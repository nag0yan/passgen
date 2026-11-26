using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Passgen;

public partial class MainWindow : Window
{
    private const int MinimumPasswordLength = 4;
    private const int MaximumPasswordLength = 128;
    private const string InvalidLengthMessage = "長さは4から128の範囲で指定してください。";

    private static readonly char[] Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
    private static readonly char[] Lowercase = "abcdefghijklmnopqrstuvwxyz".ToCharArray();
    private static readonly char[] Digits = "0123456789".ToCharArray();
    private static readonly char[] Symbols = "!@#$%^&*()-_=+[]{};:,.?".ToCharArray();

    public MainWindow()
    {
        InitializeComponent();
        GenerateButton_Click(this, new RoutedEventArgs());
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Foreground = System.Windows.Media.Brushes.DarkRed;

        if (!int.TryParse(LengthText.Text, out var length)
            || length is < MinimumPasswordLength or > MaximumPasswordLength)
        {
            StatusText.Text = InvalidLengthMessage;
            return;
        }

        var groups = new List<char[]>();
        if (UpperCheck.IsChecked == true) groups.Add(Uppercase);
        if (LowerCheck.IsChecked == true) groups.Add(Lowercase);
        if (DigitCheck.IsChecked == true) groups.Add(Digits);
        if (SymbolCheck.IsChecked == true) groups.Add(Symbols);

        if (groups.Count == 0)
        {
            StatusText.Text = "文字種を1つ以上選択してください。";
            return;
        }

        if (length < groups.Count)
        {
            StatusText.Text = "文字種の数より長くしてください。";
            return;
        }

        try
        {
            PasswordText.Text = Generate(length, groups);
            StatusText.Text = string.Empty;
        }
        catch (CryptographicException ex)
        {
            StatusText.Text = $"生成に失敗しました: {ex.Message}";
        }
    }

    private void IncreaseLengthButton_Click(object sender, RoutedEventArgs e)
    {
        AdjustPasswordLength(1);
    }

    private void DecreaseLengthButton_Click(object sender, RoutedEventArgs e)
    {
        AdjustPasswordLength(-1);
    }

    private void AdjustPasswordLength(int change)
    {
        if (!int.TryParse(LengthText.Text, out var length))
        {
            StatusText.Foreground = System.Windows.Media.Brushes.DarkRed;
            StatusText.Text = InvalidLengthMessage;
            return;
        }

        var adjustedLength = Math.Clamp(
            (long)length + change,
            MinimumPasswordLength,
            MaximumPasswordLength);
        LengthText.Text = adjustedLength.ToString();
        StatusText.Text = string.Empty;
    }

    private static string Generate(int length, IReadOnlyList<char[]> groups)
    {
        var allCharacters = groups.SelectMany(group => group).Distinct().ToArray();
        var result = new char[length];

        for (var i = 0; i < groups.Count; i++)
        {
            result[i] = GetRandomCharacter(groups[i]);
        }

        for (var i = groups.Count; i < length; i++)
        {
            result[i] = GetRandomCharacter(allCharacters);
        }

        var remainingLength = result.Length;
        for (var i = remainingLength - 1; i > 0; i--)
        {
            var j = GetRandomIndex(i + 1);
            (result[i], result[j]) = (result[j], result[i]);
        }

        return new string(result);
    }

    private static char GetRandomCharacter(char[] characters)
    {
        return characters[GetRandomIndex(characters.Length)];
    }

    private static int GetRandomIndex(int upperBoundExclusive)
    {
        Span<byte> bytes = stackalloc byte[4];
        const ulong RandomSpaceSize = 1UL << 32;
        var limit = RandomSpaceSize - (RandomSpaceSize % (uint)upperBoundExclusive);

        do
        {
            RandomNumberGenerator.Fill(bytes);
            var value = (uint)bytes[0]
                | ((uint)bytes[1] << 8)
                | ((uint)bytes[2] << 16)
                | ((uint)bytes[3] << 24);

            if (value < limit)
            {
                return (int)(value % (uint)upperBoundExclusive);
            }
        }
        while (true);
    }

    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(PasswordText.Text))
        {
            return;
        }

        Clipboard.SetText(PasswordText.Text);
        StatusText.Foreground = System.Windows.Media.Brushes.DarkGreen;
        StatusText.Text = "クリップボードにコピーしました。";
    }
}
