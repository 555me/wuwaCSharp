namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IOutAreaBorderTypeT
{
	public EOutAreaBorderType Type { get; set; }

	public IOutAreaBorderTypeT()
	{
		Type = EOutAreaBorderType.TeleportTimer;
	}
}
