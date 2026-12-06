using System.Globalization;
using System.Text.RegularExpressions;

namespace PharmacyManagement.Helpers
{
    /// <summary>
    /// Small reusable input checks.
    /// Part 1 are pure checks on text (return true / false).
    /// Part 2 are checks on a control: when the check fails they show a
    /// warning, put the cursor in the control and return false, so a form
    /// can simply write:   if (!Validator.Required(txtName, "Name")) return;
    /// </summary>
    public static class Validator
    {
        // ------------------------------------------------------------------
        // Part 1 - pure checks on text
        // ------------------------------------------------------------------

        /// <summary>True when the text contains something else than spaces.</summary>
        public static bool Required(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        /// <summary>Simple e-mail check: something@something.something without spaces.</summary>
        public static bool IsValidEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }
            return Regex.IsMatch(value.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        /// <summary>Phone check: digits, spaces, + - ( ) only, with 6 to 15 digits.</summary>
        public static bool IsValidPhone(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            string text = value.Trim();
            if (!Regex.IsMatch(text, @"^\+?[0-9 ()\-]+$"))
            {
                return false;
            }

            int digits = 0;
            foreach (char c in text)
            {
                if (char.IsDigit(c)) digits++;
            }
            return digits >= 6 && digits <= 15;
        }

        /// <summary>
        /// Converts text to a decimal number (uses the decimal sign of Windows).
        /// Thousands separators are NOT accepted on purpose: .NET simply drops them,
        /// so on a computer with "." as decimal sign the text "2,50" would be read
        /// as 250 and a price would be saved 100 times too high. Now such a text is
        /// refused and the user is asked to type the number again.
        /// </summary>
        public static bool TryParseDecimal(string value, out decimal result)
        {
            const NumberStyles style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            return decimal.TryParse((value ?? "").Trim(), style, CultureInfo.CurrentCulture, out result);
        }

        /// <summary>Converts text to a decimal number that is zero or more.</summary>
        public static bool TryParseNonNegativeDecimal(string value, out decimal result)
        {
            return TryParseDecimal(value, out result) && result >= 0;
        }

        /// <summary>Converts text to a whole number.</summary>
        public static bool TryParseInt(string value, out int result)
        {
            return int.TryParse((value ?? "").Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out result);
        }

        /// <summary>Converts text to a whole number that is zero or more.</summary>
        public static bool TryParseNonNegativeInt(string value, out int result)
        {
            return TryParseInt(value, out result) && result >= 0;
        }

        // ------------------------------------------------------------------
        // Part 2 - checks on a control, with a warning for the user
        // ------------------------------------------------------------------

        /// <summary>Shows the warning, moves the cursor to the control and returns false.</summary>
        public static bool Fail(Control control, string message)
        {
            UiHelper.ShowWarning(message);
            if (control != null && control.CanFocus)
            {
                control.Focus();
            }
            return false;
        }

        /// <summary>The control (TextBox, ComboBox, ...) must contain text.</summary>
        public static bool Required(Control control, string fieldName)
        {
            if (Required(control.Text))
            {
                return true;
            }
            return Fail(control, fieldName + " is required.");
        }

        /// <summary>The text may not be longer than the database column.</summary>
        public static bool MaxLength(Control control, string fieldName, int maxLength)
        {
            if (control.Text.Trim().Length <= maxLength)
            {
                return true;
            }
            return Fail(control, fieldName + " can have at most " + maxLength + " characters.");
        }

        /// <summary>An item must be chosen in the ComboBox.</summary>
        public static bool Selected(ComboBox comboBox, string fieldName)
        {
            if (comboBox.SelectedIndex >= 0)
            {
                return true;
            }
            return Fail(comboBox, "Please choose a value for " + fieldName + ".");
        }

        /// <summary>E-mail may be empty, but if it is filled in it must look like an e-mail address.</summary>
        public static bool OptionalEmail(Control control, string fieldName)
        {
            if (!Required(control.Text) || IsValidEmail(control.Text))
            {
                return true;
            }
            return Fail(control, fieldName + " is not a valid e-mail address (example: name@example.com).");
        }

        /// <summary>Phone must be valid. When required is false an empty box is accepted.</summary>
        public static bool Phone(Control control, string fieldName, bool required)
        {
            if (!Required(control.Text))
            {
                return required ? Fail(control, fieldName + " is required.") : true;
            }
            if (IsValidPhone(control.Text))
            {
                return true;
            }
            return Fail(control, fieldName + " is not a valid phone number. Use digits, spaces, + or - (6 to 15 digits).");
        }

        /// <summary>The control must contain a number that is zero or more, e.g. a price.</summary>
        public static bool NonNegativeDecimal(Control control, string fieldName, out decimal value)
        {
            if (TryParseNonNegativeDecimal(control.Text, out value))
            {
                return true;
            }
            string example = (12.5m).ToString("0.00");      // shows the decimal sign of this computer
            return Fail(control, fieldName + " must be a number that is zero or more, "
                + "written without thousands separators (example: " + example + ").");
        }

        /// <summary>The control must contain a whole number that is zero or more, e.g. a quantity.</summary>
        public static bool NonNegativeInt(Control control, string fieldName, out int value)
        {
            if (TryParseNonNegativeInt(control.Text, out value))
            {
                return true;
            }
            return Fail(control, fieldName + " must be a whole number that is zero or more.");
        }
    }
}
