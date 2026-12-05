using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.SplineMoveTask;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public class SceneItemAttachTargetComponent : EntityComponent
{
	private AttachTargetComponent? Config;

	private CreatureDataComponent? CreatureDataComp;

	private int? TargetPbDataId;

	private string? TargetAttachPoint;

	private string? TargetActorRef;

	private SceneItemDynamicAttachTargetComponent.AttachParam? AttachParam;

	private SceneItemDynamicAttachTargetComponent? DynamicAttachComp;

	private SceneItemActorComponent? ActorComp;

	private SceneItemMoveComponent? MoveComp;

	private bool IsSplineMoveBroken;

	private bool IsSpecialRuleSwordRailAttached;

	private int? LastSplineMoveTaskId;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(SceneItemActorComponent),
		typeof(CreatureDataComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected I4, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected I4, but got Unknown
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Invalid comparison between Unknown and I4
		object obj = ((args != null) ? args.GetP1<CreateEntityData>() : null)?.GetParam<SceneItemAttachTargetComponent>();
		Config = (AttachTargetComponent?)((obj is AttachTargetComponent) ? obj : null);
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (!IsSpecialRuleSwordRailAttachRule())
		{
			AttachTargetComponent? config = Config;
			if (((config != null) ? config.AttachTarget : null) == null)
			{
				Log instance = Log.Instance;
				(string, object) reference = ("PbDataId:", CreatureDataComp?.GetPbDataId());
				instance.Error((ELogModule)74, (ELogAuthor)7, "[SceneItemAttachTargetComponent]附加目标配置无效，请联系对应策划检查配置", new ReadOnlySpan<(string, object)>(in reference));
				return true;
			}
		}
		AttachParam = new SceneItemDynamicAttachTargetComponent.AttachParam();
		switch (Config.PosRule)
		{
		case (EAttachRuleType)1L:
			AttachParam.PosAbsolute = true;
			AttachParam.PosAttachType = SceneItemDynamicAttachTargetComponent.EAttachType.CalcUseCurrentRelation;
			break;
		case (EAttachRuleType)2L:
			AttachParam.PosAbsolute = false;
			AttachParam.PosAttachType = SceneItemDynamicAttachTargetComponent.EAttachType.UseZeroRelativeTransform;
			break;
		default:
			AttachParam.PosAbsolute = false;
			AttachParam.PosAttachType = SceneItemDynamicAttachTargetComponent.EAttachType.CalcUseInitialRelation;
			break;
		}
		switch (Config.RotRule)
		{
		case (EAttachRuleType)1L:
			AttachParam.RotAbsolute = true;
			AttachParam.RotAttachType = SceneItemDynamicAttachTargetComponent.EAttachType.CalcUseCurrentRelation;
			break;
		case (EAttachRuleType)2L:
			AttachParam.RotAbsolute = false;
			AttachParam.RotAttachType = SceneItemDynamicAttachTargetComponent.EAttachType.UseZeroRelativeTransform;
			break;
		default:
			AttachParam.RotAbsolute = false;
			AttachParam.RotAttachType = SceneItemDynamicAttachTargetComponent.EAttachType.CalcUseInitialRelation;
			break;
		}
		IAttachTarget attachTarget = Config.AttachTarget;
		Nullable val = ((attachTarget != null) ? new Nullable(attachTarget.Type) : ((Nullable)null));
		if (val.HasValue)
		{
			EAttachType valueOrDefault = val.GetValueOrDefault();
			if ((int)valueOrDefault != 0)
			{
				if ((int)valueOrDefault == 1)
				{
					IAttachTarget attachTarget2 = Config.AttachTarget;
					IEntityAttachTarget val2 = (IEntityAttachTarget)(object)((attachTarget2 is IEntityAttachTarget) ? attachTarget2 : null);
					TargetPbDataId = val2.EntityId;
					TargetAttachPoint = val2.AttachPoint;
					if (val2.PosOffset != null)
					{
						AttachParam.PosAttachType = SceneItemDynamicAttachTargetComponent.EAttachType.UseZeroRelativeTransform;
						AttachParam.PosAttachOffset = (IVector?)(object)Vector.Create((double)val2.PosOffset.X.GetValueOrDefault(), (double)val2.PosOffset.Y.GetValueOrDefault(), (double)val2.PosOffset.Z.GetValueOrDefault());
					}
				}
			}
			else
			{
				IAttachTarget attachTarget3 = Config.AttachTarget;
				string[] array = ((IActorAttachTarget)((attachTarget3 is IActorAttachTarget) ? attachTarget3 : null)).ActorRef.PathName.Split('.');
				if (array.Length < 3)
				{
					Log instance2 = Log.Instance;
					(string, object) reference2 = ("PbDataId:", CreatureDataComp?.GetPbDataId());
					instance2.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemAttachTargetComponent] Invalid ActorRefConfig", new ReadOnlySpan<(string, object)>(in reference2));
					return false;
				}
				TargetActorRef = array[1] + "." + array[2];
			}
		}
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (ActorComp == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId:", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)74, (ELogAuthor)7, "[SceneItemAttachTargetComponent] Invalid ActorComp", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		if (IsOnMoveWithSplineEndAttachTiming())
		{
			MoveComp = ((EntityComponent)this).Entity.GetComponent<SceneItemMoveComponent>();
			if (MoveComp == null)
			{
				Log instance2 = Log.Instance;
				(string, object) reference2 = ("PbDataId:", CreatureDataComp?.GetPbDataId());
				instance2.Error((ELogModule)74, (ELogAuthor)7, "[SceneItemAttachTargetComponent] Invalid MoveComp", new ReadOnlySpan<(string, object)>(in reference2));
				return false;
			}
		}
		if (IsSpecialRuleSwordRailAttachRule())
		{
			return true;
		}
		DynamicAttachComp = ((EntityComponent)this).Entity.GetComponent<SceneItemDynamicAttachTargetComponent>();
		if (DynamicAttachComp == null)
		{
			Log instance3 = Log.Instance;
			(string, object) reference3 = ("PbDataId:", CreatureDataComp?.GetPbDataId());
			instance3.Error((ELogModule)74, (ELogAuthor)7, "[SceneItemAttachTargetComponent] Invalid DynamicAttachComp", new ReadOnlySpan<(string, object)>(in reference3));
			return false;
		}
		return true;
	}

	protected override void OnActivate()
	{
		if (IsOnMoveWithSplineEndAttachTiming())
		{
			RegisterSplineMoveEndEvents();
		}
		else
		{
			HandleAttachByRule();
		}
	}

	protected override bool OnEnd()
	{
		if (IsSpecialRuleSwordRailAttached)
		{
			DetachBySpecialRuleSwordRail();
		}
		else if (DynamicAttachComp != null)
		{
			HandleTargetDetach();
		}
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		return true;
	}

	private bool IsOnMoveWithSplineEndAttachTiming()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		AttachTargetComponent? config = Config;
		if (config == null)
		{
			return false;
		}
		IAttachTiming attachTiming = config.AttachTiming;
		return (int)((attachTiming != null) ? new Nullable(attachTiming.Type) : ((Nullable)null)).GetValueOrDefault() == 1;
	}

	private bool IsSpecialRuleSwordRailAttachRule()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		AttachTargetComponent? config = Config;
		if (config == null || (int)config.PosRule.GetValueOrDefault() != 3)
		{
			AttachTargetComponent? config2 = Config;
			if (config2 == null)
			{
				return false;
			}
			return (int)config2.RotRule.GetValueOrDefault() == 3;
		}
		return true;
	}

	private IOnMoveWithSplineEndAttachTiming? GetOnMoveWithSplineEndAttachTiming()
	{
		if (!IsOnMoveWithSplineEndAttachTiming())
		{
			return null;
		}
		AttachTargetComponent? config = Config;
		IAttachTiming obj = ((config != null) ? config.AttachTiming : null);
		return (IOnMoveWithSplineEndAttachTiming?)(object)((obj is IOnMoveWithSplineEndAttachTiming) ? obj : null);
	}

	private void RegisterSplineMoveEndEvents()
	{
		IOnMoveWithSplineEndAttachTiming onMoveWithSplineEndAttachTiming = GetOnMoveWithSplineEndAttachTiming();
		int? num = ((onMoveWithSplineEndAttachTiming != null) ? new int?(onMoveWithSplineEndAttachTiming.SplineEntityId) : ((int?)null));
		if ((!num.HasValue || num.GetValueOrDefault() == 0) ? true : false)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId:", CreatureDataComp?.GetPbDataId());
			buffer[1] = ("SplineEntityId", (onMoveWithSplineEndAttachTiming != null) ? new int?(onMoveWithSplineEndAttachTiming.SplineEntityId) : ((int?)null));
			instance.Error((ELogModule)74, (ELogAuthor)7, "[SceneItemAttachTargetComponent] OnMoveWithSplineEnd AttachTiming SplineEntityId invalid", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		UpdateLastSplineMoveTaskId();
		if (!EventSystem.Instance.HasWithTarget<Entity>(((EntityComponent)this).Entity, EEventName.OnSceneItemSplineMoveStarted, OnSceneItemSplineMoveStarted))
		{
			EventSystem.Instance.AddWithTargetUseHoldKey<Entity>(this, ((EntityComponent)this).Entity, EEventName.OnSceneItemSplineMoveStarted, OnSceneItemSplineMoveStarted);
		}
		if (!EventSystem.Instance.HasWithTarget<Entity>(((EntityComponent)this).Entity, EEventName.OnSceneItemSplineMoveBroken, OnSceneItemSplineMoveBroken))
		{
			EventSystem.Instance.AddWithTargetUseHoldKey<Entity>(this, ((EntityComponent)this).Entity, EEventName.OnSceneItemSplineMoveBroken, OnSceneItemSplineMoveBroken);
		}
		if (!EventSystem.Instance.HasWithTarget<Entity>(((EntityComponent)this).Entity, EEventName.OnSceneItemSplineMoveStopped, OnSceneItemSplineMoveStopped))
		{
			EventSystem.Instance.AddWithTargetUseHoldKey<Entity>(this, ((EntityComponent)this).Entity, EEventName.OnSceneItemSplineMoveStopped, OnSceneItemSplineMoveStopped);
		}
	}

	private void OnSceneItemSplineMoveStarted(Entity _)
	{
		UpdateLastSplineMoveTaskId();
	}

	private void OnSceneItemSplineMoveBroken(Entity _)
	{
		UpdateLastSplineMoveTaskId();
		IsSplineMoveBroken = true;
	}

	private void OnSceneItemSplineMoveStopped(Entity _)
	{
		UpdateLastSplineMoveTaskId();
		bool isSplineMoveBroken = IsSplineMoveBroken;
		IsSplineMoveBroken = false;
		if (!isSplineMoveBroken && !IsSpecialRuleSwordRailAttached)
		{
			IOnMoveWithSplineEndAttachTiming onMoveWithSplineEndAttachTiming = GetOnMoveWithSplineEndAttachTiming();
			int? num = ((onMoveWithSplineEndAttachTiming != null) ? new int?(onMoveWithSplineEndAttachTiming.SplineEntityId) : ((int?)null));
			bool flag = ((!num.HasValue || num.GetValueOrDefault() == 0) ? true : false);
			if (!flag && LastSplineMoveTaskId == onMoveWithSplineEndAttachTiming.SplineEntityId)
			{
				HandleAttachByRule();
			}
		}
	}

	private void UpdateLastSplineMoveTaskId()
	{
		SceneItemSplineMoveTask sceneItemSplineMoveTask = MoveComp?.GetCurSplineMoveTask();
		if (sceneItemSplineMoveTask != null)
		{
			LastSplineMoveTaskId = sceneItemSplineMoveTask.SplineEntityId;
		}
	}

	private void AttachBySpecialRuleSwordRail()
	{
		AActor val = ActorComp?.Owner;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId:", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)74, (ELogAuthor)7, "[SceneItemAttachTargetComponent] SceneItemActor invalid", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
		}
		AActor val2 = (AActor)obj;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log instance2 = Log.Instance;
			(string, object) reference2 = ("PbDataId:", CreatureDataComp?.GetPbDataId());
			instance2.Error((ELogModule)74, (ELogAuthor)7, "[SceneItemAttachTargetComponent] SpecialRuleSwordRail target actor invalid", new ReadOnlySpan<(string, object)>(in reference2));
		}
		else
		{
			IsSpecialRuleSwordRailAttached = AttachToActorController.Instance.AttachToActor(val, val2, EDetachType.DestroyExternal, "SceneItemAttachTargetComponent.AttachBySpecialRuleSwordRail", null, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false, doAttach: true, ignoreTargetLocationX: false, ignoreTargetLocationY: true);
		}
	}

	private void HandleAttachByRule()
	{
		if (IsSpecialRuleSwordRailAttachRule())
		{
			AttachBySpecialRuleSwordRail();
		}
		else
		{
			HandleTargetAttach();
		}
	}

	private void DetachBySpecialRuleSwordRail()
	{
		AActor val = ActorComp?.Owner;
		if (val != null && ((UnrealObject)val).IsValid() && AttachToActorController.Instance.DetachActor(val, destroy: false, "SceneItemAttachTargetComponent.DetachBySpecialRuleSwordRail", (EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1))
		{
			IsSpecialRuleSwordRailAttached = false;
		}
	}

	private void HandleTargetAttach()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		AttachTargetComponent? config = Config;
		Nullable val;
		if (config == null)
		{
			val = null;
		}
		else
		{
			IAttachTarget attachTarget = config.AttachTarget;
			val = ((attachTarget != null) ? new Nullable(attachTarget.Type) : ((Nullable)null));
		}
		Nullable val2 = val;
		if (!val2.HasValue)
		{
			return;
		}
		EAttachType valueOrDefault = val2.GetValueOrDefault();
		if ((int)valueOrDefault != 0)
		{
			if ((int)valueOrDefault == 1)
			{
				DynamicAttachComp.RegEntityTarget(TargetPbDataId.Value, TargetAttachPoint, AttachParam, "[SceneItemAttachTargetComponent] HandleTargetAttach");
			}
		}
		else
		{
			DynamicAttachComp.RegRefActorTarget(TargetActorRef, AttachParam, "[SceneItemAttachTargetComponent] HandleTargetAttach");
		}
	}

	private void HandleTargetDetach()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		AttachTargetComponent? config = Config;
		Nullable val;
		if (config == null)
		{
			val = null;
		}
		else
		{
			IAttachTarget attachTarget = config.AttachTarget;
			val = ((attachTarget != null) ? new Nullable(attachTarget.Type) : ((Nullable)null));
		}
		Nullable val2 = val;
		if (val2.HasValue)
		{
			EAttachType valueOrDefault = val2.GetValueOrDefault();
			if ((int)valueOrDefault <= 1)
			{
				DynamicAttachComp.UnRegTarget("[SceneItemAttachTargetComponent] HandleTargetDetach");
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemAttachTargetComponent sceneItemAttachTargetComponent = (SceneItemAttachTargetComponent)(object)componentTemplate;
		if (sceneItemAttachTargetComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (sceneItemAttachTargetComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		TargetPbDataId = sceneItemAttachTargetComponent.TargetPbDataId;
		TargetAttachPoint = sceneItemAttachTargetComponent.TargetAttachPoint;
		TargetActorRef = sceneItemAttachTargetComponent.TargetActorRef;
		if (sceneItemAttachTargetComponent.AttachParam == null)
		{
			AttachParam = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttachParam), "AttachParam"))
		{
			return false;
		}
		if (sceneItemAttachTargetComponent.DynamicAttachComp == null)
		{
			DynamicAttachComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DynamicAttachComp), "DynamicAttachComp"))
		{
			return false;
		}
		if (sceneItemAttachTargetComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemAttachTargetComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		IsSplineMoveBroken = sceneItemAttachTargetComponent.IsSplineMoveBroken;
		IsSpecialRuleSwordRailAttached = sceneItemAttachTargetComponent.IsSpecialRuleSwordRailAttached;
		LastSplineMoveTaskId = sceneItemAttachTargetComponent.LastSplineMoveTaskId;
		return true;
	}
}
