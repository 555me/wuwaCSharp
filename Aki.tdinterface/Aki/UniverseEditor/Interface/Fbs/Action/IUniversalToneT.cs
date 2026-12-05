namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUniversalToneT
{
	public int UniversalToneId { get; set; }

	public int TimberId { get; set; }

	public byte NullMask { get; set; }

	public IUniversalToneT()
	{
		UniversalToneId = 0;
		TimberId = 0;
		NullMask = 0;
	}
}
