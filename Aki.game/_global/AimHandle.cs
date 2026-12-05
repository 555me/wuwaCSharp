using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.NewWorld.SceneItem.Model;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class AimHandle : HudUnitHandleBase
{
	private const int MAX_AIM_DISTANCE = 5000;

	[StaticVariableRuleIgnore]
	private static int aimTagId = GameplayTagDefine.EGameplayTagId["功能.功能制作.瞄准模式.显示准星"];

	[StaticVariableRuleIgnore]
	private static int jmxjTagId = GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.寂寞小姐"];

	private const string PROFILE_AIM_TRACE = "ProfileAimTrace";

	[StaticVariableRuleIgnore]
	private static readonly Stat TickStatsObject = Stat.Create("[BattleView]AimHandleTick", "", "");

	private bool IsLoadingAimUnit;

	private AimUnit? AimUnit;

	private readonly Vector AimedTraceLineStart = Vector.Create();

	private readonly Vector AimedTraceLineEnd = Vector.Create();

	private UTraceLineElement? AimedLineTraceElement;

	private bool IsAimRole;

	private bool IsPhantomRole;

	private bool IsFollowerAiming;

	private int AimTraceFrame;

	private int AimTraceIndex;

	private FAsyncTraceDelegate? AimTraceDelegate;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		TryActivate();
		AimTraceDelegate = DelegateUtils.ToManualReleaseDelegate<FAsyncTraceDelegate>((Delegate)new Action<bool, UTraceBaseElement, double, double>(AimTraceHitResultHandle));
	}

	protected override void OnDestroyed()
	{
		base.OnDestroyed();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool, UTraceBaseElement, double, double>(AimTraceHitResultHandle));
		UTraceLineElement? aimedLineTraceElement = AimedLineTraceElement;
		if (aimedLineTraceElement != null)
		{
			((UTraceBaseElement)aimedLineTraceElement).Dispose();
		}
		AimedLineTraceElement = null;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRoleCompleted);
		EventSystem.Instance.Add(EEventName.OnAimStateChanged, (Action)OnAimStateChanged);
		EventSystem.Instance.Add<bool, bool>(EEventName.BattleUiFollowerAimStateChanged, OnFollowerAimStateChanged);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRoleCompleted);
		EventSystem.Instance.Remove(EEventName.OnAimStateChanged, (Action)OnAimStateChanged);
		EventSystem.Instance.Remove<bool, bool>(EEventName.BattleUiFollowerAimStateChanged, OnFollowerAimStateChanged);
	}

	protected override void OnTick(float delta)
	{
		RefreshAimStatus();
	}

	public override void OnShowHud()
	{
		base.OnShowHud();
		RefreshAimVisible();
		RefreshAimStatus();
	}

	private void OnChangeRoleCompleted(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		TryActivate();
	}

	private void OnAimStateChanged()
	{
		RefreshAimVisible();
		RefreshAimStatus();
	}

	private void OnFollowerAimStateChanged(bool isAiming, bool defaultAim)
	{
		IsFollowerAiming = isAiming & defaultAim;
		TryActivate();
	}

	private void RefreshAimVisible()
	{
		if (AimUnit == null || !IsAimRole)
		{
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			AimUnit.SetTargetVisible(visible: false, immediately: true);
			return;
		}
		bool flag = false;
		bool arrowLineVisible = true;
		if (IsFollowerAiming)
		{
			flag = true;
		}
		else
		{
			CharacterUnifiedStateComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterUnifiedStateComponent>();
			BaseTagComponent component2 = ((Entity)getCurrentEntity.Entity).GetComponent<BaseTagComponent>();
			flag = component.DirectionState == ECharDirectionState.AimDirection;
			if (!flag && IsPhantomRole)
			{
				flag = component2.HasTag(aimTagId);
			}
			if (component2.HasTag(jmxjTagId))
			{
				arrowLineVisible = false;
			}
		}
		AimUnit.SetArrowLineVisible(arrowLineVisible);
		AimUnit.SetTargetVisible(flag, immediately: false);
	}

	private void RefreshAimStatus()
	{
		if (AimUnit != null && AimUnit.GetTargetVisible() && AimUnit.GetActive())
		{
			AimTrace();
		}
	}

	private void AimTraceHitResultHandle(bool result, UTraceBaseElement? element, double frame, double index)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Invalid comparison between Unknown and I4
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Invalid comparison between Unknown and I4
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Invalid comparison between Unknown and I4
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Invalid comparison between Unknown and I4
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Invalid comparison between Unknown and I4
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((int)frame < AimTraceFrame || ((int)frame == AimTraceFrame && (int)index < AimTraceIndex))
			{
				return;
			}
			AimTraceFrame = (int)frame;
			AimTraceIndex = (int)index;
			if (AimUnit == null || !AimUnit.GetTargetVisible() || !AimUnit.GetActive())
			{
				return;
			}
			if (!result)
			{
				AimUnit.SetAimStatus(EAimStatus.NoTarget);
				return;
			}
			UKuroHitResult val = ((element != null) ? element.HitResult : null);
			if (val == null)
			{
				AimUnit.SetAimStatus(EAimStatus.NoTarget);
				return;
			}
			TArray<TWeakObjectPtr<AActor>> actors = val.Actors;
			int num = actors.Num();
			if (num <= 0)
			{
				AimUnit.SetAimStatus(EAimStatus.NoTarget);
				return;
			}
			TArray<TWeakObjectPtr<UPrimitiveComponent>> components = val.Components;
			for (int i = 0; i < num; i++)
			{
				TWeakObjectPtr<AActor> val2 = actors.Get(i);
				if (!val2.IsValid(false, false))
				{
					AimUnit.SetAimStatus(EAimStatus.NoTarget);
					return;
				}
				EntityHandle entityByActor = ActorUtils.GetEntityByActor(TWeakObjectPtr<AActor>.op_Implicit(val2), showLog: false);
				if (entityByActor == null)
				{
					entityByActor = SceneInteractionModel.Instance.GetEntityByActor(TWeakObjectPtr<AActor>.op_Implicit(val2), isAccurate: true);
				}
				if (entityByActor == null)
				{
					AimUnit.SetAimStatus(EAimStatus.NoTarget);
					return;
				}
				CreatureDataComponent component = ((Entity)entityByActor.Entity).GetComponent<CreatureDataComponent>();
				Nullable val3 = component?.GetEntityType();
				if ((int)val3.GetValueOrDefault() == 1)
				{
					AimUnit.SetAimStatus(EAimStatus.NoTarget);
					return;
				}
				if ((int)val3.GetValueOrDefault() == 5)
				{
					if (((Entity)entityByActor.Entity).GetComponent<SceneItemHitComponent>() == null || (int)component.GetBaseInfo().Camp != 7)
					{
						AimUnit.SetAimStatus(EAimStatus.NoTarget);
					}
					else
					{
						AimUnit.SetAimStatus(EAimStatus.Target);
					}
					return;
				}
				if ((int)val3.GetValueOrDefault() == 8)
				{
					BaseCharacterComponent component2 = ((Entity)entityByActor.Entity).GetComponent<BaseCharacterComponent>();
					if (component2 != null && LockOnUtils.CheckFriendCamp((int)component2.Actor.Camp))
					{
						AimUnit.SetAimStatus(EAimStatus.NoTarget);
					}
					else
					{
						AimUnit.SetAimStatus(EAimStatus.Target);
					}
					return;
				}
				if ((int)val3.GetValueOrDefault() == 2)
				{
					TWeakObjectPtr<UPrimitiveComponent> val4 = components.Get(i);
					if (!val4.IsValid(false, false))
					{
						continue;
					}
					string name = val4.GetName();
					if (name == "CollisionCylinder")
					{
						continue;
					}
					CharacterActorComponent component3 = ((Entity)entityByActor.Entity).GetComponent<CharacterActorComponent>();
					if (component3 == null || !component3.IsPartComponentEnable(name))
					{
						continue;
					}
					BaseCharacterComponent component4 = ((Entity)entityByActor.Entity).GetComponent<BaseCharacterComponent>();
					if (component4 != null && LockOnUtils.CheckFriendCamp((int)component4.Actor.Camp))
					{
						AimUnit.SetAimStatus(EAimStatus.NoTarget);
						return;
					}
					CharacterPartComponent component5 = ((Entity)entityByActor.Entity).GetComponent<CharacterPartComponent>();
					if (component5 != null && component5.IsWeakness(name))
					{
						AimUnit.SetAimStatus(EAimStatus.Weakness);
					}
					else
					{
						AimUnit.SetAimStatus(EAimStatus.Target);
					}
					return;
				}
				AimUnit.SetAimStatus(EAimStatus.NoTarget);
				return;
			}
			AimUnit.SetAimStatus(EAimStatus.NoTarget);
		}
		catch (Exception item)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)21, "AimTraceHitResultHandle异常", new ReadOnlySpan<(string, object)>(("error", (object)item)));
		}
	}

	private void TryActivate()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		IsAimRole = false;
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			Deactivate();
			return;
		}
		CreatureDataComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			Deactivate();
			return;
		}
		Nullable roleConfig = component.GetRoleConfig();
		RoleInfo value = roleConfig.Value;
		IsPhantomRole = value.RoleType == 2;
		value = roleConfig.Value;
		if (!value.IsAim && !IsPhantomRole && !IsFollowerAiming)
		{
			Deactivate();
			return;
		}
		IsAimRole = true;
		Activate();
	}

	private void Activate()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (AimUnit != null)
		{
			RefreshAimVisible();
			RefreshAimStatus();
		}
		else
		{
			if (IsLoadingAimUnit)
			{
				return;
			}
			IsLoadingAimUnit = true;
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<AimUnit>(NewHudUnit<AimUnit>(typeof(AimUnit), "UiItem_Aim"), (Action<AimUnit>)((AimUnit aimUnit) =>
			{
				AimUnit = aimUnit;
				if (IsAimRole)
				{
					RefreshAimVisible();
					RefreshAimStatus();
				}
				else
				{
					AimUnit.SetTargetVisible(visible: false, immediately: true);
				}
			})), (Action<Exception>)((Exception _) =>
			{
				IsLoadingAimUnit = false;
			}), true);
		}
	}

	private void Deactivate()
	{
		if (AimUnit != null)
		{
			AimUnit.SetTargetVisible(visible: false, immediately: true);
		}
	}

	private void AimTrace()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		Vector aimedTraceLineStart = AimedTraceLineStart;
		Vector aimedTraceLineEnd = AimedTraceLineEnd;
		FVectorDouble val = characterCameraManager.D_GetCameraLocation();
		aimedTraceLineStart.FromUeVector(ref val);
		FVector actorForwardVector = ((AActor)characterCameraManager).GetActorForwardVector();
		aimedTraceLineEnd.FromUeVector(ref actorForwardVector);
		aimedTraceLineEnd.MultiplyEqual(5000.0);
		aimedTraceLineEnd.AdditionEqual(aimedTraceLineStart);
		AimedLineTraceElement = AimedLineTraceElement ?? BulletModel.Instance.NewTraceElement<UTraceLineElement>(BulletModel.Instance.ObjectTypeTakeAim, (HashSet<EObjectTypeQuery>?)null, false);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)AimedLineTraceElement, (IVector)(object)aimedTraceLineStart);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)AimedLineTraceElement, (IVector)(object)aimedTraceLineEnd);
		TraceHandle val2 = TraceElementCommon.Instance.AsyncLineTrace(AimedLineTraceElement, "ProfileAimTrace", AimTraceDelegate);
		AimTraceFrame = val2.Frame;
		AimTraceIndex = val2.Index;
	}
}
