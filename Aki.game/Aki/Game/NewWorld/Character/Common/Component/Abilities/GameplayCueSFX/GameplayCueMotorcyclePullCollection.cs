using System;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.GameplayCueSFX;

public class GameplayCueMotorcyclePullCollection : GameplayCueBase
{
	private const float FAKE_CAPTURE_DISTANCE = 150f;

	private const float FAKE_CAPTURE_DISTANCE_SQUARED = 22500f;

	private const float FAKE_MOVE_ACCELERATION = 500f;

	private const float FAKE_MOVE_MAX_SPEED = 6000f;

	private const float NORMALIZE = 0.01f;

	private const int PULL_COLLECTION_EFFECT_BUFF_ID = 640003034;

	private GameplayCueHookCommonItem? HookItem;

	private GrapplingHookPointComponent? PullingTarget;

	private VehicleBuffComponent? MotorcycleBuffComponent;

	private Nullable LastLocation;

	private readonly Vector PullingTargetLocation = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector TmpVector = Vector.Create(0.0, 0.0, 0.0);

	private bool FakePullCollectionProgress;

	private bool FakePullCollectionFinished;

	private float CurrentMoveSpeed;

	protected override void OnInit()
	{
	}

	public override void OnDisable()
	{
		MotorcycleBuffComponent?.RemoveBuff(640003034L, 1, "模拟摩托车采集物采集过程结束");
		FakePullCollectionFinished = true;
	}

	protected override void OnTick(float delta)
	{
		if (HookItem != null)
		{
			if (FakePullCollectionProgress)
			{
				FakePullCollectionProgressTick(delta);
			}
			else
			{
				PullCollectionProgressTick(delta);
			}
		}
	}

	private void FakePullCollectionProgressTick(float delta)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		if (FakePullCollectionFinished)
		{
			Log.Instance.Info((ELogModule)76, (ELogAuthor)80, "模拟摩托车采集物采集过程已经结束", default(ReadOnlySpan<(string, object)>));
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
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			MotorcycleBuffComponent?.RemoveBuff(640003034L, 1, "模拟摩托车采集物采集过程结束");
			FakePullCollectionFinished = true;
			return;
		}
		CurrentMoveSpeed = MathF.Min(CurrentMoveSpeed + 500f, 6000f);
		TmpVector.DeepCopy(characterActorComponent.ActorLocationProxy);
		if (TmpVector.SubtractionEqual(PullingTargetLocation).SizeSquared() < 22500.0)
		{
			MotorcycleBuffComponent?.RemoveBuff(640003034L, 1, "模拟摩托车采集物采集过程结束");
			FakePullCollectionFinished = true;
			return;
		}
		TmpVector.Normalize(0.009999999776482582);
		TmpVector.MultiplyEqual((double)(CurrentMoveSpeed * delta)).AdditionEqual(PullingTargetLocation);
		HookItem?.Tick(TmpVector.ToUeVector(false));
		PullingTargetLocation.DeepCopy(TmpVector);
	}

	private void PullCollectionProgressTick(float delta)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		GrapplingHookPointComponent? pullingTarget = PullingTarget;
		if (pullingTarget != null && ((EntityComponent)pullingTarget).Valid && ((EntityComponent)PullingTarget).Active)
		{
			FVectorDouble val = PullingTarget.TriggerLocation.ToUeVector(false);
			HookItem?.Tick(val);
			LastLocation = val;
		}
	}

	protected override void OnCreate()
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity? entity = EntityHandle.Entity;
		MotorcycleExploreComponent motorcycleExploreComponent = ((entity != null) ? ((Entity)entity).GetComponent<MotorcycleExploreComponent>() : null);
		if (motorcycleExploreComponent == null || !((EntityComponent)motorcycleExploreComponent).Valid)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "GameplayCueMotorcyclePullCollection播放失败, 摩托车探索组件已失效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		WorldEntity? entity2 = EntityHandle.Entity;
		MotorcycleBuffComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<VehicleBuffComponent>() : null);
		VehicleBuffComponent? motorcycleBuffComponent = MotorcycleBuffComponent;
		if (motorcycleBuffComponent == null || !((EntityComponent)motorcycleBuffComponent).Valid)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "GameplayCueMotorcyclePullCollection播放失败, 摩托车Buff组件已失效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GrapplingHookPointComponent pullingTarget = motorcycleExploreComponent.PullingTarget;
		if (pullingTarget == null || !((EntityComponent)pullingTarget).Active)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "GameplayCueMotorcyclePullCollection播放失败, 当前探索组件正在交互实体已失效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PullingTarget = pullingTarget;
		FakePullCollectionProgress = !pullingTarget.PullCollectionWithProgress;
		if (FakePullCollectionProgress)
		{
			PullingTargetLocation.DeepCopy(PullingTarget.TriggerLocation);
		}
		HookItem = GameplayCueHookCommonItem.Spawn(ActorInternal, FNameUtil.GetDynamicFName(CueConfig.Socket).Value, PullingTargetLocation.ToUeVector(false), GetResourcePaths());
	}

	private string[] GetResourcePaths()
	{
		WorldEntity? entity = EntityHandle.Entity;
		BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		string[] array = CueConfig.Resources();
		if (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid)
		{
			return array;
		}
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = baseActorComponent.GetReplaceEffect(array[i]) ?? array[i];
		}
		return array2;
	}

	protected override void OnDestroy()
	{
		if (HookItem != null)
		{
			HookItem.Destroy();
			HookItem = null;
		}
	}
}
