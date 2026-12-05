namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IWarningPreformTypeT
{
	public EWarningPreformType Type { get; set; }

	public IWarningPreformTypeT()
	{
		Type = EWarningPreformType.FadeInScreen;
	}
}
