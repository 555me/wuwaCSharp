using System;
using System.Collections.Generic;
using UnrealEngine;

public class BulletLogicForceController : BulletLogicController<LogicDataForce, object>, IStaticVariableResetter
{
	private const float WEIGHT_COEFFICIENT = 14f;

	private const float TOLERANCE = 1E-05f;

	private const float FORCE_DAMPING_RATIO = 0.5f;

	private const float MOVE_TIME = 0.1f;

	private const float FORCE_RATIO = 5000f;

	private const float MIN_WEIGHT = 50f;

	private const float LENGTH_CONVERSION = 100f;

	private readonly LogicDataForce Parameter;

	private readonly BulletInfo BulletInfo;

	private readonly BulletActorComponent BulletActorComp;

	private readonly Dictionary<Entity, int> VelocityAdditionHandlerMap;

	private static Dictionary<int, int>? _lastVelocityAdditionHandler;

	private static Dictionary<int, int>? _lastGravityAdditionHandler;

	private readonly Dictionary<Entity, int> GravityAdditionHandlerMap;

	private readonly bool ConstantForce;

	private Vector? ConstantForceVector;

	private readonly bool IsLaunching;

	private readonly bool NeedCheckTag;

	private HashSet<Entity> InAreaButNotGlidingEntity = new HashSet<Entity>();

	private HashSet<Entity> InAreaButNotGlidingEntity2 = new HashSet<Entity>();

	private readonly Vector UpForce = Vector.Create();

	private readonly float ImmuneStopDuration;

	private static Dictionary<int, int> LastVelocityAdditionHandler => _lastVelocityAdditionHandler;

	private static Dictionary<int, int> LastGravityAdditionHandler => _lastGravityAdditionHandler;

	static BulletLogicForceController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public BulletLogicForceController(LogicDataForce bulletLogicBase, Entity bullet)
		: base(bulletLogicBase, bullet)
	{
		Parameter = bulletLogicBase;
		BulletInfo = (bullet as BulletEntity).GetBulletInfo();
		BulletActorComp = bullet.GetComponent<BulletActorComponent>();
		VelocityAdditionHandlerMap = new Dictionary<Entity, int>();
		GravityAdditionHandlerMap = new Dictionary<Entity, int>();
		NeedTick = true;
		ConstantForce = Parameter.ConstantForce;
		IsLaunching = Parameter.IsLaunching;
		NeedCheckTag = LogicController.WorkHaveTag.GameplayTags.Num() > 0;
		ImmuneStopDuration = LogicController.ImmuneStopDuration;
	}

	public override void OnInit()
	{
		InitForce();
	}

	private void InitForce()
	{
		if (ConstantForce)
		{
			CharacterMoveComponent? attackerMoveComp = BulletInfo.AttackerMoveComp;
			if (attackerMoveComp == null || attackerMoveComp.IsStandardGravity)
			{
				ConstantForceVector = Vector.Create((IVector)((!Parameter.TowardsBullet) ? ((object)Vector.UpVectorProxy) : ((object)BulletActorComp.ActorUpProxy)));
			}
			else
			{
				ConstantForceVector = Vector.Create((IVector)(object)((!Parameter.TowardsBullet) ? BulletInfo.AttackerMoveComp.GravityUp : BulletActorComp.ActorUpProxy));
			}
			ConstantForceVector.MultiplyEqual((double)Parameter.ForceBase);
		}
	}

	protected override void Update(float deltaTime)
	{
		base.Update(deltaTime);
		BulletLogicPhysicalForce();
	}

	public override void BulletLogicAction(object? param = null)
	{
		if (Parameter.ConstantForce)
		{
			BulletLogicPhysicalForce();
		}
	}

