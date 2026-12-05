namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class ICommonTargetT
{
	public ECommonTargetType Type { get; set; }

	public ICommonTargetT()
	{
		Type = ECommonTargetType.Player;
	}
}
