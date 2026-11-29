using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueGridSelectBase : UiPanelBase
{
	protected LevelSequencePlayer? InteractAnimationPlayer;

	protected LevelSequencePlayer? StateAnimationPlayer;

	private bool IsSelectOn;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		InteractAnimationPlayer = new LevelSequencePlayer(RootItem);
		StateAnimationPlayer = new LevelSequencePlayer(RootItem);
	}

	public void SetSelected(bool isSelectOn)
	{
		IsSelectOn = isSelectOn;
	}

	public void SetState(bool groupEnable)
	{
		GetItem(0).SetUIActive(groupEnable);
		GetItem(1).SetUIActive(!groupEnable);
	}

	public void SetSequenceToStart(string seqDefine)
	{
		AActor owner = ((UActorComponent)RootItem).GetOwner();
		JumpToFirstFrame((AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null), seqDefine);
	}

	public void ResetAllSequence()
	{
		SetSequenceToStart("Float");
		string currentSequence = InteractAnimationPlayer.GetCurrentSequence();
		if (currentSequence != null)
		{
			AActor owner = ((UActorComponent)RootItem).GetOwner();
			JumpToFirstFrame((AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null), currentSequence);
			InteractAnimationPlayer.StopPlayingSequence();
		}
		StateAnimationPlayer.PlayLevelSequenceByName("UnSle");
		StateAnimationPlayer.StopSequenceByKey("UnSle", needEvent: false, toLastFrame: true);
	}

	public void PlaySequence(string seqDefine, bool notDistribute = false)
	{
		switch (seqDefine)
		{
		case "Float":
		case "Move":
		case "Pre":
		case "PreUp":
		{
			string currentSequence2 = InteractAnimationPlayer.GetCurrentSequence();
			if (currentSequence2 != null)
			{
				AActor owner2 = ((UActorComponent)RootItem).GetOwner();
				JumpToFirstFrame((AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null), currentSequence2);
				InteractAnimationPlayer.StopPlayingSequence();
			}
			if (!IsSelectOn)
			{
				InteractAnimationPlayer.PlayLevelSequenceByName(seqDefine);
			}
			break;
		}
		case "Sle":
		case "UnSle":
		{
			string currentSequence = StateAnimationPlayer.GetCurrentSequence();
			if (currentSequence != null)
			{
				if (notDistribute && seqDefine == currentSequence)
				{
					break;
				}
				AActor owner = ((UActorComponent)RootItem).GetOwner();
				JumpToFirstFrame((AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null), currentSequence);
				StateAnimationPlayer.StopPlayingSequence();
			}
			StateAnimationPlayer.PlayLevelSequenceByName(seqDefine);
			break;
		}
		}
	}

	private void JumpToFirstFrame(AUIBaseActor actor, string sequenceName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected Obj, but got Unknown
		FFrameTime val = new FFrameTime();
		actor.SequenceJumpToSecondByKey(sequenceName, ref val);
	}
}
