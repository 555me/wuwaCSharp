using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class FragmentMemoryTopicData
{
	private int Id;

	private List<FragmentMemoryCollectData> FragmentMemoryCollectDataList = new List<FragmentMemoryCollectData>();

	private bool UnlockState = true;

	public int GetId()
	{
		return Id;
	}

	public void Phrase(PhotoMemoryTopicInfo data)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		Id = data.Id;
		UnlockState = data.IsUnlock;
		FragmentMemoryCollectDataList = new List<FragmentMemoryCollectData>();
		foreach (PhotoMemoryCollectInfo collectInfo in data.CollectInfos)
		{
			FragmentMemoryCollectData fragmentMemoryCollectData = new FragmentMemoryCollectData();
			fragmentMemoryCollectData.Phrase(collectInfo);
			fragmentMemoryCollectData.PhraseFromConfig(FragmentMemoryConfig.Instance.GetPhotoMemoryCollectById(collectInfo.Id).Value);
			fragmentMemoryCollectData.BindSourceTopic(this);
			FragmentMemoryCollectDataList.Add(fragmentMemoryCollectData);
		}
		foreach (PhotoMemoryCollect item in FragmentMemoryConfig.Instance.GetPhotoMemoryCollectConfigListByTopicId(Id))
		{
			PhotoMemoryCollect current2 = item;
			FragmentMemoryCollectData fragmentMemoryCollectData2 = null;
			foreach (FragmentMemoryCollectData fragmentMemoryCollectData4 in FragmentMemoryCollectDataList)
			{
				if (fragmentMemoryCollectData4.GetId() == current2.Id)
				{
					fragmentMemoryCollectData2 = fragmentMemoryCollectData4;
					break;
				}
			}
			if (fragmentMemoryCollectData2 == null)
			{
				FragmentMemoryCollectData fragmentMemoryCollectData3 = new FragmentMemoryCollectData();
				fragmentMemoryCollectData3.PhraseFromConfig(current2);
				fragmentMemoryCollectData3.BindSourceTopic(this);
				FragmentMemoryCollectDataList.Add(fragmentMemoryCollectData3);
			}
		}
		FragmentMemoryCollectDataList.Sort((FragmentMemoryCollectData a, FragmentMemoryCollectData b) => a.GetRank() - b.GetRank());
		EventSystem.Instance.Emit(EEventName.FragmentRewardTopicRedDot, Id);
	}

	public bool GetFirstOpen()
	{
		return FragmentMemoryModel.Instance.GetTopicFirstOpenRedDotState(Id);
	}

	public bool GetRedDotState()
	{
		if (!UnlockState)
		{
			return false;
		}
		if (GetFirstOpen())
		{
			return true;
		}
		foreach (FragmentMemoryCollectData fragmentMemoryCollectData in FragmentMemoryCollectDataList)
		{
			if (fragmentMemoryCollectData.GetIfCanGetReward())
			{
				return true;
			}
		}
		return false;
	}

	public bool GetCollectRedDotState()
	{
		if (!UnlockState)
		{
			return false;
		}
		foreach (FragmentMemoryCollectData fragmentMemoryCollectData in FragmentMemoryCollectDataList)
		{
			if (fragmentMemoryCollectData.GetIfCanGetReward())
			{
				return true;
			}
		}
		return false;
	}

	public ClueEntrance GetClueEntrance()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable photoMemoryTopicById = FragmentMemoryConfig.Instance.GetPhotoMemoryTopicById(Id);
		FragmentMemoryConfig instance = FragmentMemoryConfig.Instance;
		PhotoMemoryTopic value = photoMemoryTopicById.Value;
		return instance.GetClueEntrance(value.ClueId).Value;
	}

	public IReadOnlyList<ClueContent> GetClueContent()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		FragmentMemoryConfig instance = FragmentMemoryConfig.Instance;
		ClueEntrance clueEntrance = GetClueEntrance();
		return instance.GetClueContent(clueEntrance.ContentGroupId);
	}

	public List<FragmentMemoryCollectData> GetCollectDataList()
	{
		return FragmentMemoryCollectDataList;
	}

	public int GetMemoryCollectNum()
	{
		return FragmentMemoryCollectDataList.Count;
	}

	public bool GetCollectRewardDoneState()
	{
		if (FragmentMemoryCollectDataList.Count == 0)
		{
			return false;
		}
		foreach (FragmentMemoryCollectData fragmentMemoryCollectData in FragmentMemoryCollectDataList)
		{
			if (!fragmentMemoryCollectData.GetIfGetReward())
			{
				return false;
			}
		}
		return true;
	}

	public int GetFinishCollectNum()
	{
		int num = 0;
		foreach (FragmentMemoryCollectData fragmentMemoryCollectData in FragmentMemoryCollectDataList)
		{
			if (fragmentMemoryCollectData.GetIfUnlock())
			{
				num++;
			}
		}
		return num;
	}

	public bool GetAllCollectState()
	{
		foreach (FragmentMemoryCollectData fragmentMemoryCollectData in FragmentMemoryCollectDataList)
		{
			if (!fragmentMemoryCollectData.GetIfUnlock())
			{
				return false;
			}
		}
		return true;
	}

	public bool GetUnlockState()
	{
		return UnlockState;
	}

	public PhotoMemoryTopic GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return FragmentMemoryConfig.Instance.GetPhotoMemoryTopicById(Id).Value;
	}

	public string GetConditionDesc()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryTopic config = GetConfig();
		return LevelGeneralCommons.GetConditionGroupHintText(config.ConditionGroupId) ?? "";
	}
}
