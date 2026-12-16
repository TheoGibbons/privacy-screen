namespace PrivacyScreen;

/// <summary>The caption shown on the black screen and the word that removes it.</summary>
internal sealed record PrivacyOptions(string Caption, string UnlockWord)
{
    internal const string DefaultCaption = "type unlock";
    internal const string DefaultUnlockWord = "unlock";
    internal const int MaxUnlockLength = 32;

    internal static PrivacyOptions Default { get; } = new(DefaultCaption, DefaultUnlockWord);

    internal const string Usage =
        "Usage: PrivacyScreen.exe [--caption \"<text>\"] [--unlock <word>]\n\n" +
        "--caption   The text in the middle of each monitor. \"\" shows a plain black screen.\n" +
        "--unlock    The word to type to remove the screen: letters A-Z and digits 0-9, any case.\n\n" +
        "Both are optional. With --unlock alone, the caption is \"type <word>\".";

    /// <summary>
    /// Reads <c>--caption</c> and <c>--unlock</c>. Throws <see cref="ArgumentException"/>
    /// with a message meant for the user.
    /// </summary>
    internal static PrivacyOptions Parse(IReadOnlyList<string> args)
    {
        string? caption = null, unlock = null;
        for (int i = 0; i < args.Count; i++)
        {
            switch (args[i])
            {
                case "--caption":
                    caption = Value(args, ref i, caption);
                    break;
                case "--unlock":
                    unlock = Value(args, ref i, unlock);
                    break;
                default:
                    throw new ArgumentException($"Unknown argument: {args[i]}");
            }
        }
        // The keyboard hook compares virtual-key codes, which equal the character
        // only for A-Z and 0-9, so nothing else could ever be typed to match.
        if (unlock != null && !IsValidWord(unlock))
            throw new ArgumentException(
                $"--unlock must be 1 to {MaxUnlockLength} letters (A-Z) or digits (0-9), not \"{unlock}\".");
        return new(
            caption ?? (unlock == null ? DefaultCaption : "type " + unlock),
            unlock ?? DefaultUnlockWord);
    }

    internal static bool IsValidWord(string word) =>
        word.Length is > 0 and <= MaxUnlockLength && word.All(char.IsAsciiLetterOrDigit);

    private static string Value(IReadOnlyList<string> args, ref int i, string? existing)
    {
        string name = args[i];
        if (existing != null) throw new ArgumentException($"{name} is given more than once.");
        if (i + 1 >= args.Count) throw new ArgumentException($"{name} needs a value.");
        return args[++i];
    }
}
