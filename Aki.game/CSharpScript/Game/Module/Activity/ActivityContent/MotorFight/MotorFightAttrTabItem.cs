using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightAttrTabItem : GridProxyAbstract<EMotorFightAttrShowType>
{
	private class ETabComponent
	{
		public const int TextName = 0;

		public const int ToggleRoot = 1;

		public const int ItemRedDot = 2;
	}

	private EMotorFightAttrShowType Type;

	public Action<EMotorFightAttrShowType> OnToggleClickCallBack = (EMotorFightAttrShowType type) =>
	{
	};

	protected override void OnStart()
	{
		GetExtendToggle(1).bLockStateOnSelect = true;
		SetToggleState(state: false);
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(EMotorFightAttrShowType type, bool isSelected, int gridIndex)
	{
		Type = type;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), MotorFightDefine.motorFightAttrShowTypeToName[type]);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void OnToggleClick(EToggleState _)
	{
		OnToggleClickCallBack(Type);
	}

	public override object GetKey(EMotorFightAttrShowType data, int displayIndex)
	{
		return data;
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(1).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}
}
