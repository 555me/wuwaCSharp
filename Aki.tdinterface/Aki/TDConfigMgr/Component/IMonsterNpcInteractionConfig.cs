using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterNpcInteractionConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMonsterNpcInteractionConfig? FbInstance;

	protected IMonsterNpcInteractionConfig_SetValue? PocoInterface;

	public virtual EMonsterNpcInteractionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMonsterNpcInteractionType.WallRun;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMonsterNpcInteractionConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterNpcInteractionConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterNpcInteractionConfig_SetValue());
	}

	public static IMonsterNpcInteractionConfig Create(Aki.TDConfigMgr.Component.Fb.IMonsterNpcInteractionConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterNpcInteractionConfig
		{
			FbInstance = instance
		};
	}

	public static IMonsterNpcInteractionConfig CreateFromSetValue(IMonsterNpcInteractionConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterNpcInteractionConfig
		{
			PocoInterface = value
		};
	}

	public IMonsterNpcInteractionConfig_SetValue ToSetValue()
	{
		return new IMonsterNpcInteractionConfig_SetValue
		{
			Type = Type
		};
	}
}
