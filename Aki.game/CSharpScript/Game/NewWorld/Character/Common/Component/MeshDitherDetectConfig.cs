using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class MeshDitherDetectConfig
{
	public int Id;

	public bool MarkDelete;

	public int Priority;

	public FName BaseBoneName = CharacterNameDefines.Instance.BIP_001_SPINE;

	public FName TargetBoneName = CharacterNameDefines.Instance.BIP_001_NECK;

	public FName BasisBoneName = CharacterNameDefines.Instance.BIP_001_SPINE;

	public float CapsuleAdditionRadius;

	public float CapsuleAdditionHeight;

	public Vector CapsuleAdditionOffset = Vector.Create();

	public Rotator CapsuleAdditionRotator = Rotator.Create();

	public bool EnableDebug;

	public bool OverrideDitherConfig;

	public float StartHideDistance;

	public float CompleteHideDistance;

	public float StartDitherValue;

	public MeshDitherDetectConfig(SMeshDitherDetectConfig meshDitherDetectConfig, int id)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		Priority = meshDitherDetectConfig.Priority;
		BaseBoneName = meshDitherDetectConfig.TraceConfig.BaseBoneName;
		TargetBoneName = meshDitherDetectConfig.TraceConfig.TargetBoneName;
		BasisBoneName = meshDitherDetectConfig.TraceConfig.BasisBoneName;
		CapsuleAdditionRadius = meshDitherDetectConfig.TraceConfig.AdditionCapsuleSize.X;
		CapsuleAdditionHeight = meshDitherDetectConfig.TraceConfig.AdditionCapsuleSize.Y;
		Vector capsuleAdditionOffset = CapsuleAdditionOffset;
		FVector additionCapsuleOffset = meshDitherDetectConfig.TraceConfig.AdditionCapsuleOffset;
		FVectorDouble val = FVectorDouble.op_Implicit(ref additionCapsuleOffset);
		capsuleAdditionOffset.DeepCopy(ref val);
		Rotator capsuleAdditionRotator = CapsuleAdditionRotator;
		FRotator additionCapsuleRotator = meshDitherDetectConfig.TraceConfig.AdditionCapsuleRotator;
		capsuleAdditionRotator.DeepCopy(ref additionCapsuleRotator);
		EnableDebug = meshDitherDetectConfig.TraceConfig.Debug;
		OverrideDitherConfig = meshDitherDetectConfig.DitherConfig.OverrideDefaultDitherConfig;
		StartHideDistance = meshDitherDetectConfig.DitherConfig.StartHideDistance;
		CompleteHideDistance = meshDitherDetectConfig.DitherConfig.CompleteHideDistance;
		StartDitherValue = meshDitherDetectConfig.DitherConfig.StartDitherValue;
	}
}
