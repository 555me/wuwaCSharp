using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ActivityMotorGiftData : ActivityBaseData
{
	private const int MotorGiftMotorPreviewId = 1007;

	protected override void PhraseEx(ActivityData data)
	{
		EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, Id);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public int GetMotorPreviewId()
	{
		return 1007;
	}

	public Nullable GetMotorPreviewConfig()
	{
		return MotorDiyConfig.Instance.GetMotorGeneralPreviewConfig(1007);
	}

	public void OpenMotorPreviewView()
	{
		if (GetMotorPreviewConfig().HasValue)
		{
			MotorcycleDiyController.Instance.OpenMotorGeneralPreviewView(1007);
		}
	}

	public bool IsRewardObtained()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorPreviewConfig = GetMotorPreviewConfig();
		if (motorPreviewConfig.HasValue)
		{
			MotorGeneralPreview value = motorPreviewConfig.Value;
			if (value.Frame > 0)
			{
				MotorcycleDiyModel instance = MotorcycleDiyModel.Instance;
				value = motorPreviewConfig.Value;
				return instance.HasFrame(value.Frame);
			}
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		return IsRewardObtained();
	}

	public override bool GetExDataRedPointShowState()
	{
		return false;
	}
}
