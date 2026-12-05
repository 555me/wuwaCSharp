using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMonsterNpcInteractConfigBase
{
	protected Aki.TDConfigMgr.Action.Fb.IMonsterNpcInteractConfigBase? FbInstance;

	protected IMonsterNpcInteractConfigBase_SetValue? PocoInterface;

	public virtual EMonsterNpcInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMonsterNpcInteractType.TriggerHook;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMonsterNpcInteractConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterNpcInteractConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterNpcInteractConfigBase_SetValue());
	}

	public static IMonsterNpcInteractConfigBase Create(Aki.TDConfigMgr.Action.Fb.IMonsterNpcInteractConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterNpcInteractConfigBase
		{
			FbInstance = instance
		};
	}

	public static IMonsterNpcInteractConfigBase CreateFromSetValue(IMonsterNpcInteractConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterNpcInteractConfigBase
		{
			PocoInterface = value
		};
	}

	public IMonsterNpcInteractConfigBase_SetValue ToSetValue()
	{
		return new IMonsterNpcInteractConfigBase_SetValue
		{
			Type = Type
		};
	}
}
