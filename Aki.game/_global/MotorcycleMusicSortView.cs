using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleMusicSortView : UiTickViewBase
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int BtnMask = 1;

		public const int SvDefault = 2;

		public const int Content = 3;

		public const int ListItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleMusicSortView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleMusicSortView motorcycleMusicSortView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				}
				new PopupCaptionItem(motorcycleMusicSortView.GetItem(0)).SetCloseCallBack(motorcycleMusicSortView.CloseView);
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = motorcycleMusicSortView.GetScrollViewWithScrollbar(2);
				if (scrollViewWithScrollbar != null)
				{
					motorcycleMusicSortView.ScrollView = new DragSortScrollView<MotorcycleMusicSortItem, int>(scrollViewWithScrollbar, motorcycleMusicSortView.CreateItem);
					if (motorcycleMusicSortView.OpenParam is IMusicSortViewOpenParams musicSortViewOpenParams)
					{
						motorcycleMusicSortView.OnCallback = musicSortViewOpenParams.OnCallback;
						UniTask val2 = motorcycleMusicSortView.ScrollView.RefreshByDataAsync(musicSortViewOpenParams.MusicList);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_00dc;
					}
					goto IL_00e3;
				}
				goto end_IL_000e;
				IL_00e3:
				if (motorcycleMusicSortView.ScrollView != null)
				{
					motorcycleMusicSortView.ScrollView.OnItemPointerDownCallback = motorcycleMusicSortView.OnDragBeginCallback;
					motorcycleMusicSortView.ScrollView.OnItemPointerUpCallback = motorcycleMusicSortView.OnDragEndCallback;
				}
				goto end_IL_000e;
				IL_00dc:
				val.GetResult();
				goto IL_00e3;
				end_IL_000e:;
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

	private DragSortScrollView<MotorcycleMusicSortItem, int>? ScrollView;

	private Action<List<int>>? OnCallback;

	public MotorcycleMusicSortView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnMotorMusicSortDragCancel, (Action)OnMotorMusicSortDragCancel);
	}

	private void OnMotorMusicSortDragCancel()
	{
		DragSortScrollView<MotorcycleMusicSortItem, int>? scrollView = ScrollView;
		if (scrollView != null && scrollView.IsDragging())
		{
			ScrollView.CancelDrag();
		}
		else
		{
			CloseMe();
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnMotorMusicSortDragCancel, (Action)OnMotorMusicSortDragCancel);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnDragBeginCallback(DragSortGridAbstract<int> item)
	{
		UUIItem? item2 = GetItem(0);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void OnDragEndCallback(DragSortGridAbstract<int> item)
	{
		UUIItem? item2 = GetItem(0);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
	}

	private MotorcycleMusicSortItem CreateItem()
	{
		return new MotorcycleMusicSortItem();
	}

	protected override void OnTick(float delta)
	{
		ScrollView?.Tick(delta);
	}

	protected override void OnAfterTick(float delta)
	{
	}

	protected override void OnBeforeDestroy()
	{
		DragSortScrollView<MotorcycleMusicSortItem, int>? scrollView = ScrollView;
		if (scrollView != null && scrollView.HasChanged())
		{
			OnCallback?.Invoke(ScrollView.GetSortedData());
		}
	}

	private void CloseView()
	{
		CloseMe();
	}
}
