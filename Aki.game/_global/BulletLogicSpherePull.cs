using System;
using System.Collections.Generic;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class BulletLogicSpherePull : BulletLogicController<LogicDataSpherePull, object>
{
	private const int DEBUG_SEGMENTS = 10;

	private const float DEBUG_DURATION = 3f;

	private const float DEBUG_THICKNESS = 3f;

	private readonly BulletInfo? BulletInfo;

	private readonly float MoveTime;

	private readonly float GroundHeightOffset;

	private readonly HashSet<Entity> CharacterInArea = new HashSet<Entity>();

	private readonly Dictionary<Entity, SpherePullPoint> PullStates = new Dictionary<Entity, SpherePullPoint>();

	private readonly Vector TargetCenter = Vector.Create();

	private readonly Vector GravityDirection = Vector.Create(0.0, 0.0, -1.0);

	private readonly SpherePullTarget SpherePullParams;

	public BulletLogicSpherePull(LogicDataSpherePull bulletLogicBase, Entity bullet)
		: base(bulletLogicBase, bullet)
	{
		NeedTick = true;
		BulletInfo = (bullet as BulletEntity).GetBulletInfo();
		MoveTime = bulletLogicBase.MoveTime;
		SpherePullParams = new SpherePullTarget
		{
			Center = (IVector)(object)TargetCenter,
			Radius = bulletLogicBase.SphereRadius,
			GroundHeight = 0f,
			GravityDirection = (IVector)(object)GravityDirection,
			Curve = CurveUtils.CreateCurveByStruct(bulletLogicBase.VelocityCurve)
		};
		GroundHeightOffset = bulletLogicBase.GroundHeightOffset;
	}

	public override void OnInit()
	{
		_ = BulletConstant.Instance.OpenMoveLog;
		BaseActorComponent attackerActorComp = BulletInfo.AttackerActorComp;
		if (attackerActorComp != null)
		{
			GravityDirection.DeepCopy(attackerActorComp.ActorGravityDirectProxy);
		}
	}

	protected override void Update(float deltaTime)
	{
		_ = BulletConstant.Instance.OpenMoveLog;
		foreach (Entity key in BulletInfo.CollisionInfo.CharacterEntityMap.Keys)
		{
			CharacterInArea.Add(key);
		}
		TargetCenter.DeepCopy(BulletInfo.ActorComponent.ActorLocationProxy);
		SpherePullParams.GroundHeight = (float)GravityUtils.Instance.GetZnInGravity(GravityDirection, TargetCenter) + GroundHeightOffset;
		float deltaSeconds = deltaTime * 0.001f;
		foreach (Entity item in CharacterInArea)
		{
			UpdateCharacterSpherePull(item, deltaSeconds);
		}
	}

	private void UpdateCharacterSpherePull(Entity characterEntity, float deltaSeconds)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		CharacterMoveComponent characterMoveComponent = ((characterEntity != null) ? characterEntity.GetComponent<CharacterMoveComponent>() : null);
		if (characterMoveComponent == null || !((EntityComponent)characterMoveComponent).Valid)
		{
			return;
		}
		if (!PullStates.TryGetValue(characterEntity, out SpherePullPoint value))
		{
			value = new SpherePullPoint();
			value.Begin(MoveTime, characterMoveComponent.ActorComp);
			PullStates.Add(characterEntity, value);
			if (!BulletConstant.Instance.OpenMoveLog)
			{
			}
		}
		else if (BulletConstant.Instance.OpenMoveLog)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, TargetCenter.ToUeVector(false), 10f, 10, (Nullable)ColorUtils.LinearGreen, 3f, 3f);
		}
		value.Advance(deltaSeconds, SpherePullParams);
	}

	public override void OnBulletDestroy()
	{
		foreach (KeyValuePair<Entity, SpherePullPoint> pullState in PullStates)
		{
			pullState.Deconstruct(out var _, out var value);
			value.OnEnd();
			_ = BulletConstant.Instance.OpenMoveLog;
		}
		PullStates.Clear();
		CharacterInArea.Clear();
	}
}
