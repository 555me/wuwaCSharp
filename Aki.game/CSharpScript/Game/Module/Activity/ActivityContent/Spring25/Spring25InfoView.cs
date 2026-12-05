using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Spring25;

public class Spring25InfoView : UiViewBase
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int ContentLayout = 1;

		public const int ContentTemplateItem = 2;

		public const int LookButton = 3;

		public const int CurrentNumText = 4;

		public const int TotalNumText = 5;

		public const int ProgressLayout = 6;

		public const int ProgressTemplateItem = 7;

		public const int BonusButton = 8;

		public const int BottomItem = 9;

		public const int ProgressItem = 10;

		public const int CountItem = 11;

		public const int SkinRewardedItem = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Spring25InfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Spring25InfoView spring25InfoView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					spring25InfoView.CaptionItem = new PopupCaptionItem(spring25InfoView.GetItem(0));
					spring25InfoView.CaptionItem.SetCloseCallBack(spring25InfoView.HandleCloseClick);
					spring25InfoView.ContentLayout = new GenericLayout<ContentItem, Spring25InfoContentData>((UUILayoutBase)(object)spring25InfoView.GetVerticalLayout(1), spring25InfoView.BuildContentItem);
					spring25InfoView.ProgressLayout = new GenericLayout<ProgressItem, Spring25InfoProgressData>((UUILayoutBase)(object)spring25InfoView.GetHorizontalLayout(6), spring25InfoView.BuildProgressItem);
					spring25InfoView.BottomPlayer = new UiSequencePlayer(spring25InfoView.GetItem(9));
					spring25InfoView.ContentPlayer = spring25InfoView.ContentLayout.GetUiAnimController();
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshContentAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Spring25InfoView _003C_003E4__this;

		public List<Spring25InfoContentData> dataList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Spring25InfoView spring25InfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = spring25InfoView.ContentLayout.RefreshByDataAsync(dataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshContentAsync_003Ed__29>(ref val2, ref this);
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
				UUIInturnAnimController contentPlayer = spring25InfoView.ContentPlayer;
				if (contentPlayer != null)
				{
					contentPlayer.Play("Start", -1, false);
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshProgressAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Spring25InfoView _003C_003E4__this;

		public List<Spring25InfoProgressData> dataList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Spring25InfoView spring25InfoView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ee;
					}
					val2 = spring25InfoView.ProgressLayout.RefreshByDataAsync(dataList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshProgressAsync_003Ed__30>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = TimerSystem.GameplayTimeInstance.Wait(1000f, (Stat)null);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshProgressAsync_003Ed__30>(ref val, ref this);
					return;
				}
				goto IL_00ee;
				IL_00ee:
				val.GetResult();
				for (int i = 0; i < dataList.Count; i++)
				{
					if (dataList[i].IsBlink)
					{
						spring25InfoView.ProgressLayout.GetLayoutItemByIndex(i)?.PlayBlinkAsync();
					}
				}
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

	private PopupCaptionItem CaptionItem { get; set; }

	private GenericLayout<ContentItem, Spring25InfoContentData> ContentLayout { get; set; }

	private GenericLayout<ProgressItem, Spring25InfoProgressData> ProgressLayout { get; set; }

	private UiSequencePlayer BottomPlayer { get; set; }

	private UUIInturnAnimController ContentPlayer { get; set; }

	public Spring25InfoView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(HandleLookClick));
		num++;
		span2[num] = (8, new Action(HandleBonusClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshByOpenParam();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.Spring25DrawRewardDone, (Action)HandleSpring25DrawRewardDone);
		EventSystem.Instance.Add(EEventName.Spring25SkinRewardDone, (Action)HandleSpring25SkinRewardDone);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.Spring25DrawRewardDone, (Action)HandleSpring25DrawRewardDone);
		EventSystem.Instance.Remove(EEventName.Spring25SkinRewardDone, (Action)HandleSpring25SkinRewardDone);
	}

	private void RefreshByOpenParam()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam is Spring25InfoViewData spring25InfoViewData)
		{
			CaptionItem.SetTitleByTextIdAndArgNew(spring25InfoViewData.TitleTextId);
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.SetText(spring25InfoViewData.CurrentNum, true);
			}
			LguiUtil.Instance.TrySetLocalTextNew(GetText(5), spring25InfoViewData.TotalNumTextId, new _003C_003Ez__ReadOnlySingleElementList<object>(spring25InfoViewData.TotalNumTextArg));
			RefreshContentAsync(spring25InfoViewData.ContentList);
			RefreshProgressAsync(spring25InfoViewData.ProgressList);
			RefreshBottomByState(spring25InfoViewData.BottomState);
		}
	}

	private void RefreshBottomByState(ESpring25InfoBottomState state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent button = GetButton(8);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(state == ESpring25InfoBottomState.QuestAllDoneFirstTime || state == ESpring25InfoBottomState.QuestAllDoneButNotFirst);
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(state <= ESpring25InfoBottomState.QuestAllDoneFirstTime);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(state <= ESpring25InfoBottomState.QuestAllDoneFirstTime);
		}
		if (state == ESpring25InfoBottomState.QuestAllDoneFirstTime)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.Spring25FirstTimeTaskAllDone, value: false);
			BottomPlayer.LitePlayAsync("Switch");
		}
		UUIItem? item3 = GetItem(12);
		if (item3 != null)
		{
			item3.SetUIActive(state == ESpring25InfoBottomState.SkinRewarded);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshContentAsync_003Ed__29))]
	private UniTask RefreshContentAsync(List<Spring25InfoContentData> dataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshContentAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dataList = dataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshContentAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshProgressAsync_003Ed__30))]
	private UniTask RefreshProgressAsync(List<Spring25InfoProgressData> dataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshProgressAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dataList = dataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshProgressAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ContentItem BuildContentItem()
	{
		return new ContentItem();
	}

	private ProgressItem BuildProgressItem()
	{
		return new ProgressItem();
	}

	private void HandleCloseClick()
	{
		CloseMe();
	}

	private void HandleLookClick()
	{
		ActivitySpring25Controller.Instance.HandleOpenSkinPreview();
	}

	private void HandleBonusClick()
	{
		ActivitySpring25Controller.Instance.HandleRequestRewardSkin();
	}

	private void HandleSpring25DrawRewardDone()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		RefreshContentAsync(((Spring25InfoViewData)(OpenParam = Spring25Model.Instance.BuildInfoViewData())).ContentList);
	}

	private void HandleSpring25SkinRewardDone()
	{
		RefreshBottomByState(((Spring25InfoViewData)(OpenParam = Spring25Model.Instance.BuildInfoViewData())).BottomState);
	}
}
