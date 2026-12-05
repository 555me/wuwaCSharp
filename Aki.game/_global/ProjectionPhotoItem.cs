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

public class ProjectionPhotoItem(string? photoPath) : UiPanelBase
{
	private enum EViewComponent
	{
		Root,
		TexPhoto,
		PnlDisable,
		PnlGrayState
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ProjectionPhotoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ProjectionPhotoItem projectionPhotoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					((UiPanelBase)projectionPhotoItem).OnBeforeStartAsync();
					projectionPhotoItem.ButtonRoot = projectionPhotoItem.GetButton(0);
					projectionPhotoItem.PhotoTexture = projectionPhotoItem.GetTexture(1);
					projectionPhotoItem.DisableItem = projectionPhotoItem.GetItem(2);
					projectionPhotoItem.GrayItem = projectionPhotoItem.GetItem(3);
					projectionPhotoItem.DisableItem.SetUIActive(projectionPhotoItem.IsDisable);
					projectionPhotoItem.GrayItem.SetUIActive(projectionPhotoItem.IsDisable);
					UniTask val = projectionPhotoItem.SetPhoto(projectionPhotoItem.photoPath);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
	private struct _003CSetPhoto_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string photoPath;

		public ProjectionPhotoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected Obj, but got Unknown
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ProjectionPhotoItem projectionPhotoItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b6;
				}
				if (photoPath != null)
				{
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					projectionPhotoItem.SetTextureByPath(photoPath, projectionPhotoItem.PhotoTexture, null, (bool _) =>
					{
						tcs.TrySetResult();
					});
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetPhoto_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00b6;
				}
				goto end_IL_000e;
				IL_00b6:
				val.GetResult();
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

	private UUIButtonComponent? ButtonRoot;

	protected UUITexture? PhotoTexture;

	private UUIItem? DisableItem;

	private UUIItem? GrayItem;

	private ProjectionPhotoDragItem? DragItem;

	private bool IsDisable;

	private bool IsHidden = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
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
		ButtonRoot.OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnPointerBeginDrag);
		ButtonRoot.OnPointerDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnPointerDrag);
		ButtonRoot.OnPointerEndDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnPointerEndDrag);
		ButtonRoot.OnPointDownCallBack.Bind((Action)OnPointDown);
		ButtonRoot.OnPointUpCallBack.Bind((Action)OnPointUp);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)ButtonRoot.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)ButtonRoot.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)ButtonRoot.OnPointerEndDragCallBack).Unbind();
		((FScriptDelegate)ButtonRoot.OnPointDownCallBack).Unbind();
		((FScriptDelegate)ButtonRoot.OnPointUpCallBack).Unbind();
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		SetHidden(IsHidden);
		UUIButtonComponent? buttonRoot = ButtonRoot;
		if (buttonRoot != null)
		{
			((UUISelectableComponent)buttonRoot).SetSelfInteractive(!IsDisable);
		}
		UUIItem? grayItem = GrayItem;
		if (grayItem != null)
		{
			grayItem.SetUIActive(IsDisable);
		}
	}

	public void SetDisable(bool isDisable)
	{
		IsDisable = isDisable;
		UUIItem? grayItem = GrayItem;
		if (grayItem != null)
		{
			grayItem.SetUIActive(isDisable);
		}
		UUIItem? disableItem = DisableItem;
		if (disableItem != null)
		{
			disableItem.SetUIActive(IsDisable);
		}
		UUIButtonComponent? buttonRoot = ButtonRoot;
		if (buttonRoot != null)
		{
			((UUISelectableComponent)buttonRoot).SetSelfInteractive(!isDisable);
		}
	}

	public void SetHidden(bool isHidden)
	{
		IsHidden = isHidden;
		RootItem.SetUIActive(!isHidden);
	}

	[AsyncStateMachine(typeof(_003CSetPhoto_003Ed__17))]
	public UniTask SetPhoto(string? photoPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetPhoto_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.photoPath = photoPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetPhoto_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool OnPointerBeginDrag(ULGUIPointerEventData? eventData)
	{
		if (IsDisable || DragItem == null || eventData == null)
		{
			return false;
		}
		DragItem.StartDrag(this, ((UUITextureBase)PhotoTexture).GetTexture());
		return true;
	}

	private bool OnPointerDrag(ULGUIPointerEventData? eventData)
	{
		if (IsDisable || DragItem == null || eventData == null)
		{
			return false;
		}
		DragItem.UpdateDrag();
		return true;
	}

	private bool OnPointerEndDrag(ULGUIPointerEventData? eventData)
	{
		if (IsDisable || DragItem == null)
		{
			return false;
		}
		DragItem.StopDrag();
		return true;
	}

	public void SetDragItem(ProjectionPhotoDragItem dragItem)
	{
		DragItem = dragItem;
	}

	private void OnPointDown()
	{
		EventSystem.Instance.Emit(EEventName.OnProjectionPhotoItemPointDown);
	}

	private void OnPointUp()
	{
		EventSystem.Instance.Emit(EEventName.OnProjectionPhotoItemPointUp);
	}
}
