using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Level.KeepFollowing;
using UnrealEngine;

public class FollowingMoveParams
{
	public float KeepStandDistance = 10f;

	public float WalkRunDivideSpeed = 250f;

	public float WalkRunDivideFloat = 30f;

	public float RunSprintDivideSpeed = 550f;

	public float RunSprintDivideFloat = 50f;

	public float ChangeSpeedAcceleration = 20f;

	public float ToleranceDistance = 20f;

	public bool EnableCompensate = true;

	public float CompensateDistance = 50f;

	public float CompensateDistanceSquared = 2500f;

	public float CompensateSpeed = 600f;

	public bool EnableTimeOutTeleport = true;

	public float IllegalDistance = 500f;

	public float TimeOutDuration = 3000f;

	public (double X, double Y) WalkOffsetLocation = (X: 0.0, Y: 60.0);

	public (double X, double Y) RunOffsetLocation = (X: 0.0, Y: 80.0);

	public (double X, double Y) FollowingSpeedRange = (X: 50.0, Y: 600.0);

	public float MinFollowingSpeed = 15.000001f;

	public float HeightDifference = 30f;

	public float ObstacleTime = 2000f;

	public List<int> TeleportEffectBuffId = new List<int>();

	public float StandardWalkSpeed = 100f;

	public float StandardRunSpeed = 400f;

	public float StandardSprintSpeed = 700f;

	public bool UseStandardSpeed;

	public bool NotKeepSync;

	public bool AutoTurnToTarget;

	public float StartMoveDelayTime;

	public float ChangeRunDelayTime;

	public float KeepStandDistanceWithTarget;

	public FreeFollowingParams FreeFollowing = new FreeFollowingParams();

	public bool FollowSitEnable;

	public float FollowSitFindChairRadius;

	public float FollowSitExitDistance;

	public float FollowSitExitDistanceSquared;

	public List<(double X, double Y)> WalkOffsetList = new List<(double, double)>();

	public List<(double X, double Y)> RunOffsetList = new List<(double, double)>();

	public FollowingMoveParams(BP_KeepFollowingConfig_C? data = null)
	{
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return;
		}
		KeepStandDistance = data.保持站立距离;
		WalkRunDivideSpeed = data.走跑状态分界速度;
		WalkRunDivideFloat = data.走跑分界速度浮动;
		RunSprintDivideSpeed = data.跑冲刺分界速度;
		RunSprintDivideFloat = data.跑冲刺分界速度浮动;
		ChangeSpeedAcceleration = data.变速加速度;
		ToleranceDistance = data.跟随距离容差;
		WalkOffsetLocation = (X: data.步行跟随方位向量.X, Y: data.步行跟随方位向量.Y);
		RunOffsetLocation = (X: data.跑步跟随方位向量.X, Y: data.跑步跟随方位向量.Y);
		FollowingSpeedRange = (X: data.跟随变速范围.X, Y: data.跟随变速范围.Y);
		EnableCompensate = data.是否启用位移修正;
		CompensateDistance = data.位移修正距离;
		CompensateSpeed = data.位移修正速度;
		EnableTimeOutTeleport = data.是否启用超时传送;
		IllegalDistance = data.异常距离;
		TimeOutDuration = data.超时时间;
		HeightDifference = data.高低差允许范围;
		ObstacleTime = data.被阻挡触发传送时间;
		StandardWalkSpeed = data.StandardWalkSpeed;
		StandardRunSpeed = data.StandardRunSpeed;
		StandardSprintSpeed = data.StandardSprintSpeed;
		UseStandardSpeed = data.只使用标准速度;
		KeepStandDistanceWithTarget = data.保持站立角色距离;
		StartMoveDelayTime = data.移动延迟时间;
		ChangeRunDelayTime = data.加速延迟时间;
		NotKeepSync = data.非近距离同步跟随;
		AutoTurnToTarget = data.自动转向目标;
		FreeFollowing = new FreeFollowingParams(data.自动跟随信息);
		SFollowSitConfig 跟随坐下信息 = data.跟随坐下信息;
		FollowSitEnable = 跟随坐下信息.Enable;
		FollowSitFindChairRadius = 跟随坐下信息.FindChairRadius;
		FollowSitExitDistance = 跟随坐下信息.ExitSitDownDistance;
		FollowSitExitDistanceSquared = FollowSitExitDistance * FollowSitExitDistance;
		for (int i = 0; i < data.步行跟随方位备选.Num(); i++)
		{
			FVector2D val = data.步行跟随方位备选.Get(i);
			(double, double) item = (val.X, val.Y);
			if ((!(Math.Abs(item.Item1) < 0.0001) || !(Math.Abs(item.Item2) < 0.0001)) && !WalkOffsetList.Contains(item))
			{
				WalkOffsetList.Add(item);
			}
		}
		for (int j = 0; j < data.跑步跟随方位备选.Num(); j++)
		{
			FVector2D val2 = data.跑步跟随方位备选.Get(j);
			(double, double) item2 = (val2.X, val2.Y);
			if ((!(Math.Abs(item2.Item1) < 0.0001) || !(Math.Abs(item2.Item2) < 0.0001)) && !RunOffsetList.Contains(item2))
			{
				RunOffsetList.Add(item2);
			}
		}
		for (int k = 0; k < data.传送特效buffID.Num(); k++)
		{
			int item3 = data.传送特效buffID.Get(k);
			if (!TeleportEffectBuffId.Contains(item3))
			{
				TeleportEffectBuffId.Add(item3);
			}
		}
		CompensateDistanceSquared = CompensateDistance * CompensateDistance;
		MinFollowingSpeed = (float)(FollowingSpeedRange.X * 0.30000001192092896);
	}
}
