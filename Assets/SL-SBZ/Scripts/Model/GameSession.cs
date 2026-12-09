using System;
using System.Collections.Generic;

namespace SweetBonanza.Model
{
    /// <summary>
    /// Single owner of session state and bet math.
    /// Written only by GameManager (Controller). Holds no UI references.
    /// </summary>
    internal class GameSession
    {
        internal GameState State = GameState.Initializing;

        internal double Balance;
        internal double BetAmount;
        internal int BetIndex;
        internal int BetLevelIndex;
        internal int[] BetLevels;
        internal float BetMultiplier;
        internal float[] AvailableBets;
        internal float AnteBetMultiplier;
        internal float BuyFeatureCostMultiplier;
        internal float MaxWinMultiplier;
        internal Dictionary<SymbolType, float[]> Payouts;

        internal bool IsAnteBetActive;
        internal bool IsInFreeSpins;
        internal int RemainingFreeSpins;
        internal int TotalFreeSpinsAwarded = 10;
        internal double AccumulatedFreeSpinsWin;
        internal bool IsAutoplaying;
        internal SpinSpeed SpinSpeed;
        internal int RemainingAutoplaySpins;

        internal bool IsIdle => State == GameState.Idle;
        internal bool CanBuyFeature => IsIdle && !IsAnteBetActive && !IsInFreeSpins && !IsAutoplaying;
        internal bool IsRoundStoppable => State == GameState.Spinning || State == GameState.DroppingInitial || State == GameState.TumblingDown;
        internal bool HasBets => AvailableBets != null && AvailableBets.Length > 0;
        internal double MinBet => StakeFor(0, 0);
        internal double MaxBet => StakeFor(AvailableBets.Length - 1, BetLevels.Length - 1);

        /// <summary>Bet actually charged per spin (base bet, or base bet x ante multiplier).</summary>
        internal double EffectiveBet => IsAnteBetActive ? BetAmount * AnteBetMultiplier : BetAmount;
        internal double BuyFeatureCost => BetAmount * BuyFeatureCostMultiplier;

        internal double GetSpinCost(double betAmount, bool isAnteBet, bool isBonusBuy)
        {
            return isBonusBuy ? betAmount * BuyFeatureCostMultiplier : (isAnteBet ? betAmount * AnteBetMultiplier : betAmount);
        }

        /// <summary>What the server charges for a spin: coin (bets[i]) x bet level x bet multiplier.</summary>
        internal double StakeFor(int coinIndex, int levelIndex)
        {
            return Math.Round((double)AvailableBets[coinIndex] * BetLevels[levelIndex] * BetMultiplier, 2);
        }

        internal void SelectBet(int coinIndex, int levelIndex)
        {
            BetIndex = Math.Max(0, Math.Min(coinIndex, AvailableBets.Length - 1));
            BetLevelIndex = Math.Max(0, Math.Min(levelIndex, BetLevels.Length - 1));
            BetAmount = StakeFor(BetIndex, BetLevelIndex);
        }

        internal bool CanStepCoin(int delta) => IsInRange(BetIndex + delta, AvailableBets.Length);
        internal bool CanStepLevel(int delta) => IsInRange(BetLevelIndex + delta, BetLevels.Length);
        internal bool CanStepTotal(int delta) => delta > 0 ? BetAmount < MaxBet : BetAmount > MinBet;

        internal bool StepCoin(int delta)
        {
            if (!CanStepCoin(delta)) return false;
            SelectBet(BetIndex + delta, BetLevelIndex);
            return true;
        }

        internal bool StepLevel(int delta)
        {
            if (!CanStepLevel(delta)) return false;
            SelectBet(BetIndex, BetLevelIndex + delta);
            return true;
        }

        /// <summary>
        /// Moves to the next higher (+1) or lower (-1) total of all coin x level combinations.
        /// When several combinations give that total, keeps the current coin, then the current level.
        /// </summary>
        internal bool StepTotal(int delta)
        {
            int bestCoin = -1, bestLevel = -1;
            double bestStake = 0;
            for (int l = 0; l < BetLevels.Length; l++)
            {
                for (int c = 0; c < AvailableBets.Length; c++)
                {
                    double stake = StakeFor(c, l);
                    bool beyond = delta > 0 ? stake > BetAmount : stake < BetAmount;
                    if (!beyond) continue;
                    bool closer = bestCoin < 0 || (delta > 0 ? stake < bestStake : stake > bestStake);
                    bool sameButPreferred = stake == bestStake && Preference(c, l) > Preference(bestCoin, bestLevel);
                    if (!closer && !sameButPreferred) continue;
                    bestStake = stake;
                    bestCoin = c;
                    bestLevel = l;
                }
            }
            if (bestCoin < 0) return false;
            SelectBet(bestCoin, bestLevel);
            return true;
        }

        internal void SelectMaxBet()
        {
            SelectBet(AvailableBets.Length - 1, BetLevels.Length - 1);
        }

        /// <summary>Selects the coin x level combination closest to the given total.</summary>
        internal void SelectCustomBet(double newBet)
        {
            if (!HasBets) return;

            int bestCoin = 0, bestLevel = 0;
            double closestDiff = double.MaxValue;
            for (int l = 0; l < BetLevels.Length; l++)
            {
                for (int c = 0; c < AvailableBets.Length; c++)
                {
                    double diff = Math.Abs(StakeFor(c, l) - newBet);
                    if (diff >= closestDiff) continue;
                    closestDiff = diff;
                    bestCoin = c;
                    bestLevel = l;
                }
            }
            SelectBet(bestCoin, bestLevel);
        }

        private int Preference(int coinIndex, int levelIndex) => (coinIndex == BetIndex ? 2 : 0) + (levelIndex == BetLevelIndex ? 1 : 0);

        private static bool IsInRange(int index, int length) => index >= 0 && index < length;
    }
}
