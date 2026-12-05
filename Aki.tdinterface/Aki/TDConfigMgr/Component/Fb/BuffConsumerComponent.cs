using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class BuffConsumerComponent : IComponentBase
{
	private IBuffConsumerComponent Instance;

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

	public virtual long BuffId => Instance.BuffId;

	public virtual long? BulletId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.BulletId;
		}
	}

	public virtual int? ProducerEntityId
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.ProducerEntityId;
		}
	}

	public static BuffConsumerComponent Create(IBuffConsumerComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new BuffConsumerComponent
		{
			Instance = instance.Value
		};
	}
}
