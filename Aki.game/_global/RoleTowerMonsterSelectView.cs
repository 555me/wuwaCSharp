using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class RoleTowerMonsterSelectView : UiViewBase
{
	private static class EChildType
	{
		public const int UiItemBackBtn = 0;

		public const int TxtTitle = 1;

		public const int PnlMonsterItem = 2;

		public const int UiItemMonsterInfoGroup = 3;
	}

	private GenericLayout<RoleTowerMonsterSelectItem, RoleTowerMonsterSelectData>? CardLayout;

	private UUIInturnAnimController? MonsterListAnim;

	private int CurSelectBranchId;

	private new RoleTowerMonsterSelectViewParams? OpenParam => base.OpenParam as RoleTowerMonsterSelectViewParams;

	public RoleTowerMonsterSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBack)) };
	}

	protected override void OnStart()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		CardLayout = new GenericLayout<RoleTowerMonsterSelectItem, RoleTowerMonsterSelectData>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateCard);
		UActorComponent componentByClass = ((UActorComponent)GetHorizontalLayout(2)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		MonsterListAnim = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UUIInturnAnimController? monsterListAnim = MonsterListAnim;
		if (monsterListAnim != null)
		{
			monsterListAnim.Play("", -1, false);
		}
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeShow()
	{
		CurSelectBranchId = 0;
		RefreshCards();
	}

	private RoleTowerMonsterSelectItem CreateCard()
	{
		RoleTowerMonsterSelectItem roleTowerMonsterSelectItem = new RoleTowerMonsterSelectItem();
		roleTowerMonsterSelectItem.SetConfirmCallback(OnCardConfirm);
		return roleTowerMonsterSelectItem;
	}

	private void RefreshCards()
	{
		IReadOnlyList<(int, int)> curBranchOptions = RoleTowerModel.Instance.GetCurBranchOptions();
		RefreshTitle(curBranchOptions);
		List<RoleTowerMonsterSelectData> list = new List<RoleTowerMonsterSelectData>();
		foreach (var (num, floorId) in curBranchOptions)
		{
			list.Add(new RoleTowerMonsterSelectData
			{
				BranchId = num,
				FloorId = floorId,
				IsSelected = (num == CurSelectBranchId)
			});
		}
		CardLayout?.RefreshByData(list);
	}

	private void RefreshTitle(IReadOnlyList<(int branchId, int floorId)> options)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int num;
		if (options.Count <= 0)
		{
			num = 0;
		}
		else
		{
			Nullable floorCfg = RoleTowerModel.Instance.GetFloorCfg(options[0].floorId);
			if (!floorCfg.HasValue)
			{
				num = 0;
			}
			else
			{
				RoleTowerFloor valueOrDefault = floorCfg.GetValueOrDefault();
				num = valueOrDefault.FloorIndex;
			}
		}
		int num2 = num;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "PrefabTextItem_239132332_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num2));
	}

	private void OnCardConfirm(int branchId)
	{
		if (branchId > 0)
		{
			CurSelectBranchId = branchId;
			OpenParam?.OnConfirm?.Invoke(branchId);
			CloseMe();
		}
	}

	private void OnClickBack()
	{
		CloseMe();
	}
}
