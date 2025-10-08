namespace CSV_to_SRT.Tests
{
    [TestClass]
    public sealed class PaddingFormatterTests
    {
        [DataTestMethod]
        [DataRow("", "00:00:00,000")]
        [DataRow("0", "00:00:00,000")]
        [DataRow("5", "00:00:05,000")]
        [DataRow("12", "00:00:12,000")]
        [DataRow("30", "00:00:30,000")]
        [DataRow("1:2", "00:01:02,000")]
        [DataRow("5:15", "00:05:15,000")]
        [DataRow("9:59", "00:09:59,000")]
        [DataRow("12:30", "00:12:30,000")]
        [DataRow("0:0:0", "00:00:00,000")]
        [DataRow("1:25:45", "01:25:45,000")]
        [DataRow("01:25:45", "01:25:45,000")]
        [DataRow("1:2:3", "01:02:03,000")]
        [DataRow("12:34:56", "12:34:56,000")]
        [DataRow("23:59:59", "23:59:59,000")]
        [DataRow("10:20:30", "10:20:30,000")]
        public void PaddingFormatter_ReturnsExpectedFormat(string input, string expected)
        {
            // Act
            var result = input.ToTimeFormat();

            // Assert
            Assert.AreEqual(expected, result);
        }
    }
}