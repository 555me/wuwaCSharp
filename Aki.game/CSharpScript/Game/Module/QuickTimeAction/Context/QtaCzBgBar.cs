using System;
using AkiClient.Game.Aki.Data.QuickTimeAction.Customization;

namespace CSharpScript.Game.Module.QuickTimeAction.Context;

public class QtaCzBgBar
{
	public QtaCzProgress CzProgress = new QtaCzProgress();

	public Nullable Anchor;

	public float Angle;

	public void InitByConfig(SQtaCustomizationParam_BgBar cfg)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CzProgress.InitByConfig(cfg.Progress);
		Anchor = cfg.Anchor;
		Angle = cfg.Angle;
	}
}
