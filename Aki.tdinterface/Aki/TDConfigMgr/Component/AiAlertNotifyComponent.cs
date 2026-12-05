using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class AiAlertNotifyComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.AiAlertNotifyComponent? FbInstance;

	protected new AiAlertNotifyComponent_SetValue? PocoInterface;

	private IExtraAiAlert _ExtraAiAlertCache;

	private bool _ExtraAiAlertInited;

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

	public virtual IExtraAiAlert ExtraAiAlert
	{
		get
		{
			if (_ExtraAiAlertInited)
			{
				return _ExtraAiAlertCache;
			}
			_ExtraAiAlertInited = true;
			if (FbInstance != null)
			{
				_ExtraAiAlertCache = IExtraAiAlert.Create(FbInstance.ExtraAiAlert);
			}
			else
			{
				_ExtraAiAlertCache = PocoInterface?.ExtraAiAlert;
			}
			return _ExtraAiAlertCache;
		}
		set
		{
			GetOrCreatePoco().ExtraAiAlert = value;
			_ExtraAiAlertInited = false;
		}
	}

	public virtual List<int>? ExcludeEntities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExcludeEntities;
			}
			return PocoInterface?.ExcludeEntities;
		}
		set
		{
			GetOrCreatePoco().ExcludeEntities = value;
		}
	}

	public virtual string? AlertSound
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AlertSound;
			}
			return PocoInterface?.AlertSound;
		}
		set
		{
			GetOrCreatePoco().AlertSound = value;
		}
	}

	private AiAlertNotifyComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AiAlertNotifyComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AiAlertNotifyComponent_SetValue());
	}

	public static AiAlertNotifyComponent Create(Aki.TDConfigMgr.Component.Fb.AiAlertNotifyComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AiAlertNotifyComponent
		{
			FbInstance = instance
		};
	}

	public static AiAlertNotifyComponent CreateFromSetValue(AiAlertNotifyComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AiAlertNotifyComponent
		{
			PocoInterface = value
		};
	}

	public new AiAlertNotifyComponent_SetValue ToSetValue()
	{
		return new AiAlertNotifyComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			ExtraAiAlert = ExtraAiAlert,
			ExcludeEntities = ExcludeEntities,
			AlertSound = AlertSound
		};
	}
}
