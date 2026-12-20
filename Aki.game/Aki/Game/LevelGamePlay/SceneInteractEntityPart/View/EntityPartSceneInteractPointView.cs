using Aki.Game.LevelGamePlay.SceneInteract.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractEntityPart.View;

public sealed class EntityPartSceneInteractPointView : SceneInteractPointViewBase
{
	private enum EChildType
	{
		Normal,
		Active
	}

	private UiSequencePlayer? SequencePlayer;

	private bool IsInteractable;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos.Add((0, typeof(UUIItem)));
		ComponentRegisterInfos.Add((1, typeof(UUIItem)));
	}

	protected override void OnStart()
	{
		UUIItem rootItem = RootItem;
		if (rootItem != null)
		{
			SequencePlayer = new UiSequencePlayer(rootItem);
		}
		ResetToNormal();
		RefreshPosition();
	}

	private UUIItem? GetMarkerRootItem()
	{
		return GetOriginalItem() ?? RootItem;
	}

	private void ResetToNormal()
	{
		StopInnerSequence("Start");
		StopInnerSequence("Loop");
		StopInnerSequence("Close");
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetAlpha(0f);
		}
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		IsInteractable = false;
	}

	public override void RefreshPosition()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.ConvertWorldPositionToLguiPosition(TargetLocation.ToUeVector(false), TempVector);
		UUIItem? markerRootItem = GetMarkerRootItem();
		if (markerRootItem != null)
		{
			markerRootItem.SetAnchorOffset(new FVector2D((float)TempVector.X, (float)TempVector.Z));
		}
	}

	public void SetActiveState(bool active)
	{
		if (IsInteractable == active)
		{
			return;
		}
		IsInteractable = active;
		UiSequencePlayer sequencePlayer = SequencePlayer;
		if (sequencePlayer != null)
		{
			if (active)
			{
				StopInnerSequence("Close");
				sequencePlayer.PlaySequencePurely("Start");
			}
			else
			{
				StopInnerSequence("Start");
				StopInnerSequence("Loop");
				sequencePlayer.PlaySequencePurely("Close");
			}
		}
	}

	private void StopInnerSequence(string sequenceKey)
	{
		UUIItem? rootItem = RootItem;
		AActor obj = ((rootItem != null) ? ((UActorComponent)rootItem).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		if (obj2 != null)
		{
			((AUIBaseActor)obj2).StopSequenceByKey(sequenceKey);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public override void RefreshKeyAction(string? actionName)
	{
	}
}
