namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IWarningPreformFadeInScreenT
{
	public EWarningPreformType Type { get; set; }

	public IWarningPreformFadeInScreenT()
	{
		Type = EWarningPreformType.FadeInScreen;
	}
}
