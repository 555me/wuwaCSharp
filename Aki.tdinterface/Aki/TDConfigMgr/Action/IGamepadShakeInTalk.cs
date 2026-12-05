using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGamepadShakeInTalk
{
	protected Aki.TDConfigMgr.Action.Fb.IGamepadShakeInTalk? FbInstance;

	protected IGamepadShakeInTalk_SetValue? PocoInterface;

	private IGamepadShakeOptions _OptionsCache;

	private bool _OptionsInited;

	public virtual float DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	public virtual IGamepadShakeOptions Options
	{
		get
		{
			if (_OptionsInited)
			{
				return _OptionsCache;
			}
			_OptionsInited = true;
			if (FbInstance != null)
			{
				_OptionsCache = IGamepadShakeOptions.Create(FbInstance.Options);
			}
			else
			{
				_OptionsCache = PocoInterface?.Options;
			}
			return _OptionsCache;
		}
		set
		{
			GetOrCreatePoco().Options = value;
			_OptionsInited = false;
		}
	}

	private IGamepadShakeInTalk_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGamepadShakeInTalk 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGamepadShakeInTalk_SetValue());
	}

	public static IGamepadShakeInTalk Create(Aki.TDConfigMgr.Action.Fb.IGamepadShakeInTalk? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGamepadShakeInTalk
		{
			FbInstance = instance
		};
	}

	public static IGamepadShakeInTalk CreateFromSetValue(IGamepadShakeInTalk_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGamepadShakeInTalk
		{
			PocoInterface = value
		};
	}

	public IGamepadShakeInTalk_SetValue ToSetValue()
	{
		return new IGamepadShakeInTalk_SetValue
		{
			DelayTime = DelayTime,
			Options = Options
		};
	}
}
