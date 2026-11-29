using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;

public class WheelTowerSeasonBgItem : UiPanelBase
{
	private enum ESeasonBgItemComponent
	{
		TweenRoot,
		SpineActor
	}

	private UiSequencePlayer SequencePlayer;

	private ULGUIPlayTweenComponent? TweenComponent;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		SequencePlayer = new UiSequencePlayer(RootItem);
		TweenComponent = (ULGUIPlayTweenComponent)((UActorComponent)GetItem(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TweenComponent.Play();
	}

	public UiSequencePlayer GetSequencePlayer()
	{
		return SequencePlayer;
	}

	public ULGUIPlayTweenComponent GetTweenComponent()
	{
		return TweenComponent;
	}

	public void StopAllTweenAndSpine()
	{
		TweenComponent.Stop();
		GetSpine(1).SetTimeScale(0f);
	}
}
