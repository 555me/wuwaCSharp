using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SequencePlayback;

public sealed class LevelSequencePlaybackCore
{
	private int EndFrameNumber;

	private float EndSubFrame;

	private readonly TArray<AActor> TempBindingActors = new TArray<AActor>();

	public ULevelSequence Sequence { get; }

	public ALevelSequenceActor? Director { get; private set; }

	public ULevelSequencePlayer? Player { get; private set; }

	public int PlayerIndex { get; private set; } = -1;

	public double StartFrame { get; private set; }

	public double EndFrame { get; private set; }

	public LevelSequencePlaybackCore(ULevelSequence sequence)
	{
		Sequence = sequence;
	}

	public bool Create(out string error)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		error = "";
		FMovieSceneSequencePlaybackSettings val = new FMovieSceneSequencePlaybackSettings();
		val.bAutoPlay = false;
		val.PlayRate = 1f;
		val.bRestoreState = false;
		val.bDisableMovementInput = false;
		val.bDisableLookAtInput = false;
		val.bDisableCameraCuts = true;
		val.bPauseAtEnd = true;
		AActor val2 = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null, false);
		Director = (ALevelSequenceActor?)(object)((val2 is ALevelSequenceActor) ? val2 : null);
		ALevelSequenceActor? director = Director;
		if (director == null || !((UnrealObject)director).IsValid())
		{
			Director = null;
			error = "创建 LevelSequenceActor 失败";
			return false;
		}
		Director.ResetBindings();
		Director.PlaybackSettings = val;
		Director.SetSequence(Sequence);
		Player = Director.SequencePlayer;
		ULevelSequencePlayer? player = Player;
		if (player == null || !((UnrealObject)player).IsValid())
		{
			Player = null;
			error = "LevelSequencePlayer 无效";
			return false;
		}
		UMovieSceneSequence sequence = ((UMovieSceneSequencePlayer)Player).Sequence;
		if (sequence == null || !((UnrealObject)sequence).IsValid() || ((UnrealUObject)((UMovieSceneSequencePlayer)Player).Sequence).ObjectIndex != ((UnrealUObject)Sequence).ObjectIndex)
		{
			error = "LevelSequencePlayer 初始化 Sequence 失败";
			return false;
		}
		((UMovieSceneSequencePlayer)Player).SetDisableCameraCuts(true);
		((UMovieSceneSequencePlayer)Player).ClearKeyFrames();
		SetOriginTransform();
		PlayerIndex = ((UnrealUObject)Player).ObjectIndex;
		int value = ((UMovieSceneSequencePlayer)Player).StartTime.Value;
		EndFrameNumber = value + ((UMovieSceneSequencePlayer)Player).DurationFrames;
		EndSubFrame = ((UMovieSceneSequencePlayer)Player).DurationSubFrames;
		StartFrame = value;
		EndFrame = (float)EndFrameNumber + EndSubFrame;
		if (EndFrame - StartFrame <= 0.001)
		{
			error = "Sequence 播放区间为空";
			return false;
		}
		return true;
	}

	public void Release()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		ALevelSequenceActor director = Director;
		ULevelSequencePlayer player = Player;
		Director = null;
		Player = null;
		PlayerIndex = -1;
		if (player != null && ((UnrealObject)player).IsValid() && !((UMovieSceneSequencePlayer)player).IsStopped())
		{
			((UMovieSceneSequencePlayer)player).Stop();
		}
		ALevelSequenceActor val = director;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			director.ResetBindings();
			director.SetTickOptimize(false, false, false);
			if (TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				if (((UnrealObject)director).IsValid())
				{
					ActorSystem.Instance.Put("LevelSequencePlaybackCore.Release", (AActor)(object)director, (TClearFunction)null);
				}
			}), (Stat)null, "LevelSequencePlaybackCore.Release") == null)
			{
				ActorSystem.Instance.Put("LevelSequencePlaybackCore.Release", (AActor)(object)director, (TClearFunction)null);
			}
		}
	}

	private void SetOriginTransform()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = new FVectorDouble(0.0, 0.0, 0.0);
		if (!Sequence.D_GetCenterOffset(ref val))
		{
			val = new FVectorDouble(0.0, 0.0, 0.0);
		}
		Director.bOverrideInstanceData = true;
		UObject defaultInstanceData = Director.DefaultInstanceData;
		UDefaultLevelSequenceInstanceData val2 = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
		if (val2 != null)
		{
			val2.TransformOriginActor = null;
			FVector val3 = new FVector((float)val.X, (float)val.Y, (float)val.Z);
			val2.TransformOrigin = new FTransform(ref val3);
		}
	}

	public void EnableTickOptimize(double centerX, double centerY, double centerZ)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? director = Director;
		if (director != null && ((UnrealObject)director).IsValid())
		{
			((AActor)Director).D_K2_SetActorLocation(new FVectorDouble(centerX, centerY, centerZ), false, ref WorldGlobal.SweepHitResult, true);
			Director.SetTickOptimize(true, true, true);
		}
	}

	public bool ParseSegments(Dictionary<string, LevelSequenceSegment> result, List<string> warnings, out string error)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		result.Clear();
		error = "";
		ULevelSequencePlayer? player = Player;
		if (player == null || !((UnrealObject)player).IsValid())
		{
			error = "LevelSequencePlayer 无效";
			return false;
		}
		UMovieScene movieScene = Sequence.GetMovieScene();
		if (movieScene == null || !((UnrealObject)movieScene).IsValid())
		{
			error = "MovieScene 无效";
			return false;
		}
		FFrameRate tickResolution = movieScene.TickResolution;
		FFrameRate frameRate = ((UMovieSceneSequencePlayer)Player).GetFrameRate();
		if (tickResolution.Numerator <= 0 || tickResolution.Denominator <= 0 || frameRate.Numerator <= 0 || frameRate.Denominator <= 0)
		{
			error = $"帧率无效 TickResolution={tickResolution.Numerator}/{tickResolution.Denominator} DisplayRate={frameRate.Numerator}/{frameRate.Denominator}";
			return false;
		}
		TArray<FMovieSceneMarkedFrame> markedFrames = movieScene.MarkedFrames;
		int num = markedFrames.Num();
		List<string> list = new List<string>(num);
		List<double> list2 = new List<double>(num);
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < num; i++)
		{
			FMovieSceneMarkedFrame val = markedFrames.Get(i);
			if (!((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
			{
				string item = val.Label ?? "";
				double num2 = (double)val.FrameNumber.Value * (double)frameRate.Numerator * (double)tickResolution.Denominator / ((double)frameRate.Denominator * (double)tickResolution.Numerator);
				if (list.Contains(item))
				{
					hashSet.Add(item);
				}
				int num3 = list2.Count;
				while (num3 > 0 && list2[num3 - 1] > num2)
				{
					num3--;
				}
				list.Insert(num3, item);
				list2.Insert(num3, num2);
			}
		}
		if (list.Count == 0)
		{
			error = "Sequence 中没有 Mark";
			return false;
		}
		for (int j = 0; j < list.Count; j++)
		{
			string text = list[j];
			if (string.IsNullOrEmpty(text) || hashSet.Contains(text))
			{
				continue;
			}
			double num4 = list2[j];
			double num5 = EndFrame;
			string text2 = null;
			if (j + 1 < list.Count && list2[j + 1] < EndFrame)
			{
				num5 = list2[j + 1];
				text2 = list[j + 1];
				if (string.IsNullOrEmpty(text2) || hashSet.Contains(text2))
				{
					warnings.Add("Mark " + text + " 的结束 Mark 为空或重名，无法定位片段终点");
					continue;
				}
			}
			if (num4 < StartFrame - 0.001 || num5 - num4 <= 0.001)
			{
				warnings.Add($"Mark {text} 无法解析有效区间 [{num4:F3}, {num5:F3})");
			}
			else
			{
				result[text] = new LevelSequenceSegment(text, num4, num5, text2);
			}
		}
		if (hashSet.Count > 0)
		{
			warnings.Add("Sequence 中存在重名 Mark：" + string.Join(",", hashSet));
		}
		return true;
	}

	public bool SetBindingByTag(FName tag, AActor actor)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? director = Director;
		if (director == null || !((UnrealObject)director).IsValid() || actor == null || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		TempBindingActors.Empty(true);
		TempBindingActors.Add(actor);
		Director.SetBindingByTag(tag, ref TempBindingActors, false, false);
		TempBindingActors.Empty(true);
		return true;
	}

	public bool UnbindByTag(FName tag)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? director = Director;
		if (director == null || !((UnrealObject)director).IsValid())
		{
			return false;
		}
		TempBindingActors.Empty(true);
		Director.SetBindingByTag(tag, ref TempBindingActors, false, false);
		return true;
	}

	public bool IsValid()
	{
		ALevelSequenceActor? director = Director;
		if (director != null && ((UnrealObject)director).IsValid())
		{
			ULevelSequencePlayer? player = Player;
			if (player == null)
			{
				return false;
			}
			return ((UnrealObject)player).IsValid();
		}
		return false;
	}

	public bool IsSamePlayer(ULevelSequencePlayer? player)
	{
		if (player != null && ((UnrealObject)player).IsValid())
		{
			ULevelSequencePlayer? player2 = Player;
			if (player2 != null && ((UnrealObject)player2).IsValid())
			{
				return ((UnrealUObject)player).ObjectIndex == PlayerIndex;
			}
		}
		return false;
	}

	public bool IsPlaying()
	{
		ULevelSequencePlayer? player = Player;
		if (player != null && ((UnrealObject)player).IsValid())
		{
			return ((UMovieSceneSequencePlayer)Player).IsPlaying();
		}
		return false;
	}

	public double GetCurrentFrame()
	{
		ULevelSequencePlayer? player = Player;
		if (player == null || !((UnrealObject)player).IsValid())
		{
			return 0.0;
		}
		FFrameTime time = ((UMovieSceneSequencePlayer)Player).GetCurrentTime().Time;
		return (float)time.FrameNumber.Value + time.SubFrame;
	}

	public bool PlaySegment(LevelSequenceSegment segment, bool isLoop)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		ULevelSequencePlayer? player = Player;
		if (player == null || !((UnrealObject)player).IsValid())
		{
			return false;
		}
		((UMovieSceneSequencePlayer)Player).CleanPauseOnFrame();
		if (Math.Abs(GetCurrentFrame() - segment.StartFrame) > 0.001)
		{
			((UMovieSceneSequencePlayer)Player).SetPlaybackPosition(new FMovieSceneSequencePlaybackParams
			{
				MarkedFrame = segment.Mark,
				PositionType = (EMovieScenePositionType)2,
				UpdateMethod = (EUpdatePositionMethod)1
			});
		}
		FMovieSceneSequencePlaybackParams val = CreateSegmentEndParams(segment);
		if (isLoop)
		{
			((UMovieSceneSequencePlayer)Player).PlayTo_Loop(val, segment.Mark);
		}
		else
		{
			((UMovieSceneSequencePlayer)Player).PlayToWithEventSweep(val);
		}
		return true;
	}

	public bool StopLoopAtSegmentEnd(LevelSequenceSegment segment)
	{
		ULevelSequencePlayer? player = Player;
		if (player == null || !((UnrealObject)player).IsValid() || GetCurrentFrame() >= segment.EndFrame - 0.001)
		{
			return false;
		}
		((UMovieSceneSequencePlayer)Player).PlayToWithEventSweep(CreateSegmentEndParams(segment));
		return true;
	}

	public void ResumeLoop(LevelSequenceSegment segment)
	{
		ULevelSequencePlayer? player = Player;
		if (player != null && ((UnrealObject)player).IsValid())
		{
			((UMovieSceneSequencePlayer)Player).PlayTo_Loop(CreateSegmentEndParams(segment), segment.Mark);
		}
	}

	public void StopEvaluation()
	{
		ULevelSequencePlayer? player = Player;
		if (player != null && ((UnrealObject)player).IsValid() && ((UMovieSceneSequencePlayer)Player).IsPlaying())
		{
			((UMovieSceneSequencePlayer)Player).Pause();
		}
	}

	private FMovieSceneSequencePlaybackParams CreateSegmentEndParams(LevelSequenceSegment segment)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		if (segment.EndMark == null)
		{
			return new FMovieSceneSequencePlaybackParams
			{
				Frame = new FFrameTime
				{
					FrameNumber = new FFrameNumber
					{
						Value = EndFrameNumber
					},
					SubFrame = EndSubFrame
				},
				PositionType = (EMovieScenePositionType)0,
				UpdateMethod = (EUpdatePositionMethod)0
			};
		}
		return new FMovieSceneSequencePlaybackParams
		{
			MarkedFrame = segment.EndMark,
			PositionType = (EMovieScenePositionType)2,
			UpdateMethod = (EUpdatePositionMethod)0
		};
	}
}
