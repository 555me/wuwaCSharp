using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TreasureBoxComponent : IComponentBase
{
	private ITreasureBoxComponent Instance;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual int TypeId => Instance.TypeId;

	public virtual bool? IsSupportDiscoverDevice
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsSupportDiscoverDevice;
		}
	}

	public static TreasureBoxComponent Create(ITreasureBoxComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TreasureBoxComponent
		{
			Instance = instance.Value
		};
	}
}
