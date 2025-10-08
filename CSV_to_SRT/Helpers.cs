using static System.Int32;
using static System.String;

namespace CSV_to_SRT
{
    /// <summary>
    /// Provides utility methods for formatting time strings for SRT subtitle files.
    /// </summary>
    public static class Helpers
    {
        /// <summary>
        /// Formats two time strings into SRT subtitle time range format.
        /// </summary>
        /// <param name="startTime">The start time string (e.g., "1:30:45" or "30").</param>
        /// <param name="endTime">The end time string (e.g., "2:15:30" or "45").</param>
        /// <returns>A formatted SRT time range string (e.g., "01:30:45,000 --> 02:15:30,000").</returns>
        /// <example>
        /// <code>
        /// string result = "1:30:45".TimeFormatter("2:15:30");
        /// // Returns: "01:30:45,000 --> 02:15:30,000"
        /// </code>
        /// </example>
        public static string TimeFormatter(this string startTime, string endTime)
        {
            return $"{startTime.ToTimeFormat()} --> {endTime.ToTimeFormat()}";
        }

        /// <summary>
        /// Converts a string to HH:MM:SS time format.
        /// </summary>
        /// <param name="timeStamp">The input string containing time components separated by colons.</param>
        /// <returns>A formatted time string in HH:MM:SS format.</returns>
        /// <example>
        /// <code>
        /// string result = "1:30".ToTimeFormat();
        /// // Returns: "00:01:30,000"
        /// </code>
        /// </example>
        public static string ToTimeFormat(this string timeStamp)
        {
            if (IsNullOrEmpty(timeStamp)) return "00:00:00,000";

            var timeComponents = new int[3]; // hours, minutes, seconds

            var parts = timeStamp.Split(':', StringSplitOptions.RemoveEmptyEntries);
            // Fill from right to left (seconds, minutes, hours)
            for (var i = 0; i < Math.Min(parts.Length, 3); i++)
            {
                if (TryParse(parts[parts.Length - 1 - i], out var value))
                {
                    timeComponents[2 - i] = value;
                }
            }

            return $"{timeComponents[0]:D2}:{timeComponents[1]:D2}:{timeComponents[2]:D2},000";
        }
    }
}
