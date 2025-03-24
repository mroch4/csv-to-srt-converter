using static System.Int32;
using static System.String;

namespace CSV_to_SRT
{
	public static class Helpers
	{
		public static string TimeFormatter(this string t1, string t2)
		{
			var t1P = t1.PaddingFormatter();
			var t2P = t2.PaddingFormatter();

			return $"{t1P},000 --> {t2P},000";
		}

		public static string PaddingFormatter(this string t)
		{
			var members = new List<string>();

			var stringMembers = t.Split(":").ToList();
			switch (stringMembers.Count)
			{
				case 0:
					members.Add("00");
					members.Add("00");
					members.Add("00");
					break;
				case 1:
					members.Add("00");
					members.Add("00");
					break;

				case 2:
					members.Add("00");
					break;

				case 3:
					break;

				default:
					throw new NotImplementedException();
			}

			foreach (var member in stringMembers)
			{
				if (TryParse(member, out var value))
				{
					members.Add(value > 9 ? value.ToString() : $"0{value}");
				}
			}

			return Join(":", members);
		}
	}
}
