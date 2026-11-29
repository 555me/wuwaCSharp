using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEntityDecorationConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IEntityDecorationConfig? FbInstance;

	protected IEntityDecorationConfig_SetValue? PocoInterface;

	public virtual EEntityDecorationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEntityDecorationType.Add;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEntityDecorationConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityDecorationConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityDecorationConfig_SetValue());
	}

	public static IEntityDecorationConfig Create(Aki.TDConfigMgr.Action.Fb.IEntityDecorationConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityDecorationConfig
		{
			FbInstance = instance
		};
	}

	public static IEntityDecorationConfig CreateFromSetValue(IEntityDecorationConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityDecorationConfig
		{
			PocoInterface = value
		};
	}

	public IEntityDecorationConfig_SetValue ToSetValue()
	{
		return new IEntityDecorationConfig_SetValue
		{
			Type = Type
		};
	}
}
