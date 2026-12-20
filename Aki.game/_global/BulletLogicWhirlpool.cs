using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class BulletLogicWhirlpool : BulletLogicController<LogicDataWhirlpool, object>
{
	private const int DEBUG_SEGMENTS = 10;

	private const float DEBUG_DURATION = 3f;

	private const float DEBUG_THICKNESS = 3f;

	private readonly float WeightLimit;

	private readonly BulletInfo? BulletInfo;

	private readonly int Id;

	private readonly float MoveTime;

	private readonly HashSet<Entity> CharacterInArea = new HashSet<Entity>();

	private readonly Dictionary<Entity, WhirlpoolChain> ChainBeamMap = new Dictionary<Entity, WhirlpoolChain>();

	private readonly Vector Location = Vector.Create();

	public BulletLogicWhirlpool(LogicDataWhirlpool bulletLogicBase, Entity bullet)
		: base(bulletLogicBase, bullet)
	{
		NeedTick = true;
		WeightLimit = bulletLogicBase.WeightLimit;
		BulletInfo = (bullet as BulletEntity).GetBulletInfo();
		Id = WhirlpoolPoint.GenId();
		MoveTime = bulletLogicBase.MoveTime;
	}

	public override void OnInit()
	{
	}

	protected override void Update(float deltaTime)
	{
		foreach (Entity key in BulletInfo.CollisionInfo.CharacterEntityMap.Keys)
		{
			CharacterInArea.Add(key);
		}
		foreach (Entity item in CharacterInArea)
		{
			UpdateCharacterWhirlpool(item, deltaTime);
		}
	}

	private void UpdateCharacterWhirlpool(Entity characterEntity, float deltaTime)
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		CharacterMoveComponent characterMoveComponent = ((characterEntity != null) ? characterEntity.GetComponent<CharacterMoveComponent>() : null);
		if (characterMoveComponent == null || !((EntityComponent)characterMoveComponent).Valid || WeightLimit < characterMoveComponent.CharacterWeight)
		{
			DestroyChain(characterEntity);
			return;
		}
		if (characterMoveComponent.GetWhirlpoolId() != Id)
		{
			if (!characterMoveComponent.GetWhirlpoolEnable() || characterMoveComponent.CompareWhirlpoolPriority(MoveTime))
			{
				GetToLocation();
				int id = Id;
				float moveTime = MoveTime;
				Vector location = Location;
				Vector actorLocationProxy = characterMoveComponent.ActorComp.ActorLocationProxy;
				byte curveType = TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EVelocityCurveType>.op_Implicit(LogicController.VelocityCurve);
				bool cancelByHit = LogicController.CancelByHit;
				int needTagId;
				if (!GameplayTagUtils.IsValidTag((Nullable)LogicController.TagNeed))
				{
					needTagId = 0;
				}
				else
				{
					FGameplayTag tagNeed = LogicController.TagNeed;
					needTagId = GameplayTagUtils.GetTagIdByName(((object)tagNeed.TagName/*cast due to constrained. prefix*/).ToString());
				}
				characterMoveComponent.BeginWhirlpool(id, moveTime, location, actorLocationProxy, -1f, (EVelocityCurveType)curveType, cancelByHit, needTagId, LogicController.VelocityCurveAsset, LogicController.ArcHeight);
				if (!BulletConstant.Instance.OpenMoveLog)
				{
				}
			}
		}
		else
		{
			GetToLocation();
			if (BulletConstant.Instance.OpenMoveLog)
			{
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, Location.ToUeVector(false), 10f, 10, (Nullable)ColorUtils.LinearGreen, 3f, 3f);
			}
			characterMoveComponent.UpdateWhirlpoolLocation(Location);
		}
		UpdateChain(characterEntity, characterMoveComponent, deltaTime);
	}

	private void UpdateChain(Entity characterEntity, CharacterMoveComponent moveComp, float deltaTime)
	{
		if (!moveComp.GetWhirlpoolEnable() || moveComp.GetWhirlpoolId() != Id)
		{
			DestroyChain(characterEntity);
			return;
		}
		if (!ChainBeamMap.TryGetValue(characterEntity, out WhirlpoolChain value))
		{
			if (!ObjectUtils.SoftObjectReferenceValid<UNiagaraSystem>(LogicController.ChainEffect))
			{
				return;
			}
			value = new WhirlpoolChain(GameplayCueBeamCommonItem.Spawn((ABaseCharacter)(object)moveComp.ActorComp.Actor, ((FSoftObjectPtr)LogicController.ChainEffect).ToAssetPathName()));
			ChainBeamMap[characterEntity] = value;
		}
		value.Tick(Location, moveComp.ActorComp.ActorLocationProxy, deltaTime);
	}

	private void DestroyChain(Entity characterEntity)
	{
		if (ChainBeamMap.TryGetValue(characterEntity, out WhirlpoolChain value))
		{
			value.Beam.Destroy();
			ChainBeamMap.Remove(characterEntity);
		}
	}

	private void GetToLocation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (FNameUtil.IsNothing(LogicController.AttackerSocketName))
		{
			Location.FromUeVector(BulletInfo.ActorComponent.ActorLocationProxy);
			return;
		}
		Vector location = Location;
		FVectorDouble socketLocation = BulletInfo.AttackerActorComp.GetSocketLocation(LogicController.AttackerSocketName);
		location.FromUeVector(ref socketLocation);
	}

	public override void OnBulletDestroy()
	{
		foreach (WhirlpoolChain value in ChainBeamMap.Values)
		{
			value.Beam.Destroy();
		}
		ChainBeamMap.Clear();
		foreach (Entity item in CharacterInArea)
		{
			CharacterMoveComponent characterMoveComponent = ((item != null) ? item.GetComponent<CharacterMoveComponent>() : null);
			if (characterMoveComponent != null && ((EntityComponent)characterMoveComponent).Valid && characterMoveComponent.GetWhirlpoolEnable() && characterMoveComponent.GetWhirlpoolId() == Id)
			{
				characterMoveComponent.EndWhirlpool("子弹销毁");
				_ = BulletConstant.Instance.OpenMoveLog;
			}
		}
		CharacterInArea.Clear();
	}
}
