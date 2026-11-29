using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleTowerSystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRoleTowerSystemConfig? FbInstance;

	protected new IRoleTowerSystemConfig_SetValue? PocoInterface;

	private List<IRoleTowerSystemVar> _VarsCache;

	private bool _VarsInited;

	public override EEnableSystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableSystemType.GradingSystem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IRoleTowerSystemVar> Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IRoleTowerSystemVar> vars = FbInstance.Vars;
				if (vars != null)
				{
					_VarsCache = new List<IRoleTowerSystemVar>(vars.Count);
					for (int i = 0; i < vars.Count; i++)
					{
						_VarsCache.Add(IRoleTowerSystemVar.Create(vars[i]));
					}
				}
			}
			else
			{
				_VarsCache = PocoInterface?.Vars;
			}
			return _VarsCache;
		}
		set
		{
			GetOrCreatePoco().Vars = value;
			_VarsInited = false;
		}
	}

	private IRoleTowerSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerSystemConfig_SetValue());
	}

	public static IRoleTowerSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.IRoleTowerSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerSystemConfig
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerSystemConfig CreateFromSetValue(IRoleTowerSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerSystemConfig
		{
			PocoInterface = value
		};
	}

	public new IRoleTowerSystemConfig_SetValue ToSetValue()
	{
		return new IRoleTowerSystemConfig_SetValue
		{
			Type = Type,
			Vars = Vars
		};
	}
}
