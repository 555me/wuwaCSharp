using System;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.Selfie;

internal class SelfieSightLimitSnapshot
{
	private readonly SightLockData? SightLockDataCache;

	public SelfieSightLimitSnapshot(CharacterAnimationComponent animComp)
	{
		SightLockDataCache = animComp.GetSightLockData();
		if (SightLockDataCache == null)
		{
			Log.Instance.Warn((ELogModule)231, (ELogAuthor)104, "[Selfie] ApplyLimit SightLockDataCache 为空", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void ApplyLimit(CharacterAnimationComponent animComp, float[] pitchLimit, float[] yawLimit, Nullable sightDirectInSightBone, Nullable upAxisInSightBone)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (SightLockDataCache == null)
		{
			Log.Instance.Warn((ELogModule)231, (ELogAuthor)104, "[Selfie] ApplyLimit SightLockDataCache 为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			animComp.SetSightBoneLimit(yawLimit[0], yawLimit[1], pitchLimit[0], pitchLimit[1], 0f, sightDirectInSightBone ?? SightLockDataCache.SightDirectInSightBone, upAxisInSightBone ?? SightLockDataCache.UpAxisInSightBone);
		}
	}

	public void Restore(CharacterAnimationComponent animComp)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (SightLockDataCache == null)
		{
			Log.Instance.Warn((ELogModule)231, (ELogAuthor)104, "[Selfie] Restore SightLockDataCache 为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			animComp.SetSightBoneLimit(SightLockDataCache.YawLimit[0], SightLockDataCache.YawLimit[1], SightLockDataCache.PitchLimit[0], SightLockDataCache.PitchLimit[1], SightLockDataCache.AssistLimit, SightLockDataCache.SightDirectInSightBone, SightLockDataCache.UpAxisInSightBone);
		}
	}
}
