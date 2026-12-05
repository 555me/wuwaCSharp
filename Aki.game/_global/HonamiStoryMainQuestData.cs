using System;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryMainQuestData : HonamiStoryQuestDataBase
{
	private readonly int ActivityQuestId;

	public HonamiStoryMainQuestData()
	{
		TaskType = EHonamiStoryQuestType.Main;
		ActivityQuestId = ActivityData.ActivityQuestId;
	}

	public override LevelPlayInfo? GetLevelPlayInfo()
	{
		if (!IsInDungeon)
		{
			return null;
		}
		int curAreaId = HonamiStoryModel.Instance.CurAreaId;
		HonamiStoryAreaData honamiStoryAreaData = ActivityData.GetHonamiStoryAreaData(curAreaId);
		if (honamiStoryAreaData == null)
		{
			return null;
		}
		return LevelPlayModel.Instance.GetLevelPlayInfo(honamiStoryAreaData.LevelPlayId);
	}

	public override string GetNameKey()
	{
		if (IsInDungeon)
		{
			LevelPlayInfo levelPlayInfo = GetLevelPlayInfo();
			if (levelPlayInfo != null)
			{
				return levelPlayInfo.NameKey;
			}
		}
		Quest quest = QuestNewModel.Instance.GetQuest(ActivityQuestId);
		if (quest == null)
		{
			return "";
		}
		return quest.NameKey;
	}

	public override string GetDesc()
	{
		if (IsInDungeon)
		{
			return "";
		}
		Quest quest = QuestNewModel.Instance.GetQuest(ActivityQuestId);
		if (quest == null)
		{
			return "";
		}
		return quest.QuestDescribe;
	}

	public override int GetRewardId()
	{
		if (IsInDungeon)
		{
			LevelPlayInfo levelPlayInfo = GetLevelPlayInfo();
			if (levelPlayInfo != null)
			{
				return levelPlayInfo.RewardId;
			}
		}
		return QuestNewModel.Instance.GetQuest(ActivityQuestId)?.RewardId.GetValueOrDefault() ?? 0;
	}

	public override bool IsFinished()
	{
		return HonamiStoryUtil.CheckActivityQuestFinished();
	}

	public override bool CanMapTrack()
	{
		return false;
	}

	public override bool MapTrack(bool isTrack)
	{
		Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "主线任务不能追踪", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	public override BehaviorTreeViewShowData? GetTreeShowData()
	{
		bool flag = HonamiStoryUtil.CheckInActivityQuest();
		if (!IsInDungeon & flag)
		{
			return QuestNewModel.Instance.GetQuest(ActivityQuestId)?.Tree?.GetBlackBoard()?.CreateShowData();
		}
		return GetLevelPlayInfo()?.Tree?.GetBlackBoard()?.CreateShowData();
	}
}
