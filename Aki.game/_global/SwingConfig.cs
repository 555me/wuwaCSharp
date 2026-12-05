using AkiClient.Game.Aki.Data.Level.Swing;
using UnrealEngine;

public class SwingConfig
{
	public int SitOnModelBufferTime = 400;

	public int StandUpModelBufferTime = 500;

	public float StandUpMoveAwayDist = 10f;

	public string AttachSocket = "Bone_Root";

	public Rotator AttachRotator = Rotator.Create();

	public Vector AttachLocation = Vector.Create();

	public string ReferenceActor = "SkeletalMesh";

	public bool ExitImmediately;

	public string AnimMontagePath = "";

	public bool IsRole;

	public bool Init(BP_CharacterSwingConfig_C? asset = null)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		IsRole = false;
		if (asset != null)
		{
			SitOnModelBufferTime = asset.SitOnModelBufferTime;
			StandUpModelBufferTime = asset.StandUpModelBufferTime;
			StandUpMoveAwayDist = asset.StandUpMoveAwayDist;
			ExitImmediately = asset.ExitImmediately;
			AttachSocket = asset.AttachSocket;
			ReferenceActor = asset.ReferenceActor;
			AttachRotator.Set(asset.AttachRotator.Y, asset.AttachRotator.Z, asset.AttachRotator.X);
			AttachLocation.Set((double)asset.AttachLocation.X, (double)asset.AttachLocation.Y, (double)asset.AttachLocation.Z);
			AnimMontagePath = ((FSoftObjectPtr)asset.SwingAnimation).ToAssetPathName();
			if (AnimMontagePath.Length < 1)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public bool InitRole(int roleId, BP_RoleSwingConfig_C? asset = null)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		IsRole = true;
		if (asset != null)
		{
			SitOnModelBufferTime = asset.SitOnModelBufferTime;
			StandUpModelBufferTime = asset.StandUpModelBufferTime;
			StandUpMoveAwayDist = asset.StandUpMoveAwayDist;
			ExitImmediately = asset.ExitImmediately;
			AttachSocket = asset.AttachSocket;
			ReferenceActor = asset.ReferenceActor;
			AttachRotator.Set(asset.AttachRotator.Y, asset.AttachRotator.Z, asset.AttachRotator.X);
			AttachLocation.Set((double)asset.AttachLocation.X, (double)asset.AttachLocation.Y, (double)asset.AttachLocation.Z);
			string text = FindRoleMontage(roleId, asset.SwingAnimation);
			if (text == null)
			{
				return false;
			}
			AnimMontagePath = text;
			return true;
		}
		return false;
	}

	private string? FindRoleMontage(int roleId, TArray<SRoleSwingConfig>? arr)
	{
		if (arr != null)
		{
			for (int i = 0; i < arr.Num(); i++)
			{
				if (arr.Get(i).RoleId.Contains(roleId))
				{
					return ((FSoftObjectPtr)arr.Get(i).SwingMontage).ToAssetPathName();
				}
			}
		}
		return null;
	}
}
