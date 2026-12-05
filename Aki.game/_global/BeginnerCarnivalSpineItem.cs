using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BeginnerCarnivalSpineItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(USpineSkeletonAnimationComponent)) };
	}

	public void SetAnimation(int trackIndex, string animationName, bool loop)
	{
		GetSpine(0).SetAnimation(trackIndex, animationName, loop);
	}
}
