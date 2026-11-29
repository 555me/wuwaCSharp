namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAssistCharacterSplineMoveTargetT
{
	public ESplineMoveTargetType Type { get; set; }

	public int TrailRoleId { get; set; }

	public IAssistCharacterSplineMoveTargetT()
	{
		Type = ESplineMoveTargetType.Entity;
		TrailRoleId = 0;
	}
}
