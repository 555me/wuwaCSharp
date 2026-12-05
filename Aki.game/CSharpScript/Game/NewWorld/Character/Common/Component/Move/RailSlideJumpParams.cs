using AkiClient.Game.Aki.Data.Level.RailSlide;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class RailSlideJumpParams
{
	public int BaseJumpHeight = 50;

	public float BaseJumpDistanceRate = 0.5f;

	public int MaxJumpDistance = 1000;

	public int MaxJumpHeight = 300;

	public int JumpAcceleration = -1000;

	public int TargetSpeedForJump = 300;

	public int AllTimeForJump = 800;

	public int JumpBlendTime = 200;

	public int LandBlendTime;

	public void InitSideJump(BP_RailSlideConfig_C asset, bool? isKatixiya = null)
	{
		BaseJumpDistanceRate = asset.基础跳远倍率;
		BaseJumpHeight = asset.基础跳跃高度;
		MaxJumpDistance = asset.最大跳跃距离;
		MaxJumpHeight = asset.最大跳跃高度;
		JumpAcceleration = ((isKatixiya == true) ? asset.起跳加速度_卡提西亚 : asset.起跳加速度);
		TargetSpeedForJump = asset.起跳目标速度;
		AllTimeForJump = asset.跳跃空中总时长;
		JumpBlendTime = ((isKatixiya == true) ? asset.起跳时长_卡提西亚 : asset.起跳时长);
		LandBlendTime = ((isKatixiya == true) ? asset.落地时长_卡提西亚 : asset.落地时长);
	}

	public void InitFreeJump(BP_RailSlideConfig_C asset)
	{
		BaseJumpDistanceRate = asset.前向基础跳远倍率;
		BaseJumpHeight = asset.前向基础跳跃高度;
		MaxJumpDistance = asset.前向最大跳跃距离;
		MaxJumpHeight = asset.前向最大跳跃高度;
		JumpAcceleration = asset.前向起跳加速度;
		TargetSpeedForJump = asset.前向起跳目标速度;
		AllTimeForJump = asset.前向跳跃空中总时长;
		JumpBlendTime = asset.前向起跳时长;
		LandBlendTime = asset.前向落地时长;
	}
}
