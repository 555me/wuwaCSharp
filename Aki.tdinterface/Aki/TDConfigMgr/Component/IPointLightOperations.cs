using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPointLightOperations
{
	protected Aki.TDConfigMgr.Component.Fb.IPointLightOperations? FbInstance;

	protected IPointLightOperations_SetValue? PocoInterface;

	private IEntityMatch _MatchCache;

	private bool _MatchInited;

	public virtual IEntityMatch Match
	{
		get
		{
			if (_MatchInited)
			{
				return _MatchCache;
			}
			_MatchInited = true;
			if (FbInstance != null)
			{
				_MatchCache = IEntityMatch.Create(FbInstance.Match);
			}
			else
			{
				_MatchCache = PocoInterface?.Match;
			}
			return _MatchCache;
		}
		set
		{
			GetOrCreatePoco().Match = value;
			_MatchInited = false;
		}
	}

	public virtual string SwitchToTargetState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SwitchToTargetState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SwitchToTargetState;
		}
		set
		{
			GetOrCreatePoco().SwitchToTargetState = value;
		}
	}

	private IPointLightOperations_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPointLightOperations 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPointLightOperations_SetValue());
	}

	public static IPointLightOperations Create(Aki.TDConfigMgr.Component.Fb.IPointLightOperations? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPointLightOperations
		{
			FbInstance = instance
		};
	}

	public static IPointLightOperations CreateFromSetValue(IPointLightOperations_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPointLightOperations
		{
			PocoInterface = value
		};
	}

	public IPointLightOperations_SetValue ToSetValue()
	{
		return new IPointLightOperations_SetValue
		{
			Match = Match,
			SwitchToTargetState = SwitchToTargetState
		};
	}
}
