using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.WaterInteraction;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class WaterEffectSubConfig
{
	public List<WaterEffectGroup> MoveEffects = new List<WaterEffectGroup>();

	public List<WaterEffectGroup> ShallowMoveEffects = new List<WaterEffectGroup>();

	public float ShallowMoveDepthThreshold;

	public FGameplayTagContainer? ShallowFallbackTag;

	public List<WaterEffectItem> FallEffects = new List<WaterEffectItem>();

	public List<WaterEffectItem> JumpEffects = new List<WaterEffectItem>();

	public List<WaterEffectItem> FlyEffects = new List<WaterEffectItem>();

	public float FallJumpDepthThreshold;

	public bool TriggerInGrass;

	public float FlyEffectHeightThreshold;

	public bool ShouldUseShallowFootSplashes(double depth)
	{
		if (ShallowMoveEffects.Count > 0)
		{
			return depth < (double)ShallowMoveDepthThreshold;
		}
		return false;
	}

	public WaterEffectItem? FindShallowMoveEffect(double depth, double speed)
	{
		if (!ShouldUseShallowFootSplashes(depth))
		{
			return null;
		}
		return FindMoveEffectInGroups(ShallowMoveEffects, depth, speed);
	}

	public WaterEffectItem? FindWadeMoveEffect(double depth, double speed, bool useShallowFootSplashes)
	{
		if (useShallowFootSplashes)
		{
			return null;
		}
		return FindMoveEffectInGroups(MoveEffects, depth, speed);
	}

	public WaterEffectItem? FindMoveEffect(double depth, double speed)
	{
		return FindMoveEffectInGroups(MoveEffects, depth, speed);
	}

	private WaterEffectItem? FindMoveEffectInGroups(List<WaterEffectGroup> groups, double depth, double speed)
	{
		int i;
		for (i = 0; i < groups.Count && !(depth < groups[i].WaterDepthThreshold); i++)
		{
		}
		if (i == 0)
		{
			return null;
		}
		return groups[i - 1].FindEffectAtSpeed(speed);
	}

	public WaterEffectItem? FindFallEffectAtSpeed(float speed)
	{
		int i;
		for (i = 0; i < FallEffects.Count && !((double)speed < FallEffects[i].SpeedThreshold); i++)
		{
		}
		if (i == 0)
		{
			return null;
		}
		return FallEffects[i - 1];
	}

	public WaterEffectItem? FindJumpEffectAtSpeed(float speed)
	{
		int i;
		for (i = 0; i < JumpEffects.Count && !((double)speed < JumpEffects[i].SpeedThreshold); i++)
		{
		}
		if (i == 0)
		{
			return null;
		}
		return JumpEffects[i - 1];
	}

	public WaterEffectItem? FindFlyEffectAtSpeed(float speed)
	{
		int i;
		for (i = 0; i < FlyEffects.Count && !((double)speed < FlyEffects[i].SpeedThreshold); i++)
		{
		}
		if (i == 0)
		{
			return null;
		}
		return FlyEffects[i - 1];
	}

	public void Init(SWaterEffectSubConfig configData)
	{
		MoveEffects.Clear();
		ShallowMoveEffects.Clear();
		FallEffects.Clear();
		JumpEffects.Clear();
		FlyEffects.Clear();
		int num = configData.MoveEffects.Num();
		for (int i = 0; i < num; i++)
		{
			WaterEffectGroup waterEffectGroup = new WaterEffectGroup();
			waterEffectGroup.Init(configData.MoveEffects.Get(i));
			MoveEffects.Add(waterEffectGroup);
		}
		int num2 = configData.ShallowMoveEffects.Num();
		for (int j = 0; j < num2; j++)
		{
			WaterEffectGroup waterEffectGroup2 = new WaterEffectGroup();
			waterEffectGroup2.Init(configData.ShallowMoveEffects.Get(j));
			ShallowMoveEffects.Add(waterEffectGroup2);
		}
		ShallowMoveDepthThreshold = configData.ShallowMoveDepthThreshold;
		ShallowFallbackTag = configData.ShallowFallbackTag;
		int num3 = configData.FallEffects.Num();
		for (int k = 0; k < num3; k++)
		{
			WaterEffectItem waterEffectItem = new WaterEffectItem();
			waterEffectItem.Init(configData.FallEffects.Get(k));
			FallEffects.Add(waterEffectItem);
		}
		int num4 = configData.JumpEffects.Num();
		for (int l = 0; l < num4; l++)
		{
			WaterEffectItem waterEffectItem2 = new WaterEffectItem();
			waterEffectItem2.Init(configData.JumpEffects.Get(l));
			JumpEffects.Add(waterEffectItem2);
		}
		int num5 = configData.FlyEffects.Num();
		for (int m = 0; m < num5; m++)
		{
			WaterEffectItem waterEffectItem3 = new WaterEffectItem();
			waterEffectItem3.Init(configData.FlyEffects.Get(m));
			FlyEffects.Add(waterEffectItem3);
		}
		FallJumpDepthThreshold = configData.FallJumpDepthThreshold;
		TriggerInGrass = configData.TriggerInGrass;
		FlyEffectHeightThreshold = configData.FlyEffectTriggerHeight;
	}
}
