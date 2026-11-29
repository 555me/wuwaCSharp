using System;
using UnrealEngine;

public class HudUnitUtils : IStaticVariableResetter
{
	private static readonly FName HIT_CASE_SOCKET;

	private const string SCENE_ITEM_ACTOR_KEY = "Center";

	public static HudUnitPositionUtil PositionUtil;

	static HudUnitUtils()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		HIT_CASE_SOCKET = new FName("HitCase");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		PositionUtil = new HudUnitPositionUtil();
	}

	public static void ResetStaticDefaultValue()
	{
		PositionUtil = null;
	}

	public static Nullable GetWorldLocation(EntityHandle? targetEntity, string? targetSocketName)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (targetEntity == null || !targetEntity.Valid)
		{
			return null;
		}
		if (!(((Entity)targetEntity.Entity).GetComponent<BaseActorComponent>().Owner is TsBaseCharacter tsBaseCharacter))
		{
			return null;
		}
		USkeletalMeshComponent mesh = ((ACharacter)tsBaseCharacter).Mesh;
		FName val = HIT_CASE_SOCKET;
		if (!string.IsNullOrEmpty(targetSocketName))
		{
			Nullable dynamicFName = FNameUtil.GetDynamicFName(targetSocketName);
			if (dynamicFName.HasValue)
			{
				FName value = dynamicFName.Value;
				if (((USceneComponent)mesh).DoesSocketExist(value))
				{
					val = value;
				}
			}
		}
		else if (!((USceneComponent)mesh).DoesSocketExist(val))
		{
			val = HIT_CASE_SOCKET;
		}
		return ((USceneComponent)mesh).D_GetSocketLocation(val);
	}

	public static Nullable GetSceneItemWorldLocation(EntityHandle? targetEntity, string? targetSocketName)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (targetEntity == null || !targetEntity.Valid)
		{
			return null;
		}
		WorldEntity? entity = targetEntity.Entity;
		if (entity == null || (int)(((Entity)entity).GetComponent<CreatureDataComponent>()?.GetEntityType()).GetValueOrDefault() != 5)
		{
			return null;
		}
		WorldEntity? entity2 = targetEntity.Entity;
		return ((entity2 != null) ? ((Entity)entity2).GetComponent<SceneItemActorComponent>() : null)?.GetSocketLocation(FNameUtil.GetDynamicFName(targetSocketName) ?? FNameUtil.NONE);
	}
}
