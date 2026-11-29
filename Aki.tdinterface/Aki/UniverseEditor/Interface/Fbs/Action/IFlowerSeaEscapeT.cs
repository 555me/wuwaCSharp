namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowerSeaEscapeT
{
	public ESimpleGameplayType Type { get; set; }

	public int EndAreaEntityId { get; set; }

	public string ConfigDa { get; set; }

	public string SpreadingState { get; set; }

	public string PausedState { get; set; }

	public string ResetState { get; set; }

	public IFlowerSeaEscapeT()
	{
		Type = ESimpleGameplayType.Cipher;
		EndAreaEntityId = 0;
		ConfigDa = null;
		SpreadingState = null;
		PausedState = null;
		ResetState = null;
	}
}
