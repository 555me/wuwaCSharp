using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.StaticScene.Preprocessor;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.RefCompController;

public class ManualSequencePlayer
{
	private float CachedEndSeconds;

	private float CachedStartSeconds;

	private ULevelSequence? Sequence;

	private ALevelSequenceActor? SequenceActor;

	public bool Init(ULevelSequence sequence, bool enableCenterOffset, IFloatingSubtitleLanguageDiff? preprocessOperation = null)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (SequenceActor != null && Sequence == sequence)
		{
			if (enableCenterOffset)
			{
				ApplyCenterOffset();
			}
			else
			{
				ClearCenterOffset();
			}
			CacheStartEndSeconds();
			return true;
		}
		Release();
		Sequence = sequence;
		AActor val = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null, false);
		SequenceActor = (ALevelSequenceActor?)(object)((val is ALevelSequenceActor) ? val : null);
		if (SequenceActor == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "[ManualSequencePlayer] 获取 LevelSequenceActor 失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		LevelSequencePreprocessHelper.Instance.Apply(sequence, preprocessOperation);
		UpdateManualAudio(isAdvancing: false);
		SequenceActor.SetSequence(sequence);
		ULevelSequencePlayer sequencePlayer = SequenceActor.SequencePlayer;
		if (sequencePlayer != null)
		{
			UKuroAudioManualSequenceLibrary.Execute((UMovieSceneSequencePlayer)(object)sequencePlayer, false);
			((UMovieSceneSequencePlayer)sequencePlayer).Play();
			((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(0f);
			((UMovieSceneSequencePlayer)sequencePlayer).Pause();
		}
		if (enableCenterOffset)
		{
			ApplyCenterOffset();
		}
		else
		{
			ClearCenterOffset();
		}
		CacheStartEndSeconds();
		return true;
	}

	public void SetPositionBySeconds(float seconds, EUpdatePositionMethod method)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		ALevelSequenceActor? sequenceActor = SequenceActor;
		ULevelSequencePlayer val = ((sequenceActor != null) ? sequenceActor.SequencePlayer : null);
		if (val != null)
		{
			FMovieSceneSequencePlaybackParams playbackPosition = new FMovieSceneSequencePlaybackParams
			{
				Time = seconds,
				PositionType = (EMovieScenePositionType)1,
				UpdateMethod = method
			};
			((UMovieSceneSequencePlayer)val).SetPlaybackPosition(playbackPosition);
		}
	}

	public void SetPositionSilently(float seconds)
	{
		UpdateManualAudio(isAdvancing: false);
		SetPositionBySeconds(seconds, (EUpdatePositionMethod)1);
	}

	public void UpdateManualAudio(bool isAdvancing)
	{
		UMovieSceneSequencePlayer player = GetPlayer();
		if (player != null)
		{
			UKuroAudioManualSequenceLibrary.Execute(player, isAdvancing);
		}
	}

	public void PauseManualAudio()
	{
		UMovieSceneSequencePlayer player = GetPlayer();
		if (player != null)
		{
			UKuroAudioManualSequenceLibrary.Pause(player);
		}
	}

	public float? GetMarkTimeInSeconds(string mark)
	{
		if (Sequence == null)
		{
			return null;
		}
		return SequenceDriveHelper.GetMarkTimeInSeconds(Sequence, mark);
	}

	public float GetCurrentSeconds()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? sequenceActor = SequenceActor;
		ULevelSequencePlayer val = ((sequenceActor != null) ? sequenceActor.SequencePlayer : null);
		if (val == null)
		{
			return 0f;
		}
		FQualifiedFrameTime currentTime = ((UMovieSceneSequencePlayer)val).GetCurrentTime();
		return ((float)currentTime.Time.FrameNumber.Value + currentTime.Time.SubFrame) * (float)currentTime.Rate.Denominator / (float)currentTime.Rate.Numerator;
	}

	public float GetStartSeconds()
	{
		return CachedStartSeconds;
	}

	public float GetEndSeconds()
	{
		return CachedEndSeconds;
	}

	public UMovieSceneSequencePlayer? GetPlayer()
	{
		ALevelSequenceActor? sequenceActor = SequenceActor;
		if (sequenceActor == null)
		{
			return null;
		}
		return (UMovieSceneSequencePlayer?)(object)sequenceActor.SequencePlayer;
	}

	public ALevelSequenceActor? GetSequenceActor()
	{
		return SequenceActor;
	}

	public bool HasActor()
	{
		return SequenceActor != null;
	}

	public void Release()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		if (SequenceActor != null)
		{
			ULevelSequencePlayer sequencePlayer = SequenceActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				UKuroAudioManualSequenceLibrary.TearDown((UMovieSceneSequencePlayer)(object)sequencePlayer);
			}
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).Stop();
			}
			ALevelSequenceActor sequenceActor = SequenceActor;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ActorSystem.Instance.Put("ManualSequencePlayer.Release", (AActor)(object)sequenceActor, (TClearFunction)null);
			}), (Stat)null, (string)null);
			SequenceActor = null;
		}
		Sequence = null;
	}

	private void CacheStartEndSeconds()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? sequenceActor = SequenceActor;
		ULevelSequencePlayer val = ((sequenceActor != null) ? sequenceActor.SequencePlayer : null);
		if (val == null)
		{
			CachedStartSeconds = 0f;
			CachedEndSeconds = 0f;
			return;
		}
		FQualifiedFrameTime startTime = ((UMovieSceneSequencePlayer)val).GetStartTime();
		FQualifiedFrameTime endTime = ((UMovieSceneSequencePlayer)val).GetEndTime();
		CachedStartSeconds = ((float)startTime.Time.FrameNumber.Value + startTime.Time.SubFrame) * (float)startTime.Rate.Denominator / (float)startTime.Rate.Numerator;
		CachedEndSeconds = ((float)endTime.Time.FrameNumber.Value + endTime.Time.SubFrame) * (float)endTime.Rate.Denominator / (float)endTime.Rate.Numerator;
	}

	private void ApplyCenterOffset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (SequenceActor != null)
		{
			FVectorDouble val = new FVectorDouble();
			ULevelSequence sequence = SequenceActor.GetSequence();
			if (((sequence != null) ? new bool?(sequence.D_GetCenterOffset(ref val)) : ((bool?)null)) != true)
			{
				val.Set(0.0, 0.0, 0.0);
			}
			SequenceActor.bOverrideInstanceData = true;
			UObject defaultInstanceData = SequenceActor.DefaultInstanceData;
			if (defaultInstanceData != null && ((UnrealUObject)defaultInstanceData).IsA(UDefaultLevelSequenceInstanceData.StaticClass()))
			{
				UObject defaultInstanceData2 = SequenceActor.DefaultInstanceData;
				UObject obj = ((defaultInstanceData2 is UDefaultLevelSequenceInstanceData) ? defaultInstanceData2 : null);
				FVector val2 = val.ToVector();
				((UDefaultLevelSequenceInstanceData)obj).TransformOrigin = new FTransform(ref val2);
			}
			else
			{
				Log.Instance.Warn((ELogModule)76, (ELogAuthor)80, "[ManualSequencePlayer] DefaultInstanceData 缺失或类型不符, 中心偏移未写入", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private void ClearCenterOffset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (SequenceActor != null)
		{
			FVectorDouble val = new FVectorDouble();
			val.Set(0.0, 0.0, 0.0);
			SequenceActor.bOverrideInstanceData = false;
			UObject defaultInstanceData = SequenceActor.DefaultInstanceData;
			if (defaultInstanceData != null && ((UnrealUObject)defaultInstanceData).IsA(UDefaultLevelSequenceInstanceData.StaticClass()))
			{
				UObject defaultInstanceData2 = SequenceActor.DefaultInstanceData;
				UObject obj = ((defaultInstanceData2 is UDefaultLevelSequenceInstanceData) ? defaultInstanceData2 : null);
				FVector val2 = val.ToVector();
				((UDefaultLevelSequenceInstanceData)obj).TransformOrigin = new FTransform(ref val2);
			}
		}
	}
}
