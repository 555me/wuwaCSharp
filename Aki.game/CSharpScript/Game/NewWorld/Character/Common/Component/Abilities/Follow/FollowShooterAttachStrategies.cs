using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Fight.Enum;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class FollowShooterAttachStrategies : IStaticVariableResetter
{
	private static Dictionary<BPEFollowShooterAttachStrategy, IFollowShooterAttachStrategy>? strategyRegistry;

	private static Dictionary<USceneComponent, BPEFollowShooterAttachStrategy>? sceneComponentAttachStrategyMap;

	private static void registerFollowShooterAttachStrategy(BPEFollowShooterAttachStrategy strategyEnum, IFollowShooterAttachStrategy strategy)
	{
		strategyRegistry[strategyEnum] = strategy;
	}

	public static IFollowShooterAttachStrategy getFollowShooterAttachStrategy(BPEFollowShooterAttachStrategy strategyEnum)
	{
		Dictionary<BPEFollowShooterAttachStrategy, IFollowShooterAttachStrategy>? dictionary = strategyRegistry;
		if (dictionary != null && dictionary.TryGetValue(strategyEnum, out IFollowShooterAttachStrategy value))
		{
			return value;
		}
		return strategyRegistry[BPEFollowShooterAttachStrategy.DirectAttach];
	}

	public static List<IFollowShooterAttachStrategy> getAllFollowShooterAttachStrategies()
	{
		return new List<IFollowShooterAttachStrategy>(strategyRegistry.Values);
	}

	public static void setSceneComponentAttachStrategy(USceneComponent sceneComponent, BPEFollowShooterAttachStrategy strategyEnum)
	{
		sceneComponentAttachStrategyMap[sceneComponent] = strategyEnum;
	}

	public static BPEFollowShooterAttachStrategy getSceneComponentAttachStrategy(USceneComponent sceneComponent)
	{
		return sceneComponentAttachStrategyMap.GetValueOrDefault(sceneComponent, BPEFollowShooterAttachStrategy.DirectAttach);
	}

	public static void clearFollowShooterAttachStrategiesStateForSceneComponent(USceneComponent sceneComponent)
	{
		foreach (IFollowShooterAttachStrategy value in strategyRegistry.Values)
		{
			if (value is SocketTrackingStrategy socketTrackingStrategy)
			{
				socketTrackingStrategy.ClearForSceneComponent(sceneComponent);
			}
		}
		sceneComponentAttachStrategyMap.Remove(sceneComponent);
	}

	public static void CreateStaticDefaultValue()
	{
		strategyRegistry = new Dictionary<BPEFollowShooterAttachStrategy, IFollowShooterAttachStrategy>();
		sceneComponentAttachStrategyMap = new Dictionary<USceneComponent, BPEFollowShooterAttachStrategy>();
		registerFollowShooterAttachStrategy(BPEFollowShooterAttachStrategy.DirectAttach, new DirectAttachStrategy());
		registerFollowShooterAttachStrategy(BPEFollowShooterAttachStrategy.SocketTracking, new SocketTrackingStrategy());
	}

	public static void ResetStaticDefaultValue()
	{
		strategyRegistry = null;
		sceneComponentAttachStrategyMap = null;
	}

	static FollowShooterAttachStrategies()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
