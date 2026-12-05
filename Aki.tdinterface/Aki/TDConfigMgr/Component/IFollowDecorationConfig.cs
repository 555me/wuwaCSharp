using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFollowDecorationConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IFollowDecorationConfig? FbInstance;

	protected IFollowDecorationConfig_SetValue? PocoInterface;

	public virtual EFollowDecorationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFollowDecorationType.Chair;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFollowDecorationConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFollowDecorationConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFollowDecorationConfig_SetValue());
	}

	public static IFollowDecorationConfig Create(Aki.TDConfigMgr.Component.Fb.IFollowDecorationConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFollowDecorationConfig
		{
			FbInstance = instance
		};
	}

	public static IFollowDecorationConfig CreateFromSetValue(IFollowDecorationConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFollowDecorationConfig
		{
			PocoInterface = value
		};
	}

	public IFollowDecorationConfig_SetValue ToSetValue()
	{
		return new IFollowDecorationConfig_SetValue
		{
			Type = Type
		};
	}
}
