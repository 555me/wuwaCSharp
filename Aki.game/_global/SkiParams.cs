using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Level.Ski;
using UnrealEngine;

public class SkiParams
{
	public float InitSpeed = 700f;

	public float BaseAccForSpeedUp = 300f;

	public float BaseAccForSpeedDown = 300f;

	public float BaseTargetSpeed = 1000f;

	public float SlopExtraTargetSpeed = 200f;

	public float SlopExtraAccel = 150f;

	public float TurnSpeed = 50f;

	public float IgnoreStepHeight = 20f;

	public float JumpMaxHorizontalSpeed = 3500f;

	public float JumpTurnRate = 0.4f;

	public float JumpHeightRate = 1f;

	public float JumpTimeScale = 1f;

	public List<int> TagList = new List<int>();

	private const int DEFAULT_SKI_MAX_SPEED = 3500;

	public SkiParams(BP_SkiConfig_C asset)
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		InitSpeed = asset.初始速度;
		BaseAccForSpeedUp = asset.基础加速度;
		BaseAccForSpeedDown = asset.基础减速度;
		BaseTargetSpeed = asset.基础目标速度;
		SlopExtraTargetSpeed = asset.斜坡额外目标速度;
		SlopExtraAccel = asset.斜坡额外加速度;
		TurnSpeed = asset.转向速度;
		IgnoreStepHeight = asset.忽视阶梯高度;
		JumpTurnRate = asset.跳跃转向速度系数;
		JumpHeightRate = asset.跳跃高度缩放系数;
		JumpTimeScale = asset.跳跃滞空缩放系数;
		JumpMaxHorizontalSpeed = asset.跳跃下落最大平面速度;
		TArray<FGameplayTag> gameplayTags = asset.期间Tag.GameplayTags;
		int num = gameplayTags.Num();
		for (int i = 0; i < num; i++)
		{
			TagList.Add(GameplayTagExtensions.TagId(gameplayTags.Get(i)));
		}
	}
}
