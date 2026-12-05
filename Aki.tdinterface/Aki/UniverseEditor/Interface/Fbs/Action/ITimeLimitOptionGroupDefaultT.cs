namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITimeLimitOptionGroupDefaultT
{
	public ETimeLimitOptionGroupStyle Type { get; set; }

	public int TimeoutOptionIndex { get; set; }

	public float TimeLimit { get; set; }

	public ITimeLimitOptionGroupDefaultT()
	{
		Type = ETimeLimitOptionGroupStyle.Default;
		TimeoutOptionIndex = 0;
		TimeLimit = 0f;
	}
}
