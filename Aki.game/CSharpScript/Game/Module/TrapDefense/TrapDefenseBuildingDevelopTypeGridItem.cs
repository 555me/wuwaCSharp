using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopTypeGridItem : LoopScrollMediumItemGrid<TrapDefenseBuildingDevelopItemData>
{
	private TrapDefenseBuildingDevelopItemData TrapData;

	public Action<TrapDefenseBuildingDevelopItemData> OnItemClickCallback;

	public Func<TrapDefenseBuildingDevelopItemData, bool> CanExecuteChangeCb;

	public Action<TrapDefenseBuildingDevelopTypeGridItem, TrapDefenseBuildingDevelopItemData> OnPointDownCb;

	public Action<TrapDefenseBuildingDevelopTypeGridItem, TrapDefenseBuildingDevelopItemData> OnPointUpCb;

	protected override void OnStart()
	{
		BindOnExtendTogglePress(OnToggleDown);
		BindOnExtendToggleRelease(OnToggleUp);
	}

	protected override void OnRefresh(TrapDefenseBuildingDevelopItemData data, bool isSelected, int gridIndex)
	{
		TrapData = data;
		SetSelected(isSelected, bForce: true);
		UpdateInfo();
	}

	public void UpdateInfo()
	{
		string bottomTextId = (TrapData.GetIsUnlock() ? "TowerDefense_Building_BdLv_Text" : "TowerDefense_Building_BdLock_Text");
		bool flag = TrapDefenseModel.Instance.ViewModelBuildingDevelop.CheckNeedOrganNew(TrapData);
		bool? isReceivedFlagVisible = TrapDefenseModel.Instance.ViewModelBuildingDevelop.CheckSlotEquipped(TrapData);
		ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(TrapData.Id);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_ItemQualityNormal");
		bool? isRecommendOrgan = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetIsRecommendOrgan(TrapData);
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid();
		propMediumItemGrid.Data = TrapData;
		propMediumItemGrid.IsRecommendVisible = isRecommendOrgan;
		propMediumItemGrid.BottomTextId = bottomTextId;
		propMediumItemGrid.BottomTextParameter = new object[1] { (TrapData != null) ? ((object)TrapData.GetLevel()) : "" };
		propMediumItemGrid.IsLockVisible = !(TrapData?.GetIsUnlock() ?? false);
		int value;
		if (!TrapData.IsInDungeon)
		{
			TrapDefenseBuildingDevelopItemData trapData = TrapData;
			if (trapData != null && trapData.GetIsUnlock())
			{
				value = ((TrapData?.CheckNeedRedDot() ?? false) ? 1 : 0);
				goto IL_0137;
			}
		}
		value = 0;
		goto IL_0137;
		IL_0137:
		propMediumItemGrid.IsRedDotVisible = (byte)value != 0;
		propMediumItemGrid.IconPath = TrapData?.GetIconPath();
		propMediumItemGrid.IsDisable = !(TrapData?.GetIsUnlock() ?? false);
		propMediumItemGrid.IsNewVisible = !isRecommendOrgan.HasValue & flag;
		propMediumItemGrid.IsReceivedFlagVisible = isReceivedFlagVisible;
		propMediumItemGrid.IsBranchUpgrade = ((trapDefenseMachineIdInfo.Branch > 0) ? new bool?(true) : ((bool?)null));
		propMediumItemGrid.QualityIcon = resourcePath;
		PropMediumItemGrid parameters = propMediumItemGrid;
		Apply(parameters);
	}

	public void OnForceSelected()
	{
		if (TrapDefenseModel.Instance.ViewModelBuildingDevelop.SetOrganClicked(TrapData))
		{
			UpdateState();
		}
		SetSelected(bSelected: true, bForce: true);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
		if (TrapDefenseModel.Instance.ViewModelBuildingDevelop.SetOrganClicked(TrapData))
		{
			UpdateState();
		}
		if (fireEvent)
		{
			OnItemClickCallback?.Invoke(TrapData);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		if (CanExecuteChangeCb == null)
		{
			return true;
		}
		return CanExecuteChangeCb(TrapData);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	protected override void OnBeforeDestroy()
	{
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: true);
		}
	}

	private void OnToggleDown(MediumItemGridExtendCallback _)
	{
		OnPointDownCb?.Invoke(this, TrapData);
	}

	private void OnToggleUp(MediumItemGridExtendCallback _)
	{
		OnPointUpCb?.Invoke(this, TrapData);
	}

	public void UpdateState()
	{
		UpdateInfo();
	}
}
