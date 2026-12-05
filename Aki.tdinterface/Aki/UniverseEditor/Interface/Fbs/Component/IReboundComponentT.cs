namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IReboundComponentT
{
	public bool Disabled { get; set; }

	public long BulletId { get; set; }

	public IForwardFrontReboundT Option { get; set; }

	public byte NullMask { get; set; }

	public IReboundComponentT()
	{
		Disabled = false;
		BulletId = 0L;
		Option = null;
		NullMask = 0;
	}
}
