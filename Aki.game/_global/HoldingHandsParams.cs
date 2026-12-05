using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;
using AkiClient.Game.Aki.Data.Level.KeepFollowing;
using UnrealEngine;

public class HoldingHandsParams
{
	public bool Debug;

	public int ReachableTag;

	public List<int> InvitingTags = new List<int>();

	public List<int> LeadingTags = new List<int>();

	public List<int> FollowingTags = new List<int>();

	public List<int> DisableTags = new List<int>();

	public double EndTime = 5.0;

	public double LongPressDuration = 1.0;

	public double IkAlphaDamping = 500.0;

	public double BindVecDamping = 100.0;

	public double BindVecDampingInvitation = 400.0;

	public double WalkRotateSpeedMax = 180.0;

	public double RunRotateSpeedMax = 180.0;

	public double InputScaleRun = 1.0;

	public HoldingHandsRange YawRange = new HoldingHandsRange(-90f, 90f);

	public HoldingHandsRange PitchRange = new HoldingHandsRange(-90f, 90f);

	public HoldingHandsRange ShoulderYawRange = new HoldingHandsRange(-90f, 90f);

	public HoldingHandsRange ShoulderPitchRange = new HoldingHandsRange(-90f, 90f);

	public double ReachableExtraAngle = 5.0;

	public double BindDistanceUnReachable = 10.0;

	public double BindDistanceReachable = 30.0;

	public double UnReachableDistanceScale = 0.8;

	public double ReachableDistanceScale = 1.0;

	public double ShoulderDeltaHeightUnReachable = 35.0;

	public double ShoulderDeltaHeightReachable = 40.0;

	public int LeaderHitPriority = 50;

	public int FollowerHitPriority = 49;

	public float LeaderMass = 90f;

	public float FollowerMass = 60f;

	public double InvitationDistance = 83.0;

	public float InvitationDistanceTolerance = 5f;

	public double InvitationEndDistance = 55.0;

	public float InvitationEndDistanceTolerance;

	public float InvitationEndMoveSpeed = 50f;

	public float InvitationTurnSpeed = 200f;

	public double HandMinAngle = 45.0;

	public double LeaderBindPosScale = 1.0;

	public double FollowerBindPosScale = 1.0;

	public double BindPosDistance = 2.0;

	public TSoftObjectPtr<BP_KeepFollowingConfig_C>? KeepFollowingDa;

	public HoldingHandsParams(BP_HoldingHandsConfig_C? asset = null)
	{
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		if (asset != null)
		{
			Debug = asset.Debug;
			ReachableTag = GameplayTagExtensions.TagId(asset.牵手范围内);
			InvitingTags = GameplayTagUtils.ConvertFromUeContainer(asset.邀请中);
			LeadingTags = GameplayTagUtils.ConvertFromUeContainer(asset.牵手中);
			FollowingTags = GameplayTagUtils.ConvertFromUeContainer(asset.被牵手中);
			DisableTags = GameplayTagUtils.ConvertFromUeContainer(asset.牵手禁止);
			EndTime = asset.超时终止时长;
			LongPressDuration = asset.长按退出时长;
			IkAlphaDamping = asset.进出牵手阻尼;
			BindVecDamping = asset.牵手点阻尼;
			WalkRotateSpeedMax = asset.走路最大旋转速度;
			RunRotateSpeedMax = asset.跑步最大旋转速度;
			InputScaleRun = asset.跑步速度缩放;
			FFloatRange 牵手点偏转角范围 = asset.牵手点偏转角范围;
			YawRange = new HoldingHandsRange(牵手点偏转角范围.LowerBound.Value, 牵手点偏转角范围.UpperBound.Value);
			FFloatRange 牵手点俯仰角范围 = asset.牵手点俯仰角范围;
			PitchRange = new HoldingHandsRange(牵手点俯仰角范围.LowerBound.Value, 牵手点俯仰角范围.UpperBound.Value);
			FFloatRange 肩部偏转角范围 = asset.肩部偏转角范围;
			ShoulderYawRange = new HoldingHandsRange(肩部偏转角范围.LowerBound.Value, 肩部偏转角范围.UpperBound.Value);
			FFloatRange 肩部俯仰角范围 = asset.肩部俯仰角范围;
			ShoulderPitchRange = new HoldingHandsRange(肩部俯仰角范围.LowerBound.Value, 肩部俯仰角范围.UpperBound.Value);
			ReachableExtraAngle = asset.范围内额外角度;
			BindDistanceUnReachable = asset.范围外牵手点最大距离;
			BindDistanceReachable = asset.范围内牵手点最大距离;
			ReachableDistanceScale = asset.范围内可达距离缩放;
			UnReachableDistanceScale = asset.范围外可达距离缩放;
			ShoulderDeltaHeightReachable = asset.范围内肩部最大高度差;
			ShoulderDeltaHeightUnReachable = asset.范围外肩部最大高度差;
			LeaderHitPriority = asset.牵手者碰撞优先级;
			FollowerHitPriority = asset.被牵手者碰撞优先级;
			LeaderMass = asset.牵手者质量;
			FollowerMass = asset.被牵手者质量;
			InvitationDistance = asset.邀请距离;
			InvitationDistanceTolerance = asset.邀请距离容差;
			InvitationEndDistance = asset.邀请结束距离;
			InvitationEndDistanceTolerance = asset.邀请结束距离容差;
			InvitationEndMoveSpeed = asset.邀请结束移动速度;
			InvitationTurnSpeed = asset.邀请旋转速度;
			BindVecDampingInvitation = asset.邀请时牵手点阻尼;
			HandMinAngle = asset.手掌最小夹角;
			LeaderBindPosScale = asset.牵手者牵手点位置缩放;
			FollowerBindPosScale = asset.被牵手者牵手点位置缩放;
			BindPosDistance = asset.贴合距离;
			KeepFollowingDa = asset.跟随配置;
		}
	}
}
