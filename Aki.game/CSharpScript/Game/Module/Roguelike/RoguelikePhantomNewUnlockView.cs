using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikePhantomNewUnlockView : UiViewBase
{
	private class EComponents
	{
		public const int BtnMask = 0;

		public const int TxtTitle = 1;

		public const int PanelTitle = 2;

		public const int TxtClose = 3;

		public const int ScrollView = 4;

		public const int Content = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikePhantomNewUnlockView _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikePhantomNewUnlockView roguelikePhantomNewUnlockView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<AActor> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016d;
					}
					val2 = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_RoguePhantomList", roguelikePhantomNewUnlockView.GetItem(5), null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				roguelikePhantomNewUnlockView.PhantomSelectItemLayout = new GenericScrollViewNew<RoguelikePhantomSelectDragItem, IPhantomSelectItemData>(roguelikePhantomNewUnlockView.GetScrollViewWithScrollbar(4), roguelikePhantomNewUnlockView.CreatePhantomSelectDragItem);
				List<int> list = (List<int>)roguelikePhantomNewUnlockView.OpenParam;
				List<IPhantomSelectItemData> list2 = new List<IPhantomSelectItemData>();
				for (int i = 0; i < list.Count; i++)
				{
					int phantomId = list[i];
					PhantomSelectItemData item = new PhantomSelectItemData
					{
						PhantomId = phantomId,
						Index = i,
						IsLock = false
					};
					list2.Add(item);
				}
				UniTask val3 = roguelikePhantomNewUnlockView.PhantomSelectItemLayout.RefreshByDataAsync(list2);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
					return;
				}
				goto IL_016d;
				IL_016d:
				val.GetResult();
				List<RoguelikePhantomSelectDragItem>.Enumerator enumerator = roguelikePhantomNewUnlockView.PhantomSelectItemLayout.GetScrollItemList().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.SetToggleInteractive(bInteract: false);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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

	private GenericScrollViewNew<RoguelikePhantomSelectDragItem, IPhantomSelectItemData>? PhantomSelectItemLayout;

	public RoguelikePhantomNewUnlockView(UiViewInfo info)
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
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(CloseBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CloseBtn()
	{
		CloseMe();
	}

	private RoguelikePhantomSelectDragItem CreatePhantomSelectDragItem()
	{
		return new RoguelikePhantomSelectDragItem
		{
			CanToggleStateChange = CanToggleStateChange
		};
	}

	private bool CanToggleStateChange(bool bState)
	{
		return false;
	}
}
