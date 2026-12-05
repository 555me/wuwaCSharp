using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using Cysharp.Threading.Tasks;

public class LuPaAimHandle : HudUnitHandleBase
{
	private const long BUFF_ID = 12076110101L;

	private bool IsLoadingAimUnit;

	private LuPaAimUnit? AimUnit;

	private ITagTask? TagTask;

	private bool IsAiming;

	private CharacterBuffComponent? BuffComponent;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private EntityHandle? LockTarget;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		TryActivate();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRole);
		EventSystem.Instance.Add<EntityHandle>(EEventName.SpecialSkillLuPaSwitchLockTarget, OnSwitchLockTarget);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRole);
		EventSystem.Instance.Remove<EntityHandle>(EEventName.SpecialSkillLuPaSwitchLockTarget, OnSwitchLockTarget);
	}

	private void OnChangeRole(int newEntityId, int oldEntityId)
	{
		TryActivate();
	}

	private void OnSwitchLockTarget(EntityHandle? target)
	{
		LockTarget = target;
		RefreshLockState();
	}

	private void RefreshAimVisible()
	{
		if (AimUnit != null)
		{
			AimUnit.SetTargetVisible(IsAiming);
		}
	}

	private void RefreshLockState()
	{
		if (AimUnit != null)
		{
			EntityHandle? lockTarget = LockTarget;
			if (lockTarget != null && lockTarget.Valid)
			{
				AimUnit.SetLockState(hasTarget: true);
			}
			else
			{
				AimUnit.SetLockState(hasTarget: false);
			}
		}
	}

	private void TryActivate()
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData == null || curRoleData.CreatureRoleId != 1207)
		{
			Deactivate();
			return;
		}
		TagTask = curRoleData.GameplayTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.Common.瞄准镜头.露帕瞄准"], OnAimTagChanged);
		IsAiming = curRoleData.GameplayTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.瞄准镜头.露帕瞄准"]);
		BuffComponent = curRoleData.BuffComponent;
		if (IsAiming)
		{
			Activate();
		}
	}

	private void Activate()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (AimUnit != null)
		{
			RefreshAimVisible();
		}
		else if (!IsLoadingAimUnit)
		{
			IsLoadingAimUnit = true;
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<LuPaAimUnit>(NewHudUnit<LuPaAimUnit>(typeof(LuPaAimUnit), "UiItem_AimLuPa"), (Action<LuPaAimUnit>)((LuPaAimUnit aimUnit) =>
			{
				AimUnit = aimUnit;
				RefreshAimVisible();
				RefreshLockState();
			})), (Action<Exception>)((Exception _) =>
			{
				IsLoadingAimUnit = false;
			}), true);
		}
	}

	private void Deactivate()
	{
		if (TagTask != null)
		{
			TagTask.EndTask();
			TagTask = null;
		}
		BuffComponent = null;
		IsAiming = false;
		LockTarget = null;
		RefreshAimVisible();
	}

	private void OnAimTagChanged(int tagId, bool tagExist)
	{
		IsAiming = tagExist;
		if (IsAiming)
		{
			Activate();
		}
		else
		{
			RefreshAimVisible();
		}
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (IsAiming && AimUnit != null && BuffComponent != null)
		{
			if (Buff == null || BuffComponent.GetBuffByHandle(BuffHandle) == null)
			{
				Buff = BuffComponent.GetBuffById(12076110101L);
				BuffHandle = Buff?.Handle ?? 0;
			}
			if (Buff != null && Buff.Duration > 0f)
			{
				AimUnit.SetProgress(Buff.GetRemainDuration() / Buff.Duration);
			}
		}
	}
}
