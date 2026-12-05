using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class NpcPerformSequence
{
	private readonly FName sequenceCameraTag = new FName("SequenceCamera");

	private string SequencePath = "";

	private int? LoadSequenceHandleId;

	private ULevelSequencePlayer? LevelSequencePlayer;

	private ALevelSequenceActor? LevelSequenceActor;

	private UDefaultLevelSequenceInstanceData? LevelSequenceInstanceData;

	private Action? OnFinishedCallback;

	public void Destroy()
	{
		ULevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer != null && ((UnrealObject)levelSequencePlayer).IsValid() && ((UMovieSceneSequencePlayer)LevelSequencePlayer).IsPlaying())
		{
			Log.Instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]开始销毁Npc表现Sequence时，Sequence仍在播放，等播放完成后销毁", default(ReadOnlySpan<(string, object)>));
			((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)LevelSequencePlayer).OnFinished).Clear();
			((UMovieSceneSequencePlayer)LevelSequencePlayer).OnFinished.Add((Action)OnDestroyedWhenFinished);
		}
		else
		{
			Log.Instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]开始销毁Npc表现Sequence", default(ReadOnlySpan<(string, object)>));
			DestroyInternal();
		}
	}

	private void DestroyInternal()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		if (LoadSequenceHandleId.HasValue)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadSequenceHandleId.Value);
			LoadSequenceHandleId = null;
		}
		ULevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer != null && ((UnrealObject)levelSequencePlayer).IsValid())
		{
			((UMovieSceneSequencePlayer)LevelSequencePlayer).Stop();
			((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)LevelSequencePlayer).OnFinished).Clear();
			LevelSequencePlayer = null;
		}
		ALevelSequenceActor? levelSequenceActor = LevelSequenceActor;
		if (levelSequenceActor != null && ((UnrealObject)levelSequenceActor).IsValid())
		{
			ALevelSequenceActor tmp = LevelSequenceActor;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ActorSystem.Instance.Put("NpcPerformSequence.DestroyInternal", (AActor)(object)tmp, (TClearFunction)null);
			}), (Stat)null, (string)null);
			LevelSequenceActor = null;
		}
		LevelSequenceInstanceData = null;
		OnFinishedCallback = null;
		CameraController.Instance.ExitCameraMode(ECustomCameraMode.Sequence, 0f, (EViewTargetBlendFunction)0);
	}

	private void OnDestroyedWhenFinished()
	{
		Finish();
		DestroyInternal();
	}

	public void SetTransformOriginEntity(Entity entity)
	{
		AActor owner = entity.GetComponent<BaseActorComponent>().Owner;
		SetTransformOriginActor(owner);
	}

	public void SetTransformOriginActor(AActor actor)
	{
		if (LevelSequenceInstanceData != null)
		{
			LevelSequenceActor.bOverrideInstanceData = true;
			LevelSequenceInstanceData.TransformOriginActor = actor;
		}
	}

	public void Load(string sequencePath, Action? onLoaded = null)
	{
		if (SequencePath == sequencePath && IsValid())
		{
			if (onLoaded != null)
			{
				onLoaded();
			}
			return;
		}
		SequencePath = sequencePath;
		LoadSequenceHandleId = ResourceSystem.Instance.LoadAsync<ULevelSequence>(SequencePath, (Action<ULevelSequence, string>)((ULevelSequence? levelSequence, string _) =>
		{
			CreateLevelSequence(levelSequence);
			if (onLoaded != null)
			{
				onLoaded();
			}
		}), 100, "js_undefined");
	}

	public void Play(Action? onFinished = null)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (!IsValid())
		{
			Log.Instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]尝试播放Npc表现Sequence时，LevelSequencePlayer为空或不可用", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (IsPlaying())
		{
			Log.Instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]尝试播放Npc表现Sequence时，Sequence正在播放中,停止后重新播放", default(ReadOnlySpan<(string, object)>));
			StopInternal();
		}
		BP_CineCamera_C cineCamera = CameraController.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera;
		cineCamera.ResetSeqCineCamSetting();
		AddBindingByTag(sequenceCameraTag, (AActor?)(object)cineCamera);
		CameraController.Instance.EnterCameraMode(ECustomCameraMode.Sequence, 0f, (EViewTargetBlendFunction)0);
		PlayInternal(onFinished);
		EventSystem.Instance.Emit(EEventName.OnPlayNpcPerformSequence);
	}

	public void AddBindingByTag(FName tag, AActor? actor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		LevelSequenceActor.AddBindingByTag(tag, actor, false, true);
	}

	private void CreateLevelSequence(ULevelSequence? levelSequence)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		LevelSequenceActor = ActorSystem.Instance.Get<ALevelSequenceActor>(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null, false);
		LevelSequenceActor.SetSequence(levelSequence);
		LevelSequencePlayer = LevelSequenceActor.SequencePlayer;
		UObject defaultInstanceData = LevelSequenceActor.DefaultInstanceData;
		LevelSequenceInstanceData = (UDefaultLevelSequenceInstanceData?)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
		LevelSequenceActor.bOverrideInstanceData = true;
		FVector val = new FVector(0f);
		if (levelSequence.GetCenterOffset(ref val))
		{
			LevelSequenceInstanceData.TransformOrigin = new FTransform(ref val);
		}
		else
		{
			LevelSequenceInstanceData.TransformOrigin = new FTransform();
		}
	}

	private void PlayInternal(Action? onFinished = null)
	{
		Log instance = Log.Instance;
		ULevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		(string, object) reference = ("SequenceName", (levelSequencePlayer != null) ? ((UMovieSceneSequencePlayer)levelSequencePlayer).Sequence : null);
		instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]开始播放Npc表现Sequence", new ReadOnlySpan<(string, object)>(in reference));
		OnFinishedCallback = onFinished;
		((UMovieSceneSequencePlayer)LevelSequencePlayer).OnFinished.Add((Action)OnFinished);
		((UMovieSceneSequencePlayer)LevelSequencePlayer).Play();
	}

	public void Stop()
	{
		Log.Instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]Npc表现Sequence被停止", default(ReadOnlySpan<(string, object)>));
		StopInternal();
	}

	private void StopInternal()
	{
		CameraController.Instance.ExitCameraMode(ECustomCameraMode.Sequence, 0f, (EViewTargetBlendFunction)0);
		ULevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer != null && ((UnrealObject)levelSequencePlayer).IsValid())
		{
			((UMovieSceneSequencePlayer)LevelSequencePlayer).Stop();
		}
	}

	public void Pause()
	{
		ULevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer != null && ((UnrealObject)levelSequencePlayer).IsValid())
		{
			((UMovieSceneSequencePlayer)LevelSequencePlayer).Pause();
		}
	}

	public void Continue()
	{
		ULevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer != null && ((UnrealObject)levelSequencePlayer).IsValid())
		{
			((UMovieSceneSequencePlayer)LevelSequencePlayer).Play();
		}
	}

	public bool IsPlaying()
	{
		ULevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer == null || !((UnrealObject)levelSequencePlayer).IsValid())
		{
			return false;
		}
		return ((UMovieSceneSequencePlayer)LevelSequencePlayer).IsPlaying();
	}

	public bool IsValid()
	{
		ULevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer == null)
		{
			return false;
		}
		return ((UnrealObject)levelSequencePlayer).IsValid();
	}

	private void OnFinished()
	{
		Log instance = Log.Instance;
		ULevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		(string, object) reference = ("SequenceName", (levelSequencePlayer != null) ? ((UMovieSceneSequencePlayer)levelSequencePlayer).Sequence : null);
		instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]Npc表现Sequence播放完成", new ReadOnlySpan<(string, object)>(in reference));
		Finish();
	}

	private void Finish()
	{
		CameraController.Instance.ExitCameraMode(ECustomCameraMode.Sequence, 0f, (EViewTargetBlendFunction)0);
		if (OnFinishedCallback != null)
		{
			OnFinishedCallback();
		}
		EventSystem.Instance.Emit(EEventName.OnNpcPerformSequenceFinished);
	}

	public NpcPerformSequence()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
	}
}
