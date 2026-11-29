using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGroupFinishDestroy : IGroupFinishConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IGroupFinishDestroy? FbInstance;

	protected new IGroupFinishDestroy_SetValue? PocoInterface;

	private IEntityState _SwitchSpecifiedStatusCache;

	private bool _SwitchSpecifiedStatusInited;

	public override EGroupFinishConfig Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGroupFinishConfig.Silence;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IEntityState? SwitchSpecifiedStatus
	{
		get
		{
			if (_SwitchSpecifiedStatusInited)
			{
				return _SwitchSpecifiedStatusCache;
			}
			_SwitchSpecifiedStatusInited = true;
			if (FbInstance != null)
			{
				_SwitchSpecifiedStatusCache = IEntityState.Create(FbInstance.SwitchSpecifiedStatus);
			}
			else
			{
				_SwitchSpecifiedStatusCache = PocoInterface?.SwitchSpecifiedStatus;
			}
			return _SwitchSpecifiedStatusCache;
		}
		set
		{
			GetOrCreatePoco().SwitchSpecifiedStatus = value;
			_SwitchSpecifiedStatusInited = false;
		}
	}

	private IGroupFinishDestroy_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupFinishDestroy 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupFinishDestroy_SetValue());
	}

	public static IGroupFinishDestroy Create(Aki.TDConfigMgr.Component.Fb.IGroupFinishDestroy? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupFinishDestroy
		{
			FbInstance = instance
		};
	}

	public static IGroupFinishDestroy CreateFromSetValue(IGroupFinishDestroy_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupFinishDestroy
		{
			PocoInterface = value
		};
	}

	public new IGroupFinishDestroy_SetValue ToSetValue()
	{
		return new IGroupFinishDestroy_SetValue
		{
			Type = Type,
			SwitchSpecifiedStatus = SwitchSpecifiedStatus
		};
	}
}
