using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;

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
			Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewTabUnlockAnim);
			if (player != null && player.TryGetValue(Id, out var value))
			{
				return value;
			}
			return true;
		}
		set
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.QuestReviewTabUnlockAnim);
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, bool>();
			}
			dictionary[Id] = value;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewTabUnlockAnim, dictionary);
		}
	}

	public void UpdateByServerData(QuestReviewTabInfo data)
	{
		if (data.UnlockCondition)
		{
			IsUnlockedInternal = true;
		}
	}
}
