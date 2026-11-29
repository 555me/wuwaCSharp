using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class UndergroundComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.UndergroundComponent? FbInstance;

	protected new UndergroundComponent_SetValue? PocoInterface;

	private List<IUndergroundStateInfo> _StateInfoCache;

	private bool _StateInfoInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual int TestState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TestState;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TestState;
		}
		set
		{
			GetOrCreatePoco().TestState = value;
		}
	}

	public virtual bool IsRestartPlayer
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsRestartPlayer;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsRestartPlayer;
		}
		set
		{
			GetOrCreatePoco().IsRestartPlayer = value;
		}
	}

	public virtual List<string> DestroyTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DestroyTag;
			}
			return PocoInterface?.DestroyTag;
		}
		set
		{
			GetOrCreatePoco().DestroyTag = value;
		}
	}

	public virtual List<IUndergroundStateInfo> StateInfo
	{
		get
		{
			if (_StateInfoInited)
			{
				return _StateInfoCache;
			}
			_StateInfoInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IUndergroundStateInfo> stateInfo = FbInstance.StateInfo;
				if (stateInfo != null)
				{
					_StateInfoCache = new List<IUndergroundStateInfo>(stateInfo.Count);
					for (int i = 0; i < stateInfo.Count; i++)
					{
						_StateInfoCache.Add(IUndergroundStateInfo.Create(stateInfo[i]));
					}
				}
			}
			else
			{
				_StateInfoCache = PocoInterface?.StateInfo;
			}
			return _StateInfoCache;
		}
		set
		{
			GetOrCreatePoco().StateInfo = value;
			_StateInfoInited = false;
		}
	}

	private UndergroundComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("UndergroundComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new UndergroundComponent_SetValue());
	}

	public static UndergroundComponent Create(Aki.TDConfigMgr.Component.Fb.UndergroundComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new UndergroundComponent
		{
			FbInstance = instance
		};
	}

	public static UndergroundComponent CreateFromSetValue(UndergroundComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new UndergroundComponent
		{
			PocoInterface = value
		};
	}

	public new UndergroundComponent_SetValue ToSetValue()
	{
		return new UndergroundComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			TestState = TestState,
			IsRestartPlayer = IsRestartPlayer,
			DestroyTag = DestroyTag,
			StateInfo = StateInfo
		};
	}
}
