namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IProgressBarLeftTypeT
{
	public EProgressBarLeftType Type { get; set; }

	public IProgressBarLeftTypeT()
	{
		Type = EProgressBarLeftType.UseCount;
	}
}
