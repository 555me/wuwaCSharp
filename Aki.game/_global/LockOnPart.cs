using AkiClient.Game.Aki.Data.Fight.Struct;
using UnrealEngine;

public class LockOnPart
{
	public FName BoneName = FNameUtil.NONE;

	public string BoneNameString = "";

	public bool SoftLockValid = true;

	public bool HardLockValid = true;

	public string AimPartBoneName = "";

	public string EnablePartName = "";

	public LockOnPart(FName config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		BoneNameString = ((object)config/*cast due to constrained. prefix*/).ToString();
		BoneName = config;
		SoftLockValid = true;
		HardLockValid = true;
		AimPartBoneName = BoneNameString;
		EnablePartName = "";
	}

	public LockOnPart(SLockOnPart config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		BoneNameString = config.BoneName;
		BoneName = new FName(BoneNameString);
		SoftLockValid = config.SoftLockValid;
		HardLockValid = config.HardLockValid;
		AimPartBoneName = config.AimPartBoneName;
		EnablePartName = config.EnablePartName;
	}
}
