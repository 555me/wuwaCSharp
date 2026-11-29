using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Area;

public class AreaView : UiTickViewBase
{
	private enum EChildCom
	{
		AreaNameText,
		Bg
	}

	private bool IsCanClose;

	public AreaView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UiViewSequence.AddSequenceFinishEvent("Start", (string _) =>
		{
			IsCanClose = true;
		});
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpdateAreaView, (Action)UpdateAreaView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateAreaView, (Action)UpdateAreaView);
	}

	private void SetName()
	{
		if (GetText(0) != null && !string.IsNullOrEmpty(AreaModel.Instance.AreaHintName))
		{
			GetText(0).SetText(AreaModel.Instance.AreaHintName, true);
		}
	}

	protected override void OnBeforeShow()
	{
		SetName();
	}

	protected override void OnTick(float delta)
	{
		if (IsCanClose && IsShow)
		{
			IsCanClose = false;
			CloseMe();
		}
	}

	private void UpdateAreaView()
	{
		UiViewSequence.ReplaySequence("Start");
		SetName();
	}
}
