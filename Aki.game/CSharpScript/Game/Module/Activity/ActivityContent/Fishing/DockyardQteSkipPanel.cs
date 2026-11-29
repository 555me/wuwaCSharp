using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardQteSkipPanel : UiPanelBase, IDockyardLeftTipsInterface
{
	private class EComponentDefine
	{
		public const int Content = 0;

		public const int Continue = 1;

		public const int Exit = 2;
	}

	protected LevelSequencePlayer LevelSequencePlayer;

	public Action? ContinueFunc;

	public Action? ExitFunc;

	public bool LockState { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnContinueClick));
		num++;
		span2[num] = (2, new Action(OnExitClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent((string eventName) =>
		{
			if (eventName == "Hide")
			{
				SetActive(visibility: false);
			}
		});
	}

	public void SetPanelVisible(bool bVisible)
	{
		if (!LockState)
		{
			if (bVisible)
			{
				LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
				LevelSequencePlayer.PlaySequencePurely("Show");
				SetActive(visibility: true);
			}
			else
			{
				LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
				LevelSequencePlayer.PlaySequencePurely("Hide");
			}
		}
	}

	public void SetQtePanelText(int currentCount, int maxCount)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "Fishing_QTE_Unfish", new _003C_003Ez__ReadOnlySingleElementList<object>(maxCount - currentCount));
	}

	public void SetQtePanelTextVisible(bool bVisible)
	{
		((UUIItem)GetText(0)).SetUIActive(bVisible);
	}

	public void SetButtonContinueVisible(bool bVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(bVisible);
	}

	public void SetButtonExitVisible(bool bVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(bVisible);
	}

	private void OnContinueClick()
	{
		ContinueFunc?.Invoke();
	}

	private void OnExitClick()
	{
		ExitFunc?.Invoke();
	}
}
