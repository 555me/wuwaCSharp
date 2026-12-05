using System;
using System.Threading;
using Sharphereal.Core;
using Sharphereal.UniTaskExtensions.Threading.Tasks.Internal;
using UnrealEngine;

namespace Sharphereal.UniTaskExtensions.Threading.Tasks;

public static class TickHelper
{
	private static int mainThreadId;

	private static ContinuationQueue?[]? yielders;

	private static PlayerLoopRunner?[]? runners;

	public static int MainThreadId => mainThreadId;

	public static bool IsMainThread => Thread.CurrentThread.ManagedThreadId == mainThreadId;

	private static void Init()
	{
		mainThreadId = Thread.CurrentThread.ManagedThreadId;
		if (runners == null)
		{
			Initialize();
		}
	}

	private static void Destroy()
	{
	}

	private static void InsertLoop(PlayerLoopTiming targetTiming)
	{
		yielders[(int)targetTiming] = new ContinuationQueue(targetTiming);
		runners[(int)targetTiming] = new PlayerLoopRunner(targetTiming);
	}

	public static void Initialize()
	{
		SynchronizationContext.SetSynchronizationContext(new UniTaskSynchronizationContext());
		yielders = new ContinuationQueue[7];
		runners = new PlayerLoopRunner[7];
		InsertLoop(PlayerLoopTiming.PrePhysics);
		InsertLoop(PlayerLoopTiming.StartPhysics);
		InsertLoop(PlayerLoopTiming.DuringPhysics);
		InsertLoop(PlayerLoopTiming.EndPhysics);
		InsertLoop(PlayerLoopTiming.PostPhysics);
		InsertLoop(PlayerLoopTiming.PostUpdateWork);
		InsertLoop(PlayerLoopTiming.LastDemotable);
	}

	public static void AddContinuation(PlayerLoopTiming timing, Action continuation)
	{
		(yielders[(int)timing] ?? throw new InvalidOperationException("Target playerLoopTiming is not injected. Please check PlayerLoopHelper.Initialize. PlayerLoopTiming:" + timing)).Enqueue(continuation);
	}

	public static void AddAction(PlayerLoopTiming timing, IPlayerLoopItem action)
	{
		(runners[(int)timing] ?? throw new InvalidOperationException("Target playerLoopTiming is not injected. Please check PlayerLoopHelper.Initialize. PlayerLoopTiming:" + timing)).AddAction(action);
	}

	private static void Tick(ETickingGroup tickingGroup, float deltaTime, float unscaledDeltaTime)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)tickingGroup != 7)
		{
			if ((int)tickingGroup == 0)
			{
				Time.Tick(deltaTime, unscaledDeltaTime);
			}
			UniTaskSynchronizationContext.Run();
			yielders[tickingGroup]?.Run();
			runners[tickingGroup]?.Run();
		}
	}
}
