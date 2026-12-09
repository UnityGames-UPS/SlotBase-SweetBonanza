using System;
using System.Text;
using System.Globalization;
using TMPro;

namespace SweetBonanza.View
{
    /// <summary>
    /// Formats numbers and currencies into TextMeshPro sprite tags.
    /// Sweet Bonanza TMP Sprite Assets map indices 0..9 to digits 0..9, index 10 to '.', and index 11 to '$'.
    /// </summary>
    internal static class SpriteTextUtility
    {
        private const string DotSprite = "<sprite=10>";
        private const string XSprite = "<sprite name=\"x\">";
        private static readonly string[] DigitSprites =
        {
            "<sprite=0>", "<sprite=1>", "<sprite=2>", "<sprite=3>", "<sprite=4>",
            "<sprite=5>", "<sprite=6>", "<sprite=7>", "<sprite=8>", "<sprite=9>"
        };
        private static readonly StringBuilder SharedBuilder = new StringBuilder(128);

        private static void AppendSpriteChars(StringBuilder sb, string source, bool includeDot = false)
        {
            for (int i = 0; i < source.Length; i++)
            {
                char c = source[i];
                if (c >= '0' && c <= '9')
                {
                    sb.Append(DigitSprites[c - '0']);
                }
                else if (includeDot && c == '.')
                {
                    sb.Append(DotSprite);
                }
            }
        }

        /// <summary>
        /// Formats an amount into TMP sprite index tags (<sprite=0>..<sprite=11>).
        /// If targetText has no spriteAsset assigned, falls back to plain numeric string.
        /// </summary>
        /// <summary>Amount as plain text: decimals only when there are real digits (24 -> "24", 2.5 -> "2.5", 1.25 -> "1.25").</summary>
        internal static string FormatAmount(double amount)
        {
            if (amount < 0) amount = 0;
            return amount.ToString("0.##", CultureInfo.InvariantCulture);
        }

        internal static string FormatWithSpriteAsset(double amount, TMP_Text targetText)
        {
            if (targetText != null && targetText.spriteAsset == null)
            {
                return FormatAmount(amount);
            }

            return FormatSpriteAmount(amount);
        }

        /// <summary>
        /// Formats an integer count into TMP sprite index tags (<sprite=0>..<sprite=9>).
        /// If targetText has no spriteAsset assigned, falls back to plain integer string.
        /// </summary>
        internal static string FormatCountWithSpriteAsset(int count, TMP_Text targetText)
        {
            if (targetText != null && targetText.spriteAsset == null)
            {
                if (count < 0) count = 0;
                return count.ToString(CultureInfo.InvariantCulture);
            }

            return FormatCount(count);
        }

        /// <summary>
        /// Formats an integer count into Sweet Bonanza TMP sprite tags.
        /// (e.g. 10 -> "<sprite=1><sprite=0>")
        /// </summary>
        private static string FormatCount(int count)
        {
            if (count < 0) count = 0;
            string s = count.ToString(CultureInfo.InvariantCulture);

            SharedBuilder.Clear();
            AppendSpriteChars(SharedBuilder, s);
            return SharedBuilder.ToString();
        }

        /// <summary>
        /// Formats an amount into sprite index tags.
        /// </summary>
        private static string FormatSpriteAmount(double amount)
        {
            SharedBuilder.Clear();
            AppendSpriteChars(SharedBuilder, FormatAmount(amount), includeDot: true);
            return SharedBuilder.ToString();
        }

        /// <summary>
        /// Formats top tumble win text.
        /// </summary>
        internal static string FormatTopTumbleWin(double amount, TMP_Text targetText = null)
        {
            return FormatWithSpriteAsset(amount, targetText);
        }

        /// <summary>
        /// Formats formula display: "[BaseWin] x [RunningMultiplier]" (e.g. "5 x 30").
        /// </summary>
        internal static string FormatTopTumbleWinFormula(double baseWin, int runningMultiplier, TMP_Text targetText = null)
        {
            string winStr = FormatTopTumbleWin(baseWin, targetText);
            string multDigits = FormatCountWithSpriteAsset(runningMultiplier, targetText);
            return $"{winStr} <sprite name=\"x\"> {multDigits}";
        }

        /// <summary>
        /// Formats bomb multiplier values into sprite tags with an "x" suffix.
        /// (e.g. 2 -> "<sprite=2><sprite name=\"x\">")
        /// (e.g. 50 -> "<sprite=5><sprite=0><sprite name=\"x\">")
        /// </summary>
        internal static string FormatBombMultiplier(int multiplier)
        {
            if (multiplier <= 0) return string.Empty;

            string s = multiplier.ToString(CultureInfo.InvariantCulture);
            SharedBuilder.Clear();
            AppendSpriteChars(SharedBuilder, s);
            SharedBuilder.Append(XSprite);
            return SharedBuilder.ToString();
        }
    }
}
