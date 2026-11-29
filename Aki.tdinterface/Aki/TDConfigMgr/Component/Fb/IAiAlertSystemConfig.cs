using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAiAlertSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAiAlertSystemConfig Instance;

	public virtual int AreaId => Instance.AreaId;

	public virtual float? PlayerHatredDeltaValue
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PlayerHatredDeltaValue;
		}
	}

	public static IAiAlertSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IAiAlertSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAiAlertSystemConfig
		{
			Instance = instance.Value
		};
	}
}
