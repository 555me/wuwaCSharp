using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraSequenceComponent : UiCameraComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBindBlackScreen_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiCameraSequenceComponent _003C_003E4__this;

		public int operationId;

		public ALevelSequenceActor sequenceActor;

		private UiCameraSequenceBlackScreenView _003CblackScreenView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiCameraSequenceComponent uiCameraSequenceComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CblackScreenView_003E5__2 = uiCameraSequenceComponent.BlackScreenView;
					if (_003CblackScreenView_003E5__2 != null)
					{
						goto IL_00ba;
					}
					UUIItem layerRootUiItem = UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pop);
					_003CblackScreenView_003E5__2 = new UiCameraSequenceBlackScreenView();
					uiCameraSequenceComponent.BlackScreenView = _003CblackScreenView_003E5__2;
					UniTask val = _003CblackScreenView_003E5__2.CreateThenShowByResourceIdAsync("UiView_BlackScreen_Prefab", layerRootUiItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBindBlackScreen_003Ed__28>(ref val2, ref this);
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
				goto IL_00ba;
				IL_00ba:
				if (operationId != uiCameraSequenceComponent.SequenceOperationId || uiCameraSequenceComponent.SequenceActor != sequenceActor || uiCameraSequenceComponent.BlackScreenView != _003CblackScreenView_003E5__2)
				{
					_003CblackScreenView_003E5__2.Destroy();
					if (uiCameraSequenceComponent.BlackScreenView == _003CblackScreenView_003E5__2)
					{
						uiCameraSequenceComponent.BlackScreenView = null;
					}
				}
				else if (((UnrealObject)sequenceActor).IsValid())
				{
					sequenceActor.AddBindingByTag(BlackTextureBindingTag, _003CblackScreenView_003E5__2.GetBlackScreenTextureActor(), false, false);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CblackScreenView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CblackScreenView_003E5__2 = null;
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

	private static readonly FName UiCameraBindingTag = new FName("UiCamera");

	private static readonly FName FightCameraBindingTag = new FName("FightCamera");

	private static readonly FName BlackTextureBindingTag = new FName("BlackTexture");

	private ALevelSequenceActor? SequenceActor;

	private UDefaultLevelSequenceInstanceData? InstanceData;

	private Action<bool>? FinishedCallback;

	private Action? EventCallback;

	private string EventName = string.Empty;

	private int LoadHandleId;

	private int SequenceOperationId;

	private UiCameraSequenceBlackScreenView? BlackScreenView;

	public bool IsPlaying
	{
		get
		{
			if (LoadHandleId == 0)
			{
				return SequenceActor != null;
			}
			return true;
		}
	}

	public bool PlaySequence(TSoftObjectPtr<ULevelSequence> sequence, float playRate, bool reverse, AActor? originActor = null, Action<bool>? onFinished = null, Action? onStarted = null)
	{
		return LoadAndPlay(sequence, playRate, reverse, originActor, onFinished, onStarted);
	}

	public void Pause()
	{
		ALevelSequenceActor? sequenceActor = SequenceActor;
		if (sequenceActor != null)
		{
			ULevelSequencePlayer sequencePlayer = sequenceActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).Pause();
			}
		}
	}

	public void Continue()
	{
		ALevelSequenceActor? sequenceActor = SequenceActor;
		if (sequenceActor != null)
		{
			ULevelSequencePlayer sequencePlayer = sequenceActor.SequencePlayer;
			if (((sequencePlayer != null) ? new bool?(((UMovieSceneSequencePlayer)sequencePlayer).IsPaused()) : ((bool?)null)) == true)
			{
				((UMovieSceneSequencePlayer)SequenceActor.SequencePlayer).Play();
			}
		}
	}

	public void SetTransformOrigin(FTransformDouble transform)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (SequenceActor != null && InstanceData != null)
		{
			SequenceActor.bOverrideInstanceData = true;
			InstanceData.TransformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(transform);
		}
	}

	public void SetTransformOriginActor(AActor? actor)
	{
		if (SequenceActor != null && InstanceData != null && actor != null)
		{
			SequenceActor.bOverrideInstanceData = true;
			InstanceData.TransformOriginActor = actor;
		}
	}

	public void AddEvent(string eventName, Action callback)
	{
		EventName = eventName;
		EventCallback = callback;
	}

	public void ExecuteEvent(string eventName)
	{
		if (EventName == eventName)
		{
			EventCallback?.Invoke();
		}
	}

	public void StopSequence(bool notifyInterrupted = true)
	{
		SequenceOperationId++;
		Action<bool>? obj = (notifyInterrupted ? FinishedCallback : null);
		FinishedCallback = null;
		DestroySequence();
		obj?.Invoke(obj: false);
	}

	public override void Clear()
	{
		StopSequence(notifyInterrupted: false);
	}

	private bool LoadAndPlay(TSoftObjectPtr<ULevelSequence> sequence, float playRate, bool reverse, AActor? originActor, Action<bool>? onFinished, Action? onStarted)
	{
		TSoftObjectPtr<UObject> val = new TSoftObjectPtr<UObject>((FSoftObjectPtr)(object)sequence);
		if (!UKismetSystemLibrary.IsValidSoftObjectReference(ref val))
		{
			return false;
		}
		StopSequence();
		int operationId = ++SequenceOperationId;
		FinishedCallback = onFinished;
		LoadHandleId = ResourceSystem.Instance.LoadAsync<ULevelSequence>(((FSoftObjectPtr)sequence).ToAssetPathName(), (Action<ULevelSequence, string>)((ULevelSequence? levelSequence, string _) =>
		{
			if (operationId == SequenceOperationId)
			{
				LoadHandleId = 0;
				if (levelSequence == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Sequence", ((FSoftObjectPtr)sequence).ToAssetPathName());
					buffer[1] = ("OperationId", operationId);
					instance.Warn((ELogModule)67, (ELogAuthor)59, "Ui相机Sequence加载失败", (ReadOnlySpan<(string, object)>)buffer);
					Finish(completed: false);
				}
				else
				{
					Play(levelSequence, playRate, reverse, originActor, operationId, onStarted);
				}
			}
		}), 100, "Ui.UiCamera");
		return true;
	}

	private void Play(ULevelSequence sequence, float playRate, bool reverse, AActor? originActor, int operationId, Action? onStarted)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		ULevelSequencePlayer.CreateLevelSequencePlayer((UObject)(object)GlobalData.World, sequence, new FMovieSceneSequencePlaybackSettings(), ref SequenceActor);
		ALevelSequenceActor? sequenceActor = SequenceActor;
		if (((sequenceActor != null) ? sequenceActor.SequencePlayer : null) == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Sequence", ((UnrealUObject)sequence).GetName());
			buffer[1] = ("OperationId", operationId);
			instance.Warn((ELogModule)67, (ELogAuthor)59, "Ui相机SequencePlayer创建失败", (ReadOnlySpan<(string, object)>)buffer);
			Finish(completed: false);
			return;
		}
		SequenceActor.SetSequence(sequence);
		((AActor)SequenceActor).SetTickableWhenPaused(true);
		UObject defaultInstanceData = SequenceActor.DefaultInstanceData;
		InstanceData = (UDefaultLevelSequenceInstanceData?)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
		SetTransformOriginActor(originActor);
		BindCameras(sequence, operationId);
		ULevelSequencePlayer sequencePlayer = SequenceActor.SequencePlayer;
		((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(playRate);
		((UMovieSceneSequencePlayer)sequencePlayer).OnFinished.Add((Action)OnFinished);
		if (reverse)
		{
			((UMovieSceneSequencePlayer)sequencePlayer).PlayReverse();
		}
		else
		{
			((UMovieSceneSequencePlayer)sequencePlayer).Play();
		}
		onStarted?.Invoke();
	}

	private void BindCameras(ULevelSequence sequence, int operationId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (SequenceActor != null)
		{
			SequenceActor.ResetBindings();
			if (((UMovieSceneSequence)sequence).HasBindingTag(BlackTextureBindingTag, true))
			{
				UniTaskExtensions.Forget(BindBlackScreen(SequenceActor, operationId));
			}
			if (((UMovieSceneSequence)sequence).HasBindingTag(UiCameraBindingTag, true) && Owner.CameraActor != null)
			{
				SequenceActor.AddBindingByTag(UiCameraBindingTag, (AActor)(object)Owner.CameraActor, false, false);
			}
			FightCamera? fightCamera = CameraController.Instance.MainModel.FightCamera;
			ACameraActor val = ((fightCamera == null) ? null : ((Entity)fightCamera).GetComponent<FightCameraDisplayComponent>()?.CameraActor);
			if (((UMovieSceneSequence)sequence).HasBindingTag(FightCameraBindingTag, true) && val != null)
			{
				SequenceActor.AddBindingByTag(FightCameraBindingTag, (AActor)(object)val, false, false);
			}
		}
	}

	private void OnFinished()
	{
		Finish(completed: true);
	}

	private void Finish(bool completed)
	{
		SequenceOperationId++;
		Action<bool>? finishedCallback = FinishedCallback;
		FinishedCallback = null;
		if (completed && Mode is UiCameraNormalMode uiCameraNormalMode)
		{
			uiCameraNormalMode.RefreshBlendInCameraSequenceOutput();
		}
		DestroySequence();
		finishedCallback?.Invoke(completed);
	}

	private void DestroySequence()
	{
		if (LoadHandleId != 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadHandleId);
			LoadHandleId = 0;
		}
		ALevelSequenceActor? sequenceActor = SequenceActor;
		ULevelSequencePlayer val = ((sequenceActor != null) ? sequenceActor.SequencePlayer : null);
		if (val != null)
		{
			((UMovieSceneSequencePlayer)val).OnFinished.Remove((Action)OnFinished);
			((UMovieSceneSequencePlayer)val).Stop();
		}
		ALevelSequenceActor? sequenceActor2 = SequenceActor;
		if (sequenceActor2 != null)
		{
			sequenceActor2.SetShouldLatentDestroy(true);
		}
		SequenceActor = null;
		InstanceData = null;
		EventName = string.Empty;
		EventCallback = null;
		DestroyBlackScreen();
	}

	[AsyncStateMachine(typeof(_003CBindBlackScreen_003Ed__28))]
	private UniTask BindBlackScreen(ALevelSequenceActor sequenceActor, int operationId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CBindBlackScreen_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceActor = sequenceActor;
		obj.operationId = operationId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBindBlackScreen_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyBlackScreen()
	{
		BlackScreenView?.Destroy();
		BlackScreenView = null;
	}

	static UiCameraSequenceComponent()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
	}
}
