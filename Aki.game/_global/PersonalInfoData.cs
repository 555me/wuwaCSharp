using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.LinkedItem;

public class PersonalInfoData
{
	public List<RoleShowEntry> RoleShowList = new List<RoleShowEntry>();

	public List<int> CardShowList = new List<int>();

	public int? CurCardId;

	private int BirthdayInternal;

	public bool IsBirthdayDisplay;

	public List<PersonalCardData> CardDataList = new List<PersonalCardData>();

	public string Signature = "";

	public int? HeadPhotoId;

	public bool IsOtherData;

	public int Level;

	public int WorldLevel;

	public string Name = "";

	public List<PersonalPlayerTitleData> PlayerTitleDataList = new List<PersonalPlayerTitleData>();

	public int? CurPlayerTitleId;

	public int? CurPlayerTitleLevel;

	public int Sex;

	public int PlayerId;

	public int LastModifyNameTime;

	public string ModifyName = "";

	public string? ThirdUserId;

	public string? ThirdOnlineId;

	public int Birthday
	{
		get
		{
			return BirthdayInternal;
		}
		set
		{
			BirthdayModel.Instance.ResetYear = (int)Math.Floor((double)value / 10000.0);
			BirthdayInternal = value % 10000;
			if (value < 10000)
			{
				BirthdayInternal = 0;
			}
		}
	}

	public int GetUnlockCardDataCount()
	{
		int num = 0;
		foreach (PersonalCardData cardData in CardDataList)
		{
			if (cardData.IsUnLock)
			{
				num++;
			}
		}
		return num;
	}

	public PersonalCardData[] GetCardList(bool needShowLockCard)
	{
		List<PersonalCardData> list = new List<PersonalCardData>(CardDataList);
		list.RemoveAll((PersonalCardData cardData) =>
		{
			if (LinkedItemConfig.Instance.ShouldHide(cardData.CardId, cardData.IsUnLock))
			{
				return true;
			}
			return !needShowLockCard && !cardData.IsUnLock;
		});
		list.Sort((PersonalCardData cardDataA, PersonalCardData cardDataB) =>
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			if (cardDataA.IsUnLock != cardDataB.IsUnLock)
			{
				return Convert.ToInt32(cardDataB.IsUnLock) - Convert.ToInt32(cardDataA.IsUnLock);
			}
			Nullable config = ConfigBackgroundCardById.GetConfig(cardDataA.CardId, true);
			Nullable config2 = ConfigBackgroundCardById.GetConfig(cardDataB.CardId, true);
			BackgroundCard value = config.Value;
			int sortIndex = value.SortIndex;
			value = config2.Value;
			if (sortIndex != value.SortIndex)
			{
				value = config2.Value;
				int sortIndex2 = value.SortIndex;
				value = config.Value;
				return sortIndex2 - value.SortIndex;
			}
			return cardDataB.CardId - cardDataA.CardId;
		});
		return list.ToArray();
	}
}
