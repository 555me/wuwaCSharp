namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITimeLimitOptionGroupBaseStyleT
{
	public ETimeLimitOptionGroupStyle Type { get; set; }

	public ITimeLimitOptionGroupBaseStyleT()
	{
		Type = ETimeLimitOptionGroupStyle.Default;
	}
}
