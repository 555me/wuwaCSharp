using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game;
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
	private struct _003CUpdateInteractionAsync_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyScene _003C_003E4__this;

		public int generation;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyScene diceGameAssemblyScene = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					goto IL_00cb;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00c4;
				IL_00c4:
				val.GetResult();
				goto IL_00cb;
				IL_00cb:
				if (generation == diceGameAssemblyScene.Generation && diceGameAssemblyScene.IsReady && ((UnrealObject)diceGameAssemblyScene.ViewRoot).IsValid())
				{
					bool flag = diceGameAssemblyScene.CanInteract();
					bool flag2 = flag && !diceGameAssemblyScene.IsPointerOverUi();
					diceGameAssemblyScene.Preview.SetPreviewInteractionEnabled(flag2);
					long num2 = (flag2 ? diceGameAssemblyScene.HitPreviewSlot() : (-1));
					diceGameAssemblyScene.SetHoveredSlot(num2);
					if (flag)
					{
						diceGameAssemblyScene.UpdateHoverAudio(num2);
					}
					UniTask val2 = UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateInteractionAsync_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_00c4;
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
	private struct _003CWaitCameraBlendAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CustomPromise promise;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<int> val;
				if (num != 0)
				{
					val = UniTask.WhenAny(new UniTask[2]
					{
						promise.Promise,
						UniTaskEx.Delay(2000, true, (PlayerLoopTiming)0, default(CancellationToken), false)
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CWaitCameraBlendAsync_003Ed__40>(ref val, ref this);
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

	private readonly UUIItem ViewRoot;

	private readonly int ViewId;

	private readonly Func<bool> CanInteract;

	private readonly Action<int, int> ShowDiceDetails;

	private readonly UUIButtonComponent? RaycastButton;

	private readonly UUIItem?[] ScreenInputRoots;

	private readonly List<int> DiceIds = new List<int>();

	private ADiceGameAssemblyPreviewActor? Preview;

	private ACameraActor? GeneralCamera;

	private ACameraActor? SelectPlanCamera;

	private ACameraActor? CoreBadgeCamera;

	private EDiceGameAssemblyCameraType? CurrentCameraType;

	private DiceGameAssemblyCameraHandle? BaseCameraHandle;

	private DiceGameAssemblyCameraHandle? OverlayCameraHandle;

	private UiCameraHandleData? BlendTargetHandle;

	private CustomPromise? CameraBlendPromise;

	private int Generation;

	private const long InvalidSlot = -1L;

	private const string HitProxyPrefix = "DieHit_";

	private const string CameraTagGeneral = "CameraGeneral";

	private const string CameraTagSelectPlan = "CameraSelectPlan";

	private const string CameraTagCoreBadge = "CameraCoreBadge";

	private const string CameraBlendName = "1001";

	private const int CameraBlendTimeoutMs = 2000;

	private long PressedSlot = -1L;

	private long HoveredSlot = -1L;

	private long AudibleHoveredSlot = -1L;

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

	internal EDiceGameAssemblyCameraType? CameraType => CurrentCameraType;

	internal int DiceCount => DiceIds.Count;

	internal DiceGameAssemblyScene(UUIItem viewRoot, int viewId, Func<bool> canInteract, Action<int, int> showDiceDetails, UUIButtonComponent? raycastButton, params UUIItem?[] screenInputRoots)
	{
		ViewRoot = viewRoot;
		ViewId = viewId;
		CanInteract = canInteract;
		ShowDiceDetails = showDiceDetails;
		RaycastButton = raycastButton;
		ScreenInputRoots = screenInputRoots;
	}

	internal UniTask InitializeAsync(EDiceGameAssemblyCameraType initialCameraType)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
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
		CacheSceneCameras();
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnCameraHandleSettled);
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandleFail, OnCameraHandleSettled);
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
		ApplyCamera(initialCameraType, blend: false);
		UniTaskExtensions.Forget(UpdateInteractionAsync(generation));
		return UniTask.CompletedTask;
	}

	internal void Refresh(IReadOnlyList<int> diceIds, int emptySlotCount = 0, string? emptyDiceBp = null)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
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
		if (emptySlotCount > 0 && string.IsNullOrWhiteSpace(emptyDiceBp))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGameAssemblyScene] 构筑活动缺少 EmptyDiceBp", new ReadOnlySpan<(string, object)>(("EmptySlotCount", (object)emptySlotCount)));
		}
		else
		{
			for (int i = 0; i < emptySlotCount; i++)
			{
				val.Add(emptyDiceBp);
			}
		}
		HoveredSlot = -1L;
		if (!Preview.RefreshPreview(ref val))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGameAssemblyScene] 原生构筑预览刷新失败", new ReadOnlySpan<(string, object)>(("DiceCount", (object)DiceIds.Count)));
		}
		Preview.SetPreviewInteractionEnabled(CanInteract() && !IsPointerOverUi());
	}

	internal void ApplyCamera(EDiceGameAssemblyCameraType cameraType, bool blend = true)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ApplyCameraAsync(cameraType, blend));
	}

	internal UniTask ApplyCameraAsync(EDiceGameAssemblyCameraType cameraType, bool blend = true)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		CurrentCameraType = cameraType;
		UiCameraModel instance = UiCameraModel.Instance;
		if (!EnsureBaseCameraHandle(instance))
		{
			return CompleteCameraBlend();
		}
		ACameraActor targetCamera = GetTargetCamera(cameraType);
		ACameraActor val = ((targetCamera == BaseCameraHandle.Camera) ? null : targetCamera);
		if (!IsInStack(instance, OverlayCameraHandle))
		{
			OverlayCameraHandle = null;
		}
		if ((val == null) ? (OverlayCameraHandle == null) : (OverlayCameraHandle?.Camera == val))
		{
			UiCameraHandleData uiCameraHandleData = OverlayCameraHandle ?? BaseCameraHandle;
			if (CameraBlendPromise == null || BlendTargetHandle != uiCameraHandleData)
			{
				return UniTask.CompletedTask;
			}
			return WaitCameraBlendAsync(CameraBlendPromise);
		}
		string blendName = (blend ? "1001" : null);
		DiceGameAssemblyCameraHandle diceGameAssemblyCameraHandle = ((val != null) ? new DiceGameAssemblyCameraHandle(val, ViewId) : null);
		UniTask result = (blend ? BeginCameraBlend(diceGameAssemblyCameraHandle ?? BaseCameraHandle) : CompleteCameraBlend());
		if (OverlayCameraHandle != null)
		{
			instance.PopCameraHandle(OverlayCameraHandle, blendName);
		}
		OverlayCameraHandle = ((diceGameAssemblyCameraHandle != null) ? (instance.PushCameraHandle(diceGameAssemblyCameraHandle, blend, playSequence: false, blendName) as DiceGameAssemblyCameraHandle) : null);
		return result;
	}

	private bool EnsureBaseCameraHandle(UiCameraModel model)
	{
		if (IsInStack(model, BaseCameraHandle))
		{
			return true;
		}
		BaseCameraHandle = null;
		OverlayCameraHandle = null;
		ACameraActor targetCamera = GetTargetCamera(EDiceGameAssemblyCameraType.General);
		if (targetCamera == null || !((UnrealObject)targetCamera).IsValid())
		{
			return false;
		}
		BaseCameraHandle = model.PushCameraHandle(new DiceGameAssemblyCameraHandle(targetCamera, ViewId), blend: false, playSequence: false) as DiceGameAssemblyCameraHandle;
		return BaseCameraHandle != null;
	}

	internal void RestoreCameraHandles()
	{
		EDiceGameAssemblyCameraType? currentCameraType = CurrentCameraType;
		if (currentCameraType.HasValue)
		{
			EDiceGameAssemblyCameraType valueOrDefault = currentCameraType.GetValueOrDefault();
			if (!IsInStack(UiCameraModel.Instance, BaseCameraHandle))
			{
				ApplyCamera(valueOrDefault, blend: false);
			}
		}
	}

	private static bool IsInStack(UiCameraModel model, UiCameraHandleData? handle)
	{
		if (handle != null)
		{
			return model.FindHandleDataByHandleId(handle.GetHandleId()) == handle;
		}
		return false;
	}

	private UniTask BeginCameraBlend(UiCameraHandleData target)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		CompleteCameraBlend();
		CustomPromise val = new CustomPromise();
		BlendTargetHandle = target;
		CameraBlendPromise = val;
		return WaitCameraBlendAsync(val);
	}

	[AsyncStateMachine(typeof(_003CWaitCameraBlendAsync_003Ed__40))]
	private static UniTask WaitCameraBlendAsync(CustomPromise promise)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitCameraBlendAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.promise = promise;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitCameraBlendAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCameraHandleSettled(UiCameraHandleData handle)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (handle == BlendTargetHandle)
		{
			CompleteCameraBlend();
		}
	}

	private UniTask CompleteCameraBlend()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise? cameraBlendPromise = CameraBlendPromise;
		CameraBlendPromise = null;
		BlendTargetHandle = null;
		if (cameraBlendPromise != null)
		{
			cameraBlendPromise.SetResult();
		}
		return UniTask.CompletedTask;
	}

	private void CacheSceneCameras()
	{
		object obj = FindSceneCameraByTag("CameraGeneral");
		if (obj == null)
		{
			ADiceGameAssemblyPreviewActor? preview = Preview;
			obj = ((preview != null) ? preview.GetSceneCamera() : null);
		}
		GeneralCamera = (ACameraActor?)obj;
		SelectPlanCamera = FindSceneCameraByTag("CameraSelectPlan");
		CoreBadgeCamera = FindSceneCameraByTag("CameraCoreBadge");
	}

	private ACameraActor? FindSceneCameraByTag(string tag)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ADiceGameAssemblyPreviewActor? preview = Preview;
		if (preview == null || !((UnrealObject)preview).IsValid() || GlobalData.World == null)
		{
			return null;
		}
		Nullable dynamicFName = FNameUtil.GetDynamicFName(tag);
		if (!dynamicFName.HasValue)
		{
			return null;
		}
		TArray<AActor> val = new TArray<AActor>();
		UGameplayStatics.GetAllActorsOfClassWithTag((UObject)(object)GlobalData.World, TSubclassOf<AActor>.op_Implicit(ACameraActor.StaticClass()), dynamicFName.Value, ref val);
		if (val.Num() <= 0)
		{
			return null;
		}
		AActor val2 = val.Get(0);
		return (ACameraActor?)(object)((val2 is ACameraActor) ? val2 : null);
	}

	private ACameraActor? GetTargetCamera(EDiceGameAssemblyCameraType cameraType)
	{
		if (!IsReady)
		{
			return null;
		}
		ACameraActor val = cameraType switch
		{
			EDiceGameAssemblyCameraType.SelectPlan => SelectPlanCamera, 
			EDiceGameAssemblyCameraType.CoreBadge => CoreBadgeCamera, 
			_ => GeneralCamera, 
		};
		if (val != null && ((UnrealObject)val).IsValid())
		{
			return val;
		}
		ACameraActor? generalCamera = GeneralCamera;
		if (generalCamera != null && ((UnrealObject)generalCamera).IsValid())
		{
			return GeneralCamera;
		}
		return Preview.GetSceneCamera();
	}

	private void OnDieClicked(long slotId)
	{
		if (IsReady && CanInteract() && !IsPointerOverUi() && slotId >= 1 && slotId <= DiceIds.Count)
		{
			OpenDieDetails((int)slotId - 1);
		}
	}

	private void OpenDieDetails(int slotIndex)
	{
		AudioSystem.Instance.PostEvent("play_ui_dice_button_click_dice");
		ShowDiceDetails(DiceIds[slotIndex], slotIndex);
	}

	internal bool TryGetDieScreenPosition(int slotIndex, out FVector2D screenPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		screenPosition = new FVector2D();
		USkeletalMeshComponent val = ((IsReady && slotIndex >= 0 && slotIndex < DiceIds.Count) ? ((ADiceGameDiceBoardActor)Preview).GetDieComponent((long)(slotIndex + 1)) : null);
		APlayerController playerController = Global.PlayerController;
		if (val == null || !((UnrealObject)val).IsValid() || playerController == null || !((UnrealObject)playerController).IsValid())
		{
			return false;
		}
		FVectorDouble val2 = ((USceneComponent)val).D_K2_GetComponentLocation();
		return UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val2, ref screenPosition, false);
	}

	internal void ClickDie(int slotIndex)
	{
		if (IsReady && CanInteract() && slotIndex >= 0 && slotIndex < DiceIds.Count)
		{
			OpenDieDetails(slotIndex);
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

	[AsyncStateMachine(typeof(_003CUpdateInteractionAsync_003Ed__53))]
	private UniTask UpdateInteractionAsync(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateInteractionAsync_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateInteractionAsync_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateHoverAudio(long slot)
	{
		if (slot != AudibleHoveredSlot)
		{
			AudibleHoveredSlot = slot;
			if (slot != -1 && !Info.Instance.IsInGamepad())
			{
				AudioSystem.Instance.PostEvent("play_ui_dice_button_cursor_dice");
			}
		}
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
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		(int, FVector2D)? tuple = LguiEventSystemManager.Instance.LguiEventSystemActor?.DispatchingTouch;
		if (tuple.HasValue)
		{
			(int, FVector2D) valueOrDefault = tuple.GetValueOrDefault();
			long num = -1L;
			if (!((ADiceGameDiceBoardActor)Preview).TryHitDieAtScreenPosition(valueOrDefault.Item2, ref num) || num > DiceIds.Count)
			{
				return -1L;
			}
			return num;
		}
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
		if (!name.StartsWith("DieHit_", StringComparison.Ordinal) || !long.TryParse(name.AsSpan("DieHit_".Length), out var result) || result > DiceIds.Count)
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
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Generation++;
		PressedSlot = -1L;
		HoveredSlot = -1L;
		AudibleHoveredSlot = -1L;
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
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnCameraHandleSettled));
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandleFail, (Delegate)new Action<UiCameraHandleData>(OnCameraHandleSettled));
		ReleaseCameraHandles();
		CompleteCameraBlend();
		CurrentCameraType = null;
		GeneralCamera = null;
		SelectPlanCamera = null;
		CoreBadgeCamera = null;
		ADiceGameAssemblyPreviewActor? preview = Preview;
		if (preview != null && ((UnrealObject)preview).IsValid())
		{
			Preview.SetPreviewInteractionEnabled(false);
			((ADiceGameDiceBoardActor)Preview).OnDieClicked.Remove((Action<long>)OnDieClicked);
			((ADiceGameDiceBoardActor)Preview).OnDieDetailsRequested.Remove((Action<long>)OnDieClicked);
		}
		DiceIds.Clear();
		ADiceGameAssemblyPreviewActor? preview2 = Preview;
		if (preview2 != null && ((UnrealObject)preview2).IsValid())
		{
			((AActor)Preview).K2_DestroyActor();
		}
		Preview = null;
	}

	private void ReleaseCameraHandles()
	{
		UiCameraModel instance = UiCameraModel.Instance;
		if (IsInStack(instance, BaseCameraHandle) || IsInStack(instance, OverlayCameraHandle))
		{
			instance.PopCameraHandleByCloseView(ViewId, (instance.CurrentHandle?.GetViewId() != ViewId) ? EUiCameraHandleOperationType.Delete : EUiCameraHandleOperationType.Activate);
		}
		BaseCameraHandle = null;
		OverlayCameraHandle = null;
	}
}
