using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;

public class QuestReviewLineData(QuestReviewLine config)
{
	public bool SkipAnim;

	private readonly QuestReviewLine Config = config;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewLine config = Config;
			return config.Id;
		}
	}

	public int DisplayOrder
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewLine config = Config;
			return config.DisplayOrder;
		}
	}

	public int StartNode
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewLine config = Config;
			return config.StartNodeId;
		}
	}

	public string LineColorHex
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewLine config = Config;
			return "#" + config.LineColor;
		}
	}

	public string StarIcon
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewLine config = Config;
			return config.StarIcon;
		}
	}

	public string RoundIcon
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewLine config = Config;
			return config.RoundIcon;
		}
	}

	public string ShowSeqName
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewLine config = Config;
			return config.ShowSeqName;
		}
	}

	public string DestroySeqName
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QuestReviewLine config = Config;
			return config.DestroySeqName;
		}
	}

	public string NodeFirstActivateSeqName => DisplayOrder switch
	{
		1 => "FristActivate", 
		2 => "FristActivate2", 
		3 => "FristActivate3", 
		_ => "FristActivate", 
	};

	public EQuestReviewLineState State { get; private set; } = EQuestReviewLineState.Show;

	public bool IsShow
	{
		get
		{
			if (Id == 3200)
			{
				return HasFused;
			}
			return State != EQuestReviewLineState.Hide;
		}
	}

	public bool IsFirstTimeShow
	{
		get
		{
			bool value = true;
			LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewLineUnlockAnim)?.TryGetValue(Id, out value);
			return value;
		}
		set
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewLineUnlockAnim) ?? new Dictionary<int, bool>();
			dictionary[Id] = value;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewLineUnlockAnim, dictionary);
		}
	}

	public bool IsDestroy => State == EQuestReviewLineState.Destroy;

	public bool IsFirstTimeDestroy
	{
		get
		{
			bool value = true;
			LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewLineDestroyAnim)?.TryGetValue(Id, out value);
			return value;
		}
		set
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewLineDestroyAnim) ?? new Dictionary<int, bool>();
			dictionary[Id] = value;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewLineDestroyAnim, dictionary);
		}
	}

	public bool IsFusionLine => DestroySeqName == "Change";

	public bool IsTempLine { get; set; }

	public bool HasFused
	{
		get
		{
			return LocalStorage.GetPlayer(ELocalStoragePlayerKey.QuestReviewNewLineHasFused, defaultValue: false);
		}
		set
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewNewLineHasFused, value);
		}
	}

	public void UpdateByServerData(QuestReviewLineInfo data)
	{
		if (data.DestroyCondition)
		{
			State = EQuestReviewLineState.Destroy;
		}
		else if (data.ShowCondition)
		{
			State = EQuestReviewLineState.Show;
		}
		else
		{
			State = EQuestReviewLineState.Hide;
		}
	}
}
