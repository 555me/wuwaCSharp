using UnrealEngine;

public class MotorHandIkConfigs
{
	public FName MotorBone = FNameUtil.EMPTY;

	public FName HandName = FNameUtil.EMPTY;

	public Transform HandTrans;

	public MotorHandIkConfigs(Transform handTrans, bool isRight)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		HandTrans = handTrans;
		if (isRight)
		{
			MotorBone = FNameUtil.GetDynamicFName("Bone_Other002_R").Value;
			HandName = FNameUtil.GetDynamicFName("Bip001RHand").Value;
		}
		else
		{
			MotorBone = FNameUtil.GetDynamicFName("Bone_Other002_L").Value;
			HandName = FNameUtil.GetDynamicFName("Bip001LHand").Value;
		}
	}
}
