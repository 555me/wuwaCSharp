namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientModifyTargetT
{
	public EClientModifyTargetType Type { get; set; }

	public IClientModifyTargetT()
	{
		Type = EClientModifyTargetType.Self;
	}
}
