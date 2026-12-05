using System;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.HonamiStory;

public abstract class HonamiStoryQuestDataBase : IStaticVariableResetter
{
	public HonamiStoryActivityData ActivityData;

	public EHonamiStoryQuestType TaskType = EHonamiStoryQuestType.Main;

	private static int IdInternal;

	public int Id;

	public bool IsInDungeon => HonamiStoryUtil.CheckInHonamiStoryDungeon();

	static HonamiStoryQuestDataBase()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		IdInternal = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		IdInternal = 0;
	}

	public HonamiStoryQuestDataBase()
	{
		ActivityData = HonamiStoryModel.Instance.GetActivityData();
		Id = IdInternal++;
	}

	public bool DoMapTrack(bool isTrack)
	{
		if (!CanMapTrack())
		{
			return false;
		}
		return MapTrack(isTrack);
	}

	public abstract string GetNameKey();

	public abstract string GetDesc();

	public abstract int GetRewardId();

	public abstract bool IsFinished();

	public abstract LevelPlayInfo? GetLevelPlayInfo();

	public abstract BehaviorTreeViewShowData? GetTreeShowData();

	public abstract bool CanMapTrack();

	public abstract bool MapTrack(bool isTrack);
}
