using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public class TowerViewExtension : IViewExtension
{
	private bool Active;

	private readonly Action RefreshEnter;

	public TowerViewExtension(Action refreshEnter)
	{
		RefreshEnter = refreshEnter;
	}

	public bool ShouldActivate()
	{
		if (!TowerModel.Instance.IsOpenFloorFormation() && !BattleTeamModel.Instance.Context.IsMowingInstance)
		{
			return TowerDefenseController.Instance.CheckInUiFlow();
		}
		return true;
	}

	public void OnViewStart()
	{
		Active = true;
		EventSystem.Instance.Add(EEventName.TowerDefensePhantomChanged, (Action)OnPhantomChanged);
	}

	public void OnViewRefresh()
	{
	}

	public void OnDetach()
	{
		if (Active)
		{
			EventSystem.Instance.Remove(EEventName.TowerDefensePhantomChanged, (Action)OnPhantomChanged);
			Active = false;
		}
	}

	public IEnterGateResult ContributeEnterGate()
	{
		if (TowerDefenseController.Instance.CheckInUiFlow() && !TowerDefenseController.Instance.CheckAllPhantomsReady())
		{
			return new IEnterGateResult
			{
				Ok = false
			};
		}
		return new IEnterGateResult
		{
			Ok = true
		};
	}

	public void OnClickTowerDetails()
	{
		BattleTeamModel instance = BattleTeamModel.Instance;
		if (instance.Context.IsMowingInstance)
		{
			UiManager.Instance.OpenView(EUiViewName.InstanceDungeonMonsterPreView, instance.Context.InstanceDungeonId);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.TowerFloorDetailView);
		}
	}

	public void OnClickTowerRecommend()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(TowerController.Instance.TowerFormationRecommendRequest(TowerModel.Instance.CurrentSelectFloor), (Action)(() =>
		{
			UiManager.Instance.OpenView(EUiViewName.TowerRecommendView);
		}));
	}

	private void OnPhantomChanged()
	{
		RefreshEnter();
	}
}
