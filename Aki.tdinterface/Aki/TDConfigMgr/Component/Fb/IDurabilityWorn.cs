using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDurabilityWorn
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDurabilityWorn Instance;

	public virtual int? SlightWear
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.SlightWear;
		}
	}

	public virtual int? SevereWear
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.SevereWear;
		}
	}

	public static IDurabilityWorn Create(Aki.UniverseEditor.Interface.Fbs.Component.IDurabilityWorn? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDurabilityWorn
		{
			Instance = instance.Value
		};
	}
}