	private void BulletLogicPhysicalForce()
	{
		List<int> tagIds = GameplayTagUtils.ConvertFromUeContainer(LogicController.WorkHaveTag);
		if (ConstantForce)
		{
			if (!IsLaunching)
			{
				HashSet<Entity> inAreaButNotGlidingEntity = InAreaButNotGlidingEntity2;
				HashSet<Entity> inAreaButNotGlidingEntity2 = InAreaButNotGlidingEntity;
				InAreaButNotGlidingEntity = inAreaButNotGlidingEntity;
				InAreaButNotGlidingEntity2 = inAreaButNotGlidingEntity2;
				InAreaButNotGlidingEntity.Clear();
			}
			{
				foreach (KeyValuePair<Entity, int> item in BulletInfo.CollisionInfo.CharacterEntityMap)
				{
					Entity key = item.Key;
					if (key != null && (!NeedCheckTag || key.GetComponent<BaseTagComponent>().HasAnyTag(tagIds)))
					{
						TowardsConstantForce(key);
					}
				}
				return;
			}
		}
		foreach (KeyValuePair<Entity, int> item2 in BulletInfo.CollisionInfo.CharacterEntityMap)
		{
			Entity key2 = item2.Key;
			BaseTagComponent component = key2.GetComponent<BaseTagComponent>();
			if (key2 != null && (!NeedCheckTag || component.HasAnyTag(tagIds)) && !component.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.免疫子弹吸附"]))
			{
				PhysicalForce(key2);
			}
		}
	}

	private void PhysicalForce(Entity character)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		CharacterMoveComponent component = character.GetComponent<CharacterMoveComponent>();
		if (component == null || !((EntityComponent)component).Valid || component.CharacterWeight > (float)Parameter.LimitWeight)
		{
			return;
		}
		Vector actorLocationProxy = character.GetComponent<BaseActorComponent>().ActorLocationProxy;
		double num = Vector.Dist(BulletActorComp.ActorLocationProxy, actorLocationProxy);
		if (num > (double)Parameter.OuterRadius || num < (double)Parameter.InnerRadius || Parameter.OuterRadius <= 0f)
		{
			return;
		}
		float num2 = Math.Max(50f, component.CharacterWeight) - 14f;
		double num3 = Math.Exp(0.0 - num / (double)Parameter.OuterRadius * (double)Parameter.ForceDampingRatio * 0.5) * (double)Parameter.ForceBase * 5000.0 / (double)(num2 * num2) * 100.0;
		Vector val = Vector.Create((IVector)(object)BulletActorComp.ActorLocation);
		val.SubtractionEqual(actorLocationProxy);
		if (LogicController.ForceHorizontal)
		{
			val.Z = 0.0;
		}
		val.Normalize(9.999999747378752E-06);
		val.MultiplyEqual(num3);
		int value = (VelocityAdditionHandlerMap.TryGetValue(character, out var value2) ? value2 : 0);
		value = component.SetAddMoveWorld(val.ToUeVector(false), 0.1f, null, value, null);
		VelocityAdditionHandlerMap[character] = value;
		if (ImmuneStopDuration > 0f)
		{
			CharacterHitComponent component2 = character.GetComponent<CharacterHitComponent>();
			if (component2 != null && !component2.IsImmuneTimeScaleEffect())
			{
				component2.AddImmuneTimeScaleEffectTimer(ImmuneStopDuration * 1000f);
			}
		}
	}

