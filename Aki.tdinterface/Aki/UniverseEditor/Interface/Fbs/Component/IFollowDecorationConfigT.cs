namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowDecorationConfigT
{
	public EFollowDecorationType Type { get; set; }

	public IFollowDecorationConfigT()
	{
		Type = EFollowDecorationType.Chair;
	}
}
