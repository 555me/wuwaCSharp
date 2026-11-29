using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Follower.Jellyfish;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;

public class JellyfishBarrierRippleAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : LevelEntityAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private const string LogPrefix = "[JellyfishBarrierRippleAbility]";

	private readonly Dictionary<int, BP_JellyfishBarrierRipple_C> Barriers = new Dictionary<int, BP_JellyfishBarrierRipple_C>();

	private readonly HashSet<int> PendingEntityIds = new HashSet<int>();

	private readonly List<int> TempEntityIds = new List<int>();

	private readonly Dictionary<int, float> BarrierCooldowns = new Dictionary<int, float>();

	private readonly List<int> TempCooldownKeys = new List<int>();

	private bool IsListening;

	private bool HasLastLocation;

	private readonly Vector LastLocation = Vector.Create();

	private readonly Vector StepVector = Vector.Create();

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector HitLocation = Vector.Create();

	private readonly Vector PlaneCenter = Vector.Create();

	private readonly Vector PlaneNormal = Vector.Create();

	private readonly Vector PlaneAxisX = Vector.Create();

	private readonly Vector PlaneAxisZ = Vector.Create();

	private readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public override bool NeedTickInternal => true;

	public override bool ShouldActivate(Entity entity)
	{
		return IsInInteractMove(entity);
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !IsInInteractMove(entity);
	}

	private static bool IsInInteractMove(Entity entity)
	{
		BlackboardController instance = BlackboardController.Instance;
		if (instance.GetBooleanValueByEntity(((ObjectBase)entity).Id, "IsInMoving") != true)
		{
			return instance.GetBooleanValueByEntity(((ObjectBase)entity).Id, "NeedBack") == true;
		}
		return true;
	}

	public override void OnActivated(Entity entity)
	{
		HasLastLocation = false;
		BarrierCooldowns.Clear();
		CollectExistBarriers();
		StartListen();
	}

	public override void OnDeactivated(Entity entity)
	{
		Clear();
	}

	public override void OnDestroy(Entity entity)
	{
		Clear();
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		TickCooldowns(deltaMilliseconds);
		ResolvePendingBarriers();
		if (Barriers.Count == 0)
		{
			HasLastLocation = false;
			return;
		}
		BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
		AActor val = component?.Owner;
		if (component == null || val == null || val.bHidden)
		{
			HasLastLocation = false;
			return;
		}
		Vector actorLocationProxy = component.ActorLocationProxy;
		if (!HasLastLocation)
		{
			LastLocation.DeepCopy(actorLocationProxy);
			HasLastLocation = true;
			return;
		}
		actorLocationProxy.Subtraction(LastLocation, StepVector);
		double num = StepVector.SizeSquared();
		double num2 = 1000.0;
		if (num > 0.0 && num <= num2 * num2)
		{
			TempEntityIds.Clear();
			TempEntityIds.AddRange(Barriers.Keys);
			foreach (int tempEntityId in TempEntityIds)
			{
				TryPlayRipple(entity, tempEntityId, actorLocationProxy);
			}
		}
		LastLocation.DeepCopy(actorLocationProxy);
	}

	private void TryPlayRipple(Entity entity, int barrierEntityId, Vector currentLocation)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		if (BarrierCooldowns.ContainsKey(barrierEntityId) || !Barriers.TryGetValue(barrierEntityId, out BP_JellyfishBarrierRipple_C value))
		{
			return;
		}
		UBoxComponent val = (((UnrealObject)value).IsValid() ? value.DetectBox : null);
		if (val == null)
		{
			Barriers.Remove(barrierEntityId);
			PendingEntityIds.Add(barrierEntityId);
		}
		else
		{
			if (((AActor)value).bHidden || IsEntityActorHidden(barrierEntityId))
			{
				return;
			}
			Vector planeCenter = PlaneCenter;
			FVectorDouble val2 = ((USceneComponent)val).D_K2_GetComponentLocation();
			planeCenter.FromUeVector(ref val2);
			Vector planeNormal = PlaneNormal;
			FVector rightVector = ((USceneComponent)val).GetRightVector();
			planeNormal.FromUeVector(ref rightVector);
			LastLocation.Subtraction(PlaneCenter, TempVector);
			double num = TempVector.DotProduct(PlaneNormal);
			currentLocation.Subtraction(PlaneCenter, TempVector);
			double num2 = TempVector.DotProduct(PlaneNormal);
			if (num > 0.0 == num2 > 0.0)
			{
				return;
			}
			double num3 = num / (num - num2);
			StepVector.Multiply(num3, HitLocation);
			LastLocation.Addition(HitLocation, HitLocation);
			FVector scaledBoxExtent = val.GetScaledBoxExtent();
			Vector planeAxisX = PlaneAxisX;
			rightVector = ((USceneComponent)val).GetForwardVector();
			planeAxisX.FromUeVector(ref rightVector);
			Vector planeAxisZ = PlaneAxisZ;
			rightVector = ((USceneComponent)val).GetUpVector();
			planeAxisZ.FromUeVector(ref rightVector);
			HitLocation.Subtraction(PlaneCenter, TempVector);
			if (Math.Abs(TempVector.DotProduct(PlaneAxisX)) > (double)scaledBoxExtent.X || Math.Abs(TempVector.DotProduct(PlaneAxisZ)) > (double)scaledBoxExtent.Z)
			{
				return;
			}
			TSoftObjectPtr<UEffectModelBase> rippleEffect = value.RippleEffect;
			string text = ((rippleEffect != null) ? ((FSoftObjectPtr)rippleEffect).ToAssetPathName() : null);
			if (string.IsNullOrEmpty(text))
			{
				Log.Instance.Warn((ELogModule)48, (ELogAuthor)10, "[JellyfishBarrierRippleAbility] 屏障波纹蓝图未配置RippleEffect", new ReadOnlySpan<(string, object)>(("BarrierEntityId", (object)barrierEntityId)));
				BarrierCooldowns[barrierEntityId] = 500f;
				return;
			}
			if (num > 0.0)
			{
				TempVector.DeepCopy(PlaneNormal);
			}
			else
			{
				PlaneNormal.UnaryNegation(TempVector);
			}
			TempVector.ToOrientationQuat((IQuat)(object)TempQuat);
			FQuat val3 = TempQuat.ToUeQuat();
			val2 = HitLocation.ToUeVector(false);
			rightVector = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
			FTransformDouble value2 = new FTransformDouble(ref val3, ref val2, ref rightVector);
			EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(value2), text, "[JellyfishBarrierRippleAbility]");
			BarrierCooldowns[barrierEntityId] = 500f;
		}
	}

	private static bool IsEntityActorHidden(int entityId)
	{
		EntityHandle? entityById = CreatureModel.Instance.GetEntityById(entityId);
		object obj;
		if (entityById == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityById.Entity;
			obj = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
		}
		AActor val = (AActor)obj;
		if (val != null)
		{
			return val.bHidden;
		}
		return true;
	}

	private void TickCooldowns(float deltaMilliseconds)
	{
		if (BarrierCooldowns.Count == 0)
		{
			return;
		}
		TempCooldownKeys.Clear();
		TempCooldownKeys.AddRange(BarrierCooldowns.Keys);
		foreach (int tempCooldownKey in TempCooldownKeys)
		{
			float num = BarrierCooldowns[tempCooldownKey] - deltaMilliseconds;
			if (num <= 0f)
			{
				BarrierCooldowns.Remove(tempCooldownKey);
			}
			else
			{
				BarrierCooldowns[tempCooldownKey] = num;
			}
		}
	}

	private void CollectExistBarriers()
	{
		Barriers.Clear();
		PendingEntityIds.Clear();
		foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
		{
			WorldEntity? entity = allEntity.Entity;
			if (((entity != null) ? ((Entity)entity).GetComponent<SceneItemActorComponent>() : null) != null)
			{
				PendingEntityIds.Add(allEntity.Id);
			}
		}
		ResolvePendingBarriers();
	}

	private void ResolvePendingBarriers()
	{
		if (PendingEntityIds.Count == 0)
		{
			return;
		}
		TempEntityIds.Clear();
		TempEntityIds.AddRange(PendingEntityIds);
		foreach (int tempEntityId in TempEntityIds)
		{
			EntityHandle? entityById = CreatureModel.Instance.GetEntityById(tempEntityId);
			object obj;
			if (entityById == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityById.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemActorComponent>() : null);
			}
			SceneItemActorComponent sceneItemActorComponent = (SceneItemActorComponent)obj;
			if (sceneItemActorComponent == null)
			{
				PendingEntityIds.Remove(tempEntityId);
				continue;
			}
			if (!(sceneItemActorComponent.GetInteractionMainActor() is SceneInteractionActor sceneInteractionActor) || !((UnrealObject)sceneInteractionActor).IsValid())
			{
				if (sceneItemActorComponent.GetIsSceneInteractionLoadCompleted())
				{
					PendingEntityIds.Remove(tempEntityId);
				}
				continue;
			}
			PendingEntityIds.Remove(tempEntityId);
			if (sceneInteractionActor.GetActorByKey("JellyfishBarrierRipple") is BP_JellyfishBarrierRipple_C value)
			{
				Barriers[tempEntityId] = value;
			}
		}
	}

	private void StartListen()
	{
		if (!IsListening)
		{
			IsListening = true;
			EventSystem.Instance.Add<CreatureDataComponent, EntityHandle>(EEventName.CreateEntity, OnCreateEntity);
			EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	private void StopListen()
	{
		if (IsListening)
		{
			IsListening = false;
			EventSystem.Instance.Remove<CreatureDataComponent, EntityHandle>(EEventName.CreateEntity, OnCreateEntity);
			EventSystem.Instance.Remove<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	private void OnCreateEntity(CreatureDataComponent creatureData, EntityHandle handle)
	{
		WorldEntity? entity = handle.Entity;
		if (((entity != null) ? ((Entity)entity).GetComponent<SceneItemActorComponent>() : null) != null)
		{
			PendingEntityIds.Add(handle.Id);
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		Barriers.Remove(handle.Id);
		PendingEntityIds.Remove(handle.Id);
		BarrierCooldowns.Remove(handle.Id);
	}

	private void Clear()
	{
		StopListen();
		Barriers.Clear();
		PendingEntityIds.Clear();
		BarrierCooldowns.Clear();
		HasLastLocation = false;
	}
}
