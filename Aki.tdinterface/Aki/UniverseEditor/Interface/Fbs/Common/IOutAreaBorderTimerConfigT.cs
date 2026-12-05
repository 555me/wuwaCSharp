namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IOutAreaBorderTimerConfigT
{
	public EOutAreaBorderType Type { get; set; }

	public float OutAreaBorderTime { get; set; }

	public int TeleportTransitionConfigId { get; set; }

	public IOutAreaBorderDownTimeTextTipT OutAreaBorderTipOption { get; set; }

	public IOutAreaBorderBuffEffectT OutAreaBorderEffectOption { get; set; }

	public IOutAreaBorderTimerConfigT()
	{
		Type = EOutAreaBorderType.TeleportTimer;
		OutAreaBorderTime = 0f;
		TeleportTransitionConfigId = 0;
		OutAreaBorderTipOption = null;
		OutAreaBorderEffectOption = null;
	}
}
