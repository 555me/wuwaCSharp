using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.RefCompController;

public class ManualTickSequenceDriver
{
	private readonly ManualSequencePlayer Player = new ManualSequencePlayer();

	private float CustomTimeDilation = 1f;

	private bool IsMoving;

	private Action? OnStopped;

	private float RateAbs = 1f;

	private bool RateIsNegative;

	private float SeqAccumulatedSeconds;

	private float SeqPlayedSeconds;

	private float SeqTargetSeconds;

	private bool IsLoop;

	private float LoopStartSeconds;

	private float LoopEndSeconds;

	private bool IsWrapping;

	private float WrapFinalTargetSeconds;

	public bool IsPlaying()
	{
		return IsMoving;
	}

	public ALevelSequenceActor? GetSequenceActor()
	{
		return Player.GetSequenceActor();
	}

	public float? GetMarkTimeInSeconds(string mark)
	{
		return Player.GetMarkTimeInSeconds(mark);
	}

	public float GetCurrentSeconds()
	{
		return Player.GetCurrentSeconds();
	}

	public void Play(ULevelSequence sequence, PlayLevelSequence config, bool jumpToEnd = false, Action? onStopped = null)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (!Player.Init(sequence, config.IsEnableCenterOffset == true, config.PreprocessOperation))
		{
			return;
		}
		OnStopped = onStopped;
		RateAbs = MathF.Abs(config.Rate ?? 1f);
		RateIsNegative = (config.Rate ?? 1f) < 0f;
		SeqPlayedSeconds = Player.GetCurrentSeconds();
		SeqAccumulatedSeconds = 0f;
		IsLoop = false;
		IsWrapping = false;
		if (jumpToEnd)
		{
			Nullable playMode = config.PlayMode;
			if ((playMode.HasValue ? TPlayModeExtensions.ToEnumString(playMode.GetValueOrDefault()) : null) != EPlayLevelSequenceTypeExtensions.ToEnumString((EPlayLevelSequenceType)2))
			{
				SetupInstant(config.Mark);
				return;
			}
		}
		SetupByPlayMode(config);
	}

	private void SetupInstant(string? mark)
	{
		float? num = ResolveMarkSeconds(mark);
		if (!num.HasValue)
		{
			SetStopped();
			return;
		}
		SeqPlayedSeconds = num.Value;
		SeqTargetSeconds = num.Value;
		Player.SetPositionSilently(num.Value);
		SetStopped();
	}

	private void SetupByPlayMode(PlayLevelSequence config)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		string mark = config.Mark;
		Nullable playMode = config.PlayMode;
		string text = (playMode.HasValue ? TPlayModeExtensions.ToEnumString(playMode.GetValueOrDefault()) : null);
		if (text == EPlayLevelSequenceTypeExtensions.ToEnumString((EPlayLevelSequenceType)3))
		{
			SetupInstant(mark);
		}
		else if (text == EPlayLevelSequenceTypeExtensions.ToEnumString((EPlayLevelSequenceType)2))
		{
			SetupLoop(config);
		}
		else if (text == EPlayLevelSequenceTypeExtensions.ToEnumString((EPlayLevelSequenceType)1))
		{
			float? num = ResolveMarkSeconds(mark);
			if (!num.HasValue)
			{
				SetStopped();
				return;
			}
			SetupShortestPath(num.Value);
			IsMoving = true;
		}
		else
		{
			float? num2 = ResolveMarkSeconds(mark);
			if (!num2.HasValue)
			{
				SetStopped();
				return;
			}
			SeqTargetSeconds = num2.Value;
			IsMoving = true;
		}
	}

	private void SetupLoop(PlayLevelSequence config)
	{
		IsLoop = true;
		ILoopRange loopRange = config.LoopRange;
		if (!string.IsNullOrEmpty((loopRange != null) ? loopRange.LeftMark : null) && !string.IsNullOrEmpty(config.LoopRange.RightMark))
		{
			float? markTimeInSeconds = Player.GetMarkTimeInSeconds(config.LoopRange.LeftMark);
			float? markTimeInSeconds2 = Player.GetMarkTimeInSeconds(config.LoopRange.RightMark);
			if (!markTimeInSeconds.HasValue || !markTimeInSeconds2.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("LeftMark", config.LoopRange.LeftMark);
				buffer[1] = ("RightMark", config.LoopRange.RightMark);
				instance.Error((ELogModule)76, (ELogAuthor)80, "[ManualTickSequenceDriver] Loop 区间 Mark 非法, 跳过播放", (ReadOnlySpan<(string, object)>)buffer);
				IsLoop = false;
				SetStopped();
				return;
			}
			LoopStartSeconds = MathF.Min(markTimeInSeconds.Value, markTimeInSeconds2.Value);
			LoopEndSeconds = MathF.Max(markTimeInSeconds.Value, markTimeInSeconds2.Value);
		}
		else
		{
			LoopStartSeconds = Player.GetStartSeconds();
			LoopEndSeconds = Player.GetEndSeconds();
		}
		SeqPlayedSeconds = (RateIsNegative ? LoopEndSeconds : LoopStartSeconds);
		Player.SetPositionSilently(SeqPlayedSeconds);
		IsMoving = true;
	}

	private void SetupShortestPath(float targetSeconds)
	{
		float num = Player.GetEndSeconds() - Player.GetStartSeconds();
		float num2 = MathF.Abs(targetSeconds - SeqPlayedSeconds);
		if (num - num2 < num2 - 0.001f && num > 0.001f)
		{
			IsWrapping = true;
			WrapFinalTargetSeconds = targetSeconds;
			if (targetSeconds > SeqPlayedSeconds)
			{
				SeqTargetSeconds = Player.GetStartSeconds();
			}
			else
			{
				SeqTargetSeconds = Player.GetEndSeconds();
			}
		}
		else
		{
			IsWrapping = false;
			SeqTargetSeconds = targetSeconds;
		}
	}

	private float? ResolveMarkSeconds(string? mark)
	{
		if (string.IsNullOrEmpty(mark))
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "[ManualTickSequenceDriver] Mark 为空, 跳过播放", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		float? markTimeInSeconds = Player.GetMarkTimeInSeconds(mark);
		if (!markTimeInSeconds.HasValue)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "[ManualTickSequenceDriver] Mark 配置非法, 跳过播放", new ReadOnlySpan<(string, object)>(("Mark", (object)mark)));
			return null;
		}
		return markTimeInSeconds;
	}

	public void Tick(float deltaMs)
	{
		float num = deltaMs * 0.001f * CustomTimeDilation;
		float num2 = num * RateAbs;
		bool flag = IsMoving && Player.HasActor() && num > 0f && num2 > 0f && (!IsLoop || LoopEndSeconds - LoopStartSeconds > 0.001f);
		Player.UpdateManualAudio(flag);
		if (flag)
		{
			if (IsLoop)
			{
				TickLoop(num2);
			}
			else
			{
				TickToTarget(num2);
			}
		}
	}

	private void TickToTarget(float advance)
	{
		float num = MathF.Abs(SeqTargetSeconds - SeqPlayedSeconds);
		if (advance + 0.001f >= num)
		{
			SeqPlayedSeconds = SeqTargetSeconds;
			SeqAccumulatedSeconds = 0f;
			Player.SetPositionBySeconds(SeqPlayedSeconds, (EUpdatePositionMethod)0);
			OnReachTarget();
			return;
		}
		ClampStepResult clampStepResult = SequenceDriveHelper.ClampStep(advance, SeqAccumulatedSeconds, num);
		SeqAccumulatedSeconds = clampStepResult.NextAccumulated;
		if (clampStepResult.Step.HasValue)
		{
			if (clampStepResult.Step + 0.001f >= num)
			{
				SeqPlayedSeconds = SeqTargetSeconds;
			}
			else
			{
				int num2 = ((SeqTargetSeconds > SeqPlayedSeconds) ? 1 : (-1));
				SeqPlayedSeconds += clampStepResult.Step.Value * (float)num2;
			}
			Player.SetPositionBySeconds(SeqPlayedSeconds, (EUpdatePositionMethod)0);
		}
	}

	private void OnReachTarget()
	{
		if (IsWrapping)
		{
			IsWrapping = false;
			float seconds = (SeqPlayedSeconds = ((SeqTargetSeconds >= Player.GetEndSeconds() - 0.001f) ? Player.GetStartSeconds() : Player.GetEndSeconds()));
			SeqTargetSeconds = WrapFinalTargetSeconds;
			SeqAccumulatedSeconds = 0f;
			Player.SetPositionBySeconds(seconds, (EUpdatePositionMethod)1);
			if (MathF.Abs(SeqPlayedSeconds - SeqTargetSeconds) <= 0.001f)
			{
				SetStopped();
			}
		}
		else
		{
			SetStopped();
		}
	}

	private void TickLoop(float advance)
	{
		ClampStepResult clampStepResult = SequenceDriveHelper.ClampStep(advance, SeqAccumulatedSeconds, float.MaxValue);
		SeqAccumulatedSeconds = clampStepResult.NextAccumulated;
		if (!clampStepResult.Step.HasValue)
		{
			return;
		}
		float num = LoopEndSeconds - LoopStartSeconds;
		if (num <= 0.001f)
		{
			return;
		}
		if (RateIsNegative)
		{
			float num2 = SeqPlayedSeconds - clampStepResult.Step.Value;
			if (num2 < LoopStartSeconds)
			{
				Player.SetPositionBySeconds(LoopStartSeconds, (EUpdatePositionMethod)0);
				float num3 = (LoopStartSeconds - num2) % num;
				Player.SetPositionBySeconds(LoopEndSeconds, (EUpdatePositionMethod)1);
				num2 = (SeqPlayedSeconds = LoopEndSeconds - num3);
				Player.SetPositionBySeconds(num2, (EUpdatePositionMethod)0);
			}
			else
			{
				SeqPlayedSeconds = num2;
				Player.SetPositionBySeconds(num2, (EUpdatePositionMethod)0);
			}
		}
		else
		{
			float num4 = SeqPlayedSeconds + clampStepResult.Step.Value;
			if (num4 > LoopEndSeconds)
			{
				Player.SetPositionBySeconds(LoopEndSeconds, (EUpdatePositionMethod)0);
				float num5 = (num4 - LoopEndSeconds) % num;
				Player.SetPositionBySeconds(LoopStartSeconds, (EUpdatePositionMethod)1);
				num4 = (SeqPlayedSeconds = LoopStartSeconds + num5);
				Player.SetPositionBySeconds(num4, (EUpdatePositionMethod)0);
			}
			else
			{
				SeqPlayedSeconds = num4;
				Player.SetPositionBySeconds(num4, (EUpdatePositionMethod)0);
			}
		}
	}

	public void SetTimeDilation(float timeDilation)
	{
		CustomTimeDilation = timeDilation;
		if (timeDilation <= 0f)
		{
			PauseManualAudio();
		}
	}

	public void PauseManualAudio()
	{
		Player.PauseManualAudio();
	}

	private void SetStopped()
	{
		IsMoving = false;
		PauseManualAudio();
		Action? onStopped = OnStopped;
		OnStopped = null;
		onStopped?.Invoke();
	}

	public void Stop()
	{
		OnStopped = null;
		IsMoving = false;
		PauseManualAudio();
	}

	public void Release()
	{
		Stop();
		IsLoop = false;
		IsWrapping = false;
		RateIsNegative = false;
		SeqAccumulatedSeconds = 0f;
		Player.Release();
	}
}
