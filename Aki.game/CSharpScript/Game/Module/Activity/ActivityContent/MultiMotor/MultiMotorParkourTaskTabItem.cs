using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorParkourTaskTabItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int ToggleRoot = 0;

		public const int SpriteNum = 1;

		public const int TextName = 2;

		public const int SpriteTransitionNum = 3;

		public const int ItemRedDot = 4;
	}

	private int Data;

	public MultiMotorData? ActivityData;

	public Action<int> OnToggleCallback = (int data) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggleSpriteTransition));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		Data = data;
		if (data == 0)
		{
			RefreshAsGlobalTab();
		}
		else
		{
			RefreshAsLevelTab(data);
		}
	}

	private void RefreshAsGlobalTab()
	{
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_ComRomeText_05");
		SetSpriteByPath(resourcePath, GetSprite(1), setSize: false, null, (bool _) =>
		{
			GetUiExtendToggleSpriteTransition(3).SetAllStateSprite(((UUISpriteBase)GetSprite(1)).GetSprite());
		});
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "MultiMotorGlobalTask");
		bool uIActive = ActivityData?.HasGlobalRewardRedDot ?? false;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshAsLevelTab(int levelId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		MultiMotorLevelData value = null;
		ActivityData?.LevelDataMap.TryGetValue(levelId, out value);
		Nullable val = value?.Config;
		if (val.HasValue)
		{
			OnlineMotorLevel value2 = val.Value;
			SetSpriteByPath(value2.LevelRomanSprite, GetSprite(1), setSize: false, null, (bool _) =>
			{
				GetUiExtendToggleSpriteTransition(3).SetAllStateSprite(((UUISpriteBase)GetSprite(1)).GetSprite());
			});
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			value2 = val.Value;
			instance.SetLocalTextNew(text, value2.Name);
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(value?.HasRewardRedDot ?? false);
			}
		}
	}

	private void OnToggleClick(EToggleState _)
	{
		OnToggleCallback?.Invoke(Data);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}
}
