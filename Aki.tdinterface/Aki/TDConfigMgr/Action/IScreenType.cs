using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IScreenType
{
	protected Aki.TDConfigMgr.Action.Fb.IScreenType? FbInstance;

	protected IScreenType_SetValue? PocoInterface;

	public virtual EScreenType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EScreenType.Main;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IScreenType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IScreenType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IScreenType_SetValue());
	}

	public static IScreenType Create(Aki.TDConfigMgr.Action.Fb.IScreenType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IScreenType
		{
			FbInstance = instance
		};
	}

	public static IScreenType CreateFromSetValue(IScreenType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IScreenType
		{
			PocoInterface = value
		};
	}

	public IScreenType_SetValue ToSetValue()
	{
		return new IScreenType_SetValue
		{
			Type = Type
		};
	}
}
