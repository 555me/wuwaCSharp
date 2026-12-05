using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform;
using UnrealEngine;

public class OnlineSearchView : UiTickViewBase
{
	private enum EOnlineSearchViewComponents
	{
		SearchUIDTextInput,
		UIDClearOrPasteBtn,
		SearchConfirmBtn,
		ResultListLoopScrollView,
		ResultModelItem,
		ResultEmptyText
	}

	private LoopScrollView<OnlineHallItem, OnlineHallData>? ResultList;

	private ButtonAndSpriteItem? FunctionButtonItem;

	public OnlineSearchView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickSearchConfirmBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		FunctionButtonItem = new ButtonAndSpriteItem(GetItem(1));
		FunctionButtonItem.BindCallback(OnClickClearSearchInputBtn);
		UUIItem item = GetItem(4);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(3);
		AActor owner = ((UActorComponent)item).GetOwner();
		ResultList = new LoopScrollView<OnlineHallItem, OnlineHallData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), ProxyCreateFunction, isAsync: true);
		GetInputText(0).OnTextChange.Bind((Action<string>)SetClearOrPaste);
		RefreshShow();
	}

	protected override void OnBeforeDestroy()
	{
		OnlineModel.Instance.CleanSearchResultList();
		((FScriptDelegate)GetInputText(0).OnTextChange).Unbind();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnSearchWorld, CallBackSearchWorld);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSearchWorld, (Delegate)new Action<int>(CallBackSearchWorld));
	}

	private void RefreshShow()
	{
		ResultList.RefreshByData(OnlineModel.Instance.SearchResult, keepContentPosition: false, () =>
		{
			OnlineHallItem onlineHallItem = ResultList.UnsafeGetGridProxy(0);
			if (onlineHallItem != null)
			{
				Log.Instance.Info((ELogModule)69, (ELogAuthor)5, "OnlineSearchView_Item_Alpha:" + onlineHallItem.GetRootItem().GetAlpha(), default(ReadOnlySpan<(string, object)>));
			}
		}, playGridAnim: true);
		RefreshUiComponents();
	}

	private void RefreshUiComponents()
	{
		SetClearOrPaste(null);
		GetItem(5).SetUIActive(OnlineModel.Instance.SearchResult.Count <= 0);
	}

	private void CallBackSearchWorld(int i)
	{
		RefreshShow();
	}

	private OnlineHallItem ProxyCreateFunction()
	{
		return new OnlineHallItem(ViewInfo.Name);
	}

	private void OnClickClearSearchInputBtn()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		UUITextInputComponent inputText = GetInputText(0);
		if (inputText.GetText() == "")
		{
			if (Platform.Instance.IsCloudGame())
			{
				string pasteTarget = "";
				UKuroCloudGameWrapper.ClipBoardPaste();
				TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
				{
					ULGUIBPLibrary.ClipBoardPaste(ref pasteTarget);
					inputText.SetText(pasteTarget, false);
				}), 200f, (Stat)null, (string)null, true, 1f);
			}
			else
			{
				string text = "";
				ULGUIBPLibrary.ClipBoardPaste(ref text);
				inputText.SetText(text, false);
			}
		}
		else
		{
			inputText.SetText("", false);
		}
		SetClearOrPaste(null);
	}

	private void SetClearOrPaste(string _)
	{
		if (GetInputText(0).GetText() == "")
		{
			FunctionButtonItem.RefreshSprite("SP_Paste");
		}
		else
		{
			FunctionButtonItem.RefreshSprite("SP_Clear");
		}
	}

	private void OnClickSearchConfirmBtn()
	{
		string text = GetInputText(0).GetText();
		if (text.Length > 0)
		{
			OnlineController.Instance.LobbyQueryPlayersRequest(int.Parse(text));
		}
		else
		{
			GenericPromptController.Instance.ShowPromptByCode("OnlineInvalidUserId");
		}
	}
}
