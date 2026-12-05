using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrapDefenseSystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITrapDefenseSystemConfig? FbInstance;

	protected new ITrapDefenseSystemConfig_SetValue? PocoInterface;

	private List<ITrapDefenseSystemVar> _VarsCache;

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

	public virtual int TrapDefenseId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrapDefenseId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TrapDefenseId;
		}
		set
		{
			GetOrCreatePoco().TrapDefenseId = value;
		}
	}

	public virtual List<ITrapDefenseSystemVar> Vars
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
				List<Aki.TDConfigMgr.Quest.Fb.ITrapDefenseSystemVar> vars = FbInstance.Vars;
				if (vars != null)
				{
					_VarsCache = new List<ITrapDefenseSystemVar>(vars.Count);
					for (int i = 0; i < vars.Count; i++)
					{
						_VarsCache.Add(ITrapDefenseSystemVar.Create(vars[i]));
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

	private ITrapDefenseSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrapDefenseSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrapDefenseSystemConfig_SetValue());
	}

	public static ITrapDefenseSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.ITrapDefenseSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrapDefenseSystemConfig
		{
			FbInstance = instance
		};
	}

	public static ITrapDefenseSystemConfig CreateFromSetValue(ITrapDefenseSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrapDefenseSystemConfig
		{
			PocoInterface = value
		};
	}

	public new ITrapDefenseSystemConfig_SetValue ToSetValue()
	{
		return new ITrapDefenseSystemConfig_SetValue
		{
			Type = Type,
			TrapDefenseId = TrapDefenseId,
			Vars = Vars
		};
	}
}
