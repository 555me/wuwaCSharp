using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;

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
			Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewNodeUnlockAnim);
			if (player != null && player.TryGetValue(Id, out var value))
			{
				return value;
			}
			return true;
		}
		set
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewNodeUnlockAnim);
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, bool>();
			}
			dictionary[Id] = value;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewNodeUnlockAnim, dictionary);
		}
	}

	public bool HasRedDot
	{
		get
		{
			Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewNodeRedDot);
			if (player != null && player.TryGetValue(Id, out var value))
			{
				return value;
			}
			return true;
		}
		set
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewNodeRedDot);
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, bool>();
			}
			dictionary[Id] = value;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewNodeRedDot, dictionary);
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
