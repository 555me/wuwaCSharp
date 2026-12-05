using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class ThreeSectionTimeline
{
	private double Start;

	private double Loop;

	private double End;

	private bool LoopAsZero;

	private bool EndAsZero;

	private double WholeTime;

	private bool EnableLoop;

	private double CurrTime;

	private bool Ending;

	private bool Dead = true;

	private bool IgnoreTimeDilation;

	private EThreeSectionTimelineSection? CurrState;

	private double CurrFactor;

	public void Setup(double start, double loop, double end, bool enableLoop = true, bool ignoreTimeDilation = false)
	{
		Start = start;
		Loop = loop;
		End = end;
		WholeTime = start + loop + end;
		EnableLoop = enableLoop;
		CurrTime = 0.0;
		Ending = false;
		Dead = false;
		IgnoreTimeDilation = ignoreTimeDilation;
		CurrState = EThreeSectionTimelineSection.Start;
		CurrFactor = 0.0;
		double value = 0.001;
		if (MathUtils.Instance.IsNearlyEqual(loop, 0.0, (double?)value))
		{
			LoopAsZero = true;
		}
		else
		{
			LoopAsZero = false;
		}
		if (MathUtils.Instance.IsNearlyEqual(end, 0.0, (double?)value))
		{
			EndAsZero = true;
		}
		else
		{
			EndAsZero = false;
		}
	}

	public void Update(double delta)
	{
		if (Dead)
		{
			return;
		}
		double timeDelta = GetTimeDelta(delta);
		CurrTime += timeDelta;
		if (Ending)
		{
			if (CurrTime >= WholeTime)
			{
				Dead = true;
			}
		}
		else if (CurrTime >= Start + Loop)
		{
			if (EnableLoop)
			{
				if (LoopAsZero)
				{
					CurrTime = Start;
				}
				else
				{
					double num = CurrTime - Start;
					CurrTime = Start + (num - Math.Floor(num / Loop) * Loop);
				}
			}
			else
			{
				Ending = true;
				if (EndAsZero || CurrTime >= WholeTime)
				{
					Dead = true;
				}
			}
		}
		UpdateStateAndFactor();
	}

	public void TriggerEnd()
	{
		Ending = true;
		CurrTime = Start + Loop;
		if (EndAsZero)
		{
			Dead = true;
		}
		UpdateStateAndFactor();
	}

	public void SetLoop(bool enableLoop)
	{
		EnableLoop = enableLoop;
	}

	public EThreeSectionTimelineSection? GetCurrState()
	{
		return CurrState;
	}

	public bool IsDead()
	{
		return Dead;
	}

	public double GetCurrFactor()
	{
		return CurrFactor;
	}

	public float GetFloatFromGroup(SMaterialControllerFloatGroup floatGroup)
	{
		switch (CurrState)
		{
		case EThreeSectionTimelineSection.Start:
		{
			FKuroCurveFloat end = floatGroup.Start;
			return UKuroCurveLibrary.GetValue_Float(ref end, (float)GetCurrFactor());
		}
		case EThreeSectionTimelineSection.Loop:
		{
			FKuroCurveFloat end = floatGroup.Loop;
			return UKuroCurveLibrary.GetValue_Float(ref end, (float)GetCurrFactor());
		}
		default:
		{
			FKuroCurveFloat end = floatGroup.End;
			return UKuroCurveLibrary.GetValue_Float(ref end, (float)GetCurrFactor());
		}
		}
	}

	public FLinearColor GetColorFromGroup(SMaterialControllerColorGroup colorGroup)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		switch (CurrState)
		{
		case EThreeSectionTimelineSection.Start:
		{
			FKuroCurveLinearColor end = colorGroup.Start;
			return UKuroCurveLibrary.GetValue_LinearColor(ref end, (float)GetCurrFactor());
		}
		case EThreeSectionTimelineSection.Loop:
		{
			FKuroCurveLinearColor end = colorGroup.Loop;
			return UKuroCurveLibrary.GetValue_LinearColor(ref end, (float)GetCurrFactor());
		}
		default:
		{
			FKuroCurveLinearColor end = colorGroup.End;
			return UKuroCurveLibrary.GetValue_LinearColor(ref end, (float)GetCurrFactor());
		}
		}
	}

	private double GetTimeDelta(double delta)
	{
		if (!IgnoreTimeDilation && RenderModuleController.Instance.IsGamePaused)
		{
			return 0.0;
		}
		if (IgnoreTimeDilation)
		{
			float globalTimeDilation = RenderModuleController.Instance.GlobalTimeDilation;
			if (!MathUtils.Instance.IsNearlyEqual((double)globalTimeDilation, 1.0, (double?)null))
			{
				return delta * (double)(1f / globalTimeDilation);
			}
		}
		return delta;
	}

	private void UpdateStateAndFactor()
	{
		if (Dead)
		{
			CurrState = EThreeSectionTimelineSection.Dead;
			CurrFactor = 1.0;
			return;
		}
		if (Ending)
		{
			CurrState = EThreeSectionTimelineSection.End;
			CurrFactor = (CurrTime - Start - Loop) / End;
			return;
		}
		if (CurrTime < Start)
		{
			CurrState = EThreeSectionTimelineSection.Start;
			CurrFactor = CurrTime / Start;
			return;
		}
		CurrState = EThreeSectionTimelineSection.Loop;
		if (LoopAsZero)
		{
			CurrFactor = 1.0;
		}
		CurrFactor = (CurrTime - Start) / Loop;
	}
}
