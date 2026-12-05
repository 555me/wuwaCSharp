using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IPhotographSubTarget
{
	protected Aki.TDConfigMgr.Quest.Fb.IPhotographSubTarget? FbInstance;

	protected IPhotographSubTarget_SetValue? PocoInterface;

	public virtual EPhotographSubTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPhotographSubTargetType.SpecificRole;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPhotographSubTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhotographSubTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhotographSubTarget_SetValue());
	}

	public static IPhotographSubTarget Create(Aki.TDConfigMgr.Quest.Fb.IPhotographSubTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhotographSubTarget
		{
			FbInstance = instance
		};
	}

	public static IPhotographSubTarget CreateFromSetValue(IPhotographSubTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhotographSubTarget
		{
			PocoInterface = value
		};
	}

	public IPhotographSubTarget_SetValue ToSetValue()
	{
		return new IPhotographSubTarget_SetValue
		{
			Type = Type
		};
	}
}