	private void TowardsConstantForce(Entity character)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		CharacterUnifiedStateComponent component = character.GetComponent<CharacterUnifiedStateComponent>();
		CharacterMoveComponent component2 = character.GetComponent<CharacterMoveComponent>();
		if (component == null || !((EntityComponent)component).Valid || component2 == null || !((EntityComponent)component2).Valid)
		{
			return;
		}
		int? movementMode = 2;
		if (IsLaunching)
		{
			if (component.PositionState != ECharPositionState.Air || component.MoveState != ECharMoveState.Other)
			{
				component2.ActorComp?.Actor?.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[BulletLogicForceController.TowardsConstantForce]"
				});
			}
			movementMode = null;
		}
		else
		{
			if (component.MoveState != ECharMoveState.Glide)
			{
				InAreaButNotGlidingEntity.Add(character);
				return;
			}
			if (InAreaButNotGlidingEntity2.Contains(character))
			{
				component2.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
			}
		}
		int value = (VelocityAdditionHandlerMap.TryGetValue(character, out var value2) ? value2 : 0);
		BaseActorComponent component3 = character.GetComponent<BaseActorComponent>();
		bool flag = BulletInfo.AttackerMoveComp?.IsStandardGravity ?? true;
		float num = 0f;
		if (flag)
		{
			num = (float)(BulletActorComp.ActorLocationProxy.Z - component3.ActorLocationProxy.Z);
		}
		else
		{
			Vector val = BulletPool.CreateVector();
			val.FromUeVector(BulletActorComp.ActorLocationProxy);
			val.SubtractionEqual(component3.ActorLocationProxy);
			num = (float)Vector.DotProduct(val, BulletInfo.AttackerMoveComp.GravityUp);
			BulletPool.RecycleVector(val);
		}
		_ = BulletConstant.Instance.OpenMoveLog;
		double num2 = (double)(num - component3.ScaledHalfHeight) + BulletInfo.Size.Z;
		if (Parameter.HaveTopArea && num2 < (double)Parameter.TopAreaHeight)
		{
			if (num2 > 0.0)
			{
				if (flag)
				{
					UpForce.Set(0.0, 0.0, (double)(0f - ((UMovementComponent)component2.CharacterMovement).Velocity.Z));
				}
				else
				{
					Vector val2 = BulletPool.CreateVector();
					FVector velocity = ((UMovementComponent)component2.CharacterMovement).Velocity;
					val2.FromUeVector(ref velocity);
					double num3 = 0.0 - Vector.DotProduct(val2, BulletInfo.AttackerMoveComp.GravityUp);
					BulletPool.RecycleVector(val2);
					BulletInfo.AttackerMoveComp.GravityUp.Multiply(num3, UpForce);
				}
				value = component2.SetAddMoveWorld(UpForce.ToUeVector(false), 0.1f, Parameter.ContinueTimeCurve ?? null, value, null);
				VelocityAdditionHandlerMap[character] = value;
			}
			return;
		}
		float num4 = 0f;
		if (Parameter.TowardsBullet)
		{
			num4 = Parameter.ContinueTime;
			if (flag)
			{
				UpForce.Set(0.0, 0.0, 230.0);
			}
			else
			{
				BulletInfo.AttackerMoveComp.GravityUp.Multiply(230.0, UpForce);
			}
			int value3 = ((!Parameter.IsResetOnLast) ? (GravityAdditionHandlerMap.TryGetValue(character, out var value4) ? value4 : 0) : (LastGravityAdditionHandler.TryGetValue(Parameter.Group, out var value5) ? value5 : 0));
			value3 = component2.SetAddMoveWorld(UpForce.ToUeVector(false), num4, null, value3, movementMode);
			if (Parameter.IsResetOnLast)
			{
				LastGravityAdditionHandler[Parameter.Group] = value3;
			}
			else
			{
				GravityAdditionHandlerMap[character] = value3;
			}
		}
		else
		{
			num4 = 0.1f;
		}
		value = ((!Parameter.IsResetOnLast) ? (VelocityAdditionHandlerMap.TryGetValue(character, out var value6) ? value6 : 0) : (LastVelocityAdditionHandler.TryGetValue(Parameter.Group, out var value7) ? value7 : 0));
		value = component2.SetAddMoveWorld(ConstantForceVector.ToUeVector(false), num4, Parameter.ContinueTimeCurve ?? null, value, movementMode);
		_ = BulletConstant.Instance.OpenMoveLog;
		if (Parameter.IsResetOnLast)
		{
			LastVelocityAdditionHandler[Parameter.Group] = value;
		}
		else
		{
			VelocityAdditionHandlerMap[character] = value;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_lastVelocityAdditionHandler = new Dictionary<int, int>();
		_lastGravityAdditionHandler = new Dictionary<int, int>();
	}

	public static void ResetStaticDefaultValue()
	{
		_lastVelocityAdditionHandler = null;
		_lastGravityAdditionHandler = null;
	}
}
