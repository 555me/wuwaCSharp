namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMessageBoardT
{
	public EPhoneBoardType Type { get; set; }

	public IPhoneMessageBoardConfigT MessageBoardConfig { get; set; }

	public IMessageBoardT()
	{
		Type = EPhoneBoardType.MessageBoard;
		MessageBoardConfig = null;
	}
}
