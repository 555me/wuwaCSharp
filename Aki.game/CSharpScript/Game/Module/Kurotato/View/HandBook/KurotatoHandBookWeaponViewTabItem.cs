using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.HandBook;

public class KurotatoHandBookWeaponViewTabItem : GridProxyAbstract<EKurotatoCardType>
{
	private enum EComponents
	{
		ToggleRoot,
		TextTabName,
		ItemRedDot
	}

	private EKurotatoCardType TabType;

	public Action<EKurotatoCardType>? OnToggleCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(EKurotatoCardType tabType, bool isSelected, int gridIndex)
	{
		TabType = tabType;
		string textStringId = KurotatoDefine.KurotatoHandBookTabName[tabType];
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
		UnBindRedDot();
		BindRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	private void BindRedDot()
	{
		ERedDotName name = ((TabType == EKurotatoCardType.Weapon) ? ERedDotName.RedDotKurotatoWeapon : ERedDotName.RedDotKurotatoProp);
		RedDotController.Instance.BindRedDot(name, GetItem(2));
	}

	private void UnBindRedDot()
	{
		ERedDotName name = ((TabType == EKurotatoCardType.Weapon) ? ERedDotName.RedDotKurotatoWeapon : ERedDotName.RedDotKurotatoProp);
		RedDotController.Instance.UnBindRedDot(name);
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}

	private void OnClickToggle(EToggleState state)
	{
		OnToggleCallBack?.Invoke(TabType);
	}
}
