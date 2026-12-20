using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LordGymFourthLittleLoadingView : UiViewBase, IUiViewCameraBehavior
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHandlePostLoadSceneAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isSceneLoad;

		public LordGymFourthLittleLoadingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymFourthLittleLoadingView lordGymFourthLittleLoadingView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (isSceneLoad)
					{
						LordGymModel.Instance.EnterLordGymFourthBossScene();
					}
					lordGymFourthLittleLoadingView.PreviewCameraHandle = UiCameraModel.Instance.PushCameraHandleByOpenView(EUiViewName.LordGymFourthBossSelectView, lordGymFourthLittleLoadingView.GetViewId(), EUiCameraHandleOperationType.Activate);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandlePostLoadSceneAsync_003Ed__15>(ref val, ref this);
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymFourthLittleLoadingView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymFourthLittleLoadingView lordGymFourthLittleLoadingView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0072;
				}
				if (lordGymFourthLittleLoadingView.SyncStopPromise != null)
				{
					val = lordGymFourthLittleLoadingView.SyncStopPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnPlayingCloseSequenceAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0072;
				}
				goto end_IL_000e;
				IL_0072:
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

	private const string BossStartSequenceEvent = "StartZEnter";

	private bool IsAdvancing;

	private bool IsOpeningBossView;

	private bool TransitionCancelled;

	private CustomPromise<bool>? SyncStopPromise;

	private UiCameraHandleData? PreviewCameraHandle;

	public LordGymFourthLittleLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStartImplementImplement()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		}
		UiViewSequence.CloseSequenceName = string.Empty;
	}

	protected override void OnBeforeShow()
	{
		GameAudioController.Instance.UpdateLoadingType(ELoadingPerform.Loading);
	}

	protected override void OnAfterShow()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (!IsAdvancing && !TransitionCancelled && !WaitToDestroy && !IsPendingDestroy)
		{
			IsAdvancing = true;
			SyncStopPromise = new CustomPromise<bool>();
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(UiViewSequence.PlaySequenceAsync("Sync", SyncStopPromise, blockClick: true), (Action)OnSyncSequenceFinished));
		}
	}

	protected override void OnBeforeHide()
	{
		GameAudioController.Instance.UpdateLoadingType(null);
		if (!IsOpeningBossView)
		{
			TransitionCancelled = true;
			UiViewSequence?.StopSequenceByKey("Sync");
			SyncStopPromise?.SetResult(false);
		}
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__11))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		TransitionCancelled = true;
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		SyncStopPromise?.SetResult(false);
		CleanupPreviewCameraHandle();
	}

	protected override void OnHandleLoadScene()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (!UiSceneManager.Instance.HasLordSkeletalHandle())
		{
			UiSceneManager.Instance.InitLordSkeletalHandle();
		}
		int initialLordEntranceId = GetInitialLordEntranceId();
		if (initialLordEntranceId > 0)
		{
			LordGymController.Instance.CreateLordModelByEntranceId();
			LordGymController.Instance.LoadLordModelByEntranceIdFourth(initialLordEntranceId, autoPlayMaterialAnimation: true, playBossAudio: true);
			LordGymModel.Instance.PreloadFourthSceneEffect(initialLordEntranceId);
		}
	}

	private int GetInitialLordEntranceId()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigLordGymEntranceSetById.GetConfig((OpenParam as LordGymLordEntranceSelectViewParam)?.EntranceSetId ?? 0, true);
		if (!config.HasValue)
		{
			return 0;
		}
		LordGymEntranceSet value = config.Value;
		int lordEntranceListLength = value.LordEntranceListLength;
		if (lordEntranceListLength == 0)
		{
			return 0;
		}
		LordGymModel instance = LordGymModel.Instance;
		int num = 0;
		int num2 = 0;
		if (instance.EntranceEntityId > 0 && UiSceneManager.Instance.HasLordSkeletalHandle())
		{
			num2 = instance.EntranceEntityId;
			num = -1;
			for (int i = 0; i < lordEntranceListLength; i++)
			{
				value = config.Value;
				if (value.LordEntranceList(i) == num2)
				{
					num = i;
					break;
				}
			}
		}
		else
		{
			num2 = instance.LastChallengeLordEntranceId;
			if (num2 > 0)
			{
				num = -1;
				for (int j = 0; j < lordEntranceListLength; j++)
				{
					value = config.Value;
					if (value.LordEntranceList(j) == num2)
					{
						num = j;
						break;
					}
				}
			}
		}
		num = ((num >= 0) ? num : 0);
		value = config.Value;
		return value.LordEntranceList(num);
	}

	[AsyncStateMachine(typeof(_003COnHandlePostLoadSceneAsync_003Ed__15))]
	protected override UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePostLoadSceneAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isSceneLoad = isSceneLoad;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePostLoadSceneAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (eventName == "StartZEnter" && IsAdvancing)
		{
			OpenBossSelectView();
		}
	}

	private void OnSyncSequenceFinished()
	{
		if (!IsOpeningBossView && !TransitionCancelled && IsShowOrShowing)
		{
			OpenBossSelectView();
		}
	}

	private void OpenBossSelectView()
	{
		if (!IsOpeningBossView && !TransitionCancelled && IsShowOrShowing && !WaitToDestroy && !IsPendingDestroy)
		{
			IsOpeningBossView = true;
			LordGymModel.Instance.PlayFourthSceneEffect(GetInitialLordEntranceId());
			CloseAndOpenBossSelectView();
		}
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		if (PreviewCameraHandle == null)
		{
			return;
		}
		UiCameraHandleData previewCameraHandle = PreviewCameraHandle;
		PreviewCameraHandle = null;
		if (nextViewName == EUiViewName.LordGymFourthBossSelectView)
		{
			UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.LordGymFourthBossSelectView);
			if (viewByName != null)
			{
				previewCameraHandle.SetViewId(viewByName.GetViewId());
				return;
			}
		}
		UiCameraController.Instance.PopCameraHandleByCloseView(EUiViewName.LordGymFourthBossSelectView, nextViewName, closeViewId, operationType);
	}

	private void CleanupPreviewCameraHandle()
	{
		if (PreviewCameraHandle != null)
		{
			UiCameraHandleData previewCameraHandle = PreviewCameraHandle;
			PreviewCameraHandle = null;
			if (previewCameraHandle.GetViewId() == GetViewId())
			{
				EUiCameraHandleOperationType operationType = ((UiCameraModel.Instance.CurrentHandle != previewCameraHandle) ? EUiCameraHandleOperationType.Delete : EUiCameraHandleOperationType.Activate);
				UiCameraModel.Instance.PopCameraHandleByCloseView(GetViewId(), operationType);
			}
		}
	}

	private void CloseAndOpenBossSelectView()
	{
		LordGymLordEntranceSelectViewParam param = OpenParam as LordGymLordEntranceSelectViewParam;
		UiManager.Instance.CloseAndOpenView(EUiViewName.LordGymFourthLittleLoadingView, EUiViewName.LordGymFourthBossSelectView, param);
	}
}
