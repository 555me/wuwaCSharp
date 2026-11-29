using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractCameraOffsetConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractCameraOffsetConfig Instance;

	public virtual int? CenterOffsetPercent
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.CenterOffsetPercent;
		}
	}

	public virtual float? OffsetZ
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.OffsetZ;
		}
	}

	public static IInteractCameraOffsetConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractCameraOffsetConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractCameraOffsetConfig
		{
			Instance = instance.Value
		};
	}
}
