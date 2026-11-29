using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDurabilityStateConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IDurabilityStateConfig? FbInstance;

	protected IDurabilityStateConfig_SetValue? PocoInterface;

	private List<IDurabilityState> _DurabilityStatesCache;

	private bool _DurabilityStatesInited;

	public virtual bool? NonDestructable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NonDestructable;
			}
			return PocoInterface?.NonDestructable;
		}
		set
		{
			GetOrCreatePoco().NonDestructable = value;
		}
	}

	public virtual List<IDurabilityState> DurabilityStates
	{
		get
		{
			if (_DurabilityStatesInited)
			{
				return _DurabilityStatesCache;
			}
			_DurabilityStatesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IDurabilityState> durabilityStates = FbInstance.DurabilityStates;
				if (durabilityStates != null)
				{
					_DurabilityStatesCache = new List<IDurabilityState>(durabilityStates.Count);
					for (int i = 0; i < durabilityStates.Count; i++)
					{
						_DurabilityStatesCache.Add(IDurabilityState.Create(durabilityStates[i]));
					}
				}
			}
			else
			{
				_DurabilityStatesCache = PocoInterface?.DurabilityStates;
			}
			return _DurabilityStatesCache;
		}
		set
		{
			GetOrCreatePoco().DurabilityStates = value;
			_DurabilityStatesInited = false;
		}
	}

	private IDurabilityStateConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDurabilityStateConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDurabilityStateConfig_SetValue());
	}

	public static IDurabilityStateConfig Create(Aki.TDConfigMgr.Component.Fb.IDurabilityStateConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDurabilityStateConfig
		{
			FbInstance = instance
		};
	}

	public static IDurabilityStateConfig CreateFromSetValue(IDurabilityStateConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDurabilityStateConfig
		{
			PocoInterface = value
		};
	}

	public IDurabilityStateConfig_SetValue ToSetValue()
	{
		return new IDurabilityStateConfig_SetValue
		{
			NonDestructable = NonDestructable,
			DurabilityStates = DurabilityStates
		};
	}
}
