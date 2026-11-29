using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IElementDamage
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IElementDamage Instance;

	public virtual int DefaultValue => Instance.DefaultValue;

	public virtual int? Physics
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Physics;
		}
	}

	public virtual int? Ice
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.Ice;
		}
	}

	public virtual int? Fire
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.Fire;
		}
	}

	public virtual int? Thunder
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.Thunder;
		}
	}

	public virtual int? Wind
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.Wind;
		}
	}

	public virtual int? Light
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.Light;
		}
	}

	public virtual int? Dark
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.Dark;
		}
	}

	public static IElementDamage Create(Aki.UniverseEditor.Interface.Fbs.Component.IElementDamage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IElementDamage
		{
			Instance = instance.Value
		};
	}
}
