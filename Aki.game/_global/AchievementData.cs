using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Launcher.Platform.PlatformSdk;

public class AchievementData
{
	public int? FinishTime;

	private int NextAchievementId;

	private int LastAchievementId = -1;

	private List<TItem> Rewards = new List<TItem>();

	private bool? HasGetRewardState = false;

	private int? CurrentProgress;

	private int? MaxProgress;

	private string ThirdPartyTrophyId = "-1";

	private int Id;

	public long UUID { get; set; }

	public void OnSetUUID(long uuid)
	{
		Id = (int)UUID;
		NextAchievementId = AchievementConfig.Instance.GetAchievementNextLink(Id);
	}

	public unsafe void PrintUnsafeAddress()
	{
		fixed (int?* finishTime = &FinishTime)
		{
		}
	}

	public AchievementData(int id)
	{
		Id = id;
		NextAchievementId = AchievementConfig.Instance.GetAchievementNextLink(Id);
	}

	public void SetLastLink(int link)
	{
		LastAchievementId = link;
	}

	public void Phrase(AchievementEntry message)
	{
		FinishTime = (int)message.FinishTime;
		HasGetRewardState = message.IsReceive;
		CurrentProgress = message.Progress.CurProgress;
		MaxProgress = message.Progress.TotalProgress;
		InitThirdPartyTrophyId();
		UpdateThirdPartyTrophyData();
	}

	private void UpdateThirdPartyTrophyData()
	{
		string thirdPartyTrophyId = GetThirdPartyTrophyId();
		if (GetFinishState() != EAchievementStateEnum.UnFinished && thirdPartyTrophyId != "-1")
		{
			KuroSdkController.Instance.UnlockSdkTrophy(thirdPartyTrophyId);
		}
	}

	public int GetId()
	{
		return Id;
	}

	private void InitThirdPartyTrophyId()
	{
		if (ThirdPartyTrophyId == "-1")
		{
			if (PlatformSdkManagerNew.Instance.IsSdkOn)
			{
				ThirdPartyTrophyId = AchievementConfig.Instance.GetThirdPartyTrophyId(Id).ToString();
			}
			else if (Info.Instance.IsXboxPlatform())
			{
				ThirdPartyTrophyId = AchievementConfig.Instance.GetXSXExternalTrophyId(Id);
			}
			else
			{
				ThirdPartyTrophyId = AchievementConfig.Instance.GetExternalTrophyId(Id);
			}
		}
	}

	public string GetThirdPartyTrophyId()
	{
		return ThirdPartyTrophyId;
	}

	public bool RedPoint()
	{
		if (EAchievementStateEnum.CanGetReward != GetFinishState())
		{
			return false;
		}
		if (!GetShowState())
		{
			return false;
		}
		return true;
	}

	public string GetIconPath()
	{
		return AchievementConfig.Instance.GetAchievementIcon(Id);
	}

	public bool IfSingleAchievement()
	{
		if (NextAchievementId == -1)
		{
			return true;
		}
		return false;
	}

	public bool GetShowState()
	{
		if (!MaxProgress.HasValue)
		{
			return false;
		}
		if (GetHiddenState() && GetFinishState() == EAchievementStateEnum.UnFinished)
		{
			return false;
		}
		if (LastAchievementId != -1 && AchievementModel.Instance.GetAchievementData(LastAchievementId).GetFinishState() != EAchievementStateEnum.HaveGetReward)
		{
			return false;
		}
		if (GetFinishState() == EAchievementStateEnum.HaveGetReward && NextAchievementId > 0)
		{
			return false;
		}
		return true;
	}

	public bool GetHiddenState()
	{
		return AchievementConfig.Instance.GetAchievementHiddenState(Id);
	}

