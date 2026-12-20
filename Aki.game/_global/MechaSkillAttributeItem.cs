using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaSkillAttributeItem : UiPanelBase
{
	private enum EComponents
	{
		AttributeNameTxt,
		CurrentValueTxt,
		NextValuePnl,
		NextValueTxt,
		UpgradeArrowSprite,
		AttributeInfoPnl,
		PrimaryBackgroundSprite,
		SecondaryBackgroundSprite
	}

	private bool HasNextValue;

	private bool IsValueChanged;

	private bool NextLevelExpanded;

	public MechaSkillAttributeItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite))
		};
	}

	protected override void OnBeforeShow()
	{
		GetItem(2).SetUIActive(false);
		((UUIItem)GetSprite(4)).SetUIActive(false);
	}

	public void SetData(string attributeNameTextId, SkillAttributeValue? currentValue, SkillAttributeValue? nextValue = null)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		int num;
		if (nextValue.HasValue)
		{
			SkillAttributeValue valueOrDefault = nextValue.GetValueOrDefault();
			num = ((!string.IsNullOrEmpty(valueOrDefault.TextKey) || valueOrDefault.Args.Count > 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		HasNextValue = flag;
		IsValueChanged = flag && !IsSameValue(currentValue, nextValue);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), attributeNameTextId);
		SetValueText(GetText(1), currentValue);
		UUIText text = GetText(3);
		SetValueText(text, nextValue);
		bool isValueChanged = IsValueChanged;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(isValueChanged, ref val);
		RefreshNextLevelVisibility();
	}

	private void SetValueText(UUIText uiText, SkillAttributeValue? value)
	{
		if (value.HasValue)
		{
			SkillAttributeValue valueOrDefault = value.GetValueOrDefault();
			if (string.IsNullOrEmpty(valueOrDefault.TextKey))
			{
				uiText.SetText(string.Concat(valueOrDefault.Args), true);
			}
			else if (ConfigMultiTextLang.GetLocalTextNew(valueOrDefault.TextKey, (string)null) == null)
			{
				uiText.SetText(string.Empty, true);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(uiText, valueOrDefault.TextKey, ToArgs(valueOrDefault));
			}
		}
		else
		{
			uiText.SetText(string.Empty, true);
		}
	}

	private static object?[] ToArgs(SkillAttributeValue? value)
	{
		if (value.HasValue)
		{
			SkillAttributeValue valueOrDefault = value.GetValueOrDefault();
			if (valueOrDefault.Args.Count != 0)
			{
				object[] array = new object[valueOrDefault.Args.Count];
				for (int i = 0; i < valueOrDefault.Args.Count; i++)
				{
					array[i] = valueOrDefault.Args[i];
				}
				return array;
			}
		}
		return Array.Empty<object>();
	}

	private static bool IsSameValue(SkillAttributeValue? left, SkillAttributeValue? right)
	{
		if (left.HasValue)
		{
			SkillAttributeValue valueOrDefault = left.GetValueOrDefault();
			if (right.HasValue)
			{
				SkillAttributeValue valueOrDefault2 = right.GetValueOrDefault();
				if (valueOrDefault.TextKey != valueOrDefault2.TextKey || valueOrDefault.Args.Count != valueOrDefault2.Args.Count)
				{
					return false;
				}
				for (int i = 0; i < valueOrDefault.Args.Count; i++)
				{
					if (valueOrDefault.Args[i] != valueOrDefault2.Args[i])
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}
		return !right.HasValue;
	}

	public void SetNextLevelExpanded(bool expanded)
	{
		NextLevelExpanded = expanded;
		RefreshNextLevelVisibility();
	}

	private void RefreshNextLevelVisibility()
	{
		GetItem(2).SetUIActive(NextLevelExpanded);
		((UUIItem)GetSprite(4)).SetUIActive(NextLevelExpanded && HasNextValue && IsValueChanged);
	}
}
