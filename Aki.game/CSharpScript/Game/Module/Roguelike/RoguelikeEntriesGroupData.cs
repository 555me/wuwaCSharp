using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeEntriesGroupData
{
	public int Id;

	public int Index;

	public bool IsUnlock;

	private bool IsActiveInternal;

	private bool IsFocusInternal;

	public List<RoguelikeEntryData> GroupDataListRow1 = new List<RoguelikeEntryData>();

	public List<RoguelikeEntryData> GroupDataListRow2 = new List<RoguelikeEntryData>();

	public List<RoguelikeEntryData> GroupDataListRow3 = new List<RoguelikeEntryData>();

	public Action<bool>? ActiveStateChange;

	public Action<bool>? FocusStateChange;

	public bool IsActive
	{
		get
		{
			return IsActiveInternal;
		}
		set
		{
			if (IsActiveInternal != value)
			{
				IsActiveInternal = value;
				ActiveStateChange?.Invoke(value);
			}
		}
	}

	public bool IsFocus
	{
		get
		{
			return IsFocusInternal;
		}
		set
		{
			if (IsFocus != value)
			{
				IsFocusInternal = value;
				FocusStateChange?.Invoke(value);
			}
		}
	}

	public List<RoguelikeEntryData> GetAllEntryDataList()
	{
		List<RoguelikeEntryData> list = new List<RoguelikeEntryData>();
		list.AddRange(GroupDataListRow1);
		list.AddRange(GroupDataListRow2);
		list.AddRange(GroupDataListRow3);
		return list;
	}

	public RogueHotEntryGroup GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return RoguelikeConfig.Instance.GetRogueHotEntryGroupConfig(Id).Value;
	}
}
