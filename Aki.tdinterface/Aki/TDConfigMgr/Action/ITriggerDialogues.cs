using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITriggerDialogues : IInteractEffect
{
	protected new Aki.TDConfigMgr.Action.Fb.ITriggerDialogues? FbInstance;

	protected new ITriggerDialogues_SetValue? PocoInterface;

	private IFocusObject _FocusObjectCache;

	private bool _FocusObjectInited;

	public override EInteractEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractEffectType.ModifyTipText;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override float? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	public virtual List<string> Talks
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Talks;
			}
			return PocoInterface?.Talks;
		}
		set
		{
			GetOrCreatePoco().Talks = value;
		}
	}

	public virtual IFocusObject? FocusObject
	{
		get
		{
			if (_FocusObjectInited)
			{
				return _FocusObjectCache;
			}
			_FocusObjectInited = true;
			if (FbInstance != null)
			{
				_FocusObjectCache = IFocusObject.Create(FbInstance.FocusObject);
			}
			else
			{
				_FocusObjectCache = PocoInterface?.FocusObject;
			}
			return _FocusObjectCache;
		}
		set
		{
			GetOrCreatePoco().FocusObject = value;
			_FocusObjectInited = false;
		}
	}

	private ITriggerDialogues_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITriggerDialogues 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITriggerDialogues_SetValue());
	}

	public static ITriggerDialogues Create(Aki.TDConfigMgr.Action.Fb.ITriggerDialogues? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITriggerDialogues
		{
			FbInstance = instance
		};
	}

	public static ITriggerDialogues CreateFromSetValue(ITriggerDialogues_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITriggerDialogues
		{
			PocoInterface = value
		};
	}

	public new ITriggerDialogues_SetValue ToSetValue()
	{
		return new ITriggerDialogues_SetValue
		{
			Type = Type,
			DelayTime = DelayTime,
			Talks = Talks,
			FocusObject = FocusObject
		};
	}
}
