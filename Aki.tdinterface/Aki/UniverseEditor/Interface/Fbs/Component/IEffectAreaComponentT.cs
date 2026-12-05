namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEffectAreaComponentT
{
	public bool Disabled { get; set; }

	public IBuffAreaT Config { get; set; }

	public byte NullMask { get; set; }

	public IEffectAreaComponentT()
	{
		Disabled = false;
		Config = null;
		NullMask = 0;
	}
}
