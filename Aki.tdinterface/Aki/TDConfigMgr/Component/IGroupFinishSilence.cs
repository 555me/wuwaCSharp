using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGroupFinishSilence : IGroupFinishConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IGroupFinishSilence? FbInstance;

	protected new IGroupFinishSilence_SetValue? PocoInterface;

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

	private IGroupFinishSilence_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupFinishSilence 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupFinishSilence_SetValue());
	}

	public static IGroupFinishSilence Create(Aki.TDConfigMgr.Component.Fb.IGroupFinishSilence? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupFinishSilence
		{
			FbInstance = instance
		};
	}

	public static IGroupFinishSilence CreateFromSetValue(IGroupFinishSilence_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupFinishSilence
		{
			PocoInterface = value
		};
	}

	public new IGroupFinishSilence_SetValue ToSetValue()
	{
		return new IGroupFinishSilence_SetValue
		{
			Type = Type,
			SwitchSpecifiedStatus = SwitchSpecifiedStatus
		};
	}
}
