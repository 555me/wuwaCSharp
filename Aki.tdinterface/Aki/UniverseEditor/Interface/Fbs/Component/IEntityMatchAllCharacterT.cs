namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityMatchAllCharacterT
{
	public EEntityMatchType Type { get; set; }

	public IEntityMatchAllCharacterT()
	{
		Type = EEntityMatchType.Player;
	}
}
