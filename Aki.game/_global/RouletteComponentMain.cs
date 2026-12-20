using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;

public class RouletteComponentMain : RouletteComponentBase
{
	private bool CanEmitSelectOnFlag = true;

	private bool IsEmitGridSelectOn;

	protected RouletteMainViewProxyBase ViewProxy;

	public void RegisterViewProxy(RouletteMainViewProxyBase viewProxy)
	{
		ViewProxy = viewProxy;
	}

	public void ResetSelection()
	{
		foreach (RouletteGridBase rouletteGrid in RouletteGridList)
		{
			rouletteGrid.SetGridToggleState(bSelect: false, bFireEvent: false);
			rouletteGrid.SetGridEquipped(bSelect: false);
		}
		AreaIndexToGridIndex?.Clear();
		CurrentGridIndex = -1;
		CurrentEquipGridIndex = -1;
		IsEmptyChoose = true;
		SetRingVisible(bVisible: false);
		Reset();
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Info.Instance.IsInGamepad())
		{
			int rouletteSelectConfig = RouletteModel.Instance.GetRouletteSelectConfig();
			CanEmitSelectOnFlag = rouletteSelectConfig == 1;
		}
	}

	protected override void GamepadReturnEmptyGrid()
	{
		if (CurrentEquipGridIndex == CurrentGridIndex)
		{
			IsEmptyChoose = true;
			return;
		}
		RouletteGridBase rouletteGridBase = null;
		if (CurrentEquipGridIndex >= 0 && CurrentEquipGridIndex < RouletteGridList.Count)
		{
			rouletteGridBase = RouletteGridList[CurrentEquipGridIndex];
		}
		RouletteGridBase rouletteGridBase2 = RouletteGridList[CurrentGridIndex];
		RouletteData data = rouletteGridBase2.Data;
		if (data.State == EGridBehavior.Forbidden)
		{
			RouletteGridForbiddenSettings.TipsForbiddenState(data.GridType, data.Id);
			CurrentGridIndex = -1;
			IsEmptyChoose = true;
			return;
		}
		if (data.Id != 0 || data.GridType == ERouletteGridType.EquipItem)
		{
			rouletteGridBase?.SetGridEquipped(bSelect: false);
			rouletteGridBase2?.SetGridEquipped(bSelect: true);
			CurrentEquipGridIndex = CurrentGridIndex;
			OnEmitCurrentGridSelectOn();
			CloseRouletteMain();
		}
		IsEmptyChoose = true;
	}

	public void TryEmitCurrentGridSelectOn()
	{
		if (CanEmitSelectOnFlag)
		{
			OnEmitCurrentGridSelectOn();
		}
	}

	protected void OnEmitCurrentGridSelectOn()
	{
		if (!IsEmitGridSelectOn)
		{
			IsEmitGridSelectOn = true;
			GetCurrentGrid()?.SelectOnGrid(bSelect: true);
		}
	}

	protected override bool IsCurrentEquippedId(RouletteData gridData)
	{
		switch (gridData.GridType)
		{
		case ERouletteGridType.Explore:
		{
			int currentExploreSkillId = RouletteModel.Instance.CurrentExploreSkillId;
			if (currentExploreSkillId != 0 && gridData.Id == currentExploreSkillId)
			{
				return true;
			}
			break;
		}
		case ERouletteGridType.EquipItem:
			return RouletteModel.Instance.IsEquipItemSelectOn;
		}
		return false;
	}

	protected override int GetGridId(int index, ERouletteGridType gridType)
	{
		return ViewProxy.GetRouletteGridId(index, gridType);
	}

	protected override void SetCurrentToggleState(bool bSelect)
	{
		GetCurrentGrid()?.SetGridToggleState(bSelect);
		if (bSelect)
		{
			AudioSystem.Instance.PostEvent("play_ui_float_spl_roulette");
		}
	}

	protected override void RefreshCurrentShowName()
	{
		bool flag = Info.Instance.IsInTouch();
		string text = GetCurrentGrid()?.Data?.Name;
		if (!string.IsNullOrEmpty(text))
		{
			SetNameVisible(bVisible: true);
			RefreshName(text);
			return;
		}
		SetNameVisible(flag);
		if (flag)
		{
			RefreshName("Text_ProbeToolFunctionNotice2_Text");
		}
	}

	protected override void RefreshTips()
	{
		bool flag = Info.Instance.IsInTouch();
		bool isEmptyChoose = IsEmptyChoose;
		RouletteGridBase? currentGrid = GetCurrentGrid();
		bool flag2 = currentGrid == null || currentGrid.Data.State != EGridBehavior.Normal;
		string refreshTips = GetRefreshTips(isEmptyChoose | flag2);
		RefreshTipsByText(refreshTips, !flag);
		ViewProxy.RefreshTips();
	}

	protected virtual string? GetRefreshTips(bool isEmpty)
	{
		return null;
	}

	protected void CloseRouletteMain()
	{
		UiManager.Instance.CloseView(EUiViewName.PhantomExploreView);
	}
}
