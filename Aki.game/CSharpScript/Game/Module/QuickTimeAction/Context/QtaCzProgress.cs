using System;
using AkiClient.Game.Aki.Data.QuickTimeAction.Customization;

namespace CSharpScript.Game.Module.QuickTimeAction.Context;

public class QtaCzProgress
{
	private readonly QtaCzProgressData ProgressCfg = new QtaCzProgressData();

	private EQtaCustomization_ProgressResetType ResetType;

	private float CurProgress;

	private int Dir = 1;

	private bool Finish;

	public bool IsFinish => Finish;

	public float Progress => CurProgress;

	public void InitByConfig(SQtaCustomizationParam_Progress cfg, EQtaCustomization_ProgressResetType resetType = EQtaCustomization_ProgressResetType.停止)
	{
		ProgressCfg.InitByConfig(cfg);
		ResetType = resetType;
		if (ProgressCfg.Max < 0f)
		{
			float max = ProgressCfg.Max;
			ProgressCfg.Max = ((max < 0f) ? (1f - Math.Abs(ProgressCfg.Max)) : max);
		}
		if (ProgressCfg.Init < 0f)
		{
			float init = ProgressCfg.Init;
			CurProgress = MathUtils.Instance.Clamp((init < 0f) ? (ProgressCfg.Max + init) : init, 0f, ProgressCfg.Max);
		}
	}

	public void SetSpeed(float speed)
	{
		ProgressCfg.AutoSpeed = speed;
	}

	public void Update(float delta, bool isPressed = false)
	{
		float num = (ProgressCfg.AutoSpeed + (isPressed ? ProgressCfg.AdditionSpeed : 0f)) * delta * 0.001f * (float)Dir;
		CurProgress = MathUtils.Instance.Clamp(CurProgress + num, 0f, ProgressCfg.Max);
		if (CurProgress >= ProgressCfg.Max || CurProgress <= 0f)
		{
			switch (ResetType)
			{
			case EQtaCustomization_ProgressResetType.重置:
			{
				float num2 = ProgressCfg.AutoSpeed + ProgressCfg.AdditionSpeed;
				CurProgress = ((num2 > 0f) ? 0f : ProgressCfg.Max);
				Dir = 1;
				break;
			}
			case EQtaCustomization_ProgressResetType.倒转:
				Dir = -Dir;
				break;
			case EQtaCustomization_ProgressResetType.结束:
				Finish = true;
				break;
			case EQtaCustomization_ProgressResetType.停止:
				break;
			}
		}
	}
}
