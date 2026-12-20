using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangePhantom : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangePhantom? FbInstance;

	protected ChangePhantom_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private ChangePhantom_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ChangePhantom_SetValue());
	}

	public static ChangePhantom Create(Aki.TDConfigMgr.Action.Fb.ChangePhantom? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangePhantom
		{
			FbInstance = instance
		};
	}

	public static ChangePhantom CreateFromSetValue(ChangePhantom_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangePhantom
		{
			PocoInterface = value
		};
	}

	public ChangePhantom_SetValue ToSetValue()
	{
		return new ChangePhantom_SetValue
		{
			Id = Id
		};
	}
}
