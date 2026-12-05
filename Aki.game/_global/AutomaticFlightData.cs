using AkiClient.Game.Aki.Character.Input.ControlMonster;
using UnrealEngine;

public class AutomaticFlightData
{
	public float? MinFlySpeed;

	public float? NormalFlySpeed;

	public float? MaxFlySpeed;

	public UCurveVector? SpeedTransitionCurve;

	public float? ForwardAxisResponseValue;

	public float? BackwardAxisResponseValue;

	public int? ForwardSkill;

	public int? BackwardSkill;

	public int? CurrentSkill;

	public float? FlySpeed;

	public float? LastFlySpeed;

	public float? TargetFlySpeed;

	public EAutomaticFlightState LastState;

	public EAutomaticFlightState CurrentState;

	public AutomaticFlightData(ICM_AutomaticFlight_DataBase_C dataAsset)
	{
		MinFlySpeed = dataAsset.低飞行速度;
		NormalFlySpeed = dataAsset.标准飞行速度;
		MaxFlySpeed = dataAsset.高飞行速度;
		SpeedTransitionCurve = dataAsset.速度过渡曲线;
		ForwardAxisResponseValue = dataAsset.前向轴输入响应比例;
		BackwardAxisResponseValue = ((dataAsset.后向轴输入响应比例 > 0f) ? (0f - dataAsset.后向轴输入响应比例) : dataAsset.后向轴输入响应比例);
		ForwardSkill = dataAsset.前向轴输入响应技能;
		BackwardSkill = dataAsset.后向轴输入响应技能;
	}
}
