namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityMatchConfigT
{
	public EEntityMatchType Type { get; set; }

	public IEntityMatchConfigT()
	{
		Type = EEntityMatchType.Player;
	}
}
