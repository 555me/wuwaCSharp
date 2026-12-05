namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IElementDamageT
{
	public int DefaultValue { get; set; }

	public int Physics { get; set; }

	public int Ice { get; set; }

	public int Fire { get; set; }

	public int Thunder { get; set; }

	public int Wind { get; set; }

	public int Light { get; set; }

	public int Dark { get; set; }

	public byte NullMask { get; set; }

	public IElementDamageT()
	{
		DefaultValue = 0;
		Physics = 0;
		Ice = 0;
		Fire = 0;
		Thunder = 0;
		Wind = 0;
		Light = 0;
		Dark = 0;
		NullMask = 0;
	}
}
