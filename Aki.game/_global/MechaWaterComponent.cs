using System;
using UnrealEngine;

public class MechaWaterComponent : EntityComponent
{
	private const float ENTER_WATER_DEPTH = 0.75f;

	private const float LEAVE_WATER_DEPTH = 0.6f;

	private const float MAX_LIFT_DISTANCE = 300f;

	private const float LIFT_SPEED = 300f;

	private const float MIN_LIFT_TIME = 100f;

	private CharacterActorComponent? ActorComp;

	private CharacterAnimationComponent? AnimComp;

	private BaseTagComponent? TagComp;

	public static readonly int WaterTagId = GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.水中"];

	private static readonly int AllowDivingTagId = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.准用潜水"];

	private static readonly int DisableDivingTagId = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用潜水"];

	private static readonly int NeverEnterWaterTagId = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不会入水"];

	private bool InWaterInternal;

	private bool ShouldBlock;

	private bool IsWaterStateActive;

	private bool IsRefreshingUnderwaterState;

	public override Type[] Dependencies => new Type[3]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterAnimationComponent),
		typeof(BaseTagComponent)
	};

	public bool InWater
	{
		get
		{
			return InWaterInternal;
		}
		protected set
		{
			if (InWaterInternal != value)
			{
				InWaterInternal = value;
				if (value)
				{
					TagComp?.AddTag(WaterTagId);
				}
				else
				{
					TagComp?.RemoveTag(WaterTagId);
				}
				if (CanNotifyWaterTransition)
				{
					NotifyUnderwaterStateChanged();
				}
			}
		}
	}

	internal bool CanNotifyWaterTransition
	{
		get
		{
			if (IsWaterStateActive)
			{
				return !IsRefreshingUnderwaterState;
			}
			return false;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			CharacterAnimationComponent? animComp = AnimComp;
			if (animComp != null && ((EntityComponent)animComp).Valid)
			{
				BaseTagComponent? tagComp = TagComp;
				if (tagComp != null && ((EntityComponent)tagComp).Valid)
				{
					InWaterInternal = false;
					ShouldBlock = false;
					TagComp.AddTagAddOrRemoveListener(AllowDivingTagId, OnWaterCollisionTagChanged);
					TagComp.AddTagAddOrRemoveListener(DisableDivingTagId, OnWaterCollisionTagChanged);
					TagComp.AddTagAddOrRemoveListener(NeverEnterWaterTagId, OnWaterCollisionTagChanged);
					RefreshWaterCollision();
					IsWaterStateActive = true;
					return true;
				}
			}
		}
		return false;
	}

	protected override bool OnEnd()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		IsWaterStateActive = false;
		IsRefreshingUnderwaterState = false;
		TagComp?.RemoveTagAddOrRemoveListener(AllowDivingTagId, OnWaterCollisionTagChanged);
		TagComp?.RemoveTagAddOrRemoveListener(DisableDivingTagId, OnWaterCollisionTagChanged);
		TagComp?.RemoveTagAddOrRemoveListener(NeverEnterWaterTagId, OnWaterCollisionTagChanged);
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			UCapsuleComponent capsuleComponent = ((ACharacter)actorComp.Actor).CapsuleComponent;
			if (capsuleComponent != null)
			{
				((UPrimitiveComponent)capsuleComponent).SetCollisionResponseToChannel(KuroCollisionChannel.KuroWater, (ECollisionResponse)0);
			}
		}
		InWater = false;
		ShouldBlock = false;
		ActorComp = null;
		AnimComp = null;
		TagComp = null;
		return true;
	}

	protected override void OnTick(float delta)
	{
		InWater = CheckInWater();
		if (ShouldBlock)
		{
			TryLiftAboveWater();
		}
	}

	private void OnWaterCollisionTagChanged(int tagId, bool tagExist)
	{
		RefreshWaterCollision();
	}

	private void RefreshWaterCollision()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid)
		{
			return;
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && ((EntityComponent)tagComp).Valid)
		{
			bool flag = TagComp.HasTag(DisableDivingTagId) || !TagComp.HasTag(AllowDivingTagId) || TagComp.HasTag(NeverEnterWaterTagId);
			UCapsuleComponent capsuleComponent = ((ACharacter)ActorComp.Actor).CapsuleComponent;
			if (capsuleComponent != null)
			{
				((UPrimitiveComponent)capsuleComponent).SetCollisionResponseToChannel(KuroCollisionChannel.KuroWater, (ECollisionResponse)(flag ? 2 : 0));
			}
			bool num = !ShouldBlock & flag;
			ShouldBlock = flag;
			if (flag)
			{
				InWater = false;
			}
			if (num)
			{
				TryLiftAboveWater();
			}
		}
	}

	private void TryLiftAboveWater()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (WaterUtils.TryGetWaterDepth(ActorComp.FloorLocation.ToUeVector(false), out var waterDepth) && !(waterDepth <= 0f) && !(waterDepth > 300f))
		{
			FTransformDouble newTransform = ((AActor)ActorComp.Actor).D_GetTransform();
			FVectorDouble location = newTransform.GetLocation();
			location.Z += waterDepth;
			newTransform.SetLocation(ref location);
			float timeLength = Math.Max(waterDepth / 300f * 1000f, 100f);
			AnimComp.SetTransformWithModelBuffer(newTransform, timeLength, null, sweep: false);
		}
	}

	private bool CheckInWater()
	{
		if (ShouldBlock)
		{
			return false;
		}
		float num = DetectImmersionDepth();
		bool flag = InWater;
		if (flag)
		{
			if (num < 0.6f)
			{
				flag = false;
			}
		}
		else if (num > 0.75f)
		{
			flag = true;
		}
		return flag;
	}

	private float DetectImmersionDepth()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		float scaledHalfHeight = ActorComp.ScaledHalfHeight;
		if (scaledHalfHeight <= 0f)
		{
			return 0f;
		}
		if (!WaterUtils.TryGetWaterDepth(ActorComp.ActorLocation, out var waterDepth))
		{
			return 0f;
		}
		return (waterDepth + scaledHalfHeight) / (scaledHalfHeight * 2f);
	}

	internal bool TryRefreshUnderwaterState(out bool inWater)
	{
		if (CanNotifyWaterTransition)
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null && ((EntityComponent)actorComp).Valid)
			{
				inWater = CheckInWater();
				if (inWater != InWaterInternal)
				{
					IsRefreshingUnderwaterState = true;
					InWater = inWater;
					IsRefreshingUnderwaterState = false;
				}
				return true;
			}
		}
		inWater = false;
		return false;
	}

	private void NotifyUnderwaterStateChanged()
	{
		((EntityComponent)this).Entity.GetComponent<BaseAudioComponent>()?.OnUnderwaterStateChanged(InWater);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MechaWaterComponent mechaWaterComponent = (MechaWaterComponent)(object)componentTemplate;
		if (mechaWaterComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (mechaWaterComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (mechaWaterComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		InWaterInternal = mechaWaterComponent.InWaterInternal;
		ShouldBlock = mechaWaterComponent.ShouldBlock;
		IsWaterStateActive = mechaWaterComponent.IsWaterStateActive;
		IsRefreshingUnderwaterState = mechaWaterComponent.IsRefreshingUnderwaterState;
		return true;
	}
}
