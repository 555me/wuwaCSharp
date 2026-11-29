namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISignalBreakGameplayT
{
	public ESimpleGameplayType Type { get; set; }

	public string SignalBreakId { get; set; }

	public ISignalBreakGameplayT()
	{
		Type = ESimpleGameplayType.Cipher;
		SignalBreakId = null;
	}
}
