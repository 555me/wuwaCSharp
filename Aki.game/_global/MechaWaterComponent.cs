using System;

public class MechaWaterComponent : EntityComponent
{
	private const float ENTER_WATER_DEPTH = 0.75f;

	private const float LEAVE_WATER_DEPTH = 0.6f;

	private CharacterActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private static readonly int WaterTagId = GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.水中"];

	private bool InWaterInternal;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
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
			}
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp != null && ((EntityComponent)tagComp).Valid)
			{
				InWaterInternal = false;
				return true;
			}
		}
		return false;
	}

	protected override bool OnEnd()
	{
		InWater = false;
		ActorComp = null;
		TagComp = null;
		return true;
	}

	protected override void OnTick(float delta)
	{
		float num = DetectImmersionDepth();
		if (InWater)
		{
			if (num < 0.6f)
			{
				InWater = false;
			}
		}
		else if (num > 0.75f)
		{
			InWater = true;
		}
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
		if (mechaWaterComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		InWaterInternal = mechaWaterComponent.InWaterInternal;
		return true;
	}
}
