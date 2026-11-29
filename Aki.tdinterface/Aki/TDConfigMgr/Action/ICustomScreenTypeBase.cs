using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICustomScreenTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.ICustomScreenTypeBase? FbInstance;

	protected ICustomScreenTypeBase_SetValue? PocoInterface;

	public virtual ECustomScreenType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECustomScreenType.Spine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICustomScreenTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomScreenTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomScreenTypeBase_SetValue());
	}

	public static ICustomScreenTypeBase Create(Aki.TDConfigMgr.Action.Fb.ICustomScreenTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomScreenTypeBase
		{
			FbInstance = instance
		};
	}

	public static ICustomScreenTypeBase CreateFromSetValue(ICustomScreenTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomScreenTypeBase
		{
			PocoInterface = value
		};
	}

	public ICustomScreenTypeBase_SetValue ToSetValue()
	{
		return new ICustomScreenTypeBase_SetValue
		{
			Type = Type
		};
	}
}
