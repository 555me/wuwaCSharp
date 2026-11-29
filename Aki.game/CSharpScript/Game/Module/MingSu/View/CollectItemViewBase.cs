using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.MingSu.View;

public class CollectItemViewBase : UiViewBase
{
	protected int PoolConfigId;

	protected int CollectItemConfigId;

	protected int CurrentShowLevel;

	public CollectItemViewBase(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		MingSuModel instance = MingSuModel.Instance;
		PoolConfigId = instance.GetCurrentDragonPoolId();
		CollectItemConfigId = instance.GetCollectItemConfigId();
		CurrentShowLevel = instance.GetTargetDragonPoolLevelById(PoolConfigId) + 1;
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add(EEventName.OnAntiqueShopUpgradeSequencePlayFail, (Action)OnSubmitItemLevelUpSequencePlayFailCallback);
		EventSystem.Instance.Add(EEventName.UpdateDragonPoolView, (Action)OnUpdateDragonPoolViewCallback);
		EventSystem.Instance.Add(EEventName.OnAntiqueShopLevelMaxSequenceFinished, (Action)OnLevelMaxSequenceFinishedCallback);
		EventSystem.Instance.Add(EEventName.OnAntiqueShopUpgradeSequenceFinished, (Action)OnLevelUpSequenceFinishedCallback);
		MingSuModel.Instance.CurrentInteractCreatureDataLongId = InteractionModel.Instance.InteractCreatureDataLongId;
		OnBegined();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		EventSystem.Instance.Remove(EEventName.OnAntiqueShopUpgradeSequencePlayFail, (Action)OnSubmitItemLevelUpSequencePlayFailCallback);
		EventSystem.Instance.Remove(EEventName.UpdateDragonPoolView, (Action)OnUpdateDragonPoolViewCallback);
		EventSystem.Instance.Remove(EEventName.OnAntiqueShopLevelMaxSequenceFinished, (Action)OnLevelMaxSequenceFinishedCallback);
		EventSystem.Instance.Remove(EEventName.OnAntiqueShopUpgradeSequenceFinished, (Action)OnLevelUpSequenceFinishedCallback);
		OnEnded();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnSubmitItemLevelUp, (Action)OnSubmitItemLevelUpCallback);
		EventSystem.Instance.Add(EEventName.OnSubmitItemLevelMax, (Action)OnSubmitItemLevelMaxCallback);
		EventSystem.Instance.Add(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSubmitItemLevelUp, (Action)OnSubmitItemLevelUpCallback);
		EventSystem.Instance.Remove(EEventName.OnSubmitItemLevelMax, (Action)OnSubmitItemLevelMaxCallback);
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	private void OnUpdateDragonPoolViewCallback()
	{
		OnUpdateDragonPoolView();
	}

	private void OnSubmitItemLevelUpCallback()
	{
		OnSubmitItemLevelUp();
	}

	private void OnSubmitItemLevelMaxCallback()
	{
		OnSubmitItemLevelUp();
	}

	private void OnLevelMaxSequenceFinishedCallback()
	{
		OnLevelMaxSequenceFinished();
	}

	private void OnLevelUpSequenceFinishedCallback()
	{
		OnLevelUpSequenceFinished();
	}

	private void OnSubmitItemLevelUpSequencePlayFailCallback()
	{
		OnSubmitItemLevelUpSequencePlayFail();
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		if (configId == CollectItemConfigId)
		{
			OnCollectItemCountChanged(count);
		}
	}

	private void OnCloseView(EUiViewName viewName, int id)
	{
		if (!(viewName != EUiViewName.CompositeRewardView))
		{
			OnCloseRewardView();
		}
	}

	protected virtual void OnBegined()
	{
	}

	protected virtual void OnEnded()
	{
	}

	protected virtual void OnUpdateDragonPoolView()
	{
	}

	protected virtual void OnSubmitItemLevelUp()
	{
	}

	protected virtual void OnSubmitItemLevelMax()
	{
	}

	protected virtual void OnLevelMaxSequenceFinished()
	{
	}

	protected virtual void OnLevelUpSequenceFinished()
	{
	}

	protected virtual void OnSubmitItemLevelUpSequencePlayFail()
	{
	}

	protected virtual void OnCloseRewardView()
	{
	}

	protected virtual void OnCollectItemCountChanged(int count)
	{
	}
}
