using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class PlayerElementalCoreFollowAbilityBase(ELevelEntityAbilityType Type, EAbilityTickPhase TickPhase, int TickOrder, bool NeedTickActivate) : LevelEntityAbilityBase(Type, TickPhase, TickOrder, NeedTickActivate)
{
	private static readonly FName RootSocketName = new FName("Root");

	private readonly Vector RoleUpVector = Vector.Create();

	private readonly Vector TempTargetForward = Vector.Create();

	private readonly Vector TempVector = Vector.Create();

	public override bool OnAddAbility(Entity entity)
	{
		return entity.GetComponent<PlayerElementalCasketComponent>() != null;
	}

	public override void OnActivated(Entity entity)
	{
	}

	public override void OnDeactivated(Entity entity)
	{
	}

	protected bool GetTargetLocationAndRotation(ElementalCoreConfig config, Vector outLocation, Rotator outRotation)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
		{
			return false;
		}
		outRotation.DeepCopy(config.Rotation);
		Vector locationOffset = config.LocationOffset;
		USkeletalMeshComponent mesh = ((ACharacter)baseCharacter).Mesh;
		FVectorDouble val;
		if (mesh != null)
		{
			val = ((USceneComponent)mesh).D_GetSocketLocation(RootSocketName);
			outLocation.FromUeVector(ref val);
		}
		else
		{
			val = ((AActor)baseCharacter).D_K2_GetActorLocation();
			outLocation.FromUeVector(ref val);
		}
		Vector tempTargetForward = TempTargetForward;
		FVector actorForwardVector = ((AActor)Global.CharacterCameraManager).GetActorForwardVector();
		tempTargetForward.FromUeVector(ref actorForwardVector);
		Vector roleUpVector = RoleUpVector;
		val = ((AActor)baseCharacter).D_GetActorUpVector();
		roleUpVector.FromUeVector(ref val);
		Vector.VectorPlaneProject(TempTargetForward, RoleUpVector, TempVector);
		TempTargetForward.DeepCopy(TempVector);
		TempTargetForward.Normalize(9.99999993922529E-09);
		TempTargetForward.Multiply(locationOffset.X, TempVector);
		outLocation.AdditionEqual(TempVector);
		TempTargetForward.RotateAngleAxis(90.0, RoleUpVector, TempTargetForward);
		TempTargetForward.Multiply(locationOffset.Y, TempVector);
		outLocation.AdditionEqual(TempVector);
		RoleUpVector.Multiply(locationOffset.Z, TempVector);
		outLocation.AdditionEqual(TempVector);
		return true;
	}

	static PlayerElementalCoreFollowAbilityBase()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
