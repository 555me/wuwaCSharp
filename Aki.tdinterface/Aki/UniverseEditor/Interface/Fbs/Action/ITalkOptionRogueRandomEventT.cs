namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionRogueRandomEventT
{
	public ETalkOptionParamType Type { get; set; }

	public int OptionId { get; set; }

	public byte NullMask { get; set; }

	public ITalkOptionRogueRandomEventT()
	{
		Type = ETalkOptionParamType.QteSucceed;
		OptionId = 0;
		NullMask = 0;
	}
}
