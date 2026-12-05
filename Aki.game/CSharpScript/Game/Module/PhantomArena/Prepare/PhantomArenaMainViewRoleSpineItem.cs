using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare;

public class PhantomArenaMainViewRoleSpineItem : UiPanelBase
{
	private class EComponent
	{
		public const int SpineSkeleton1 = 0;

		public const int SpineSkeleton2 = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(USpineSkeletonAnimationComponent)),
			(1, typeof(USpineSkeletonAnimationComponent))
		};
	}

	protected override void OnStart()
	{
		GetSpine(0).SetAnimation(0, "idle", true);
		GetSpine(1).SetAnimation(0, "idle", true);
	}
}
