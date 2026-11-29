using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PinballBattleRevivePopupView : UiViewBase
{
	private GenericLayout<PinballBattleReviveRoleHeadItem, int>? RoleHeadLayout;

	private IPinballBattleRevivePopupViewParam? Param;

	public PinballBattleRevivePopupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnBtnLeftClick));
		num++;
		span2[num] = (4, new Action(OnBtnRightClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		Param = OpenParam as IPinballBattleRevivePopupViewParam;
		RoleHeadLayout = new GenericLayout<PinballBattleReviveRoleHeadItem, int>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateRoleHeadItem, (AUIBaseActor)((UActorComponent)GetItem(1)).GetOwner());
		PinballBattleSubModel pinballBattleSubModel = KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel;
		List<int> list = new List<int>();
		if (pinballBattleSubModel.FormationData != null)
		{
			foreach (PinballFormationRolePb formationDatum in pinballBattleSubModel.FormationData)
			{
				list.Add(formationDatum.RoleId);
			}
		}
		RoleHeadLayout?.RefreshByData(list);
		int value = pinballBattleSubModel.MaxReviveTime - pinballBattleSubModel.UsedReviveTime;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{value}/{pinballBattleSubModel.MaxReviveTime}", true);
		}
	}

	protected override void OnBeforeShow()
	{
		ChildPopView?.SetBackBtnShowState(state: false);
		ChildPopView?.PopItem.SetMaskResponsibleState(state: false);
	}

	private PinballBattleReviveRoleHeadItem CreateRoleHeadItem()
	{
		return new PinballBattleReviveRoleHeadItem();
	}

	private void OnBtnLeftClick()
	{
		Param?.CancelCallback?.Invoke();
		CloseMe();
	}

	private void OnBtnRightClick()
	{
		Param?.ConfirmCallback?.Invoke();
		CloseMe();
	}
}
