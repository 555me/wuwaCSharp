using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RestorePhantomFormation : ActionParams
{
	private IRestorePhantomFormation Instance;

	public virtual int? TeleportEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TeleportEntityId;
		}
	}

	public virtual bool? RetainPhantom
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.RetainPhantom;
		}
	}

	public static RestorePhantomFormation Create(IRestorePhantomFormation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RestorePhantomFormation
		{
			Instance = instance.Value
		};
	}
}
