using System;
using Aki.Config;

public class RogueScoreMachine
{
	private const int SERVER_SCORE_UP_INTERVAL = 300;

	private const int SERVER_SCORE_DOWN_INTERVAL = 1000;

	private const int MAX_SCORE_DIFF = 1000;

	private Action<float, Nullable>? UpdateScore;

	private Action? PlayUpAnim;

	private int UpdateFrame;

	private float CurScore;

	private float TargetScore;

	private Nullable CurScoreActionConfig;

	private Nullable TargetScoreActionConfig;

	private float Speed;

	public void SetUpdateCallback(Action<float, Nullable> updateScore, Action playUpAnim)
	{
		UpdateScore = updateScore;
		PlayUpAnim = playUpAnim;
	}

	public void UpdateTargetScore(float score, Nullable scoreLevelConfig)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		BattleScoreLevelConf val;
		if (scoreLevelConfig.HasValue)
		{
			val = scoreLevelConfig.Value;
			if (score >= (float)val.LowerUpperLimits(1))
			{
				val = scoreLevelConfig.Value;
				TargetScore = val.LowerUpperLimits(1);
				goto IL_003d;
			}
		}
		TargetScore = score;
		goto IL_003d;
		IL_003d:
		TargetScoreActionConfig = scoreLevelConfig;
		if (CurScore == TargetScore)
		{
			return;
		}
		bool flag = TargetScore > CurScore;
		if (flag)
		{
			PlayUpAnim?.Invoke();
		}
		if (!CurScoreActionConfig.HasValue && !TargetScoreActionConfig.HasValue)
		{
			return;
		}
		ref Nullable curScoreActionConfig = ref CurScoreActionConfig;
		int num;
		if (!curScoreActionConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			val = curScoreActionConfig.GetValueOrDefault();
			num = val.Level;
		}
		int num2 = num;
		ref Nullable targetScoreActionConfig = ref TargetScoreActionConfig;
		int num3;
		if (!targetScoreActionConfig.HasValue)
		{
			num3 = 0;
		}
		else
		{
			val = targetScoreActionConfig.GetValueOrDefault();
			num3 = val.Level;
		}
		if (Math.Abs(num3 - num2) > 1)
		{
			JumpToTarget();
			return;
		}
		bool flag2 = false;
		if (!CurScoreActionConfig.HasValue)
		{
			val = TargetScoreActionConfig.Value;
			CurScore = val.LowerUpperLimits(0);
			CurScoreActionConfig = TargetScoreActionConfig;
			if (CurScore == TargetScore)
			{
				Speed = 0f;
				UpdateScore?.Invoke(CurScore, CurScoreActionConfig);
				return;
			}
			flag2 = true;
		}
		if (Math.Abs(score - CurScore) >= 1000f)
		{
			JumpToTarget();
			return;
		}
		if (flag)
		{
			Speed = (TargetScore - CurScore) / 300f;
		}
		else
		{
			Speed = (TargetScore - CurScore) / 1000f;
		}
		if (flag2)
		{
			UpdateScore?.Invoke(CurScore, CurScoreActionConfig);
			UpdateFrame = Time.Instance.Frame;
		}
	}

	private void JumpToTarget()
	{
		CurScore = TargetScore;
		CurScoreActionConfig = TargetScoreActionConfig;
		Speed = 0f;
		UpdateScore?.Invoke(CurScore, CurScoreActionConfig);
	}

	public void Tick(float delta)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (Speed == 0f || UpdateFrame == Time.Instance.Frame)
		{
			return;
		}
		CurScore += Speed * delta;
		ref Nullable curScoreActionConfig = ref CurScoreActionConfig;
		int? num;
		BattleScoreLevelConf val;
		if (!curScoreActionConfig.HasValue)
		{
			num = null;
		}
		else
		{
			val = curScoreActionConfig.GetValueOrDefault();
			num = val.Level;
		}
		int? num2 = num;
		ref Nullable targetScoreActionConfig = ref TargetScoreActionConfig;
		int? num3;
		if (!targetScoreActionConfig.HasValue)
		{
			num3 = null;
		}
		else
		{
			val = targetScoreActionConfig.GetValueOrDefault();
			num3 = val.Level;
		}
		if (num2 != num3)
		{
			val = CurScoreActionConfig.Value;
			int num4 = val.LowerUpperLimits(0);
			val = CurScoreActionConfig.Value;
			int num5 = val.LowerUpperLimits(1);
			if (Speed > 0f)
			{
				if (CurScore >= (float)num5)
				{
					CurScoreActionConfig = TargetScoreActionConfig;
				}
			}
			else if (CurScore < (float)num4)
			{
				CurScoreActionConfig = TargetScoreActionConfig;
			}
		}
		if (Speed > 0f)
		{
			if (CurScore >= TargetScore)
			{
				CurScore = TargetScore;
				Speed = 0f;
			}
		}
		else if (CurScore <= TargetScore)
		{
			CurScore = TargetScore;
			Speed = 0f;
		}
		UpdateScore?.Invoke(CurScore, CurScoreActionConfig);
	}

	public void ResetScore()
	{
		CurScore = 0f;
		TargetScore = 0f;
		CurScoreActionConfig = null;
		TargetScoreActionConfig = null;
	}
}
