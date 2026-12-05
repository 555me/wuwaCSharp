namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IAssistCharacterTargetT
{
	public ECommonTargetType Type { get; set; }

	public int Id { get; set; }

	public IAssistCharacterTargetT()
	{
		Type = ECommonTargetType.Player;
		Id = 0;
	}
}
