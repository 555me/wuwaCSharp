using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IChildStateChangedConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IChildStateChangedConfig? FbInstance;

	protected IChildStateChangedConfig_SetValue? PocoInterface;

	private IDelayChangeState _DelayChangeStateCache;

	private bool _DelayChangeStateInited;

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	public virtual IDelayChangeState? DelayChangeState
	{
		get
		{
			if (_DelayChangeStateInited)
			{
				return _DelayChangeStateCache;
			}
			_DelayChangeStateInited = true;
			if (FbInstance != null)
			{
				_DelayChangeStateCache = IDelayChangeState.Create(FbInstance.DelayChangeState);
			}
			else
			{
				_DelayChangeStateCache = PocoInterface?.DelayChangeState;
			}
			return _DelayChangeStateCache;
		}
		set
		{
			GetOrCreatePoco().DelayChangeState = value;
			_DelayChangeStateInited = false;
		}
	}

	private IChildStateChangedConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChildStateChangedConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChildStateChangedConfig_SetValue());
	}

	public static IChildStateChangedConfig Create(Aki.TDConfigMgr.Component.Fb.IChildStateChangedConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChildStateChangedConfig
		{
			FbInstance = instance
		};
	}

	public static IChildStateChangedConfig CreateFromSetValue(IChildStateChangedConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChildStateChangedConfig
		{
			PocoInterface = value
		};
	}

	public IChildStateChangedConfig_SetValue ToSetValue()
	{
		return new IChildStateChangedConfig_SetValue
		{
			State = State,
			DelayChangeState = DelayChangeState
		};
	}
}
