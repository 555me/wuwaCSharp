using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Input;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisShapeBagGridView : GridProxyAbstract<BlockInstance?>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TetrisShapeBagGridView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisShapeBagGridView tetrisShapeBagGridView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					tetrisShapeBagGridView.Shape = new TetrisShapePanel();
					UniTask val = tetrisShapeBagGridView.Shape.CreateThenShowByActorAsync(((UActorComponent)tetrisShapeBagGridView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				if (tetrisShapeBagGridView.PoolManager != null)
				{
					tetrisShapeBagGridView.Shape.SetPoolManager(tetrisShapeBagGridView.PoolManager);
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

	private TetrisShapePanel? Shape;

	private BlockInstance? Data;

	private int Index = -1;

	private IGridPoolManager? PoolManager;

	private LevelSequencePlayer? ViewSequencePlayer;

	private long DragSessionId;

	private int DragOriginIndex = -1;

	internal Func<TetrisPointerSnapshot, BlockInstance?, long>? OnViewBeginDrag;

	internal Func<long, TetrisPointerSnapshot, bool>? OnViewDrag;

	internal Func<long, TetrisPointerSnapshot, bool>? OnViewEndDrag;

	internal Func<long, ETetrisDragCancelReason, bool>? OnViewCancelDrag;

	internal Action<TetrisPointerSnapshot, BlockInstance?>? OnViewPointerDown;

	internal Action<TetrisPointerSnapshot>? OnViewPointerUp;

	public void SetPoolManager(IGridPoolManager manager)
	{
		PoolManager = manager;
		Shape?.SetPoolManager(manager);
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			button.OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnBeginDrag);
		}
		UUIButtonComponent? button2 = GetButton(0);
		if (button2 != null)
		{
			button2.OnPointerDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnDrag);
		}
		UUIButtonComponent? button3 = GetButton(0);
		if (button3 != null)
		{
			button3.OnPointerEndDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnEndDrag);
		}
		UUIButtonComponent? button4 = GetButton(0);
		if (button4 != null)
		{
			button4.OnPointDownCallBack.Bind((Action)OnPointerDown);
		}
		UUIButtonComponent? button5 = GetButton(0);
		if (button5 != null)
		{
			button5.OnPointUpCallBack.Bind((Action)OnPointerUp);
		}
		UUIButtonComponent? button6 = GetButton(0);
		if (button6 != null)
		{
			button6.OnPointCancelCallBack.Bind((Action)OnPointerUp);
		}
		ViewSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public void PlayRefreshAnimation()
	{
		ViewSequencePlayer.PlayLevelSequenceByName("Refresh");
	}

	public override void Refresh(BlockInstance? data, bool isSelected, int gridIndex)
	{
		Data = data;
		Index = gridIndex;
		Shape.RefreshView(data);
		UpdateDragEnabled();
	}

	private void UpdateDragEnabled()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetRaycastTarget(CanDrag());
		}
	}

	public void SetInteractable(bool interactable)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetRaycastTarget(interactable && CanDrag());
		}
	}

	public void SetShapeVisible(bool isVisible)
	{
		Shape?.SetUiActive(isVisible);
		if (isVisible)
		{
			Shape?.RefreshView(Data);
		}
	}

	public void CancelDrag()
	{
		if (DragSessionId != 0L)
		{
			OnViewCancelDrag?.Invoke(DragSessionId, ETetrisDragCancelReason.Explicit);
		}
	}

	internal void ClearDragRoute(long sessionId)
	{
		if (DragSessionId == sessionId)
		{
			DragSessionId = 0L;
			DragOriginIndex = -1;
		}
	}

	internal void SetDragRoute(long sessionId, int originIndex)
	{
		DragSessionId = sessionId;
		DragOriginIndex = originIndex;
	}

	internal bool TryCreatePointerSnapshot(int pointerId, out TetrisPointerSnapshot pointer, out BlockInstance? shape)
	{
		shape = Data;
		ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(pointerId);
		if (pointerEventData == null)
		{
			pointer = default;
			return false;
		}
		pointer = CreatePointerSnapshot(pointerEventData);
		return true;
	}

	internal bool MatchesNavigationBehavior(ULGUIBehaviour behavior)
	{
		return (object)GetButton(0) == behavior;
	}

	private TetrisPointerSnapshot CreatePointerSnapshot(ULGUIPointerEventData eventData)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		return new TetrisPointerSnapshot(Info.Instance.InputControllerMainType, eventData.pointerID, eventData.mouseButtonType, eventData.pointerPosition, ComponentId, (DragSessionId == 0L) ? Index : DragOriginIndex, eventData.inputType);
	}

	public bool CanDrag()
	{
		return (object)Data != null;
	}

	private bool OnBeginDrag(ULGUIPointerEventData? eventData)
	{
		if (!CanDrag() || eventData == null)
		{
			return false;
		}
		TetrisPointerSnapshot arg = CreatePointerSnapshot(eventData);
		if ((OnViewBeginDrag?.Invoke(arg, Data) ?? 0) == 0L)
		{
			return DragSessionId != 0;
		}
		return true;
	}

	private bool OnDrag(ULGUIPointerEventData? eventData)
	{
		if (DragSessionId == 0L || eventData == null)
		{
			return false;
		}
		TetrisPointerSnapshot arg = CreatePointerSnapshot(eventData);
		return OnViewDrag?.Invoke(DragSessionId, arg) ?? false;
	}

	private bool OnEndDrag(ULGUIPointerEventData? eventData)
	{
		if (DragSessionId == 0L)
		{
			return false;
		}
		if (eventData == null)
		{
			return OnViewCancelDrag?.Invoke(DragSessionId, ETetrisDragCancelReason.MissingPointerPosition) ?? false;
		}
		TetrisPointerSnapshot arg = CreatePointerSnapshot(eventData);
		return OnViewEndDrag?.Invoke(DragSessionId, arg) ?? false;
	}

	private void OnPointerDown()
	{
		if (TryCreatePointerSnapshot(0, out TetrisPointerSnapshot pointer, out BlockInstance shape))
		{
			OnViewPointerDown?.Invoke(pointer, shape);
		}
	}

	private void OnPointerUp()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		if (TryCreatePointerSnapshot(0, out TetrisPointerSnapshot pointer, out BlockInstance _))
		{
			OnViewPointerUp?.Invoke(pointer);
		}
		else if ((int)Info.Instance.InputControllerMainType == 2 && DragSessionId != 0L)
		{
			OnViewCancelDrag?.Invoke(DragSessionId, ETetrisDragCancelReason.MissingPointerPosition);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (DragSessionId != 0L)
		{
			OnViewCancelDrag?.Invoke(DragSessionId, ETetrisDragCancelReason.SourceDestroyed);
		}
		UUIButtonComponent button = GetButton(0);
		if (button != null && ((UnrealObject)button).IsValid())
		{
			((FScriptDelegate)button.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)button.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)button.OnPointerEndDragCallBack).Unbind();
			((FScriptDelegate)button.OnPointDownCallBack).Unbind();
			((FScriptDelegate)button.OnPointUpCallBack).Unbind();
			((FScriptDelegate)button.OnPointCancelCallBack).Unbind();
		}
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
		DragSessionId = 0L;
		DragOriginIndex = -1;
		OnViewBeginDrag = null;
		OnViewDrag = null;
		OnViewEndDrag = null;
		OnViewCancelDrag = null;
		OnViewPointerDown = null;
		OnViewPointerUp = null;
	}
}
