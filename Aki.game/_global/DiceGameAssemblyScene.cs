using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

internal sealed class DiceGameAssemblyScene
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateInteractionAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyScene _003C_003E4__this;

		public int generation;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyScene diceGameAssemblyScene = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					goto IL_00bc;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00b5;
				IL_00b5:
				val.GetResult();
				goto IL_00bc;
				IL_00bc:
				if (generation == diceGameAssemblyScene.Generation && diceGameAssemblyScene.IsReady && ((UnrealObject)diceGameAssemblyScene.ViewRoot).IsValid())
				{
					bool flag = diceGameAssemblyScene.CanInteract() && !diceGameAssemblyScene.IsPointerOverUi();
					diceGameAssemblyScene.Preview.SetPreviewInteractionEnabled(flag);
					diceGameAssemblyScene.SetHoveredSlot(flag ? diceGameAssemblyScene.HitPreviewSlot() : (-1));
					UniTask val2 = UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateInteractionAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00b5;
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

	private readonly UUIItem ViewRoot;

	private readonly int ViewId;

	private readonly Func<bool> CanInteract;

	private readonly Action<int, int> ShowDiceDetails;

	private readonly UUIButtonComponent? RaycastButton;

	private readonly UUIItem?[] ScreenInputRoots;

	private readonly List<int> DiceIds = new List<int>();

	private ADiceGameAssemblyPreviewActor? Preview;

	private DiceGameAssemblyCameraHandle? CameraHandle;

	private int Generation;

	private const long InvalidSlot = -1L;

	private const string HitProxyPrefix = "DieHit_";

	private long PressedSlot = -1L;

	private long HoveredSlot = -1L;

	internal bool IsReady
	{
		get
		{
			ADiceGameAssemblyPreviewActor? preview = Preview;
			if (preview == null)
			{
				return false;
			}
			return ((UnrealObject)preview).IsValid();
		}
	}

	internal DiceGameAssemblyScene(UUIItem viewRoot, int viewId, Func<bool> canInteract, Action<int, int> showDiceDetails, UUIButtonComponent? raycastButton, params UUIItem?[] screenInputRoots)
	{
		ViewRoot = viewRoot;
		ViewId = viewId;
		CanInteract = canInteract;
		ShowDiceDetails = showDiceDetails;
		RaycastButton = raycastButton;
		ScreenInputRoots = screenInputRoots;
	}

	internal UniTask InitializeAsync()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		Release();
		int generation = Generation;
		Preview = ADiceGameAssemblyPreviewActor.CreatePreview((UObject)(object)GlobalData.World);
		ADiceGameAssemblyPreviewActor? preview = Preview;
		if (preview == null || !((UnrealObject)preview).IsValid())
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGameAssemblyScene] 构筑场景未准备完成，相机或棋盘锚点不存在", default(ReadOnlySpan<(string, object)>));
			return UniTask.CompletedTask;
		}
		((ADiceGameDiceBoardActor)Preview).OnDieClicked.Add((Action<long>)OnDieClicked);
		((ADiceGameDiceBoardActor)Preview).OnDieDetailsRequested.Add((Action<long>)OnDieClicked);
		UUIButtonComponent? raycastButton = RaycastButton;
		if (raycastButton != null)
		{
			raycastButton.OnPointDownCallBack.Bind((Action)OnPointerPressed);
		}
		UUIButtonComponent? raycastButton2 = RaycastButton;
		if (raycastButton2 != null)
		{
			raycastButton2.OnPointCancelCallBack.Bind((Action)OnPointerCancelled);
		}
		ApplyCamera();
		UniTaskExtensions.Forget(UpdateInteractionAsync(generation));
		return UniTask.CompletedTask;
	}

	internal void Refresh(IReadOnlyList<int> diceIds)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsReady)
		{
			return;
		}
		TArray<string> val = new TArray<string>();
		DiceIds.Clear();
		foreach (int diceId in diceIds)
		{
			DiceIds.Add(diceId);
			Nullable dice = DiceGameConfig.Instance.GetDice(diceId);
			object obj;
			if (!dice.HasValue)
			{
				obj = null;
			}
			else
			{
				DiceGameDice valueOrDefault = dice.GetValueOrDefault();
				obj = valueOrDefault.DiceBP;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			string text = (string)obj;
			if (string.IsNullOrWhiteSpace(text))
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGameAssemblyScene] 构筑骰子缺少 DiceBP", new ReadOnlySpan<(string, object)>(("ConfId", (object)diceId)));
			}
			val.Add(text);
		}
		HoveredSlot = -1L;
		if (!Preview.RefreshPreview(ref val))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGameAssemblyScene] 原生构筑预览刷新失败", new ReadOnlySpan<(string, object)>(("DiceCount", (object)DiceIds.Count)));
		}
		Preview.SetPreviewInteractionEnabled(CanInteract() && !IsPointerOverUi());
	}

	internal void ApplyCamera()
	{
		ADiceGameAssemblyPreviewActor? preview = Preview;
		ACameraActor val = ((preview != null && ((UnrealObject)preview).IsValid()) ? Preview.GetSceneCamera() : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			UiCameraModel instance = UiCameraModel.Instance;
			if (CameraHandle == null)
			{
				CameraHandle = new DiceGameAssemblyCameraHandle(val, ViewId);
				EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnCameraActivated);
			}
			if (instance.FindHandleDataByHandleId(CameraHandle.GetHandleId()) != CameraHandle)
			{
				instance.PushCameraHandle(CameraHandle, blend: false, playSequence: false);
			}
			if (instance.CurrentHandle == CameraHandle)
			{
				UseSceneCamera();
			}
		}
	}

	private void OnCameraActivated(UiCameraHandleData handle)
	{
		if (handle == CameraHandle && IsReady)
		{
			UseSceneCamera();
		}
	}

	private void UseSceneCamera()
	{
		ADiceGameAssemblyPreviewActor? preview = Preview;
		ACameraActor val = ((preview != null && ((UnrealObject)preview).IsValid()) ? Preview.GetSceneCamera() : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			CameraController.Instance.SetViewTarget((AActor?)(object)val, "DiceGameAssemblyView.SceneCamera", 0f, (EViewTargetBlendFunction)0);
		}
	}

	private void OnDieClicked(long slotId)
	{
		if (IsReady && CanInteract() && !IsPointerOverUi() && slotId >= 1 && slotId <= DiceIds.Count)
		{
			int num = (int)slotId - 1;
			ShowDiceDetails(DiceIds[num], num);
		}
	}

	internal void ApplyDiceSelection(bool selectAll, int selectedSlotIndex = -1, int selectedDiceId = 0)
	{
		if (IsReady)
		{
			for (int i = 0; i < DiceIds.Count; i++)
			{
				bool flag = selectAll || i == selectedSlotIndex || (selectedDiceId > 0 && DiceIds[i] == selectedDiceId);
				((ADiceGameDiceBoardActor)Preview).SetDieSelected((long)(i + 1), flag);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CUpdateInteractionAsync_003Ed__24))]
	private UniTask UpdateInteractionAsync(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateInteractionAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateInteractionAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetHoveredSlot(long slot)
	{
		if (slot != HoveredSlot)
		{
			HoveredSlot = slot;
			Preview.SetPreviewHoveredDie(slot);
		}
	}

	private void OnPointerPressed()
	{
		PressedSlot = ((IsReady && CanInteract()) ? HitPreviewSlot() : (-1));
	}

	private void OnPointerCancelled()
	{
		PressedSlot = -1L;
	}

	internal bool OnPointerClicked()
	{
		long pressedSlot = PressedSlot;
		PressedSlot = -1L;
		long num = (IsReady ? HitPreviewSlot() : (-1));
		if (pressedSlot != -1 && num == pressedSlot)
		{
			OnDieClicked(pressedSlot);
		}
		return num != -1;
	}

	private long HitPreviewSlot()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		APlayerController playerController = Global.PlayerController;
		FHitResult val = new FHitResult();
		if (playerController == null || !((UnrealObject)playerController).IsValid() || !playerController.GetHitResultUnderCursorByChannel(TEnumAsByte<ETraceTypeQuery>.op_Implicit(UKuroStaticLibrary.ConvertToTraceType((ECollisionChannel)3)), false, ref val))
		{
			return -1L;
		}
		UPrimitiveComponent val2 = ((val != null) ? val.Component.Get() : null);
		if (val2 == null || !((UnrealObject)val2).IsValid() || (object)((UActorComponent)val2).GetOwner() != Preview)
		{
			return -1L;
		}
		string name = ((UnrealUObject)val2).GetName();
		if (!name.StartsWith("DieHit_", StringComparison.Ordinal) || !long.TryParse(name.AsSpan("DieHit_".Length), out var result))
		{
			return -1L;
		}
		return result;
	}

	private bool IsPointerOverUi()
	{
		ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
		if (pointerEventData == null || !((UnrealObject)pointerEventData).IsValid())
		{
			return false;
		}
		if (!IsUiInputComponent(pointerEventData.enterComponent))
		{
			if (pointerEventData.nowIsTriggerPressed)
			{
				return IsUiInputComponent(pointerEventData.pressComponent);
			}
			return false;
		}
		return true;
	}

	private bool IsUiInputComponent(USceneComponent? component)
	{
		bool flag = false;
		USceneComponent val = component;
		while (val != null && ((UnrealObject)val).IsValid())
		{
			UUIItem[] screenInputRoots = ScreenInputRoots;
			foreach (UUIItem val2 in screenInputRoots)
			{
				if (val2 != null && ((UnrealObject)val2).IsValid() && (object)val == val2)
				{
					return true;
				}
			}
			if ((object)val == ViewRoot)
			{
				flag = true;
			}
			val = val.GetAttachParent();
		}
		if (component is UUIItem)
		{
			return !flag;
		}
		return false;
	}

	internal void Release()
	{
		Generation++;
		PressedSlot = -1L;
		HoveredSlot = -1L;
		UUIButtonComponent? raycastButton = RaycastButton;
		if (raycastButton != null)
		{
			((FScriptDelegate)raycastButton.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? raycastButton2 = RaycastButton;
		if (raycastButton2 != null)
		{
			((FScriptDelegate)raycastButton2.OnPointCancelCallBack).Unbind();
		}
		if (CameraHandle != null)
		{
			EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnCameraActivated));
			UiCameraModel instance = UiCameraModel.Instance;
			if (instance.FindHandleDataByHandleId(CameraHandle.GetHandleId()) == CameraHandle)
			{
				instance.PopCameraHandleByCloseView(ViewId, (instance.CurrentHandle != CameraHandle) ? EUiCameraHandleOperationType.Delete : EUiCameraHandleOperationType.Activate);
			}
			CameraHandle = null;
			ADiceGameAssemblyPreviewActor? preview = Preview;
			ACameraActor val = ((preview != null && ((UnrealObject)preview).IsValid()) ? Preview.GetSceneCamera() : null);
			if (val != null && (object)CameraModel.Instance.MainModel.CurrentCameraActor == val && instance.CurrentHandle != null)
			{
				UiCamera? camera = instance.Camera;
				if (camera != null && camera.IsEntered)
				{
					CameraController.Instance.SetViewTarget((AActor?)(object)instance.Camera.GetCameraActor(), "DiceGameAssemblyView.RestoreCamera", 0f, (EViewTargetBlendFunction)0);
				}
			}
		}
		ADiceGameAssemblyPreviewActor? preview2 = Preview;
		if (preview2 != null && ((UnrealObject)preview2).IsValid())
		{
			Preview.SetPreviewInteractionEnabled(false);
			((ADiceGameDiceBoardActor)Preview).OnDieClicked.Remove((Action<long>)OnDieClicked);
			((ADiceGameDiceBoardActor)Preview).OnDieDetailsRequested.Remove((Action<long>)OnDieClicked);
		}
		DiceIds.Clear();
		ADiceGameAssemblyPreviewActor? preview3 = Preview;
		if (preview3 != null && ((UnrealObject)preview3).IsValid())
		{
			((AActor)Preview).K2_DestroyActor();
		}
		Preview = null;
	}
}
