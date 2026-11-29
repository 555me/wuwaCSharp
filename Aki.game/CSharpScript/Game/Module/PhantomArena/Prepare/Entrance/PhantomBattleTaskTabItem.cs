using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomBattleTaskTabItem : GridProxyAbstract<int>
{
	private class ETabComponents
	{
		public const int Toggle = 0;

		public const int Title = 1;

		public const int RedDot = 2;
	}

	private int Data;

	public int ActivityId;

	public Action<int>? OnClickedCb;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClicked)) };
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable taskTabConfigById = PhantomArenaConfig.Instance.GetTaskTabConfigById(data);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		PhantomBattleTaskTab value = taskTabConfigById.Value;
		instance.SetLocalTextNew(text, value.Title);
		RefreshRedDot();
	}

	public void RefreshRedDot()
	{
		bool uIActive = PhantomArenaModel.Instance.CheckTaskRedDotByTab(Data, ActivityId);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void OnClicked(EToggleState toggleState)
	{
		if (OnClickedCb != null)
		{
			OnClickedCb(Data);
		}
	}

	public void SetToggleState(bool bSelect, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bSelect ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, bFire, false, false);
	}
}
