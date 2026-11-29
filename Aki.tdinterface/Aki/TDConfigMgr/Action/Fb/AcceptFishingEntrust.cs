using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AcceptFishingEntrust : ActionParams
{
	private IAcceptFishingEntrust Instance;

	public virtual int EntrustId => Instance.EntrustId;

	public virtual bool? IsAutoTracking
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsAutoTracking;
		}
	}

	public static AcceptFishingEntrust Create(IAcceptFishingEntrust? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AcceptFishingEntrust
		{
			Instance = instance.Value
		};
	}
}
