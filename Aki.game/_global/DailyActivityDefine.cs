using System;
using System.Collections.Generic;

public class DailyActivityDefine
{
	public class RewardTuple
	{
		public int Id;

		public int Num;

		public bool Received;

		public bool IsDoubleRewardVisible;
	}

	public interface IActivityGoalData
	{
		int Id { get; set; }

		int Goal { get; set; }

		List<TItem> Rewards { get; set; }

		bool Achieved { get; set; }

		EDailyActiveState State { get; set; }
	}

	public class ActivityGoalData
	{
		public int Id { get; set; }

		public int Goal { get; set; }

		public List<TItem> Rewards { get; set; }

		public bool Achieved { get; set; }

		public EDailyActiveState State { get; set; }
	}

	public enum EDailyActivityMainTab
	{
		Daily = 1,
		Weekly
	}

	public interface IDailyActivityMainTabData
	{
		EDailyActivityMainTab TabType { get; set; }

		bool IsFinished { get; set; }
	}

	public class DailyActivityMainTabData : IDailyActivityMainTabData
	{
		public EDailyActivityMainTab TabType { get; set; }

		public bool IsFinished { get; set; }
	}

	public interface IActivityRewardPanelDataAdapter
	{
		double CurrentValue { get; }

		double MaxValue { get; }

		IReadOnlyDictionary<int, IActivityGoalData> GoalMap { get; }

		List<int> GetCanRewardIdList();

		void RequestReward(List<int> idList, Action onClose);

		List<TItem> GetRewardById(int id);
	}

	public const int DAILY_ACTIVITY_HELP = 27;

	public const string REWARD_BACKGROUND_COLOR_UNFINISHED = "00000033";

	public const string REWARD_BACKGROUND_COLOR_FINISHED = "F3EAAB1E";

	public const int WEEKLY_REFRESH_TIME_STORAGE_KEY = 999;
}
