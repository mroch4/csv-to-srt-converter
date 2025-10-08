namespace CSV_to_SRT.Tests
{
    [TestClass]
    public sealed class TimeFormatterTests
    {
        [DataTestMethod]
        [DataRow("", "", "00:00:00,000 --> 00:00:00,000")]
        [DataRow("0", "0", "00:00:00,000 --> 00:00:00,000")]
        [DataRow("0", "2", "00:00:00,000 --> 00:00:02,000")]
        [DataRow("10", "20", "00:00:10,000 --> 00:00:20,000")]
        [DataRow("30", "45:30", "00:00:30,000 --> 00:45:30,000")]
        [DataRow("5:30", "10:45", "00:05:30,000 --> 00:10:45,000")]
        [DataRow("0:0:15", "0:1:30", "00:00:15,000 --> 00:01:30,000")]
        [DataRow("1:2:3", "4:5:6", "01:02:03,000 --> 04:05:06,000")]
        [DataRow("1:30:45", "2:15:30", "01:30:45,000 --> 02:15:30,000")]
        [DataRow("01:23:45", "01:25:30", "01:23:45,000 --> 01:25:30,000")]
        [DataRow("23:59:59", "24:00:00", "23:59:59,000 --> 24:00:00,000")]
        public void TimeFormatter_ReturnsExpectedSRTFormat(string startTime, string endTime, string expected)
        {
            // Act
            var result = startTime.TimeFormatter(endTime);

            // Assert
            Assert.AreEqual(expected, result);
        }
    }
}