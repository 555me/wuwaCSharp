using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

public class ProceduralVisualComponent : EntityComponent
{
	private const float DEFAULT_ROTATION_LERP_SPEED = 0.1f;

	private ProceduralVisualComponent? Config;

	private SceneItemActorComponent? ActorComp;

	private readonly Vector DefaultLookAtDir = Vector.Create(1.0, 0.0, 0.0);

	private readonly Dictionary<ISearchlightRotate, ISearchlightRuntime> SearchlightRuntimeMap = new Dictionary<ISearchlightRotate, ISearchlightRuntime>();

	public override bool NeedStartInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object param = args.GetP1<CreateEntityData>().GetParam<ProceduralVisualComponent>();
		Config = (ProceduralVisualComponent?)((param is ProceduralVisualComponent) ? param : null);
		if (Config == null)
		{
			return false;
		}
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (ActorComp == null)
		{
			return false;
		}
		DefaultLookAtDir.DeepCopy(ActorComp.ActorForwardProxy);
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (Config == null)
		{
			return;
		}
		foreach (IProceduralVisualBase config in Config.Configs)
		{
			EProceduralVisualType type = config.Type;
			if ((int)type != 0)
			{
				if ((int)type == 1)
				{
					OnTickSearchlightRotate(delta, (ISearchlightRotate?)(object)((config is ISearchlightRotate) ? config : null));
				}
			}
			else
			{
				OnTickLookAt(delta, (IProceduralVisualLookAt?)(object)((config is IProceduralVisualLookAt) ? config : null));
			}
		}
	}

	private void ApplyRotateMode(Nullable rotateMode, Rotator fromRotation, Rotator targetRotation)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (rotateMode.HasValue && (int)rotateMode.Value == 0)
		{
			targetRotation.Pitch = fromRotation.Pitch;
			targetRotation.Roll = fromRotation.Roll;
		}
	}

	private void OnTickLookAt(float delta, IProceduralVisualLookAt? config)
	{
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Invalid comparison between Unknown and I4
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Invalid comparison between Unknown and I4
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null || config == null)
		{
			return;
		}
		bool flag = LevelGeneralController.Instance.CheckConditionNew(((IProceduralVisualBase)config).Condition, ActorComp?.Owner);
		string rotateNode = config.RotateNode;
		AActor val = null;
		val = (string.IsNullOrEmpty(rotateNode) ? ActorComp.Owner : ActorComp.GetReferenceActor(rotateNode));
		if (val == null)
		{
			return;
		}
		float num = 0.1f;
		if (config.MaxAngleSpeed.HasValue && config.MaxAngleSpeed.Value > 0f)
		{
			num = config.MaxAngleSpeed.Value / (float)TimeUtil.Instance.InverseMillisecond;
		}
		Rotator val2 = Rotator.Create();
		if (!flag)
		{
			if ((int)config.InvalidProcess.GetValueOrDefault() != 1)
			{
				Rotator val3 = Rotator.Create();
				DefaultLookAtDir.Rotation((IRotator)(object)val3);
				if (val != ActorComp.Owner)
				{
					DefaultLookAtDir.DeepCopy(ActorComp.ActorForwardProxy);
				}
				Rotator val4 = Rotator.Create((IRotator)(object)val.K2_GetActorRotation());
				ApplyRotateMode(config.RotateMode, val4, val3);
				if (!val4.Equals2((IRotator)(object)val3, 0.0001f))
				{
					MathUtils.Instance.RotatorInterpConstantTo(val4, val3, delta, num, val2);
					val.K2_SetActorRotation(val2.ToUeRotator(), true);
					EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnEntitySelfDirectionUpdate);
				}
			}
			return;
		}
		Vector val5 = Vector.Create();
		Entity val6 = null;
		ELookAtTargetType type = config.Target.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				val6 = (Entity)(object)SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
			}
		}
		else
		{
			CreatureModel instance = CreatureModel.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				ILookAtTargetBase target = config.Target;
				obj = instance.GetEntityByPbDataId(((ILookAtTargetEntity)((target is ILookAtTargetEntity) ? target : null)).EntityId)?.Entity;
			}
			val6 = (Entity)obj;
		}
		if (val6 != null)
		{
			BaseActorComponent component = val6.GetComponent<BaseActorComponent>();
			if (component != null)
			{
				FVectorDouble actorLocation = component.ActorLocation;
				val5.DeepCopy(ref actorLocation);
			}
			val5.SubtractionEqual(ActorComp.ActorLocationProxy);
			val5.Z = 0.0;
			val5.Normalize(9.99999993922529E-09);
			Rotator val7 = Rotator.Create();
			val5.Rotation((IRotator)(object)val7);
			Rotator val8 = Rotator.Create((IRotator)(object)val.K2_GetActorRotation());
			ApplyRotateMode(config.RotateMode, val8, val7);
			if (!val8.Equals2((IRotator)(object)val7, 0.0001f))
			{
				MathUtils.Instance.RotatorInterpConstantTo(val8, val7, delta, num, val2);
				val.K2_SetActorRotation(val2.ToUeRotator(), true);
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnEntitySelfDirectionUpdate);
			}
		}
	}

	private void OnTickSearchlightRotate(float delta, ISearchlightRotate? config)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Invalid comparison between Unknown and I4
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null || config == null || !LevelGeneralController.Instance.CheckConditionNew(((IProceduralVisualBase)config).Condition, ActorComp?.Owner))
		{
			return;
		}
		string rotateNode = config.RotateNode;
		AActor val = ((!string.IsNullOrEmpty(rotateNode)) ? ActorComp.GetReferenceActor(rotateNode) : ActorComp.Owner);
		if (val == null)
		{
			return;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			return;
		}
		BaseActorComponent component = ((Entity)worldEntity).GetComponent<BaseActorComponent>();
		if (component != null)
		{
			Vector val2 = Vector.Create();
			val2.DeepCopy(ActorComp.ActorLocationProxy);
			val2.SubtractionEqual(component.ActorLocationProxy);
			bool flag = (int)config.Axis == 0;
			Rotator val3 = Rotator.Create();
			val2.Rotation((IRotator)(object)val3);
			float num = Rotator.NormalizeAxis(flag ? val3.Yaw : val3.Pitch);
			float num2 = 0.1f;
			if (config.MaxAngleSpeed.HasValue && config.MaxAngleSpeed.Value > 0f)
			{
				num2 = config.MaxAngleSpeed.Value / (float)TimeUtil.Instance.InverseMillisecond;
			}
			Rotator val4 = Rotator.Create((IRotator)(object)val.K2_GetActorRotation());
			float num3 = (flag ? val4.Yaw : val4.Pitch);
			if (!SearchlightRuntimeMap.TryGetValue(config, out ISearchlightRuntime value))
			{
				value = new ISearchlightRuntime
				{
					SnappedIndex = null,
					AppliedAngle = Number.op_Implicit(num3)
				};
				SearchlightRuntimeMap.Add(config, value);
			}
			Nullable snappedIndex = FindSnapIndex(config.SnapConfigs, Number.op_Implicit(num));
			float num4 = num;
			if (snappedIndex.HasValue)
			{
				num4 = config.SnapConfigs[Number.op_Implicit(snappedIndex.Value)].Angle;
			}
			value.SnappedIndex = snappedIndex;
			float value2 = Rotator.NormalizeAxis(Number.op_Implicit(Number.op_Implicit(num4) - value.AppliedAngle));
			float num5 = num2 * delta;
			if (Math.Abs(value2) <= num5)
			{
				value.AppliedAngle = Number.op_Implicit(Rotator.NormalizeAxis(num4));
			}
			else
			{
				value.AppliedAngle = Number.op_Implicit(Rotator.NormalizeAxis(Number.op_Implicit(value.AppliedAngle + Number.op_Implicit((float)Math.Sign(value2) * num5))));
			}
			Rotator val5 = Rotator.Create((IRotator)(object)val4);
			if (flag)
			{
				val5.Yaw = Number.op_Implicit(value.AppliedAngle);
			}
			else
			{
				val5.Pitch = Number.op_Implicit(value.AppliedAngle);
			}
			if (!val5.Equals2((IRotator)(object)val4, 0.0001f))
			{
				val.K2_SetActorRotation(val5.ToUeRotator(), true);
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnEntitySelfDirectionUpdate);
			}
		}
	}

	private Nullable FindSnapIndex(List<ISnapAngleConfig>? snapConfigs, Number angle)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (snapConfigs == null || snapConfigs.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < snapConfigs.Count; i++)
		{
			ISnapAngleConfig val = snapConfigs[i];
			float num = Math.Abs(val.Range);
			if (Math.Abs(Rotator.NormalizeAxis(Number.op_Implicit(angle - Number.op_Implicit(val.Angle)))) <= num)
			{
				return Number.op_Implicit(i);
			}
		}
		return null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		ProceduralVisualComponent proceduralVisualComponent = (ProceduralVisualComponent)(object)componentTemplate;
		if (proceduralVisualComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (proceduralVisualComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (proceduralVisualComponent.DefaultLookAtDir != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DefaultLookAtDir), "DefaultLookAtDir"))
		{
			return false;
		}
		if (proceduralVisualComponent.SearchlightRuntimeMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SearchlightRuntimeMap), "SearchlightRuntimeMap"))
		{
			return false;
		}
		return true;
	}
}
