namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHandBookProgressOptionT
{
	public EHandBookProgressType Type { get; set; }

	public IHandBookProgressOptionT()
	{
		Type = EHandBookProgressType.GrantEmoji;
	}
}
