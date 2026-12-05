using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Game.Camera;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class CharacterMeshDitherDetectComponent : EntityComponent
{
	private const float MIN_DITHER = 0.01f;

	private const float MAX_VALUE = 9999999f;

	private const int COMPONENT_DISABLE_KEY = -1;

	private const string PROFILE_KEY = "MeshDitherDetectTrace";

	public MeshDitherDetectConfig? MeshDitherDetectConfig;

	private int MeshDitherDetectConfigId;

	private readonly Dictionary<int, MeshDitherDetectConfig> MeshDitherDetectConfigMap = new Dictionary<int, MeshDitherDetectConfig>();

	private readonly PriorityQueue<MeshDitherDetectConfig> MeshDitherDetectConfigList = new PriorityQueue<MeshDitherDetectConfig>((Comparison<MeshDitherDetectConfig>)CompareMeshDitherDetectConfigPriority);

	private EntityHandle? EntityHandle;

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComp;

	private UTraceCapsuleElement? TraceElement;

	private int ComponentDisableHandle = -1;

	private bool EnableDither;

	private float CharacterDitherDistance = 9999999f;

	private readonly Quat GravityQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat GravityQuatInverse = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat GravityQuat1 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat GravityQuatInverse1 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TraceStartLocation = Vector.Create();

	private readonly Vector TraceEndLocation = Vector.Create();

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector1 = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Rotator TmpRotator1 = Rotator.Create();

	private readonly Rotator TmpRotator2 = Rotator.Create();

	private readonly Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterMoveComponent)
	};

	public float TraceCapsuleWidth
	{
		get
		{
			CharacterActorComponent? actorComp = ActorComp;
			float? num;
			if (actorComp == null)
			{
				num = null;
			}
			else
			{
				UCapsuleComponent capsuleComponent = ((ACharacter)actorComp.Actor).CapsuleComponent;
				num = ((capsuleComponent != null) ? new float?(capsuleComponent.GetScaledCapsuleRadius()) : ((float?)null));
			}
			float? num2 = num;
			return Math.Max(0f, num2.GetValueOrDefault() + (MeshDitherDetectConfig?.CapsuleAdditionRadius ?? 0f));
		}
	}

	public float TraceCapsuleHeight
	{
		get
		{
			CharacterActorComponent? actorComp = ActorComp;
			float? num;
			if (actorComp == null)
			{
				num = null;
			}
			else
			{
				UCapsuleComponent capsuleComponent = ((ACharacter)actorComp.Actor).CapsuleComponent;
				num = ((capsuleComponent != null) ? new float?(capsuleComponent.GetScaledCapsuleHalfHeight()) : ((float?)null));
			}
			float? num2 = num;
			return Math.Max(0f, num2.GetValueOrDefault() + (MeshDitherDetectConfig?.CapsuleAdditionHeight ?? 0f));
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	private static int CompareMeshDitherDetectConfigPriority(MeshDitherDetectConfig a, MeshDitherDetectConfig b)
	{
		if (a.Priority == b.Priority)
		{
			return -1;
		}
		return b.Priority - a.Priority;
	}

	protected override bool OnStart()
	{
		((EntityComponent)this).OnStart();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		EntityHandle = CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity);
		ComponentDisableHandle = ((EntityComponent)this).Disable("[Mesh虚化检测]组件默认禁用");
		return true;
	}

	public int EnableDetectDither(SMeshDitherDetectConfig config)
	{
		MeshDitherDetectConfig meshDitherDetectConfig = new MeshDitherDetectConfig(config, ++MeshDitherDetectConfigId);
		MeshDitherDetectConfigList.Push(meshDitherDetectConfig);
		MeshDitherDetectConfigMap[meshDitherDetectConfig.Id] = meshDitherDetectConfig;
		UpdateValidMeshDitherDetectConfig();
		return meshDitherDetectConfig.Id;
	}

	public void DisableDetectDither(int id)
	{
		if (MeshDitherDetectConfigMap.TryGetValue(id, out MeshDitherDetectConfig value))
		{
			value.MarkDelete = true;
			UpdateValidMeshDitherDetectConfig();
		}
	}

	protected override void OnTick(float delta)
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid)
		{
			return;
		}
		if (!EnableDither)
		{
			RecoverDither();
			return;
		}
		InitTraceElement();
		UpdateTraceElement();
		if (!TraceElementCommon.Instance.CapsuleTrace(TraceElement, "MeshDitherDetectTrace"))
		{
			RecoverDither();
			return;
		}
		UKuroHitResult hitResult = ((UTraceBaseElement)TraceElement).HitResult;
		UpdateDitherDistance(hitResult);
		UpdateDitherCharacterValue();
	}

	private void InitTraceElement()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (TraceElement == null)
		{
			TraceElement = new UTraceCapsuleElement();
			((UTraceBaseElement)TraceElement).bIsSingle = false;
			((UTraceBaseElement)TraceElement).bIgnoreSelf = true;
			((UTraceBaseElement)TraceElement).WorldContextObject = (UObject)(object)ActorComp.Owner;
			((UTraceBaseElement)TraceElement).ActorsToIgnore.Add((AActor)(object)ActorComp.Actor);
			((UTraceBaseElement)TraceElement).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
			((UTraceBaseElement)TraceElement).AddObjectTypeQuery(KuroObjectTypeQuery.WorldDynamic);
			((UTraceBaseElement)TraceElement).AddObjectTypeQuery(KuroObjectTypeQuery.Vehicle);
		}
	}

	private void UpdateTraceElement()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		if (!MoveComp.IsStandardGravity)
		{
			Quat.FindBetween(Vector.UpVectorProxy, MoveComp.GravityUp, GravityQuat);
			GravityQuat.Inverse(GravityQuatInverse);
		}
		CameraUtility.GetSocketLocation(null, MeshDitherDetectConfig.BasisBoneName, TmpVector, EntityHandle);
		if (MoveComp.IsStandardGravity)
		{
			ActorComp.ActorQuatProxy.RotateVector(MeshDitherDetectConfig.CapsuleAdditionOffset, TmpVector2);
			TmpVector.AdditionEqual(TmpVector2);
		}
		else
		{
			GravityQuatInverse.Multiply(ActorComp.ActorQuatProxy, TmpQuat2);
			TmpQuat2.RotateVector(MeshDitherDetectConfig.CapsuleAdditionOffset, TmpVector2);
			GravityQuat.RotateVector(TmpVector2, TmpVector1);
			TmpVector.AdditionEqual(TmpVector1);
		}
		TraceStartLocation.DeepCopy(TmpVector);
		TraceEndLocation.DeepCopy(TmpVector);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)TraceStartLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)TraceEndLocation);
		CameraUtility.GetSocketLocation(null, MeshDitherDetectConfig.BaseBoneName, TmpVector, EntityHandle);
		CameraUtility.GetSocketLocation(null, MeshDitherDetectConfig.TargetBoneName, TmpVector1, EntityHandle);
		TmpVector1.SubtractionEqual(TmpVector);
		MathUtils.Instance.LookRotationUpFirst(ActorComp.ActorForwardProxy, TmpVector1, (object)TmpRotator);
		if (MoveComp.IsStandardGravity)
		{
			Quat.FindBetween(Vector.UpVectorProxy, TmpVector1, GravityQuat);
			GravityQuat.Inverse(GravityQuatInverse);
			GravityUtils.Instance.GetRotatorInGravity(TmpRotator, GravityQuatInverse, TmpRotator1);
			TmpRotator1.AdditionEqual((IRotator)(object)MeshDitherDetectConfig.CapsuleAdditionRotator);
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator1, GravityQuat, TmpRotator);
		}
		else
		{
			GravityUtils.Instance.GetRotatorInGravity(TmpRotator, GravityQuatInverse, TmpRotator1);
			Quat.FindBetween(MoveComp.GravityUp, TmpVector1, GravityQuat1);
			GravityQuat1.Inverse(GravityQuatInverse1);
			GravityUtils.Instance.GetRotatorInGravity(TmpRotator1, GravityQuatInverse1, TmpRotator2);
			TmpRotator2.AdditionEqual((IRotator)(object)MeshDitherDetectConfig.CapsuleAdditionRotator);
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, GravityQuat1, TmpRotator1);
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator1, GravityQuat, TmpRotator);
		}
		TraceElementCommon.Instance.SetCapsuleOrientation(TraceElement, (IRotator)(object)TmpRotator.Normalize(TmpRotator));
		TraceElement.Radius = TraceCapsuleWidth;
		TraceElement.HalfHeight = TraceCapsuleHeight;
	}

	private void UpdateDitherDistance(UKuroHitResult hitResult)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		int hitCount = hitResult.GetHitCount();
		CharacterDitherDistance = 9999999f;
		for (int i = 0; i < hitCount; i++)
		{
			hitResult.Actors.Get(i);
			Nullable val = hitResult.Components?.Get(i);
			if (!val.HasValue || !val.GetValueOrDefault().IsValid(false, false))
			{
				break;
			}
			TraceElementCommon.Instance.GetImpactPoint(hitResult, i, (IVector)(object)TmpVector);
			double num = Vector.Dist(TmpVector, TraceStartLocation);
			if (!(num >= (double)CharacterDitherDistance))
			{
				CharacterDitherDistance = (float)num;
			}
		}
	}

	private void UpdateValidMeshDitherDetectConfig()
	{
		MeshDitherDetectConfig meshDitherDetectConfig = GetMeshDitherDetectConfig();
		EnableDither = meshDitherDetectConfig != null;
		MeshDitherDetectConfig = meshDitherDetectConfig;
		if (EnableDither)
		{
			if (ComponentDisableHandle != -1)
			{
				((EntityComponent)this).Enable((int?)ComponentDisableHandle, "[Mesh虚化检测]开启组件Tick功能");
				ComponentDisableHandle = -1;
			}
			CameraController.Instance.MainModel.FightCamera.LogicComponent.SetIsDitherEffectEnable(isEnable: false);
		}
		else
		{
			if (ComponentDisableHandle == -1)
			{
				ComponentDisableHandle = ((EntityComponent)this).Disable("[Mesh虚化检测]关闭组件Tick功能");
			}
			RecoverDither();
			CameraController.Instance.MainModel.FightCamera.LogicComponent.SetIsDitherEffectEnable(isEnable: true);
		}
	}

	private MeshDitherDetectConfig? GetMeshDitherDetectConfig()
	{
		while (!MeshDitherDetectConfigList.Empty)
		{
			MeshDitherDetectConfig top = MeshDitherDetectConfigList.Top;
			if (top == null)
			{
				return null;
			}
			if (top.MarkDelete)
			{
				MeshDitherDetectConfigList.Pop();
				MeshDitherDetectConfigMap.Remove(top.Id);
				continue;
			}
			return top;
		}
		return null;
	}

	private void UpdateDitherCharacterValue()
	{
		float dither = (MeshDitherDetectConfig.OverrideDitherConfig ? MathUtils.Instance.RangeClamp(CharacterDitherDistance, MeshDitherDetectConfig.CompleteHideDistance, MeshDitherDetectConfig.StartHideDistance, 0.01f, MeshDitherDetectConfig.StartDitherValue) : MathUtils.Instance.RangeClamp(CharacterDitherDistance, ActorComp.CompleteHideDistance, ActorComp.StartHideDistance, 0.01f, ActorComp.StartDitherValue));
		ActorComp.Actor.SetDitherEffect(dither, ECharacterDitherType.Fight);
	}

	private void RecoverDither()
	{
		ActorComp?.Actor.SetDitherEffect(1f, ECharacterDitherType.Fight);
	}

	private void ClearMeshDitherDetectConfig()
	{
		MeshDitherDetectConfig = null;
		MeshDitherDetectConfigList.Clear();
		MeshDitherDetectConfigMap.Clear();
	}

	protected override bool OnEnd()
	{
		((EntityComponent)this).OnEnd();
		ClearMeshDitherDetectConfig();
		ActorComp = null;
		MoveComp = null;
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterMeshDitherDetectComponent characterMeshDitherDetectComponent = (CharacterMeshDitherDetectComponent)(object)componentTemplate;
		if (characterMeshDitherDetectComponent.MeshDitherDetectConfig == null)
		{
			MeshDitherDetectConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MeshDitherDetectConfig), "MeshDitherDetectConfig"))
		{
			return false;
		}
		MeshDitherDetectConfigId = characterMeshDitherDetectComponent.MeshDitherDetectConfigId;
		if (characterMeshDitherDetectComponent.MeshDitherDetectConfigMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MeshDitherDetectConfigMap), "MeshDitherDetectConfigMap"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.MeshDitherDetectConfigList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MeshDitherDetectConfigList), "MeshDitherDetectConfigList"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.EntityHandle == null)
		{
			EntityHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EntityHandle), "EntityHandle"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.TraceElement == null)
		{
			TraceElement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceElement), "TraceElement"))
		{
			return false;
		}
		ComponentDisableHandle = characterMeshDitherDetectComponent.ComponentDisableHandle;
		EnableDither = characterMeshDitherDetectComponent.EnableDither;
		CharacterDitherDistance = characterMeshDitherDetectComponent.CharacterDitherDistance;
		if (characterMeshDitherDetectComponent.GravityQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GravityQuat), "GravityQuat"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.GravityQuatInverse != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GravityQuatInverse), "GravityQuatInverse"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.GravityQuat1 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GravityQuat1), "GravityQuat1"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.GravityQuatInverse1 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GravityQuatInverse1), "GravityQuatInverse1"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.TraceStartLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceStartLocation), "TraceStartLocation"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.TraceEndLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceEndLocation), "TraceEndLocation"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.TmpVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.TmpVector1 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector1), "TmpVector1"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.TmpVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector2), "TmpVector2"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.TmpRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator), "TmpRotator"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.TmpRotator1 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator1), "TmpRotator1"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.TmpRotator2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator2), "TmpRotator2"))
		{
			return false;
		}
		if (characterMeshDitherDetectComponent.TmpQuat2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat2), "TmpQuat2"))
		{
			return false;
		}
		return true;
	}
}
