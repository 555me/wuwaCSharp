using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class LevitateMagnetComponent : IComponentBase
{
	private ILevitateMagnetComponent Instance;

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

	public virtual int MoveSpeed => Instance.MoveSpeed;

	public virtual int? Test
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.Test;
		}
	}

	public static LevitateMagnetComponent Create(ILevitateMagnetComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new LevitateMagnetComponent
		{
			Instance = instance.Value
		};
	}
}
