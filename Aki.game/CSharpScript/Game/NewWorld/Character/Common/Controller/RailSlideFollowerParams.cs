using System;
using AkiClient.Game.Aki.Data.Level.RailSlideFollower;

namespace CSharpScript.Game.NewWorld.Character.Common.Controller;

public class RailSlideFollowerParams
{
	public float DelayStartFollow;

	public bool FollowOnRight = true;

	public bool AutoChangeSide;

	public float DynamicDistance;

	public float FrontDistance;

	public float FollowerLerpSpeed;

	public float FollowSpeedStepRate;

	public (float, float) SideDistance = (0f, 0f);

	public float ToleranceDistance;

	private const float FOLLOWER_TOLERANCE_DIST = 20f;

	public RailSlideFollowerParams(BP_RailSlideFollowerConfig_C asset = null)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (asset != null)
		{
			AutoChangeSide = asset.AutoChangeSide;
			DelayStartFollow = asset.DelayStartFollow;
			DynamicDistance = asset.DynamicDistance;
			FollowOnRight = asset.FollowOnRight;
			FrontDistance = asset.FrontDistance;
			SideDistance = (asset.SideDistance.X, asset.SideDistance.Y);
			ToleranceDistance = Math.Max(20f, asset.ToleranceDistance);
			FollowerLerpSpeed = asset.FollowerLerpSpeed;
			FollowSpeedStepRate = asset.FollowSpeedStepRate;
		}
	}
}
