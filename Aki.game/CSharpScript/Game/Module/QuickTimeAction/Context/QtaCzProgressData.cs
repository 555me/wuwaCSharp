using AkiClient.Game.Aki.Data.QuickTimeAction.Customization;

namespace CSharpScript.Game.Module.QuickTimeAction.Context;

public class QtaCzProgressData
{
	private const float PERCENT = 0.01f;

	public float Init;

	public float Max;

	public float AutoSpeed;

	public float AdditionSpeed;

	public void InitByConfig(SQtaCustomizationParam_Progress cfg)
	{
		Init = cfg.InitProgress * 0.01f;
		Max = cfg.MaxProgress * 0.01f;
		AutoSpeed = cfg.AutoSpeed * 0.01f;
		AdditionSpeed = cfg.AdditionSpeed * 0.01f;
	}
}
