using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBasePos2
{
	protected Aki.TDConfigMgr.Action.Fb.IBasePos2? FbInstance;

	protected IBasePos2_SetValue? PocoInterface;

	public virtual EPos2 Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPos2.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBasePos2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBasePos2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBasePos2_SetValue());
	}

	public static IBasePos2 Create(Aki.TDConfigMgr.Action.Fb.IBasePos2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBasePos2
		{
			FbInstance = instance
		};
	}

	public static IBasePos2 CreateFromSetValue(IBasePos2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBasePos2
		{
			PocoInterface = value
		};
	}

	public IBasePos2_SetValue ToSetValue()
	{
		return new IBasePos2_SetValue
		{
			Type = Type
		};
	}
}
