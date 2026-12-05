using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRemoveEntityDecoration : IEntityDecorationConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IRemoveEntityDecoration? FbInstance;

	protected new IRemoveEntityDecoration_SetValue? PocoInterface;

	public override EEntityDecorationType Type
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

	private IRemoveEntityDecoration_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRemoveEntityDecoration 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRemoveEntityDecoration_SetValue());
	}

	public static IRemoveEntityDecoration Create(Aki.TDConfigMgr.Action.Fb.IRemoveEntityDecoration? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRemoveEntityDecoration
		{
			FbInstance = instance
		};
	}

	public static IRemoveEntityDecoration CreateFromSetValue(IRemoveEntityDecoration_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRemoveEntityDecoration
		{
			PocoInterface = value
		};
	}

	public new IRemoveEntityDecoration_SetValue ToSetValue()
	{
		return new IRemoveEntityDecoration_SetValue
		{
			Type = Type
		};
	}
}
