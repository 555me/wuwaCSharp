namespace Aki.Game.Module.MechaSystem.Data;

public class MechaStuntItemGridRedDotData(ERedDotName redDotName, int stuntId)
{
	public ERedDotName RedDotName { get; init; } = redDotName;

	public int StuntId { get; init; } = stuntId;
}
