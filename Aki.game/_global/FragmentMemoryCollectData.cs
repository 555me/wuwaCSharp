using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;

public class FragmentMemoryCollectData
{
	private int Id;

	private int Flag;

	private FragmentMemoryTopicData? TopicData;

	private double FinishTime;

	public int GetId()
	{
		return Id;
	}

	public int GetFlag()
	{
		return Flag;
	}

	public bool GetIfCanGetReward()
	{
		if (GetIfUnlock())
		{
			return !GetIfGetReward();
		}
		return false;
	}

	public bool GetIfUnlock()
	{
		return (Flag & 1) == 1;
	}

	public FragmentMemoryTopicData? GetTopicData()
	{
		return TopicData;
	}

	public bool GetIfGetReward()
	{
		return ((Flag >> 1) & 1) == 1;
	}

	public int GetTraceEntityId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryCollect config = GetConfig();
		return config.TraceEntityId;
	}

	public int GetTraceMarkId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryCollect config = GetConfig();
		return config.TraceMarkId;
	}

	public int GetTrackMapId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryCollect config = GetConfig();
		return config.TrackMapId;
	}

	public List<int> GetQuestList()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryCollect config = GetConfig();
		return new List<int>(config.GetQuestIdListArray());
	}

	public double GetFinishTime()
	{
		return FinishTime;
	}

	public void PhraseFromConfig(PhotoMemoryCollect config)
	{
		Id = config.Id;
	}

	public int GetRank()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryCollect config = GetConfig();
		return config.Rank;
	}

	public void Phrase(PhotoMemoryCollectInfo data)
	{
		Id = data.Id;
		Flag = data.Flag;
		FinishTime = (double)MathUtils.Instance.LongToBigInt(data.CollectTime) / 1000.0;
		EventSystem.Instance.Emit(EEventName.FragmentRewardRedDot, Id);
	}

	public string GetTimeText()
	{
		if (FinishTime == 0.0)
		{
			return "";
		}
		return TimeUtil.Instance.DateFormatString(FinishTime);
	}

	public void BindSourceTopic(FragmentMemoryTopicData topicData)
	{
		TopicData = topicData;
	}

	public ClueEntrance GetClueEntrance()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return FragmentMemoryConfig.Instance.GetClueEntrance(GetClueId()).Value;
	}

	public IReadOnlyList<ClueContent> GetClueContent()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		FragmentMemoryConfig instance = FragmentMemoryConfig.Instance;
		ClueEntrance clueEntrance = GetClueEntrance();
		return instance.GetClueContent(clueEntrance.ContentGroupId);
	}

	public int GetClueId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryCollect config = GetConfig();
		return config.ClueId;
	}

	public PhotoMemoryCollect GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return FragmentMemoryConfig.Instance.GetPhotoMemoryCollectById(Id).Value;
	}

	public string GetTitle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryCollect config = GetConfig();
		return config.Title;
	}

	public string GetTipsDesc()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryCollect config = GetConfig();
		return config.TipsDesc;
	}

	public string GetDesc()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryCollect config = GetConfig();
		return config.Desc;
	}

	public int GetDropId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryCollect config = GetConfig();
		return config.DropId;
	}

	public List<TItem> GetPreviewReward()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		DropPackage value = RewardConfig.Instance.GetDropPackage(GetDropId()).Value;
		Dictionary<int, int> dictionary = value.DropPreview();
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key = item2.Key;
			int value2 = item2.Value;
			TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value2);
			list.Add(item);
		}
		return list;
	}

	public string GetThemeBg()
	{
		return GetBgResource();
	}

	public string GetBgResource()
	{
		return PlayerInfoModel.Instance.GetPlayerGender() switch
		{
			EPlayerGender.Male => GetMaleBgResource(), 
			EPlayerGender.Female => GetFemaleBgResource(), 
			_ => "", 
		};
	}

	private string GetMaleBgResource()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryCollect config = GetConfig();
		return config.BgResourceM;
	}

	private string GetFemaleBgResource()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryCollect config = GetConfig();
		return config.BgResourceF;
	}
}
