using System;
using System.Collections.Generic;
using UnrealEngine;

public class SpineAnimationQueue
{
	private List<ISpineAnimationQueueParam>? AnimationQueue;

	private UTrackEntry? TrackEntry;

	private readonly USpineSkeletonAnimationComponent Spine;

	public SpineAnimationQueue(USpineSkeletonAnimationComponent spine)
	{
		Spine = spine;
	}

	public void PushAnimation(int layerIndex, string animationName, bool loop)
	{
		if (Spine == null)
		{
			return;
		}
		if (TrackEntry != null)
		{
			if (AnimationQueue == null)
			{
				AnimationQueue = new List<ISpineAnimationQueueParam>();
			}
			AnimationQueue.Add(new SpineAnimationQueueParam
			{
				LayerIndex = layerIndex,
				AnimationName = animationName,
				Loop = loop
			});
		}
		else
		{
			TrackEntry = Spine.SetAnimation(layerIndex, animationName, loop);
			UTrackEntry? trackEntry = TrackEntry;
			if (trackEntry != null)
			{
				trackEntry.AnimationComplete.Add((Action<UTrackEntry>)OnAnimationCompleted);
			}
		}
	}

	private void OnAnimationCompleted(UTrackEntry _)
	{
		TrackEntry = null;
		if (AnimationQueue != null && AnimationQueue.Count > 0)
		{
			ISpineAnimationQueueParam spineAnimationQueueParam = AnimationQueue[0];
			AnimationQueue.RemoveAt(0);
			USpineSkeletonAnimationComponent spine = Spine;
			TrackEntry = ((spine != null) ? spine.SetAnimation(spineAnimationQueueParam.LayerIndex, spineAnimationQueueParam.AnimationName, spineAnimationQueueParam.Loop) : null);
			UTrackEntry? trackEntry = TrackEntry;
			if (trackEntry != null)
			{
				trackEntry.AnimationComplete.Add((Action<UTrackEntry>)OnAnimationCompleted);
			}
		}
	}
}
