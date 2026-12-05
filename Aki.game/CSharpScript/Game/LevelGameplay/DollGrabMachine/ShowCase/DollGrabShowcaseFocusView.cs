using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Common.DollMachine;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.ShowCase;

public class DollGrabShowcaseFocusView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCaption_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabShowcaseFocusView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabShowcaseFocusView dollGrabShowcaseFocusView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dollGrabShowcaseFocusView.CaptionItem = new PopupCaptionItem();
					UniTask val = dollGrabShowcaseFocusView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)dollGrabShowcaseFocusView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaption_003Ed__17>(ref val2, ref this);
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
				dollGrabShowcaseFocusView.CaptionItem.SetCloseCallBack(dollGrabShowcaseFocusView.CloseClick);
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
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabShowcaseFocusView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabShowcaseFocusView dollGrabShowcaseFocusView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				if (dollGrabShowcaseFocusView.IsFirstShow)
				{
					dollGrabShowcaseFocusView.IsFirstShow = false;
					dollGrabShowcaseFocusView.PlayDollIdleAnimation();
					UniTask val2 = DollGrabShowcaseController.Instance.OpenFocusViewCamera(dollGrabShowcaseFocusView.Data.ViewCameraInfo);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0089;
				}
				goto end_IL_000e;
				IL_0089:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabShowcaseFocusView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabShowcaseFocusView dollGrabShowcaseFocusView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dollGrabShowcaseFocusView.Data = dollGrabShowcaseFocusView.OpenParam as DollItemInfo;
					UniTask val = dollGrabShowcaseFocusView.InitCaption();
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
				dollGrabShowcaseFocusView.SetArrowActive(isActive: true);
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

	protected readonly Rotator OriginalRotation = Rotator.Create();

	protected readonly Rotator LastRotation = Rotator.Create();

	protected readonly Vector2D LastPosition = Vector2D.Create();

	protected readonly Vector2D CurPosition = Vector2D.Create();

	protected readonly Vector2D DeltaPosition = Vector2D.Create();

	protected DollItemInfo? Data;

	private PopupCaptionItem? CaptionItem;

	private bool IsFirstShow = true;

	private bool IsArrowActive = true;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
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
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (Data?.DollShowCaseActor != null)
		{
			Rotator originalRotation = OriginalRotation;
			FRotator val = ((AActor)Data.DollShowCaseActor).K2_GetActorRotation();
			originalRotation.DeepCopy(ref val);
			LastRotation.DeepCopy(OriginalRotation);
		}
		UUIDraggableComponent? draggable = GetDraggable(0);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDrag);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDrag);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDrag);
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__13))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerRoleTurn, OnInputUiTurn);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.NavigationTriggerRoleTurn, (Delegate)new Action<float>(OnInputUiTurn));
	}

	protected override void OnBeforeDestroy()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		StopDollIdleAnimation();
		DollGrabShowcaseController.Instance.OpenAllViewCamera();
		DollItemInfo? data = Data;
		if (data != null)
		{
			BP_DollShowCaseActor_C? dollShowCaseActor = data.DollShowCaseActor;
			if (dollShowCaseActor != null)
			{
				((AActor)dollShowCaseActor).K2_SetActorRotation(OriginalRotation.ToUeRotator(), false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitCaption_003Ed__17))]
	private UniTask InitCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaption_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaption_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void SetArrowActive(bool isActive)
	{
		if (IsArrowActive != isActive)
		{
			IsArrowActive = isActive;
			GetItem(2).SetUIActive(isActive);
			GetItem(3).SetUIActive(isActive);
		}
	}

	protected void PlayDollIdleAnimation()
	{
		if (Data.IsCollectComplete() && !string.IsNullOrEmpty(Data.DollIdleAnimPath))
		{
			USkeletalMeshComponent skeletalMesh = Data.DollShowCaseActor.SkeletalMesh;
			if (skeletalMesh != null)
			{
				skeletalMesh.Play(true);
			}
		}
	}

	protected void StopDollIdleAnimation()
	{
		USkeletalMeshComponent skeletalMesh = Data.DollShowCaseActor.SkeletalMesh;
		if (skeletalMesh != null)
		{
			skeletalMesh.Stop();
			skeletalMesh.SetPosition(0f, false);
		}
	}

	private void OnPointerBeginDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null)
		{
			FVector pointerPosition = eventData.pointerPosition;
			LguiUtil.Instance.ConvertPointerPositionToLguiPosition(pointerPosition, LastPosition);
			SetArrowActive(isActive: false);
		}
	}

	private void OnPointerDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (eventData == null)
		{
			return;
		}
		FVector pointerPosition = eventData.pointerPosition;
		LguiUtil.Instance.ConvertPointerPositionToLguiPosition(pointerPosition, CurPosition);
		CurPosition.Subtraction(LastPosition, DeltaPosition);
		LastPosition.DeepCopy(CurPosition);
		if (DeltaPosition.X == 0.0)
		{
			return;
		}
		Rotator lastRotation = LastRotation;
		lastRotation.Yaw -= (float)DeltaPosition.X;
		DollItemInfo? data = Data;
		if (data != null)
		{
			BP_DollShowCaseActor_C? dollShowCaseActor = data.DollShowCaseActor;
			if (dollShowCaseActor != null)
			{
				((AActor)dollShowCaseActor).K2_SetActorRotation(LastRotation.ToUeRotator(), false);
			}
		}
	}

	private void OnPointerEndDrag(ULGUIPointerEventData? eventData)
	{
		if (eventData != null)
		{
			SetArrowActive(isActive: true);
		}
	}

	private void CloseClick()
	{
		CloseMe();
	}

	private void OnInputUiTurn(float value)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInGamepad())
		{
			return;
		}
		if (value == 0f)
		{
			SetArrowActive(isActive: true);
			return;
		}
		SetArrowActive(isActive: false);
		Rotator lastRotation = LastRotation;
		lastRotation.Yaw -= value * 4f;
		DollItemInfo? data = Data;
		if (data != null)
		{
			BP_DollShowCaseActor_C? dollShowCaseActor = data.DollShowCaseActor;
			if (dollShowCaseActor != null)
			{
				((AActor)dollShowCaseActor).K2_SetActorRotation(LastRotation.ToUeRotator(), false);
			}
		}
	}
}
