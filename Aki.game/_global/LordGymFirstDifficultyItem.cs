using Aki.Config;

public class LordGymFirstDifficultyItem : LordGymDifficultyItem
{
	private class EComponent
	{
		public const int LordToggle = 0;

		public const int LevelText = 1;

		public const int LockItem = 2;

		public const int FinishItem = 3;

		public const int RedDotItem = 4;
	}

	protected override void SetLevelText(LordGym config)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), config.FirstGuideGymTitle);
	}
}
