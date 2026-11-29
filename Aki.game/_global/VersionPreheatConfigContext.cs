using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;

public class VersionPreheatConfigContext
{
	public string BonusPhotoPath
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ConfigPreheatBonusById.GetConfig(1, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PreheatBonus valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.Photo;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string BonusSharePhotoPath
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ConfigPreheatBonusById.GetConfig(1, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PreheatBonus valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.SharePhoto;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string BonusQuestTitleTextId
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ConfigPreheatBonusById.GetConfig(1, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PreheatBonus valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.Title;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string BonusQuestContentTextId
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ConfigPreheatBonusById.GetConfig(1, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PreheatBonus valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.Content;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string BonusNpcIconPath
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ConfigPreheatBonusById.GetConfig(1, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PreheatBonus valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.NpcIconPath;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string BonusNpcContentTextId
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ConfigPreheatBonusById.GetConfig(1, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PreheatBonus valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.NpcContent;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string BonusTextId
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ConfigPreheatBonusById.GetConfig(1, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PreheatBonus valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.BonusTxt;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public int BonusCrestIndex
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ConfigPreheatBonusById.GetConfig(1, true);
			if (!config.HasValue)
			{
				return 0;
			}
			PreheatBonus valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.CrestIndex;
		}
	}

	public IReadOnlyList<PreheatSignRe> AllQuestCfg => ConfigPreheatSignReAll.GetConfigList(true) ?? new List<PreheatSignRe>();

	public string GetQuestTitleTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatQuestTextById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatQuestText valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.MainTexPath;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetQuestContentTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatQuestTextById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatQuestText valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.QuestContent;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetQuestBeforeThemeTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatQuestTextById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatQuestText valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.ThemeBefore;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetQuestAfterThemeTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatQuestTextById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatQuestText valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.ThemeAfter;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetQuestPhotoPathById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatQuestTextById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatQuestText valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.DisplayTex;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetQuestSharePhotoPathById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatQuestTextById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatQuestText valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.ShareTex;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public int GetQuestCrestIndexById(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatQuestTextById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return 0;
		}
		PreheatQuestText valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.CrestIndex;
	}

	public int GetQuestIdById(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatSignReById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return 0;
		}
		PreheatSignRe valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.QuestId;
	}

	public int GetPreIdById(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatSignReById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return 0;
		}
		PreheatSignRe valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.PreSignId;
	}

	public List<TItem> GetQuestRewardItemListById(int id)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		Nullable config = ConfigPreheatSignReById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return list;
		}
		PreheatSignRe value = config.Value;
		Nullable config2 = ConfigDropPackageById.GetConfig(value.DropId, true);
		if (!config2.HasValue)
		{
			return list;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			DropPackage value2 = config2.Value;
			if (num2 >= value2.DropPreviewLength)
			{
				break;
			}
			value2 = config2.Value;
			Nullable val = value2.DropPreview(num);
			DicIntInt value3 = val.Value;
			int key = value3.Key;
			value3 = val.Value;
			int value4 = value3.Value;
			list.Add(new TItem(new InventoryDefine.GetItemData(key, 0), value4));
			num++;
		}
		return list;
	}

	public string GetVoteTitleTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatVoteById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatVote valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Title;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetVoteContentTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatVoteById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatVote valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Content;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetVoteLeftThemeTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatVoteById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatVote valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.OptionTheme1;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetVoteRightThemeTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatVoteById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatVote valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.OptionTheme2;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetVoteLeftTipsTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatVoteById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatVote valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Option1;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetVoteRightTipsTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatVoteById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatVote valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Option2;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetNpcContentTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatVoteById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatVote valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.NpcContent;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetNpcIconPathById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatVoteById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatVote valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.NpcIconPath;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetSelfChatContentTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreheatVoteById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PreheatVote valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.OptionContent1;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}
}
