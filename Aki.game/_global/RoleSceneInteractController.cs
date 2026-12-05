using System;
using Aki.Protocol;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Character.Role.Component;
using Google.Protobuf;

[Controller(0)]
public class RoleSceneInteractController : ControllerBase
{
	private static RoleSceneInteractController? _Instance;

	public static RoleSceneInteractController Instance => _Instance;

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void OnHookMoveNotify(Entity? entity, EntityStaticHookMoveNotify? notify, CombatCommon? combatCommon = null)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Invalid comparison between Unknown and I4
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Invalid comparison between Unknown and I4
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Invalid comparison between Unknown and I4
		RoleSceneInteractComponent roleSceneInteractComponent = ((entity != null) ? entity.GetComponent<RoleSceneInteractComponent>() : null);
		if (roleSceneInteractComponent != null && ((EntityComponent)roleSceneInteractComponent).Valid)
		{
			if ((int)notify.TargetCase == 10)
			{
				roleSceneInteractComponent.SimulateHookTargetEntity = null;
				if (roleSceneInteractComponent.SimulateHookTargetLocation == null)
				{
					roleSceneInteractComponent.SimulateHookTargetLocation = Vector.Create();
				}
				roleSceneInteractComponent.SimulateHookTargetLocation.X = notify.TargetPos.X;
				roleSceneInteractComponent.SimulateHookTargetLocation.Y = notify.TargetPos.Y;
				roleSceneInteractComponent.SimulateHookTargetLocation.Z = notify.TargetPos.Z;
			}
			else if ((int)notify.TargetCase == 14)
			{
				roleSceneInteractComponent.SimulateHookTargetLocation = null;
				EntityHandle entity2 = CreatureModel.Instance.GetEntity(notify.TargetEntityId);
				roleSceneInteractComponent.SimulateHookTargetEntity = entity2;
			}
			return;
		}
		BaseExploreComponent baseExploreComponent = ((entity != null) ? entity.GetComponent<BaseExploreComponent>() : null);
		if (baseExploreComponent == null || !((EntityComponent)baseExploreComponent).Valid)
		{
			return;
		}
		if ((int)notify.TargetCase == 10)
		{
			baseExploreComponent.SimulateInteractingTarget = null;
			if (baseExploreComponent.SimulateInteractingTargetLocation == null)
			{
				baseExploreComponent.SimulateInteractingTargetLocation = Vector.Create();
			}
			baseExploreComponent.SimulateInteractingTargetLocation.X = notify.TargetPos.X;
			baseExploreComponent.SimulateInteractingTargetLocation.Y = notify.TargetPos.Y;
			baseExploreComponent.SimulateInteractingTargetLocation.Z = notify.TargetPos.Z;
		}
		else
		{
			if ((int)notify.TargetCase != 14)
			{
				return;
			}
			if ((int)notify.HookMoveType == 1)
			{
				MotorcycleExploreComponent motorcycleExploreComponent = (MotorcycleExploreComponent)baseExploreComponent;
				EntityHandle entity3 = CreatureModel.Instance.GetEntity(notify.TargetEntityId);
				object simulatePullingTarget;
				if (entity3 == null)
				{
					simulatePullingTarget = null;
				}
				else
				{
					WorldEntity? entity4 = entity3.Entity;
					simulatePullingTarget = ((entity4 != null) ? ((Entity)entity4).GetComponent<GrapplingHookPointComponent>() : null);
				}
				motorcycleExploreComponent.SimulatePullingTarget = (GrapplingHookPointComponent?)simulatePullingTarget;
			}
			else
			{
				baseExploreComponent.SimulateInteractingTargetLocation = null;
				EntityHandle entity5 = CreatureModel.Instance.GetEntity(notify.TargetEntityId);
				object simulateInteractingTarget;
				if (entity5 == null)
				{
					simulateInteractingTarget = null;
				}
				else
				{
					WorldEntity? entity6 = entity5.Entity;
					simulateInteractingTarget = ((entity6 != null) ? ((Entity)entity6).GetComponent<GrapplingHookPointComponent>() : null);
				}
				baseExploreComponent.SimulateInteractingTarget = (GrapplingHookPointComponent?)simulateInteractingTarget;
			}
		}
	}

	public static void SendHookMovePush(Entity entity, GrapplingHookPointComponent targetPoint)
	{
		if (entity != null && entity.GetComponent<BaseActorComponent>()?.IsAutonomousProxy == true)
		{
			EntityStaticHookMovePush val = EntityStaticHookMovePush.Create();
			val.EntityId = entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
			if (targetPoint.IsMovable())
			{
				val.TargetEntityId = ((EntityComponent)targetPoint).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
			}
			else
			{
				val.TargetPos = Vector.Create();
				val.TargetPos.X = (float)targetPoint.HookLocation.X;
				val.TargetPos.Y = (float)targetPoint.HookLocation.Y;
				val.TargetPos.Z = (float)targetPoint.HookLocation.Z;
			}
			CombatNet.Instance.Send((EPushMessageId)20537, entity, (IMessage)(object)val);
		}
	}

	public static void SendPullCollectionPush(Entity entity, GrapplingHookPointComponent targetPoint)
	{
		if (entity != null && entity.GetComponent<BaseActorComponent>()?.IsAutonomousProxy == true)
		{
			EntityStaticHookMovePush val = EntityStaticHookMovePush.Create();
			val.EntityId = entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
			val.HookMoveType = (StaticHookMoveType)1;
			val.TargetEntityId = ((EntityComponent)targetPoint).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
			CombatNet.Instance.Send((EPushMessageId)20537, entity, (IMessage)(object)val);
		}
	}

	public static RoleSceneInteractController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new RoleSceneInteractController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleSceneInteractController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
