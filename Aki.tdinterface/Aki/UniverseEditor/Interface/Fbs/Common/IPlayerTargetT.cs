namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IPlayerTargetT
{
	public ECommonTargetType Type { get; set; }

	public IPlayerTargetT()
	{
		Type = ECommonTargetType.Player;
	}
}
