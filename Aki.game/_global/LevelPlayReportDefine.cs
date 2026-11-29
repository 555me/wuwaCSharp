public class LevelPlayReportDefine
{
	public enum ELevelPlayReportState
	{
		Close,
		Wait,
		Open,
		Finish,
		AllPlayerGetReward,
		Hide
	}

	public interface ILevelPlayReportConfigData
	{
		int LevelPlayId { get; set; }

		string[] Vars { get; set; }

		int[] Chests { get; set; }

		int Type { get; set; }

		string[] Descs { get; set; }

		string GetBoxNumKey { get; set; }
	}

	public class LevelPlayReportConfigData : ILevelPlayReportConfigData
	{
		public int LevelPlayId { get; set; }

		public string[] Vars { get; set; }

		public int[] Chests { get; set; }

		public int Type { get; set; }

		public string[] Descs { get; set; }

		public string GetBoxNumKey { get; set; }
	}
}
