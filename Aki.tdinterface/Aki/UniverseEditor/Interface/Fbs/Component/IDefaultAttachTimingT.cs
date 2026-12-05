namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDefaultAttachTimingT
{
	public EAttachTimingType Type { get; set; }

	public IDefaultAttachTimingT()
	{
		Type = EAttachTimingType.Default;
	}
}
