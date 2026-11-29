using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IMotorFightSystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IMotorFightSystemConfig? FbInstance;

	protected new IMotorFightSystemConfig_SetValue? PocoInterface;

	private List<IMotorFightSystemVar> _VarsCache;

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

	public virtual List<IMotorFightSystemVar> Vars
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
				List<Aki.TDConfigMgr.Quest.Fb.IMotorFightSystemVar> vars = FbInstance.Vars;
				if (vars != null)
				{
					_VarsCache = new List<IMotorFightSystemVar>(vars.Count);
					for (int i = 0; i < vars.Count; i++)
					{
						_VarsCache.Add(IMotorFightSystemVar.Create(vars[i]));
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

	private IMotorFightSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorFightSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorFightSystemConfig_SetValue());
	}

	public static IMotorFightSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.IMotorFightSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorFightSystemConfig
		{
			FbInstance = instance
		};
	}

	public static IMotorFightSystemConfig CreateFromSetValue(IMotorFightSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorFightSystemConfig
		{
			PocoInterface = value
		};
	}

	public new IMotorFightSystemConfig_SetValue ToSetValue()
	{
		return new IMotorFightSystemConfig_SetValue
		{
			Type = Type,
			Vars = Vars
		};
	}
}
