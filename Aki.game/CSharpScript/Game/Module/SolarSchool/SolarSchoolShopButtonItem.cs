using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolShopButtonItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTips = 0;
	}

	private Action? ClickCallback;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		UUIButtonComponent? rootButton = GetRootButton();
		if (rootButton != null)
		{
			rootButton.OnClickCallBack.Bind((Action)OnClick);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		UUIButtonComponent? rootButton = GetRootButton();
		if (rootButton != null)
		{
			((FScriptDelegate)rootButton.OnClickCallBack).Unbind();
		}
		ClickCallback = null;
	}

	public void PlayShow()
	{
		if (!GetActive())
		{
			SetUiActive(visibility: true);
			SequencePlayer?.PlayOrReplaySequenceByName("Start");
		}
	}

	public void SetClickCallback(Action callback)
	{
		ClickCallback = callback;
	}

	public void SetTipsText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId);
	}

	private UUIButtonComponent? GetRootButton()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		AActor? rootActor = GetRootActor();
		UActorComponent obj = ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass())) : null);
		return (UUIButtonComponent?)(object)((obj is UUIButtonComponent) ? obj : null);
	}

	private void OnClick()
	{
		ClickCallback?.Invoke();
	}
}
