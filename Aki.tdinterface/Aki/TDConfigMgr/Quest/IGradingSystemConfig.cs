using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IGradingSystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IGradingSystemConfig? FbInstance;

	protected new IGradingSystemConfig_SetValue? PocoInterface;

	private List<IGradingSystemVar>? _VarsCache;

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

	public virtual int GradingSystemId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GradingSystemId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.GradingSystemId;
		}
		set
		{
			GetOrCreatePoco().GradingSystemId = value;
		}
	}

	public virtual List<IGradingSystemVar>? Vars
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
				List<Aki.TDConfigMgr.Quest.Fb.IGradingSystemVar> vars = FbInstance.Vars;
				if (vars != null)
				{
					_VarsCache = new List<IGradingSystemVar>(vars.Count);
					for (int i = 0; i < vars.Count; i++)
					{
						_VarsCache.Add(IGradingSystemVar.Create(vars[i]));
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

	private IGradingSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGradingSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGradingSystemConfig_SetValue());
	}

	public static IGradingSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.IGradingSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGradingSystemConfig
		{
			FbInstance = instance
		};
	}

	public static IGradingSystemConfig CreateFromSetValue(IGradingSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGradingSystemConfig
		{
			PocoInterface = value
		};
	}

	public new IGradingSystemConfig_SetValue ToSetValue()
	{
		return new IGradingSystemConfig_SetValue
		{
			Type = Type,
			GradingSystemId = GradingSystemId,
			Vars = Vars
		};
	}
}
