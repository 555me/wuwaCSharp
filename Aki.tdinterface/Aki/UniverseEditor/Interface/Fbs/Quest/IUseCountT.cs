namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseCountT
{
	public EProgressBarLeftType Type { get; set; }

	public IUseCountT()
	{
		Type = EProgressBarLeftType.UseCount;
	}
}
