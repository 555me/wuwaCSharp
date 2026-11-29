using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResEndingView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueResEndingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueResEndingView rogueResEndingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueResEndingView.CaptionItem = new PopupCaptionItem(rogueResEndingView.GetItem(0));
					rogueResEndingView.CaptionItem.SetHelpBtnActive(state: false);
					rogueResEndingView.CaptionItem.SetHelpBtnActive(state: false);
					rogueResEndingView.CaptionItem.SetCloseCallBack(rogueResEndingView.OnClickBack);
					UUIText? text = rogueResEndingView.GetText(1);
					if (text != null)
					{
						((UUIItem)text).SetUIActive(false);
					}
					rogueResEndingView.BtnMulti = new RogueButtonItemA();
					rogueResEndingView.BtnMulti.SetOnClickCall(rogueResEndingView.OnClickTask);
					UniTask val = rogueResEndingView.BtnMulti.CreateThenShowByActorAsync(((UActorComponent)rogueResEndingView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				rogueResEndingView.EndingScrollView = new GenericScrollViewNew<RogueEndingCollectionItem, IRogueEndingItemParam>(rogueResEndingView.GetScrollViewWithScrollbar(8), rogueResEndingView.InitEndingItem);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private PopupCaptionItem? CaptionItem;

	private RogueButtonItemA? BtnMulti;

	private const float ROTATION_PARAM = 9f;

	private const float REDDOT_TOLERANCE = 0.1f;

	private GenericScrollViewNew<RogueEndingCollectionItem, IRogueEndingItemParam>? EndingScrollView;

	private int SeasonId;

	private List<int> EndingIdList = new List<int>();

	private readonly List<int> EndingRedDotList = new List<int>();

	private readonly List<IRogueEndingItemParam> EndingItemList = new List<IRogueEndingItemParam>();

	private bool StartFromSlider;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISliderComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIScrollViewWithScrollbarComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnClickLeft)),
			(7, new Action(OnClickRight))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SeasonId = (int)OpenParam;
	}

	protected override void OnBeforeShow()
	{
		int[] endingAwardCount = ActivityPermanentRogueModel.Instance.GetEndingAwardCount(SeasonId);
		BtnMulti.SetNum($"{endingAwardCount[0]}/{endingAwardCount[1]}");
		BtnMulti?.BindRedDot(ERedDotName.RogueResEnding, SeasonId);
		EndingIdList = ActivityPermanentRogueModel.Instance.GetEndingListBySeasonId(SeasonId);
		int[] endingCount = ActivityPermanentRogueModel.Instance.GetEndingCount(SeasonId);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(endingCount[0] == 0);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(endingCount[0] != 0);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(endingCount[0] != 0);
		}
	}

	protected override void OnBeforeHide()
	{
		BtnMulti?.UnBindRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem = null;
		BtnMulti = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PermanentRogueRewardUpdate, (Action)OnRefreshAward);
		EventSystem.Instance.Add(EEventName.RogueResEndingRedDotUpdate, (Action)RefreshEndingRedDotList);
		EventSystem.Instance.Add<int>(EEventName.RogueResEndingSwitch, RefreshEndingScrollChange);
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnStartAnimStart));
		GetSlider(5).OnValueChangeCb.Bind((Action<float>)OnSizeSliderValueChanged);
		((UUIScrollViewComponent)GetScrollViewWithScrollbar(8)).OnScrollValueChange.Bind((Action<FVector2D>)OnScrollValueChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PermanentRogueRewardUpdate, (Action)OnRefreshAward);
		EventSystem.Instance.Remove(EEventName.RogueResEndingRedDotUpdate, (Action)RefreshEndingRedDotList);
		EventSystem.Instance.Remove(EEventName.RogueResEndingSwitch, (Delegate)new Action<int>(RefreshEndingScrollChange));
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnStartAnimStart));
		((FScriptDelegate)GetSlider(5).OnValueChangeCb).Unbind();
		((FScriptDelegate)((UUIScrollViewComponent)GetScrollViewWithScrollbar(8)).OnScrollValueChange).Unbind();
	}

	private RogueEndingCollectionItem InitEndingItem()
	{
		return new RogueEndingCollectionItem
		{
			OnItemClickCall = OnClickItem
		};
	}

	private void OnClickBack()
	{
		CloseMe();
	}

	private void OnClickItem(int id)
	{
		bool endingIsUnlock = ActivityPermanentRogueModel.Instance.GetEndingIsUnlock(id);
		if (!endingIsUnlock)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Rogue_End_S1_Lock");
			return;
		}
		if (endingIsUnlock && !ActivityPermanentRogueModel.Instance.GetCacheEndingOpen(id))
		{
			ActivityPermanentRogueModel.Instance.SetCacheEndingOpen(id);
		}
		UiManager.Instance.OpenView(EUiViewName.RogueResEndingSubView, id);
	}

	private void OnClickTask()
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, ActivityPermanentRogueModel.Instance.GetEndingAwardViewData(SeasonId), (bool success, int viewId) =>
		{
			if (success)
			{
				AddChildViewById(viewId);
			}
		});
	}

	private void OnRefreshAward()
	{
	}

	private void OnClickLeft()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		int count = EndingRedDotList.Count;
		for (int num = count - 1; num >= 0; num--)
		{
			UUIItem itemByIndex = EndingScrollView.GetItemByIndex(EndingRedDotList[num]);
			if ((int)EndingScrollView.IsItemInViewport(itemByIndex, 0.1f) == 1)
			{
				UUIItem itemByIndex2 = EndingScrollView.GetItemByIndex(EndingRedDotList[num]);
				EndingScrollView.ScrollTo(itemByIndex2);
				return;
			}
		}
		UUIItem itemByIndex3 = EndingScrollView.GetItemByIndex(EndingRedDotList[count - 1]);
		EndingScrollView.ScrollTo(itemByIndex3);
	}

	private void OnClickRight()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		int count = EndingRedDotList.Count;
		for (int i = 0; i <= count - 2; i++)
		{
			UUIItem itemByIndex = EndingScrollView.GetItemByIndex(EndingRedDotList[i]);
			if ((int)EndingScrollView.IsItemInViewport(itemByIndex, 0.1f) == 2)
			{
				UUIItem itemByIndex2 = EndingScrollView.GetItemByIndex(EndingRedDotList[i]);
				EndingScrollView.ScrollTo(itemByIndex2);
				return;
			}
		}
		UUIItem itemByIndex3 = EndingScrollView.GetItemByIndex(EndingRedDotList[count - 1]);
		EndingScrollView.ScrollTo(itemByIndex3);
	}

	private void OnSizeSliderValueChanged(float value)
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(8);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(1f - value);
		}
		StartFromSlider = true;
	}

	private void OnScrollValueChanged(FVector2D inVector)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		float x = inVector.X;
		UUISliderComponent slider = GetSlider(5);
		if (!StartFromSlider && slider != null)
		{
			slider.SetValue(1f - x, false);
		}
		StartFromSlider = false;
		RefreshRedDotBtn();
	}

	private void RefreshEndingRedDotList()
	{
		EndingRedDotList.Clear();
		for (int i = 0; i < EndingIdList.Count; i++)
		{
			int num = EndingIdList[i];
			if (ActivityPermanentRogueModel.Instance.GetEndingIsUnlock(num) && !ActivityPermanentRogueModel.Instance.GetCacheEndingOpen(num))
			{
				EndingRedDotList.Add(i);
			}
		}
		RefreshRedDotBtn();
	}

	private void RefreshEndingScrollChange(int endingId)
	{
		int num = EndingIdList.IndexOf(endingId);
		if (num != -1)
		{
			UUIItem itemByIndex = EndingScrollView.GetItemByIndex(num);
			EndingScrollView.ScrollTo(itemByIndex);
		}
	}

	private void OnStartAnimStart(string param)
	{
		RefreshEnding();
	}

	private void RefreshEnding()
	{
		for (int i = 0; i < EndingIdList.Count; i++)
		{
			IRogueEndingItemParam item = new RogueEndingItemParam
			{
				ConfigId = EndingIdList[i],
				Index = i + 1,
				IsSubView = false,
				IsUnlock = ActivityPermanentRogueModel.Instance.GetEndingIsUnlock(EndingIdList[i]),
				Rotation = ((i % 2 == 0) ? 9f : (-9f))
			};
			EndingItemList.Add(item);
		}
		EndingScrollView?.RefreshByData(EndingItemList, RefreshEndingRedDotList, playGridAnim: true);
	}

	private void RefreshRedDotBtn()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (EndingRedDotList.Count == 0)
		{
			UUIButtonComponent? button = GetButton(6);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			UUIButtonComponent? button2 = GetButton(7);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
			}
			return;
		}
		UUIItem itemByIndex = EndingScrollView.GetItemByIndex(EndingRedDotList[0]);
		UUIItem itemByIndex2 = EndingScrollView.GetItemByIndex(EndingRedDotList[EndingRedDotList.Count - 1]);
		EOutOfBoundsType val = EndingScrollView.IsItemInViewport(itemByIndex, 0.1f);
		UUIButtonComponent? button3 = GetButton(6);
		if (button3 != null)
		{
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive((int)val == 1);
		}
		EOutOfBoundsType val2 = EndingScrollView.IsItemInViewport(itemByIndex2, 0.1f);
		UUIButtonComponent? button4 = GetButton(7);
		if (button4 != null)
		{
			((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive((int)val2 == 2);
		}
	}
}
