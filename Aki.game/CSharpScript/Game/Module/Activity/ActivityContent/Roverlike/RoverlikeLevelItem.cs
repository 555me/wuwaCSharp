using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLevelItem : GridProxyAbstract<RoverlikeLevelSelectItemData>
{
	private class EComponents
	{
		public const int TogTabLevel = 0;

		public const int TxtLevel = 1;

		public const int PnlLock = 2;

		public const int PnlDone = 3;

		public const int SprDifficulty = 4;

		public const int SprDifficultyLight = 5;

		public const int SprDifficultyLine = 6;

		public const int SprSeleColor = 7;
	}

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyList<string> DifficultySpriteNames = new List<string> { "SP_SeleLevelTabNorLineEasy", "SP_SeleLevelTabNorLineMedium", "SP_SeleLevelTabNorLineHard" };

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyList<string> DifficultySeleSpriteNames = new List<string> { "SP_SeleLevelTabSleLightEasy", "SP_SeleLevelTabSleLightMedium", "SP_SeleLevelTabSleLightHard" };

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyList<FColor> DifficultyLightColors = new List<FColor>
	{
		FColor.FromHex("#80B3FFFF"),
		FColor.FromHex("#5046D2FF"),
		FColor.FromHex("#B0233AFF")
	};

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyList<FColor> DifficultyLineColors = new List<FColor>
	{
		FColor.FromHex("#4D9EF2FF"),
		FColor.FromHex("#AD9CFFFF"),
		FColor.FromHex("#FF7484FF")
	};

	public Action<int>? OnSelectCallback;

	private int InstId;

	private bool IsSelected;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleStateChange));
		BtnBindInfo = list2;
	}

	public override void Refresh(RoverlikeLevelSelectItemData data, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		InstId = data.InstId;
		Nullable insConfig = RoverlikeConfig.Instance.GetInsConfig(InstId);
		int num;
		RoverRogueIns valueOrDefault;
		if (!insConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = insConfig.GetValueOrDefault();
			num = valueOrDefault.SortId;
		}
		int num2 = num;
		string text = ((num2 < 10) ? $"0{num2}" : num2.ToString());
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!data.Unlocked);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(data.Passed);
		}
		int num3;
		if (!insConfig.HasValue)
		{
			num3 = 0;
		}
		else
		{
			valueOrDefault = insConfig.GetValueOrDefault();
			num3 = valueOrDefault.Difficulty;
		}
		int num4 = num3;
		if (num4 == 0)
		{
			num4 = 1;
		}
		int index = Math.Min(Math.Max(num4 - 1, 0), 2);
		TrySetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(DifficultySpriteNames[index]), GetSprite(4), setSize: false);
		TrySetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(DifficultySeleSpriteNames[index]), GetSprite(7), setSize: false);
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(DifficultyLightColors[index]);
		}
		UUISprite? sprite2 = GetSprite(6);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetColor(DifficultyLineColors[index]);
		}
		SetToggleChecked(isSelected, fireEvent: false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleChecked(isChecked: true, fireEvent: false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleChecked(isChecked: false, fireEvent: false);
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => !IsSelected));
		}
	}

	public override object GetKey(RoverlikeLevelSelectItemData data, int gridIndex)
	{
		return data.InstId;
	}

	public void SetToggleChecked(bool isChecked, bool fireEvent)
	{
		IsSelected = isChecked;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isChecked ? 1 : 0), fireEvent, false, false);
		}
	}

	public int GetInstId()
	{
		return InstId;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnSelectCallback?.Invoke(InstId);
		}
	}

	static RoverlikeLevelItem()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
	}
}
