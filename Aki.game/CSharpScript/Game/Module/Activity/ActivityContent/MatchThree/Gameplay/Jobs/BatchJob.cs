using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public sealed class BatchJob<T>(int order, Func<IMatchThreePresentation, List<T>, UniTask> play) : IJob
{
	public readonly List<T> Events = new List<T>();

	public int ExecutionOrder => order;

	public UniTask ExecuteAsync(IMatchThreePresentation view)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return play(view, Events);
	}
}
