using System;
using System.Collections.Generic;
using System.Globalization;

using Avalonia.Data;

using AwesomeAssertions;

using NUnit.Framework;

using POETradeHelper.Common.UI.Converters;

namespace POETradeHelper.Common.UI.Tests.Converters
{
    public class NullableDecimalStringConverterTests
    {
        private readonly NullableDecimalStringConverter converter;

        public NullableDecimalStringConverterTests()
        {
            this.converter = new NullableDecimalStringConverter();
        }

        [SetCulture("")]
        [TestCaseSource(nameof(GetConvertTestCases))]
        public void ConvertShouldReturnCorrectString(decimal? value, string expected)
        {
            var result = this.converter.Convert(value, typeof(string), null, CultureInfo.CurrentCulture);

            result.Should().Be(expected);
        }

        [SetCulture("de-DE")]
        [TestCaseSource(nameof(GetConvertBackTestCases))]
        public void ConvertBackShouldReturnCorrectDecimal(string? value, decimal? expected)
        {
            var result = this.converter.ConvertBack(value, typeof(decimal?), null, CultureInfo.CurrentCulture);

            result.Should().Be(expected);
        }

        [Test]
        public void ConvertBackShouldReturnBindingNotificationForInvalidInput()
        {
            var result = this.converter.ConvertBack("abc", typeof(decimal?), null, CultureInfo.CurrentCulture);

            BindingNotification bindingNotification = result.Should().BeOfType<BindingNotification>().Which;
            bindingNotification.Error.Should()
                .BeOfType<InvalidCastException>()
                .Which.Message.Should().Be("'abc' is not a valid number.");
            bindingNotification.ErrorType.Should().Be(BindingErrorType.Error);
        }

        private static IEnumerable<TestCaseData<decimal?, string>> GetConvertTestCases()
        {
            return
            [
                new(null, string.Empty),
                new(10m, "10"),
                new(1.23m, "1.23"),
                new(1.2345m, "1.2345"),
            ];
        }

        private static IEnumerable<TestCaseData<string?, decimal?>> GetConvertBackTestCases()
        {
            return
            [
                new(string.Empty, null),
                new(null, null),
                new("1,23", 1.23m),
                new("-1,23", -1.23m),
                new("2,34", 2.34m),
            ];
        }
    }
}
