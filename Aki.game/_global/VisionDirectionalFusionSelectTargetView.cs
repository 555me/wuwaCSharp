using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionDirectionalFusionSelectTargetView : UiViewBase
{
	private enum EComponent
	{
		LeftBtn,
		RightBtn,
		GirdLayout
	}

	private GenericLayout<SelectTargetItem, int>? GirdLayout;

	private int CurrentSelectFetter;

	private UUIExtendToggle? CurrentSelectToggle;

	public VisionDirectionalFusionSelectTargetView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(2, typeof(UUIGridLayout)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickRightBtn)) };
	}

	protected override void OnStart()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		GirdLayout = new GenericLayout<SelectTargetItem, int>((UUILayoutBase)(object)GetGridLayout(2), InitGird);
		IReadOnlyList<PhantomDirectRefining> phantomDirectRefiningAll = CalabashConfig.Instance.GetPhantomDirectRefiningAll();
		List<int> list = new List<int>();
		if (phantomDirectRefiningAll != null)
		{
			foreach (PhantomDirectRefining item in phantomDirectRefiningAll)
			{
				PhantomDirectRefining current = item;
				list.Add(current.FetterGroup);
			}
		}
		list.Sort((int a, int b) =>
		{
			int[] fetterGroupMonsterIdArray = PhantomBattleModel.Instance.GetFetterGroupMonsterIdArray(a);
			int num = ((PhantomBattleModel.Instance.GetMonsterFindCountByMonsterIdArrayWithoutCost4(fetterGroupMonsterIdArray) > 0) ? 1 : 0);
			int[] fetterGroupMonsterIdArray2 = PhantomBattleModel.Instance.GetFetterGroupMonsterIdArray(b);
			int num2 = ((PhantomBattleModel.Instance.GetMonsterFindCountByMonsterIdArrayWithoutCost4(fetterGroupMonsterIdArray2) > 0) ? 1 : 0);
			return (num != num2) ? (num2 - num) : (b - a);
		});
		GirdLayout.RefreshByData(list, () =>
		{
			RefreshButton();
		});
	}

	private SelectTargetItem InitGird()
	{
		return new SelectTargetItem
		{
			OnClickToggleCallBack = OnClickGirdToggle
		};
	}

	private void RefreshButton()
	{
		((UUISelectableComponent)GetButton(1)).SetSelfInteractive(CurrentSelectFetter > 0);
	}

	private void OnClickRightBtn()
	{
		CalabashModel.Instance.SetDirectionalFusionTargetFetter(CurrentSelectFetter);
		CloseMe();
	}

	private void OnClickGirdToggle(int fetter, UUIExtendToggle toggle)
	{
		if (fetter <= 0)
		{
			CurrentSelectFetter = fetter;
			CurrentSelectToggle = null;
			RefreshButton();
		}
		else if (CurrentSelectFetter != fetter)
		{
			UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
			if (currentSelectToggle != null)
			{
				currentSelectToggle.SetToggleStateForce((EToggleState)0, false, false, false);
			}
			CurrentSelectToggle = toggle;
			CurrentSelectFetter = fetter;
			RefreshButton();
		}
	}
}
