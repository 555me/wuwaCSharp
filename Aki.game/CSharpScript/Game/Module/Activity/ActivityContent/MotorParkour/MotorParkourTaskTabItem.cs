using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourTaskTabItem : GridProxyAbstract<MotorParkourLevelData>
{
	private class EComponents
	{
		public const int ToggleRoot = 0;

		public const int SpriteNum = 1;

		public const int TextName = 2;

		public const int SpriteTransitionNum = 3;

		public const int ItemRedDot = 4;
	}

	private MotorParkourLevelData Data;

	public Action<MotorParkourLevelData> OnToggleCallback = (MotorParkourLevelData data) =>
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

	public override void Refresh(MotorParkourLevelData data, bool isSelected, int gridIndex)
	{
		Data = data;
		SetSpriteByPath(data.RomanNum, GetSprite(1), setSize: false, null, (bool _) =>
		{
			GetUiExtendToggleSpriteTransition(3).SetAllStateSprite(((UUISpriteBase)GetSprite(1)).GetSprite());
		});
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.LevelName);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(data.HasRewardRedDot);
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

	public override object GetKey(MotorParkourLevelData data, int displayIndex)
	{
		return data.Id;
	}
}
