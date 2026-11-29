using System;
using UnrealEngine;

public class LockOnDebugData
{
	public string? ShowTip;

	public EColorType ColorType;

	private readonly Vector TargetLocation = Vector.Create();

	private static readonly FLinearColor RedColor = new FLinearColor(1f, 0f, 0f, 1f);

	private static readonly FLinearColor GreenColor = new FLinearColor(0f, 1f, 0f, 1f);

	private static readonly FLinearColor BlackColor = new FLinearColor(0f, 0f, 0f, 1f);

	private readonly LockOnInfo Info;

	public LockOnDebugData(LockOnInfo info)
	{
		Info = info;
	}

	public void DrawDebug(Entity me)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get<Entity>(Info.EntityHandle.Id);
		if (!string.IsNullOrEmpty(Info.SocketName))
		{
			Vector targetLocation = TargetLocation;
			FTransformDouble skillBoneTransform = GetSkillBoneTransform(val, Info.SocketName);
			FVectorDouble location = skillBoneTransform.GetLocation();
			targetLocation.DeepCopy(ref location);
		}
		else
		{
			TargetLocation.DeepCopy(val.GetComponent<BaseActorComponent>().ActorLocationProxy);
		}
		Nullable val2 = null;
		switch (ColorType)
		{
		case EColorType.Red:
			val2 = RedColor;
			break;
		case EColorType.Green:
			val2 = GreenColor;
			break;
		case EColorType.Black:
			val2 = BlackColor;
			break;
		}
		UWorld? world = GlobalData.World;
		BaseActorComponent component = me.GetComponent<BaseActorComponent>();
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)world, (FVectorDouble)((component != null) ? component.ActorLocationProxy.ToUeVector(false) : new FVectorDouble()), TargetLocation.ToUeVector(false), 15f, val2 ?? GreenColor, 0f, 0f);
		if (!string.IsNullOrEmpty(ShowTip))
		{
			Vector val3 = Vector.Create(TargetLocation.X, TargetLocation.Y, TargetLocation.Z);
			val3.Z += GetDebugTextOffset(val);
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, val3.ToUeVector(false), ShowTip, (AActor)null, (Nullable)(val2 ?? GreenColor), 0f);
		}
	}

	private double GetDebugTextOffset(Entity? target)
	{
		TsBaseCharacter obj = ((target == null) ? null : target.GetComponent<CharacterActorComponent>()?.Actor);
		float? num;
		if (obj == null)
		{
			num = null;
		}
		else
		{
			UCapsuleComponent capsuleComponent = ((ACharacter)obj).CapsuleComponent;
			num = ((capsuleComponent != null) ? new float?(capsuleComponent.GetScaledCapsuleHalfHeight()) : ((float?)null));
		}
		float? num2 = num;
		float valueOrDefault = num2.GetValueOrDefault();
		if (valueOrDefault > 0f)
		{
			return (double)valueOrDefault + 50.0;
		}
		return 120.0;
	}

	private FTransformDouble GetSkillBoneTransform(Entity target, string bone)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter tsBaseCharacter = target.GetComponent<CharacterActorComponent>()?.Actor;
		if (tsBaseCharacter == null || !((UnrealObject)tsBaseCharacter).IsValid() || string.IsNullOrEmpty(bone))
		{
			return MathUtils.Instance.DefaultTransformDouble;
		}
		USkeletalMeshComponent mesh = ((ACharacter)tsBaseCharacter).Mesh;
		Nullable dynamicFName = FNameUtil.GetDynamicFName(bone);
		if (mesh != null && dynamicFName.HasValue && ((USceneComponent)mesh).DoesSocketExist(dynamicFName.Value))
		{
			return ((USceneComponent)mesh).D_GetSocketTransform(dynamicFName.Value, (ERelativeTransformSpace)0);
		}
		return MathUtils.Instance.DefaultTransformDouble;
	}

	static LockOnDebugData()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
	}
}
