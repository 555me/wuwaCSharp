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

namespace CSharpScript.Game.Module.Activity.ActivityContent.Spring25;

public class Spring25LetterListView : UiViewBase
{
	private class EComponent
	{
		public const int BackButton = 0;

		public const int InfoText = 1;

		public const int ContentLayout = 2;

		public const int ListTemplateItem = 3;

		public const int TitleText = 4;

		public const int LetterScroll = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Spring25LetterListView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Spring25LetterListView spring25LetterListView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					spring25LetterListView.Player = new UiSequencePlayer(spring25LetterListView.GetRootItem());
					spring25LetterListView.TabList = new GenericLayout<TabItem, Spring25LetterListTabData>((UUILayoutBase)(object)spring25LetterListView.GetVerticalLayout(2), spring25LetterListView.BuildItem);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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

	private UiSequencePlayer Player { get; set; }

	private GenericLayout<TabItem, Spring25LetterListTabData> TabList { get; set; }

	public Spring25LetterListView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(HandleBackClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshByOpenParam();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Emit(EEventName.Spring25CloseLetterList);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.Spring25SelectLetter, HandleSpring25SelectLetter);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.Spring25SelectLetter, (Delegate)new Action<int>(HandleSpring25SelectLetter));
	}

	private void RefreshByOpenParam()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam is Spring25LetterListViewData spring25LetterListViewData)
		{
			TabList.RefreshByData(spring25LetterListViewData.TabDataList);
			LguiUtil.Instance.TrySetLocalTextNew(GetText(1), spring25LetterListViewData.InfoTextId);
			LguiUtil.Instance.TrySetLocalTextNew(GetText(4), spring25LetterListViewData.TitleTextId);
			UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
			if (scrollViewWithScrollbar != null)
			{
				FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)scrollViewWithScrollbar).ContentUIItem.Get()).RelativeLocation;
				FVector2D val = new FVector2D(ref relativeLocation);
				scrollViewWithScrollbar.ScrollToTop(ref val, (UUIItem)(object)GetText(1), false);
			}
		}
	}

	private void HandleBackClick()
	{
		CloseMe();
	}

	private void HandleSpring25SelectLetter(int i)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		OpenParam = Spring25Model.Instance.BuildLetterListViewData();
		RefreshByOpenParam();
		Player.LiteReplayAsync("Switch");
	}

	private TabItem BuildItem()
	{
		return new TabItem();
	}
}
