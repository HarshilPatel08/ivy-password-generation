namespace IVYPasswordGenerator.Apps;

[App(icon: Icons.Key, path: ["Password Generator"])]
public class PasswordGeneratorPage : ViewBase
{
    public override object? Build()
    {
        var service = UseService<IPasswordGeneratorService>();

        var length = this.UseState<int>(16);

        // Multi-select state for character types
        var charTypes = this.UseState<string[]>(new[] { "Uppercase", "Lowercase", "Numeric", "Special" });

        // Options for the select input
        var charTypeOptions = new[]
        {
            new Option<string>("ABC", "Uppercase"),
            new Option<string>("abc", "Lowercase"),
            new Option<string>("123", "Numeric"),
            new Option<string>("#&@", "Special")
        };

        var password = this.UseState<string>("");
        var error = this.UseState<string?>(() => null);
        var copied = this.UseState<bool>(false);

        void Generate()
        {
            copied.Set(false);

            if (length.Value < 8 || length.Value > 128)
            {
                error.Set($"Length must be between 8 and 128. Current: {length.Value}");
                return;
            }

            if (charTypes.Value.Length == 0)
            {
                error.Set("Select at least one character option.");
                return;
            }

            error.Set((string?)null);

            var includeUpper = charTypes.Value.Contains("Uppercase");
            var includeLower = charTypes.Value.Contains("Lowercase");
            var includeNumeric = charTypes.Value.Contains("Numeric");
            var includeSpecial = charTypes.Value.Contains("Special");

            password.Set(service.GeneratePassword(
                length.Value,
                includeLower,
                includeUpper,
                includeNumeric,
                includeSpecial
            ));
        }

        object? ErrorCallout()
            => error.Value != null ? new Callout(error.Value, variant: CalloutVariant.Error) : null;

        object? CopiedCallout()
            => copied.Value ? new Callout("Copied to clipboard", variant: CalloutVariant.Success) : null;

        return Layout.Vertical(new Card(
            Layout.Vertical(
                Text.H1("Password Generator").Color(Colors.Blue),
                Text.Block("Generate secure passwords using the options below."),
                Text.Block(""),
                ErrorCallout(),
                CopiedCallout(),
                Text.Block(""),

                // Password length input (slider)
                Layout.Horizontal(
                    Text.Block("Password Length"),
                    length.ToSliderInput()
                        .Min(8)
                        .Max(128)
                        .Step(1),
                    Text.Block(length.Value.ToString())
                ),

                Text.Block(""),

                // Multi-variant character type selection (checkbox style)
                Text.Block("Character Types"),
                Layout.Horizontal(
                    charTypes.ToSelectInput(charTypeOptions)
                             .Variant(SelectInputs.List)
                             .Placeholder("Select character types")
                ),
                // .Style("display: flex !important; flex-wrap: wrap; gap: 16px;"),
                Text.Block(""),

                // Generate button
                Layout.Horizontal(
                    new Button("Generate", _ => Generate()).Primary()
                ),
                Text.Block(""),

                // Result with copy button
                Layout.Horizontal(
                    Text.Block("Result"),
                    password.ToTextInput(placeholder: "Generated password will appear here").Width(119),
                    new Button("Copy", _ =>
                    {
                        if (!string.IsNullOrEmpty(password.Value))
                        {
                            TextCopy.ClipboardService.SetText(password.Value);
                            copied.Set(true);
                        }
                    })
                )
            )
            .Align(Align.Center)
            .Padding(16)
        )
        .Width(200))
        .Align(Align.Center);
    }
}
