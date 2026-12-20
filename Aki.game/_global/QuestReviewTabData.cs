using Aki.Config;
using Aki.Protocol;

public class QuestReviewTabData(QuestReviewTab config)
{
	private bool IsUnlockedInternal;

	private readonly QuestReviewTab Config = config;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewTab config = Config;
			return config.Id;
		}
	}

	public int QuestTree
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewTab config = Config;
			return config.QuestTree;
		}
	}

	public string NameId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewTab config = Config;
			return config.TabName;
		}
	}

	public bool IsUnlocked => IsUnlockedInternal;

	public bool IsSelected { get; set; }

	public bool IsFirstTimeShow
	{
		get
		{
			return QuestReviewModel.Instance.GetTabFirstTimeShow(Id);
		}
		set
		{
			QuestReviewModel.Instance.SetTabFirstTimeShow(Id, value);
		}
	}

	public void UpdateByServerData(QuestReviewTabInfo data)
	{
		IsUnlockedInternal = data.UnlockCondition;
	}
}
