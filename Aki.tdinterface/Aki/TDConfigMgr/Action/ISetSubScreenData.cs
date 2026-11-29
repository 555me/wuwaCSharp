using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetSubScreenData
{
	protected Aki.TDConfigMgr.Action.Fb.ISetSubScreenData? FbInstance;

	protected ISetSubScreenData_SetValue? PocoInterface;

	private ISubScreenConfig _TargetSubScreenConfigCache;

	private bool _TargetSubScreenConfigInited;

	private ISubScreenTransition _TransitionCache;

	private bool _TransitionInited;

	public virtual IScreenType TargetScreen
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetScreen;
			}
			return PocoInterface?.TargetScreen;
		}
		set
		{
			GetOrCreatePoco().TargetScreen = value;
		}
	}

	public virtual ISubScreenConfig TargetSubScreenConfig
	{
		get
		{
			if (_TargetSubScreenConfigInited)
			{
				return _TargetSubScreenConfigCache;
			}
			_TargetSubScreenConfigInited = true;
			if (FbInstance != null)
			{
				_TargetSubScreenConfigCache = ISubScreenConfig.Create(FbInstance.TargetSubScreenConfig);
			}
			else
			{
				_TargetSubScreenConfigCache = PocoInterface?.TargetSubScreenConfig;
			}
			return _TargetSubScreenConfigCache;
		}
		set
		{
			GetOrCreatePoco().TargetSubScreenConfig = value;
			_TargetSubScreenConfigInited = false;
		}
	}

	public virtual ISubScreenTransition Transition
	{
		get
		{
			if (_TransitionInited)
			{
				return _TransitionCache;
			}
			_TransitionInited = true;
			if (FbInstance != null)
			{
				_TransitionCache = ISubScreenTransition.Create(FbInstance.Transition);
			}
			else
			{
				_TransitionCache = PocoInterface?.Transition;
			}
			return _TransitionCache;
		}
		set
		{
			GetOrCreatePoco().Transition = value;
			_TransitionInited = false;
		}
	}

	private ISetSubScreenData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetSubScreenData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetSubScreenData_SetValue());
	}

	public static ISetSubScreenData Create(Aki.TDConfigMgr.Action.Fb.ISetSubScreenData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetSubScreenData
		{
			FbInstance = instance
		};
	}

	public static ISetSubScreenData CreateFromSetValue(ISetSubScreenData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetSubScreenData
		{
			PocoInterface = value
		};
	}

	public ISetSubScreenData_SetValue ToSetValue()
	{
		return new ISetSubScreenData_SetValue
		{
			TargetScreen = TargetScreen,
			TargetSubScreenConfig = TargetSubScreenConfig,
			Transition = Transition
		};
	}
}
