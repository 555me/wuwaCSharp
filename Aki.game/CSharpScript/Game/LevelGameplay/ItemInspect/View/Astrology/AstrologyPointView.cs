using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.View.Astrology;

public class AstrologyPointView : UiPanelBase
{
	private class EComponentType
	{
		public const int InteractButton = 0;

		public const int YellowItem = 1;

		public const int WhiteItem = 2;
	}

	private UiSequencePlayer? SequencePlayer;

	private Action? OnPreInteractPoint;

	private Action<int>? OnInteractPoint;

	private Func<bool>? IsInteractEnable;

	private int PointTagId;

	private bool IsActive;

	private bool IsWaitInteract;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnInteractClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.BindOnEndSequenceEvent(SequenceEnd);
	}

	protected override void OnBeforeHide()
	{
		InteractPoint();
	}

	protected override void OnBeforeDestroy()
	{
		OnPreInteractPoint = null;
		OnInteractPoint = null;
		PointTagId = 0;
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void SequenceEnd(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			SetActive(visibility: false);
		}
		else if (sequenceName == "Start2")
		{
			InteractPoint();
		}
	}

	private void InteractPoint()
	{
		if (IsWaitInteract)
		{
			IsWaitInteract = false;
			OnInteractPoint?.Invoke(PointTagId);
		}
	}

	public void Init(Action onPreInteractPoint, Action<int> onInteractPoint, Func<bool> isInteractEnable)
	{
		OnPreInteractPoint = onPreInteractPoint;
		OnInteractPoint = onInteractPoint;
		IsInteractEnable = isInteractEnable;
	}

	public void BindPoint(int tagId, bool isChecked)
	{
		PointTagId = tagId;
		GetItem(1).SetUIActive(!isChecked);
		GetItem(2).SetUIActive(isChecked);
	}

	public void SetPointActive(bool isActive)
	{
		if (isActive != IsActive)
		{
			IsActive = isActive;
			SequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
			if (isActive)
			{
				SetActive(visibility: true);
				SequencePlayer.PlaySequencePurely("Start");
				SequencePlayer.PlaySequencePurely("Loop");
			}
			else
			{
				SequencePlayer.PlaySequencePurely("Close");
			}
		}
	}

	private void OnInteractClick()
	{
		if (IsInteractEnable != null && IsInteractEnable())
		{
			OnPreInteractPoint?.Invoke();
			IsWaitInteract = true;
			SequencePlayer.PlaySequencePurely("Start2");
		}
	}
}
