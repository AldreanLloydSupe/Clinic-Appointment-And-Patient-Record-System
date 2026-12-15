using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    /// <summary>
    /// Philippine phone number box: a fixed "+63" prefix followed by a box that accepts only the
    /// remaining digits (e.g. 917 123 4567). <see cref="Value"/> is stored as "+63 9171234567".
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public sealed class PhoneInput : UserControl
    {
        public const string CountryCode = "+63";
        private const int MaxDigits = 10;
        public const string InvalidMobileMessage = "Enter a valid mobile number: +63 followed by 10 digits starting with 9.";

        private readonly Label prefixLabel;
        private readonly TextBox numberBox;
        private bool cleaning;

        public PhoneInput()
        {
            AutoScaleMode = AutoScaleMode.None;
            Margin = new Padding(3, 4, 3, 4);
            Size = new Size(182, 27);

            numberBox = new TextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "9XX XXX XXXX",
                Margin = Padding.Empty
            };
            prefixLabel = new Label
            {
                Text = CountryCode,
                Dock = DockStyle.Left,
                Width = 40,
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(236, 240, 244),
                ForeColor = Color.FromArgb(70, 80, 95),
                Margin = Padding.Empty
            };

            // The control added last is docked first: "+63" on the left, the number fills the rest.
            Controls.Add(numberBox);
            Controls.Add(prefixLabel);

            numberBox.KeyPress += (_, e) =>
            {
                if (char.IsControl(e.KeyChar))
                {
                    return;
                }

                // Digits only, and at most 10 of them (typing over a selection is allowed).
                if (!char.IsAsciiDigit(e.KeyChar) || numberBox.TextLength - numberBox.SelectionLength >= MaxDigits)
                {
                    e.Handled = true;
                }
            };
            // Also cleans pasted text such as "0917-123-4567" or "+63 917 123 4567".
            numberBox.TextChanged += (_, _) =>
            {
                if (cleaning)
                {
                    return;
                }

                var digits = Normalize(numberBox.Text);
                if (digits != numberBox.Text)
                {
                    cleaning = true;
                    numberBox.Text = digits;
                    numberBox.SelectionStart = digits.Length;
                    cleaning = false;
                }
            };
            prefixLabel.Click += (_, _) => numberBox.Focus();
        }

        /// <summary>When true (clinic's own phone), a 9-digit landline such as +63 2 8123 4567 is also valid.</summary>
        [DefaultValue(false)]
        public bool AllowLandline { get; set; }

        /// <summary>"+63 9171234567", or an empty string when nothing is entered. Accepts any stored format when set.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Value
        {
            get => numberBox.Text.Length == 0 ? string.Empty : $"{CountryCode} {numberBox.Text}";
            set => numberBox.Text = Normalize(value ?? string.Empty);
        }

        [Browsable(false)]
        public bool IsEmpty => numberBox.Text.Length == 0;

        /// <summary>Mobile: 10 digits starting with 9. With <see cref="AllowLandline"/>: 9 or 10 digits.</summary>
        [Browsable(false)]
        public bool IsValid
        {
            get
            {
                var digits = numberBox.Text;
                return AllowLandline
                    ? digits.Length is 9 or MaxDigits
                    : digits.Length == MaxDigits && digits[0] == '9';
            }
        }

        [DefaultValue(false)]
        public bool ReadOnly
        {
            get => numberBox.ReadOnly;
            set => numberBox.ReadOnly = value;
        }

        public void Clear() => numberBox.Clear();

        /// <summary>Stays exactly one text box tall (like a TextBox), even when docked into a taller layout cell.</summary>
        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (numberBox != null)
            {
                height = numberBox.PreferredHeight;
            }

            base.SetBoundsCore(x, y, width, height, specified);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            Height = numberBox.PreferredHeight;
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            numberBox.Focus();
        }

        /// <summary>
        /// Keeps only the national digits: drops a leading 63 country code or 0 trunk prefix.
        /// Extra digits are kept (not cut off) so a malformed stored number shows as invalid instead of
        /// being silently changed.
        /// </summary>
        internal static string Normalize(string text)
        {
            var digits = new string(text.Where(char.IsAsciiDigit).ToArray());
            if (digits.Length > MaxDigits && digits.StartsWith("63", StringComparison.Ordinal))
            {
                digits = digits[2..];
            }

            return digits.TrimStart('0');
        }
    }
}
