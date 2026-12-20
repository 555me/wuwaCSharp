using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.StaticScene.Preprocessor;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot;

public class PlotProgressSequencePlayer
{
	private string? ResourcePath;

	private ALevelSequenceActor? SequenceActor;

	private ULevelSequencePlayer? SequencePlayer;

	private IFloatingSubtitleLanguageDiff? PreprocessOperation;

	private readonly Vector StartLocation = Vector.Create();

	private readonly Vector Direct = Vector.Create();

	private float Distance;

	private float FrameLength;

	private readonly FFrameTime CurrentFrame = new FFrameTime();

	private readonly Vector TmpVector = Vector.Create();

	public bool IsPlaying => ResourcePath != null;

	public void Play(string levelSequencePath, Vector startLocation, Vector endLocation, IFloatingSubtitleLanguageDiff? preprocessOperation = null)
	{
		if (IsPlaying)
		{
			Stop();
		}
		Log.Instance.Info((ELogModule)115, (ELogAuthor)75, "[PlotProgressSequencePlayer]Play", new ReadOnlySpan<(string, object)>(("path", (object)levelSequencePath)));
		ResourcePath = levelSequencePath;
		PreprocessOperation = preprocessOperation;
		StartLocation.FromUeVector(startLocation);
		TmpVector.FromUeVector(endLocation);
		TmpVector.Subtraction(StartLocation, Direct);
		Distance = (float)Direct.Size();
		if ((double)Distance > 1E-08)
		{
			Direct.DivisionEqual((double)Distance);
		}
		ResourceSystem.Instance.LoadAsync<ULevelSequence>(levelSequencePath, (Action<ULevelSequence, string>)OnLoadComplete, 100, "js_undefined");
	}

	public void Stop()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		if (!IsPlaying)
		{
			return;
		}
		Log.Instance.Info((ELogModule)115, (ELogAuthor)75, "[PlotProgressSequencePlayer]Stop", new ReadOnlySpan<(string, object)>(("path", (object)ResourcePath)));
		ResourcePath = null;
		PreprocessOperation = null;
		if (SequenceActor != null)
		{
			((UMovieSceneSequencePlayer)SequencePlayer).Stop();
			ALevelSequenceActor tmp = SequenceActor;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ActorSystem.Instance.Put("PlotProgressSequencePlayer.Stop", (AActor)(object)tmp, (TClearFunction)null);
			}), (Stat)null, (string)null);
			SequenceActor = null;
			SequencePlayer = null;
		}
	}

	public void OnTick(float delta)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		if (SequencePlayer != null)
		{
			float num = GetProcess() * FrameLength;
			float num2 = (float)Math.Floor(num);
			CurrentFrame.FrameNumber = new FFrameNumber
			{
				Value = (int)num2
			};
			CurrentFrame.SubFrame = num - num2;
			((UMovieSceneSequencePlayer)SequencePlayer).PlayToFrame(CurrentFrame);
		}
	}

	private void OnLoadComplete(ULevelSequence? levelSequence, string path)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (!(path != ResourcePath))
		{
			if (levelSequence == null)
			{
				Log.Instance.Error((ELogModule)115, (ELogAuthor)75, "[PlotProgressSequencePlayer]Sequence加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
				ResourcePath = null;
				PreprocessOperation = null;
				return;
			}
			FMovieSceneSequencePlaybackSettings val = new FMovieSceneSequencePlaybackSettings();
			val.bDisableMovementInput = false;
			val.bDisableLookAtInput = false;
			AActor val2 = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, false);
			SequenceActor = (ALevelSequenceActor?)(object)((val2 is ALevelSequenceActor) ? val2 : null);
			SequenceActor.PlaybackSettings = val;
			LevelSequencePreprocessHelper.Instance.Apply(levelSequence, PreprocessOperation);
			SequenceActor.SetSequence(levelSequence);
			SequenceActor.bOverrideInstanceData = true;
			SequencePlayer = SequenceActor.SequencePlayer;
			((UMovieSceneSequencePlayer)SequencePlayer).Play();
			((UMovieSceneSequencePlayer)SequencePlayer).SetPlayRate(0f);
			((UMovieSceneSequencePlayer)SequencePlayer).Pause();
			FrameLength = ((UMovieSceneSequencePlayer)SequencePlayer).GetEndTime().Time.FrameNumber.Value;
		}
	}

	private float GetProcess()
	{
		if (Global.BaseCharacter == null || (double)Distance < 1E-08)
		{
			return 0f;
		}
		Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy.Subtraction(StartLocation, TmpVector);
		double num = TmpVector.DotProduct(Direct) / (double)Distance;
		return (float)MathUtils.Instance.Clamp(num, 0.0, 1.0);
	}

	public PlotProgressSequencePlayer()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
	}
}
