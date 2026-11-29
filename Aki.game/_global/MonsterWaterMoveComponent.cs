using System;
using UnrealEngine;

public class MonsterWaterMoveComponent : EntityComponent
{
	private const string TAG_WATER_BOTTOM = "怪物.水下.水底";

	private const string TAG_WATER_MIDDLE = "怪物.水下.水中";

	private const string TAG_WATER_BUBBLE = "怪物.水下.水泡";

	protected CharacterActorComponent? ActorComp;

	protected BaseTagComponent? TagComp;

	private int TagIdWaterBottom;

	private int TagIdWaterMiddle;

	private int TagIdWaterBubble;

	private bool HasInBubble;

	private bool InWater;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(BaseTagComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (ActorComp == null || TagComp == null)
		{
			return false;
		}
		TagIdWaterBottom = ResolveTagId("怪物.水下.水底");
		TagIdWaterMiddle = ResolveTagId("怪物.水下.水中");
		TagIdWaterBubble = ResolveTagId("怪物.水下.水泡");
		if (TagIdWaterBottom != 0)
		{
			TagComp.AddTagAddOrRemoveListener(TagIdWaterBottom, OnWaterStateChanged);
		}
		if (TagIdWaterMiddle != 0)
		{
			TagComp.AddTagAddOrRemoveListener(TagIdWaterMiddle, OnWaterStateChanged);
		}
		if (TagIdWaterBubble != 0)
		{
			TagComp.AddTagAddOrRemoveListener(TagIdWaterBubble, OnWaterStateChanged);
		}
		return true;
	}

	protected override void OnActivate()
	{
		ApplyWaterMode();
	}

	protected override bool OnEnd()
	{
		if (TagComp != null)
		{
			if (TagIdWaterBottom != 0)
			{
				TagComp.RemoveTagAddOrRemoveListener(TagIdWaterBottom, OnWaterStateChanged);
			}
			if (TagIdWaterMiddle != 0)
			{
				TagComp.RemoveTagAddOrRemoveListener(TagIdWaterMiddle, OnWaterStateChanged);
			}
			if (TagIdWaterBubble != 0)
			{
				TagComp.RemoveTagAddOrRemoveListener(TagIdWaterBubble, OnWaterStateChanged);
			}
		}
		TagIdWaterBottom = 0;
		TagIdWaterMiddle = 0;
		TagIdWaterBubble = 0;
		HasInBubble = false;
		InWater = false;
		ActorComp = null;
		TagComp = null;
		return true;
	}

	private static int ResolveTagId(string tagName)
	{
		if (GameplayTagDefine.EGameplayTagId.TryGetValue(tagName, out var value) && value != 0)
		{
			return value;
		}
		Log.Instance.Warn((ELogModule)85, (ELogAuthor)116, "[CharacterWaterMoveComponent] GameplayTag 不存在，跳过监听该状态", new ReadOnlySpan<(string, object)>(("TagName", (object)tagName)));
		return 0;
	}

	private void OnWaterStateChanged(int tagId, bool tagExist)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("tagId", tagId);
		buffer[1] = ("exist", tagExist);
		instance.Info((ELogModule)85, (ELogAuthor)116, "[CharacterWaterMoveComponent] tag 变化", (ReadOnlySpan<(string, object)>)buffer);
		ApplyWaterMode();
	}

	private void ApplyWaterMode()
	{
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		if (TagComp == null || ActorComp == null)
		{
			return;
		}
		TsBaseCharacter actor = ActorComp.Actor;
		UCharacterMovementComponent characterMovement = ((ACharacter)actor).CharacterMovement;
		bool flag = TagIdWaterBottom != 0 && TagComp.HasTag(TagIdWaterBottom);
		bool flag2 = TagIdWaterMiddle != 0 && TagComp.HasTag(TagIdWaterMiddle);
		if (TagIdWaterBubble != 0 && TagComp.HasTag(TagIdWaterBubble))
		{
			bool flag3 = !HasInBubble;
			HasInBubble = true;
			InWater = true;
			if (!flag3)
			{
				return;
			}
			Nullable val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
			TEnumAsByte<EMovementMode> val2 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)3);
			if (!val.HasValue || !(val.GetValueOrDefault() == val2))
			{
				val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
				Nullable val3 = ((characterMovement != null) ? new Nullable(characterMovement.DefaultLandMovementMode) : ((Nullable)null));
				if (val.HasValue != val3.HasValue || (val.HasValue && !(val.GetValueOrDefault() == val3.GetValueOrDefault())))
				{
					actor.KuroSetMovementMode(new SetMovementModeInfo
					{
						Mode = (EMovementMode)3,
						CustomMode = 0,
						Context = "[MonsterWaterMoveComponent.水中->气泡内]"
					});
				}
			}
			return;
		}
		HasInBubble = false;
		if (flag)
		{
			InWater = true;
			if (characterMovement == null || !(characterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6)) || characterMovement.CustomMovementMode != 1)
			{
				actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)6,
					CustomMode = 1,
					Context = "[CharacterWaterMoveComponent.水底→游泳]"
				});
			}
		}
		else if (flag2)
		{
			InWater = true;
			if (characterMovement == null || !(characterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5)))
			{
				actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)5,
					Context = "[CharacterWaterMoveComponent.水中→飞行]"
				});
			}
		}
		else if (InWater)
		{
			InWater = false;
			if (characterMovement != null && !(characterMovement.MovementMode == characterMovement.DefaultLandMovementMode))
			{
				actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[CharacterWaterMoveComponent.退出水中→下落]"
				});
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MonsterWaterMoveComponent monsterWaterMoveComponent = (MonsterWaterMoveComponent)(object)componentTemplate;
		if (monsterWaterMoveComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (monsterWaterMoveComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		TagIdWaterBottom = monsterWaterMoveComponent.TagIdWaterBottom;
		TagIdWaterMiddle = monsterWaterMoveComponent.TagIdWaterMiddle;
		TagIdWaterBubble = monsterWaterMoveComponent.TagIdWaterBubble;
		HasInBubble = monsterWaterMoveComponent.HasInBubble;
		InWater = monsterWaterMoveComponent.InWater;
		return true;
	}
}
