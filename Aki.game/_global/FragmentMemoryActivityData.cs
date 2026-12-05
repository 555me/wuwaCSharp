using Aki.Config;

public class FragmentMemoryActivityData : ActivityBaseData
{
	public override bool GetExDataRedPointShowState()
	{
		return EntranceRedDot();
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryActivity value = FragmentMemoryConfig.Instance.GetPhotoMemoryActivityById(Id).Value;
		int topicId = value.TopicId;
		FragmentMemoryTopicData topicDataById = FragmentMemoryModel.Instance.GetTopicDataById(topicId);
		if (topicDataById != null && topicDataById.GetCollectRewardDoneState())
		{
			return true;
		}
		return false;
	}

	public bool EntranceRedDot()
	{
		return FragmentMemoryModel.Instance.GetRedDotState();
	}

	public int GetCurrentTopicId()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		PhotoMemoryActivity value = FragmentMemoryConfig.Instance.GetPhotoMemoryActivityById(Id).Value;
		return value.TopicId;
	}
}
