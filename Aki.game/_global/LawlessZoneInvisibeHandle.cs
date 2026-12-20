using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class LawlessZoneInvisibeHandle : HudUnitHandleBase
{
	private bool IsLoadingUnit;

	private LawlessZoneInvisibeUnit? HudUnit;

	private ITagTask? TagTask;

	private bool InvisibeState;

	public CharacterActorComponent? ActorComp;

	private readonly Vector2D ScreenPos = new Vector2D();

	private bool InScreen;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		TryActivate();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRole);
		FormationAttributeController.Instance.AddValueListener(EFormationAttributeId.LawlessZoneInvisibe, OnStrengthChanged);
		FormationAttributeController.Instance.AddMaxListener(EFormationAttributeId.LawlessZoneInvisibe, OnStrengthMaxChanged);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRole);
		FormationAttributeController.Instance.RemoveValueListener(EFormationAttributeId.LawlessZoneInvisibe, OnStrengthChanged);
		FormationAttributeController.Instance.RemoveMaxListener(EFormationAttributeId.LawlessZoneInvisibe, OnStrengthMaxChanged);
	}

	protected override void OnDestroyed()
	{
		Deactivate();
	}

	private void OnStrengthChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		RefreshStrengthPercent();
	}

	private void OnStrengthMaxChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		RefreshStrengthPercent();
	}

	private void RefreshStrengthPercent()
	{
		if (HudUnit != null)
		{
			float value = FormationAttributeController.Instance.GetValue(EFormationAttributeId.LawlessZoneInvisibe);
			float max = FormationAttributeController.Instance.GetMax(EFormationAttributeId.LawlessZoneInvisibe);
			float progress = ((max <= 0f) ? 0f : (value / max));
			HudUnit.SetProgress(progress);
		}
	}

	private void OnChangeRole(int newEntityId, int oldEntityId)
	{
		ClearRoleData();
		TryActivate();
	}

	private void RefreshUnitVisible()
	{
		if (HudUnit != null)
		{
			HudUnit.SetTagVisible(InvisibeState);
		}
	}

	private void TryActivate()
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		BaseTagComponent baseTagComponent = curRoleData?.GameplayTagComponent;
		if (curRoleData == null || baseTagComponent == null)
		{
			InvisibeState = false;
			RefreshUnitVisible();
			return;
		}
		TagTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["关卡.无法地带.状态.隐身"], OnTagChanged);
		InvisibeState = baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["关卡.无法地带.状态.隐身"]);
		ActorComp = curRoleData.ActorComp;
		if (InvisibeState)
		{
			Activate();
		}
		else
		{
			RefreshUnitVisible();
		}
	}

	private void Activate()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (HudUnit != null)
		{
			RefreshUnitVisible();
		}
		else if (!IsLoadingUnit)
		{
			IsLoadingUnit = true;
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<LawlessZoneInvisibeUnit>(NewHudUnit<LawlessZoneInvisibeUnit>(typeof(LawlessZoneInvisibeUnit), "UiItem_AlertValueRole"), (Action<LawlessZoneInvisibeUnit>)((LawlessZoneInvisibeUnit hudUnit) =>
			{
				HudUnit = hudUnit;
				RefreshUnitVisible();
				RefreshStrengthPercent();
			})), (Action<Exception>)((Exception _) =>
			{
				IsLoadingUnit = false;
			}), true);
		}
	}

	private void Deactivate()
	{
		ClearRoleData();
		InvisibeState = false;
	}

	private void ClearRoleData()
	{
		if (TagTask != null)
		{
			TagTask.EndTask();
			TagTask = null;
		}
		ActorComp = null;
	}

	private void OnTagChanged(int tagId, bool tagExist)
	{
		InvisibeState = tagExist;
		if (InvisibeState)
		{
			Activate();
		}
		else
		{
			RefreshUnitVisible();
		}
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (HudUnit != null && HudUnit.GetVisible())
		{
			CalcScreenPos(delta);
		}
	}

	private void CalcScreenPos(float delta)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		InScreen = false;
		if (ActorComp != null)
		{
			FVectorDouble actorLocation = ActorComp.ActorLocation;
			InScreen = HudUnitUtils.PositionUtil.ProjectWorldToScreen(actorLocation, ScreenPos);
			if (InScreen)
			{
				HudUnit.RefreshTargetPosition(delta, ScreenPos);
			}
		}
	}

	public LawlessZoneInvisibeHandle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
