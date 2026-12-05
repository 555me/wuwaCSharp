namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPhoneMessageProgressTypeBaseT
{
	public EPhoneMessageProgressType Type { get; set; }

	public IPhoneMessageProgressTypeBaseT()
	{
		Type = EPhoneMessageProgressType.CompleteMessage;
	}
}
