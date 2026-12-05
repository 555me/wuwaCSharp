using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class FloatingMovementConfig
{
	public float MoveSpeed = 600f;

	public float SprintSpeed = 1200f;

	public float TurnSpeedDeg = 360f;

	public float AnimLerpAlpha = 0.1f;

	public float SpeedAcceleration = 0.5f;

	public float DirectionLerpAlpha = 0.1f;

	public float EnergyRecoverSpeed = 10f;

	public float EnergyRecoverCoolDownTime = 3f;

	public float AirCriticalHeight = 500f;

	public float CloseToGroundHeight = 550f;

	public float AirEnergyConsumption = 10f;

	public float DodgeEnergyConsumption = 10f;

	public float DropEnergyConsumption = 5f;

	public float FastMoveEnergyConsumption = 15f;

	public float MoveEnergyConsumption = 15f;

	public float RiseEnergyConsumption = 20f;

	public float SprintEnergyConsumption = 20f;

	public float RiseSpeed = 300f;

	public float DropSpeed = 200f;

	public List<int> ForbidRotationTagList = new List<int>();

	public List<int> ForbidCloseToGroundTagList = new List<int>();

	public MovementStateConfig DefaultMoveModeConfig = new MovementStateConfig();

	public MovementStateConfig FloatingMoveModeConfig = new MovementStateConfig();

	public MovementStateConfig RiseMoveModeConfig = new MovementStateConfig();

	public MovementStateConfig DropMoveModeConfig = new MovementStateConfig();

	public MovementStateConfig WalkMoveModeConfig = new MovementStateConfig();

	public void Init(BP_FloatingMovementConfig_C asset)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		MoveSpeed = asset.MoveSpeed;
		SprintSpeed = asset.SprintSpeed;
		TurnSpeedDeg = asset.TurnSpeedDeg;
		EnergyRecoverSpeed = asset.EnergyRecoverSpeed;
		EnergyRecoverCoolDownTime = asset.EnergyRecoverCoolDownTime;
		AirCriticalHeight = asset.AirCriticalHeight;
		CloseToGroundHeight = asset.CloseToGroundHeight;
		AirEnergyConsumption = asset.AirEnergyConsumption;
		DodgeEnergyConsumption = asset.DodgeEnergyConsumption;
		DropEnergyConsumption = asset.DropEnergyConsumption;
		FastMoveEnergyConsumption = asset.FastMoveEnergyConsumption;
		MoveEnergyConsumption = asset.MoveEnergyConsumption;
		RiseEnergyConsumption = asset.RiseEnergyConsumption;
		SprintEnergyConsumption = asset.SprintEnergyConsumption;
		RiseSpeed = asset.RiseSpeed;
		DropSpeed = asset.DropSpeed;
		AnimLerpAlpha = asset.AnimLerpAlpha;
		SpeedAcceleration = asset.SpeedAcceleration;
		DirectionLerpAlpha = asset.DirectionLerpAlpha;
		for (int i = 0; i < asset.ForbidRotationTagList.GameplayTags.Num(); i++)
		{
			ForbidRotationTagList.Add(GameplayTagExtensions.TagId(asset.ForbidRotationTagList.GameplayTags.Get(i)));
		}
		for (int j = 0; j < asset.ForbidCloseToGrounTagList.GameplayTags.Num(); j++)
		{
			ForbidCloseToGroundTagList.Add(GameplayTagExtensions.TagId(asset.ForbidCloseToGrounTagList.GameplayTags.Get(j)));
		}
		DefaultMoveModeConfig.SetConfig(asset.DefaultMode);
		FloatingMoveModeConfig.SetConfig(asset.FloatingMode);
		RiseMoveModeConfig.SetConfig(asset.RiseMode);
		DropMoveModeConfig.SetConfig(asset.DropMode);
		WalkMoveModeConfig.SetConfig(asset.WalkMode);
	}
}
