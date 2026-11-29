using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IPhotographTarget
{
	protected Aki.TDConfigMgr.Quest.Fb.IPhotographTarget? FbInstance;

	protected IPhotographTarget_SetValue? PocoInterface;

	public virtual EPhotographTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPhotographTargetType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPhotographTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhotographTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhotographTarget_SetValue());
	}

	public static IPhotographTarget Create(Aki.TDConfigMgr.Quest.Fb.IPhotographTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhotographTarget
		{
			FbInstance = instance
		};
	}

	public static IPhotographTarget CreateFromSetValue(IPhotographTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhotographTarget
		{
			PocoInterface = value
		};
	}

	public IPhotographTarget_SetValue ToSetValue()
	{
		return new IPhotographTarget_SetValue
		{
			Type = Type
		};
	}
}
