namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INextSlideRailT
{
	public ETriggerKey TriggerKey { get; set; }

	public int TargetRailEntityId { get; set; }

	public bool IsFallbackRail { get; set; }

	public byte NullMask { get; set; }

	public INextSlideRailT()
	{
		TriggerKey = ETriggerKey.Left;
		TargetRailEntityId = 0;
		IsFallbackRail = false;
		NullMask = 0;
	}
}
