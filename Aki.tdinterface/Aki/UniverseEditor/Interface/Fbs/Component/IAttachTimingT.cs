namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAttachTimingT
{
	public EAttachTimingType Type { get; set; }

	public IAttachTimingT()
	{
		Type = EAttachTimingType.Default;
	}
}
