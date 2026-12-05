using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Level.RailSlide;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class RailSlideParams
{
	public int InitSpeed = 700;

	public int BaseTargetSpeed = 1000;

	public int BaseAcceleration = 300;

	public int AccelerationForUp = -300;

	public int TargetSpeedForUp = 700;

	public int AccelerationForDown = 300;

	public int TargetSpeedForDown = 1000;

	public int AccelerationAngle = 20;

	public int MaxLandSpeed = 2000;

	public int MinLandSpeed = 500;

	public RailSlideJumpParams? SideJumpParams;

	public RailSlideJumpParams? FreeJumpParams;

	public RailControlData? ControlData;

	public float LeaningBlendAlpha = 0.1f;

	public int MaxLeaningAngle = 45;

	public int LimitInputAngle = 5;

	public bool DisableGravityLean;

	public bool DisablePitchLean;

	public int ChangeRailCooldownTime = 1000;

	public int ChangeRailDistance = 1000;

	public int ChangeRailHeight = 400;

	public int ChangeRailSpeed = 1000;

	public int StartJumpSpeed = 1000;

	public List<long> InterruptSkillList = new List<long>();

	public UCurveFloat? MoveCurve;

	public List<int> TagList = new List<int>();

	public bool DebugDraw;

	public bool LandAnimation;

	public ERailSlideAnimType AnimationType;

	private readonly int PbDataId;

	public bool IsControlState;

	private bool CurrentFreeJump;

	public int BaseJumpHeight
	{
		get
		{
			if (CurrentFreeJump && FreeJumpParams != null)
			{
				return FreeJumpParams.BaseJumpHeight;
			}
			return SideJumpParams.BaseJumpHeight;
		}
	}

	public float BaseJumpDistanceRate
	{
		get
		{
			if (CurrentFreeJump && FreeJumpParams != null)
			{
				return FreeJumpParams.BaseJumpDistanceRate;
			}
			return SideJumpParams.BaseJumpDistanceRate;
		}
	}

	public int MaxJumpDistance
	{
		get
		{
			if (CurrentFreeJump && FreeJumpParams != null)
			{
				return FreeJumpParams.MaxJumpDistance;
			}
			return SideJumpParams.MaxJumpDistance;
		}
	}

	public int MaxJumpHeight
	{
		get
		{
			if (CurrentFreeJump && FreeJumpParams != null)
			{
				return FreeJumpParams.MaxJumpHeight;
			}
			return SideJumpParams.MaxJumpHeight;
		}
	}

	public int JumpAcceleration
	{
		get
		{
			if (CurrentFreeJump && FreeJumpParams != null)
			{
				return FreeJumpParams.JumpAcceleration;
			}
			return SideJumpParams.JumpAcceleration;
		}
	}

	public int TargetSpeedForJump
	{
		get
		{
			if (CurrentFreeJump && FreeJumpParams != null)
			{
				return FreeJumpParams.TargetSpeedForJump;
			}
			return SideJumpParams.TargetSpeedForJump;
		}
	}

	public int AllTimeForJump
	{
		get
		{
			if (CurrentFreeJump && FreeJumpParams != null)
			{
				return FreeJumpParams.AllTimeForJump;
			}
			return SideJumpParams.AllTimeForJump;
		}
	}

	public int JumpBlendTime
	{
		get
		{
			if (CurrentFreeJump && FreeJumpParams != null)
			{
				return FreeJumpParams.JumpBlendTime;
			}
			return SideJumpParams.JumpBlendTime;
		}
	}

	public int LandBlendTime
	{
		get
		{
			if (CurrentFreeJump && FreeJumpParams != null)
			{
				return FreeJumpParams.LandBlendTime;
			}
			return SideJumpParams.LandBlendTime;
		}
	}

	public RailSlideParams(BP_RailSlideConfig_C? asset = null, bool? isKatixiya = null, int pbDataId = 0)
	{
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Invalid comparison between Unknown and I4
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		if (asset != null)
		{
			PbDataId = pbDataId;
			InitSpeed = asset.初始速度;
			BaseTargetSpeed = asset.基础目标速度;
			BaseAcceleration = asset.基础加速度;
			AccelerationForUp = asset.上坡加速度;
			AccelerationForDown = asset.下坡加速度;
			TargetSpeedForUp = asset.上坡目标速度;
			TargetSpeedForDown = asset.下坡目标速度;
			AccelerationAngle = asset.最大加速度角度;
			MaxLandSpeed = asset.落地最大速度;
			MinLandSpeed = asset.落地最小速度;
			SideJumpParams = new RailSlideJumpParams();
			SideJumpParams.InitSideJump(asset, isKatixiya);
			StartJumpSpeed = asset.初始进入轨道速度;
			LeaningBlendAlpha = asset.倾斜输入插值;
			MaxLeaningAngle = asset.最大倾斜角度;
			LimitInputAngle = asset.限制输入角度;
			DisableGravityLean = asset.禁止重力方向倾斜;
			DisablePitchLean = asset.禁止前后俯仰倾斜;
			ChangeRailCooldownTime = asset.切换轨道CD;
			ChangeRailDistance = asset.切换轨道水平距离;
			ChangeRailHeight = asset.切换轨道垂直距离;
			ChangeRailSpeed = asset.切换轨道基速度;
			MoveCurve = ((isKatixiya == true) ? asset.位移曲线_卡提西亚.FloatCurve : asset.位移曲线.FloatCurve);
			DebugDraw = asset.DebugDraw;
			AnimationType = (ERailSlideAnimType)(asset.是否启用定制动作 ? 1 : ((int)asset.滑轨动画类型));
			LandAnimation = asset.是否有落地动画 || (isKatixiya == true && (int)AnimationType == 0);
			FreeJumpParams = new RailSlideJumpParams();
			FreeJumpParams.InitFreeJump(asset);
			ControlData = new RailControlData(asset, pbDataId);
			for (int i = 0; i < asset.打断技能列表.Num(); i++)
			{
				InterruptSkillList.Add(asset.打断技能列表.Get(i));
			}
			for (int j = 0; j < asset.期间Tag.GameplayTags.Num(); j++)
			{
				TagList.Add(GameplayTagExtensions.TagId(asset.期间Tag.GameplayTags.Get(j)));
			}
		}
	}

	public void SetControlState(bool innerArc, List<ISwordRiderRailSplinePoint> points, float halfHeight)
	{
		IsControlState = true;
		ControlData.InitSplinePoints(innerArc, points, halfHeight);
	}

	public void ClearControlState()
	{
		IsControlState = false;
	}

	public bool IsCurrentFreeJump()
	{
		return CurrentFreeJump;
	}

	public void SetCurrentFreeJump(bool value)
	{
		CurrentFreeJump = value;
	}
}
