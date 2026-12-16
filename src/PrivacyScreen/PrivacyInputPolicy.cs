using System.Text;

namespace PrivacyScreen;

/// <summary>Recognizes local or remote unlock without forwarding keystrokes.</summary>
internal sealed class PrivacyInputPolicy
{
    private readonly string _word;
    private readonly HashSet<uint> _pressed = new();
    // The last keys typed, at most as many as the word has letters.
    private readonly StringBuilder _typed = new();
    private long _lastKeyAt;

    internal PrivacyInputPolicy(string word = PrivacyOptions.DefaultUnlockWord)
    {
        if (!PrivacyOptions.IsValidWord(word))
            throw new ArgumentException("The unlock word must be letters A-Z or digits 0-9.", nameof(word));
        _word = word.ToUpperInvariant();
    }

    internal bool OnKeyboardEvent(uint vk, uint scan, bool down, long now)
    {
        // SendInput(KEYEVENTF_UNICODE), used by Remote Desktop's TypeText,
        // arrives as VK_PACKET with the UTF-16 character in the scan code.
        if (vk == 0xE7 && scan <= char.MaxValue)
            vk = char.ToUpperInvariant((char)scan);
        // Number pad digits have their own virtual keys; the top row's equal '0'-'9'.
        else if (vk is >= 0x60 and <= 0x69)
            vk = '0' + (vk - 0x60);
        return OnKey(vk, down, now);
    }

    // Called on the hook thread. Shift/Caps do not affect letter virtual keys.
    internal bool OnKey(uint vk, bool down, long now)
    {
        if (!down) { _pressed.Remove(vk); return false; }
        if (!_pressed.Add(vk)) return false; // ignore auto-repeat
        if (vk is 0x10 or 0xA0 or 0xA1 or 0x14) return false;
        if (now - _lastKeyAt > 5000) _typed.Clear();
        _lastKeyAt = now;
        // Comparing the most recent keys, rather than counting matched letters,
        // also finds a word whose start repeats, such as "aab" typed after "aa".
        _typed.Append(vk <= char.MaxValue ? (char)vk : '\0');
        if (_typed.Length > _word.Length) _typed.Remove(0, _typed.Length - _word.Length);
        if (!_typed.Equals(_word.AsSpan())) return false;
        _typed.Clear();
        return true;
    }
}
