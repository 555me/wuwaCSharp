using Aki.Config;
using Aki.Protocol;

public class QuestReviewNodeData(QuestReviewNode config)
{
	private readonly QuestReviewNode Config = config;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewNode config = Config;
			return config.Id;
		}
	}

	public int PosIndex
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewNode config = Config;
			return config.PosIndex;
		}
	}

	public int QuestLine
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewNode config = Config;
			return config.QuestLine;
		}
	}

	public int Successor
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewNode config = Config;
			return config.SuccessorNodeId;
		}
	}

	public string TitleId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewNode config = Config;
			return config.Title;
		}
	}

	public string Desc
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewNode config = Config;
			return config.Desc;
		}
	}

	public string Brief
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewNode config = Config;
			return config.Brief;
		}
	}

	public string ImageSmall
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewNode config = Config;
			string imageSmallMale = config.ImageSmallMale;
			config = Config;
			return ImageGetter(imageSmallMale, config.ImageSmallFemale);
		}
	}

	public string ImageLarge
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewNode config = Config;
			string imageLargeMale = config.ImageLargeMale;
			config = Config;
			return ImageGetter(imageLargeMale, config.ImageLargeFemale);
		}
	}

	public bool ShowOnceUnlock
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewNode config = Config;
			return config.ShowOnceUnlock;
		}
	}

	public EQuestReviewNodeState State { get; private set; }

	public EQuestReviewNodeLineType LineType => EQuestReviewNodeLineType.Solid;

	public bool IsBranching
	{
		get
		{
			QuestReviewNodeData questReviewNodeDataById = QuestReviewModel.Instance.GetQuestReviewNodeDataById(Successor);
			if (questReviewNodeDataById == null)
			{
				return false;
			}
			return QuestLine != questReviewNodeDataById.QuestLine;
		}
	}

	public int Predecessor { get; set; }

	public bool IsFirstTimeShow
	{
		get
		{
			return QuestReviewModel.Instance.GetNodeFirstTimeShow(Id);
		}
		set
		{
			QuestReviewModel.Instance.SetNodeFirstTimeShow(Id, value);
		}
	}

	public bool HasRedDot
	{
		get
		{
			return QuestReviewModel.Instance.GetNodeRedDot(Id);
		}
		set
		{
			QuestReviewModel.Instance.SetNodeRedDot(Id, value);
		}
	}

	public void UpdateByServerData(QuestReviewNodeInfo data)
	{
		if (data.FinishCondition)
		{
			State = EQuestReviewNodeState.Finished;
		}
		else if (data.InProgressCondition)
		{
			State = EQuestReviewNodeState.InProgress;
		}
		else if (data.UnlockCondition)
		{
			State = EQuestReviewNodeState.Unlocked;
		}
		else
		{
			State = EQuestReviewNodeState.Locked;
		}
	}

	private string ImageGetter(string imageMale, string imageFemale)
	{
		if (string.IsNullOrEmpty(imageMale))
		{
			return imageFemale;
		}
		if (string.IsNullOrEmpty(imageFemale))
		{
			return imageMale;
		}
		return PlayerInfoModel.Instance.GetPlayerGender() switch
		{
			EPlayerGender.Male => imageMale, 
			EPlayerGender.Female => imageFemale, 
			_ => string.Empty, 
		};
	}
}