	public string GetReplaceDesc(string searchText)
	{
		string desc = GetDesc();
		StringBuilder stringBuilder = new StringBuilder();
		string stringConfig = ConfigCommonParamById.GetStringConfig("TutorialSearchColor");
		stringBuilder.Append("<color=");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1, 1, stringBuilder2);
		handler.AppendFormatted(stringConfig?.ToLower());
		handler.AppendLiteral(">");
		stringBuilder2.Append(ref handler);
		stringBuilder.Append(searchText);
		stringBuilder.Append("</color>");
		string oldValue = searchText ?? "";
		return desc.Replace(oldValue, stringBuilder.ToString());
	}

	public string GetReplaceTitle(string searchText)
	{
		string title = GetTitle();
		StringBuilder stringBuilder = new StringBuilder();
		string stringConfig = ConfigCommonParamById.GetStringConfig("TutorialSearchColor");
		stringBuilder.Append("<color=");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1, 1, stringBuilder2);
		handler.AppendFormatted(stringConfig?.ToLower());
		handler.AppendLiteral(">");
		stringBuilder2.Append(ref handler);
		stringBuilder.Append(searchText);
		stringBuilder.Append("</color>");
		string oldValue = searchText ?? "";
		return title.Replace(oldValue, stringBuilder.ToString());
	}

	public string GetDesc()
	{
		return AchievementConfig.Instance.GetAchievementDesc(Id);
	}

	public string GetTitle()
	{
		return AchievementConfig.Instance.GetAchievementTitle(Id);
	}

	public int GetMaxStar()
	{
		if (IfSingleAchievement())
		{
			return AchievementConfig.Instance.GetAchievementLevel(Id);
		}
		AchievementData achievementData = AchievementModel.Instance.GetAchievementData(Id);
		while (achievementData != null && achievementData.NextAchievementId > 0)
		{
			achievementData = AchievementModel.Instance.GetAchievementData(achievementData.NextAchievementId);
		}
		return AchievementConfig.Instance.GetAchievementLevel(achievementData.GetId());
	}

	public int GetFinishedStar()
	{
		if (GetShowState())
		{
			int achievementLevel = AchievementConfig.Instance.GetAchievementLevel(Id);
			if (IfSingleAchievement())
			{
				if (GetFinishState() == EAchievementStateEnum.HaveGetReward || GetFinishState() == EAchievementStateEnum.CanGetReward)
				{
					return achievementLevel;
				}
				return 0;
			}
			int allLastAchievementStar = GetAllLastAchievementStar();
			if (GetFinishState() == EAchievementStateEnum.HaveGetReward || GetFinishState() == EAchievementStateEnum.CanGetReward)
			{
				return achievementLevel + allLastAchievementStar;
			}
			if (GetFinishState() == EAchievementStateEnum.UnFinished)
			{
				return allLastAchievementStar;
			}
			return ((achievementLevel - 1 >= 0) ? (achievementLevel - 1) : 0) + allLastAchievementStar;
		}
		return 0;
	}

	private int GetAllLastAchievementStar()
	{
		int num = 0;
		int lastAchievementId = LastAchievementId;
		while (lastAchievementId != -1)
		{
			AchievementData? achievementData = AchievementModel.Instance.GetAchievementData(lastAchievementId);
			num += AchievementConfig.Instance.GetAchievementLevel(lastAchievementId);
			lastAchievementId = achievementData.LastAchievementId;
		}
		return num;
	}

	public int GetAchievementShowStar()
	{
		if (GetShowState())
		{
			int achievementLevel = AchievementConfig.Instance.GetAchievementLevel(Id);
			if (!IfSingleAchievement())
			{
				if (GetFinishState() == EAchievementStateEnum.HaveGetReward || GetFinishState() == EAchievementStateEnum.CanGetReward)
				{
					return achievementLevel;
				}
				if (achievementLevel - 1 < 0)
				{
					return 0;
				}
				return achievementLevel - 1;
			}
			return achievementLevel;
		}
		return 0;
	}

	public int GetAchievementConfigStar()
	{
		return AchievementConfig.Instance.GetAchievementLevel(GetId());
	}

	public int? GetCurrentProgress()
	{
		return CurrentProgress;
	}

	public int? GetMaxProgress()
	{
		return MaxProgress;
	}

	public List<TItem> GetRewards()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (Rewards.Count == 0)
		{
			Rewards = new List<TItem>();
			Nullable achievementReward = AchievementConfig.Instance.GetAchievementReward(Id);
			if (achievementReward.HasValue)
			{
				DropPackage value = achievementReward.Value;
				int dropPreviewLength = value.DropPreviewLength;
				for (int i = 0; i < dropPreviewLength; i++)
				{
					value = achievementReward.Value;
					Nullable val = value.DropPreview(i);
					DicIntInt value2 = val.Value;
					int key = value2.Key;
					value2 = val.Value;
					int value3 = value2.Value;
					TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value3);
					Rewards.Add(item);
				}
			}
		}
		return Rewards;
	}

	public bool GetAllFinishState()
	{
		if (NextAchievementId == 0 || NextAchievementId == -1)
		{
			return GetFinishState() == EAchievementStateEnum.CanGetReward;
		}
		return false;
	}

	public int GetNextLink()
	{
		return NextAchievementId;
	}

	public bool GetIfLastAchievement()
	{
		if (IfSingleAchievement())
		{
			return true;
		}
		if (NextAchievementId == 0)
		{
			return true;
		}
		return false;
	}

	public bool CanShowStarState()
	{
		if (GetFinishState() == EAchievementStateEnum.HaveGetReward || GetFinishState() == EAchievementStateEnum.CanGetReward)
		{
			return true;
		}
		return false;
	}

	public EAchievementStateEnum GetFinishState()
	{
		if (HasGetRewardState == true)
		{
			return EAchievementStateEnum.HaveGetReward;
		}
		if (FinishTime > 0)
		{
			return EAchievementStateEnum.CanGetReward;
		}
		return EAchievementStateEnum.UnFinished;
	}

	public int GetFinishSort()
	{
		if (GetFinishState() == EAchievementStateEnum.HaveGetReward)
		{
			return 0;
		}
		if (GetFinishState() == EAchievementStateEnum.CanGetReward)
		{
			return 2;
		}
		return 1;
	}

	public long? GetFinishTime()
	{
		return FinishTime;
	}

	public int GetGroupId()
	{
		return AchievementConfig.Instance.GetAchievementGroup(Id);
	}
}
