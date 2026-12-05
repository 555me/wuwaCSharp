using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISeamlessTeleportFinishConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISeamlessTeleportFinishConfig Instance;

	public virtual bool? IsNotStopScreenEffect
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsNotStopScreenEffect;
		}
	}

	public virtual int? EffectExtraState
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.EffectExtraState;
		}
	}

	public static ISeamlessTeleportFinishConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISeamlessTeleportFinishConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISeamlessTeleportFinishConfig
		{
			Instance = instance.Value
		};
	}
}
