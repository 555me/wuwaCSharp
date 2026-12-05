namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientModifyPlayerTargetT
{
	public EClientModifyTargetType Type { get; set; }

	public IClientModifyPlayerTargetT()
	{
		Type = EClientModifyTargetType.Self;
	}
}
