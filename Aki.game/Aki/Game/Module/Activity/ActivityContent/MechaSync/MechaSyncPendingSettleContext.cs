namespace Aki.Game.Module.Activity.ActivityContent.MechaSync;

internal struct MechaSyncPendingSettleContext
{
	public bool IsRequesting { get; private set; }

	public EMechaSyncSettleReason Reason { get; private set; }

	public bool TryStart(EMechaSyncSettleReason reason)
	{
		if (IsRequesting)
		{
			return false;
		}
		IsRequesting = true;
		Reason = reason;
		return true;
	}

	public EMechaSyncSettleReason Finish()
	{
		EMechaSyncSettleReason reason = Reason;
		this = default;
		return reason;
	}

	public void Clear()
	{
		this = default;
	}
}
