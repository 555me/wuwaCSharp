using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IFlagChallengeSystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IFlagChallengeSystemConfig? FbInstance;

	protected new IFlagChallengeSystemConfig_SetValue? PocoInterface;

	private List<IFlagChallengeSystemVar> _VarsCache;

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

	public virtual List<IFlagChallengeSystemVar> Vars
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
				List<Aki.TDConfigMgr.Quest.Fb.IFlagChallengeSystemVar> vars = FbInstance.Vars;
				if (vars != null)
				{
					_VarsCache = new List<IFlagChallengeSystemVar>(vars.Count);
					for (int i = 0; i < vars.Count; i++)
					{
						_VarsCache.Add(IFlagChallengeSystemVar.Create(vars[i]));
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

	private IFlagChallengeSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlagChallengeSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlagChallengeSystemConfig_SetValue());
	}

	public static IFlagChallengeSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.IFlagChallengeSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlagChallengeSystemConfig
		{
			FbInstance = instance
		};
	}

	public static IFlagChallengeSystemConfig CreateFromSetValue(IFlagChallengeSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlagChallengeSystemConfig
		{
			PocoInterface = value
		};
	}

	public new IFlagChallengeSystemConfig_SetValue ToSetValue()
	{
		return new IFlagChallengeSystemConfig_SetValue
		{
			Type = Type,
			Vars = Vars
		};
	}
}
