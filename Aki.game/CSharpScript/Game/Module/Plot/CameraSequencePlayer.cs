using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.Plot.Sequence;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot;

public class CameraSequencePlayer
{
	private ALevelSequenceActor? CurLevelSeqActor;

	private int LoadId = -1;

	private bool IsPlaying;

	private bool IsRelative;

	public void Play(string path, bool isRelativeCamera)
	{
		if (IsPlaying)
		{
			Stop();
		}
		IsPlaying = true;
		IsRelative = isRelativeCamera;
		LoadId = ResourceSystem.Instance.LoadAsync<ULevelSequence>(path, (Action<ULevelSequence, string>)OnLoad, 100, "js_undefined");
	}

	public void Stop()
	{
		if (IsPlaying)
		{
			IsPlaying = false;
			if (LoadId != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(LoadId);
				LoadId = -1;
			}
			if (CurLevelSeqActor != null)
			{
				((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)CurLevelSeqActor.SequencePlayer).OnStop).Clear();
				((UMovieSceneSequencePlayer)CurLevelSeqActor.SequencePlayer).Stop();
				CameraModel.Instance?.MainModel.SequenceCamera?.UnregisterLevelSequenceActor(CurLevelSeqActor);
				CurLevelSeqActor.ResetBindings();
				ActorSystem.Instance.Put("MovingShotCameraSequencePlayer.Stop", (AActor)(object)CurLevelSeqActor, (TClearFunction)null);
			}
			CurLevelSeqActor = null;
		}
	}

	private void OnLoad(ULevelSequence? sequence, string _)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		LoadId = -1;
		if (sequence != null && ObjectUtils.IsValid((UObject)(object)sequence))
		{
			ALevelSequenceActor val = (CurLevelSeqActor = ActorSystem.Instance.Spawn<ALevelSequenceActor>(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null));
			CurLevelSeqActor.SetSequence(sequence);
			CameraModel.Instance.MainModel.SequenceCamera.RegisterLevelSequenceActor(val);
			if (IsRelative)
			{
				FTransformDouble val2 = ((AActor)CameraController.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera).D_GetTransform();
				CurLevelSeqActor.bOverrideInstanceData = true;
				UObject defaultInstanceData = CurLevelSeqActor.DefaultInstanceData;
				UObject obj = ((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
				FTransform transformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(val2);
				((UDefaultLevelSequenceInstanceData)obj).TransformOrigin = transformOrigin;
			}
			TArray<AActor> val3 = new TArray<AActor>();
			BP_CineCamera_C cineCamera = CameraModel.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera;
			val3.Add((AActor)(object)cineCamera);
			cineCamera.ResetSeqCineCamSetting();
			CurLevelSeqActor.SetBindingByTag(SequenceDefine.CAMERA_TAG, ref val3, false, true);
			((UMovieSceneSequencePlayer)val.SequencePlayer).OnStop.Add((Action)OnStop);
			((UMovieSceneSequencePlayer)val.SequencePlayer).Play();
		}
	}

	private void OnStop()
	{
		Stop();
	}
}
