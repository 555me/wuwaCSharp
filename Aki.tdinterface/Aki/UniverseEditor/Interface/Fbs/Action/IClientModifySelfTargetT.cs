namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientModifySelfTargetT
{
	public EClientModifyTargetType Type { get; set; }

	public IClientModifySelfTargetT()
	{
		Type = EClientModifyTargetType.Self;
	}
}
