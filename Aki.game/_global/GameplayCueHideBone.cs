using UnrealEngine;

public class GameplayCueHideBone : GameplayCueBase
{
	protected override void OnCreate()
	{
		HideBone(bStart: true);
	}

	protected override void OnDestroy()
	{
		HideBone(bStart: false);
	}

	private void HideBone(bool bStart)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		FName value = FNameUtil.GetDynamicFName(CueConfig.Parameters(0)).Value;
		bool flag = ((CueConfig.ParametersLength > 1) ? CueConfig.Parameters(1) : "1") == "1";
		if (!bStart)
		{
			flag = !flag;
		}
		if (((USkinnedMeshComponent)((ACharacter)ActorInternal).Mesh).IsBoneHiddenByName(value) != flag)
		{
			if (flag)
			{
				EPhysBodyOp val = (EPhysBodyOp)((CueConfig.ParametersLength > 1 && int.TryParse(CueConfig.Parameters(1), out var result)) ? result : 0);
				((USkinnedMeshComponent)((ACharacter)ActorInternal).Mesh).HideBoneByName(value, val);
			}
			else
			{
				((USkinnedMeshComponent)((ACharacter)ActorInternal).Mesh).UnHideBoneByName(value);
			}
		}
	}
}
