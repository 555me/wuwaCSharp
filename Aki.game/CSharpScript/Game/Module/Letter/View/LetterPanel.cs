using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Letter.View;

public class LetterPanel : UiPanelBase
{
	private enum EComponent
	{
		SvLetterContent,
		TxtLetterContent,
		ItemLetterDecorationA,
		ItemLetterDecorationB,
		BtnNext,
		TxtTypingHint,
		TxtNextHint
	}

	private List<ITalkItem> TalkItems = new List<ITalkItem>();

	private readonly HashSet<int> LastShowTalkTalkIdSet = new HashSet<int>();

	private readonly List<ITalkItem> DisplayedTalkItems = new List<ITalkItem>();

	private readonly HashSet<int> DisplayedTalkIdSet = new HashSet<int>();

	private GenericScrollViewNew<LetterContentItem, ITalkItem>? LetterScrollView;

	private ITalkItem? CurrentTalkItem;

	private LetterContentItem? CurrentContentItem;

	private TimerHandle? HintRefreshTimer;

	private UUIDraggableComponent? NextButtonDragComponent;

	private bool IsDraggingOnNextButton;

	private Action<ITalkItem?>? OnCurrentTalkChangedCallback;

	private Action? OnLastShowTalkFinishedCallback;

	private bool LastFinishedFired;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickNext));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
		UUIItem item = GetItem(1);
		if (scrollViewWithScrollbar == null || item == null)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)7, "[LetterPanel] 信件文本滚动区组件缺失", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Func<LetterContentItem> gridProxyCreateFunction = CreateLetterContentItem;
		AActor owner = ((UActorComponent)item).GetOwner();
		LetterScrollView = new GenericScrollViewNew<LetterContentItem, ITalkItem>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		BindNextDragEvents();
		RefreshNextHints();
	}

	protected override void OnBeforeDestroy()
	{
		UnbindNextDragEvents();
		ClearHintRefreshTimer();
		LastShowTalkTalkIdSet.Clear();
		DisplayedTalkIdSet.Clear();
		DisplayedTalkItems.Clear();
		CurrentContentItem = null;
		CurrentTalkItem = null;
	}

	public void SetOnCurrentTalkChanged(Action<ITalkItem?> callback)
	{
		OnCurrentTalkChangedCallback = callback;
	}

	public void SetOnLastShowTalkFinished(Action callback)
	{
		OnLastShowTalkFinishedCallback = callback;
	}

	public void SetNextButtonVisible(bool visible)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(visible);
			}
		}
	}

	public void Advance()
	{
		OnClickNext();
	}

	public void Initialize(IWriteLetterViewOpenParam openParam)
	{
		ApplyStyle(openParam.LetterStyle);
		TalkItems = GetTalkItems(openParam);
		DisplayedTalkItems.Clear();
		DisplayedTalkIdSet.Clear();
		CurrentTalkItem = null;
		CurrentContentItem = null;
		LastFinishedFired = false;
		LetterScrollView?.RefreshByData(DisplayedTalkItems);
		if (TalkItems.Count > 0)
		{
			AppendTalkItem(TalkItems[0]);
		}
		else
		{
			NotifyCurrentTalkChanged(null);
		}
	}

	public bool RevealTalkById(int talkId)
	{
		ITalkItem val = TalkItems.Find((ITalkItem talkItem) => talkItem.Id == talkId);
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)7, "[LetterPanel] JumpTalk目标不存在", new ReadOnlySpan<(string, object)>(("TalkId", (object)talkId)));
			return false;
		}
		AppendTalkItem(val);
		return true;
	}

	public void ShowReadOnly(IReadOnlyList<ITalkItem> items, ELetterStyle? letterStyle = null)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		ClearHintRefreshTimer();
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		if (letterStyle.HasValue)
		{
			ApplyStyle(letterStyle.Value);
		}
		TalkItems = new List<ITalkItem>(items);
		DisplayedTalkItems.Clear();
		DisplayedTalkIdSet.Clear();
		LastShowTalkTalkIdSet.Clear();
		foreach (ITalkItem item3 in items)
		{
			DisplayedTalkItems.Add(item3);
			DisplayedTalkIdSet.Add(item3.Id);
		}
		CurrentTalkItem = null;
		CurrentContentItem = null;
		LetterScrollView?.RefreshByData(DisplayedTalkItems, () =>
		{
			ForceCompleteAllContentItems();
		});
	}

	private void ForceCompleteAllContentItems()
	{
		List<LetterContentItem> list = LetterScrollView?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		foreach (LetterContentItem item in list)
		{
			item.ForceComplete();
		}
	}

	public ITalkItem? GetCurrentTalkItem()
	{
		return CurrentTalkItem;
	}

	public bool IsLastShowTalkCompleted()
	{
		if (CurrentTalkItem == null)
		{
			return false;
		}
		if ((CurrentTalkItem.Options?.Count ?? 0) > 0)
		{
			return false;
		}
		if (HasFinishTalkAction(CurrentTalkItem))
		{
			return true;
		}
		return GetNextTalkItemByActionOrOrder(CurrentTalkItem) == null;
	}

	public bool IsAllShowTalkExhausted()
	{
		return IsLastShowTalkCompleted();
	}

	public void SkipToFinish()
	{
		int num = TalkItems.Count * 2 + 4;
		int num2 = 0;
		while (num2++ < num)
		{
			ITalkItem currentTalkItem = CurrentTalkItem;
			if (currentTalkItem == null)
			{
				break;
			}
			CurrentContentItem?.ForceComplete();
			if (HasFinishTalkAction(currentTalkItem))
			{
				break;
			}
			List<ITalkOption> list = currentTalkItem.Options ?? new List<ITalkOption>();
			if (list.Count > 0)
			{
				ActionInfo val = list[0].Actions?.Find((ActionInfo action) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0008: Invalid comparison between Unknown and I4
					return (int)action.Name == 39;
				});
				if (val == null)
				{
					break;
				}
				ActionParams val2 = val.Params;
				JumpTalk val3 = (JumpTalk)(object)((val2 is JumpTalk) ? val2 : null);
				if (!RevealTalkById(val3.TalkId))
				{
					break;
				}
			}
			else
			{
				ITalkItem nextTalkItemByActionOrOrder = GetNextTalkItemByActionOrOrder(currentTalkItem);
				if (nextTalkItemByActionOrOrder == null)
				{
					break;
				}
				AppendTalkItem(nextTalkItemByActionOrOrder);
			}
		}
		CurrentContentItem?.ForceComplete();
	}

	private void ApplyStyle(ELetterStyle letterStyle)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(letterStyle == ELetterStyle.A);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(letterStyle == ELetterStyle.B);
		}
	}

	private List<ITalkItem> GetTalkItems(IWriteLetterViewOpenParam openParam)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(openParam.FlowListName, openParam.FlowId, openParam.StateId);
		LastShowTalkTalkIdSet.Clear();
		if (flowStateActions == null)
		{
			return new List<ITalkItem>();
		}
		ShowTalk val = null;
		foreach (ActionInfo item in flowStateActions)
		{
			if ((int)item.Name == 87)
			{
				ActionParams val2 = item.Params;
				val = (ShowTalk)(object)((val2 is ShowTalk) ? val2 : null);
			}
		}
		if (val == null)
		{
			return new List<ITalkItem>();
		}
		List<ITalkItem> list = val.TalkItems ?? new List<ITalkItem>();
		foreach (ITalkItem item2 in list)
		{
			LastShowTalkTalkIdSet.Add(item2.Id);
		}
		return list;
	}

	private void AppendTalkItem(ITalkItem talkItem)
	{
		if (LetterScrollView == null)
		{
			return;
		}
		CurrentTalkItem = talkItem;
		CurrentContentItem = null;
		NotifyCurrentTalkChanged(talkItem);
		RefreshNextHints();
		if (!DisplayedTalkIdSet.Contains(talkItem.Id))
		{
			DisplayedTalkItems.Add(talkItem);
			DisplayedTalkIdSet.Add(talkItem.Id);
			LetterScrollView.RefreshByData(DisplayedTalkItems, () =>
			{
				TryFocusCurrentTalkItem(talkItem.Id);
			});
		}
		else
		{
			TryFocusCurrentTalkItem(talkItem.Id);
		}
	}

	private void TryFocusCurrentTalkItem(int talkId)
	{
		if (LetterScrollView == null)
		{
			return;
		}
		ITalkItem? currentTalkItem = CurrentTalkItem;
		if (currentTalkItem != null && currentTalkItem.Id == talkId)
		{
			CurrentContentItem = LetterScrollView.GetScrollItemByKey(talkId);
			BindLastFinishedIfNeeded();
			RefreshNextHints();
			UUIItem itemByKey = LetterScrollView.GetItemByKey(talkId);
			if (itemByKey != null)
			{
				LetterScrollView.LateScrollTo(itemByKey);
			}
		}
	}

	private void BindLastFinishedIfNeeded()
	{
		if (LastFinishedFired || !IsLastShowTalkCompleted())
		{
			return;
		}
		LetterContentItem contentItem = CurrentContentItem;
		if (contentItem == null)
		{
			return;
		}
		Log instance = Log.Instance;
		ITalkItem? currentTalkItem = CurrentTalkItem;
		(string, object) reference = ("TalkId", (currentTalkItem != null) ? new int?(currentTalkItem.Id) : ((int?)null));
		instance.Info((ELogModule)115, (ELogAuthor)7, "[WL-Finish] Panel.BindLastFinishedIfNeeded 末句注册", new ReadOnlySpan<(string, object)>(in reference));
		contentItem.SetOnFinished(() =>
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AlreadyFired", LastFinishedFired);
			buffer[1] = ("ContentItemMatch", CurrentContentItem == contentItem);
			instance2.Info((ELogModule)115, (ELogAuthor)7, "[WL-Finish] Panel SetOnFinished callback fired", (ReadOnlySpan<(string, object)>)buffer);
			if (!LastFinishedFired && CurrentContentItem == contentItem)
			{
				LastFinishedFired = true;
				OnLastShowTalkFinishedCallback?.Invoke();
			}
		});
	}

	private void TryFireLastFinished()
	{
		if (!LastFinishedFired && IsLastShowTalkCompleted())
		{
			LetterContentItem? currentContentItem = CurrentContentItem;
			if (currentContentItem != null && currentContentItem.IsFinished())
			{
				Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "[WL-Finish] Panel.TryFireLastFinished 末句兜底触发", default(ReadOnlySpan<(string, object)>));
				LastFinishedFired = true;
				OnLastShowTalkFinishedCallback?.Invoke();
			}
		}
	}

	private void NotifyCurrentTalkChanged(ITalkItem? talkItem)
	{
		OnCurrentTalkChangedCallback?.Invoke(talkItem);
	}

	private LetterContentItem CreateLetterContentItem()
	{
		return new LetterContentItem();
	}

	private void BindNextDragEvents()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(4);
		Nullable val = ((button != null) ? new Nullable(((ULGUIBehaviour)button).RootUIComp) : ((Nullable)null));
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			UUIItem val2 = val.GetValueOrDefault().Get();
			obj = ((val2 != null) ? ((UActorComponent)val2).GetOwner() : null);
		}
		AActor val3 = (AActor)obj;
		UActorComponent obj2 = ((val3 != null) ? val3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass())) : null);
		NextButtonDragComponent = (UUIDraggableComponent?)(object)((obj2 is UUIDraggableComponent) ? obj2 : null);
		if (NextButtonDragComponent != null)
		{
			NextButtonDragComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnNextBeginDrag);
			NextButtonDragComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnNextDrag);
			NextButtonDragComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnNextEndDrag);
		}
	}

	private void UnbindNextDragEvents()
	{
		if (NextButtonDragComponent != null)
		{
			((FScriptDelegate)NextButtonDragComponent.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)NextButtonDragComponent.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)NextButtonDragComponent.OnPointerEndDragCallBack).Unbind();
			NextButtonDragComponent = null;
		}
	}

	private void RefreshNextHints()
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		ClearHintRefreshTimer();
		ITalkItem? currentTalkItem = CurrentTalkItem;
		if (((currentTalkItem == null) ? ((int?)null) : currentTalkItem.Options?.Count).GetValueOrDefault() > 0)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		if (IsLastShowTalkCompleted())
		{
			UUIItem? item3 = GetItem(6);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(5);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			return;
		}
		bool flag = CurrentContentItem?.IsInProtectTime() ?? false;
		UUIItem? item5 = GetItem(6);
		if (item5 != null)
		{
			item5.SetUIActive(!flag);
		}
		UUIItem? item6 = GetItem(5);
		if (item6 != null)
		{
			item6.SetUIActive(flag);
		}
		if (!flag)
		{
			return;
		}
		long num = CurrentContentItem?.GetProtectRemainingMs() ?? 0;
		if (num > 0)
		{
			long num2 = Math.Min(180000L, Math.Max(20L, num));
			HintRefreshTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				HintRefreshTimer = null;
				RefreshNextHints();
			}), (float)num2, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnClickNext()
	{
		if (IsDraggingOnNextButton)
		{
			IsDraggingOnNextButton = false;
			return;
		}
		LetterContentItem? currentContentItem = CurrentContentItem;
		if (currentContentItem != null && currentContentItem.IsInProtectTime())
		{
			RefreshNextHints();
			return;
		}
		ITalkItem? currentTalkItem = CurrentTalkItem;
		if (((currentTalkItem == null) ? ((int?)null) : currentTalkItem.Options?.Count).GetValueOrDefault() > 0)
		{
			NotifyCurrentTalkChanged(CurrentTalkItem);
			RefreshNextHints();
			return;
		}
		ITalkItem nextTalkItemByActionOrOrder = GetNextTalkItemByActionOrOrder(CurrentTalkItem);
		if (nextTalkItemByActionOrOrder != null)
		{
			CurrentContentItem?.ForceComplete();
			AppendTalkItem(nextTalkItemByActionOrOrder);
		}
		else
		{
			CurrentContentItem?.ForceComplete();
			TryFireLastFinished();
			RefreshNextHints();
		}
	}

	private void OnNextBeginDrag(ULGUIPointerEventData? eventData)
	{
		IsDraggingOnNextButton = false;
	}

	private void OnNextDrag(ULGUIPointerEventData? eventData)
	{
		IsDraggingOnNextButton = true;
	}

	private void OnNextEndDrag(ULGUIPointerEventData? eventData)
	{
	}

	private void ClearHintRefreshTimer()
	{
		if (HintRefreshTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(HintRefreshTimer);
			HintRefreshTimer = null;
		}
	}

	private ITalkItem? GetNextTalkItem(ITalkItem? currentTalkItem)
	{
		if (currentTalkItem == null)
		{
			if (TalkItems.Count <= 0)
			{
				return null;
			}
			return TalkItems[0];
		}
		int num = TalkItems.FindIndex((ITalkItem talkItem) => talkItem.Id == currentTalkItem.Id);
		if (num < 0 || num >= TalkItems.Count - 1)
		{
			return null;
		}
		return TalkItems[num + 1];
	}

	private ITalkItem? GetNextTalkItemByActionOrOrder(ITalkItem? currentTalkItem)
	{
		if (currentTalkItem == null)
		{
			return null;
		}
		if (HasFinishTalkAction(currentTalkItem))
		{
			return null;
		}
		ActionInfo val = currentTalkItem.Actions?.Find((ActionInfo action) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			return (int)action.Name == 39;
		});
		if (val != null)
		{
			ActionParams val2 = val.Params;
			JumpTalk jumpTalk = (JumpTalk)(object)((val2 is JumpTalk) ? val2 : null);
			ITalkItem val3 = TalkItems.Find((ITalkItem talkItem) => talkItem.Id == jumpTalk.TalkId);
			if (val3 != null)
			{
				return val3;
			}
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)7, "[LetterPanel] JumpTalk目标不存在", new ReadOnlySpan<(string, object)>(("TalkId", (object)jumpTalk.TalkId)));
			return null;
		}
		return GetNextTalkItem(currentTalkItem);
	}

	private bool HasFinishTalkAction(ITalkItem? talkItem)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		List<ActionInfo> list = ((talkItem != null) ? talkItem.Actions : null);
		if (list == null)
		{
			return false;
		}
		foreach (ActionInfo item in list)
		{
			if ((int)item.Name == 33)
			{
				return true;
			}
		}
		return false;
	}
}
