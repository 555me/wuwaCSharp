using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKurotatoSystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IKurotatoSystemConfig? FbInstance;

	protected new IKurotatoSystemConfig_SetValue? PocoInterface;

	private List<IKurotatoSystemVar> _VarsCache;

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

	public virtual List<IKurotatoSystemVar> Vars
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
				List<Aki.TDConfigMgr.Quest.Fb.IKurotatoSystemVar> vars = FbInstance.Vars;
				if (vars != null)
				{
					_VarsCache = new List<IKurotatoSystemVar>(vars.Count);
					for (int i = 0; i < vars.Count; i++)
					{
						_VarsCache.Add(IKurotatoSystemVar.Create(vars[i]));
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

	private IKurotatoSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKurotatoSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKurotatoSystemConfig_SetValue());
	}

	public static IKurotatoSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.IKurotatoSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKurotatoSystemConfig
		{
			FbInstance = instance
		};
	}

	public static IKurotatoSystemConfig CreateFromSetValue(IKurotatoSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKurotatoSystemConfig
		{
			PocoInterface = value
		};
	}

	public new IKurotatoSystemConfig_SetValue ToSetValue()
	{
		return new IKurotatoSystemConfig_SetValue
		{
			Type = Type,
			Vars = Vars
		};
	}
}
