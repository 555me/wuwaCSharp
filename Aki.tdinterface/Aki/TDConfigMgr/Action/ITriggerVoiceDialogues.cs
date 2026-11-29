using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITriggerVoiceDialogues : IInteractEffect
{
	protected new Aki.TDConfigMgr.Action.Fb.ITriggerVoiceDialogues? FbInstance;

	protected new ITriggerVoiceDialogues_SetValue? PocoInterface;

	private PlayFlow _FlowCache;

	private bool _FlowInited;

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

	public virtual PlayFlow Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			if (FbInstance != null)
			{
				_FlowCache = PlayFlow.Create(FbInstance.Flow);
			}
			else
			{
				_FlowCache = PocoInterface?.Flow;
			}
			return _FlowCache;
		}
		set
		{
			GetOrCreatePoco().Flow = value;
			_FlowInited = false;
		}
	}

	public virtual bool? ShowTalker
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowTalker;
			}
			return PocoInterface?.ShowTalker;
		}
		set
		{
			GetOrCreatePoco().ShowTalker = value;
		}
	}

	private ITriggerVoiceDialogues_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITriggerVoiceDialogues 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITriggerVoiceDialogues_SetValue());
	}

	public static ITriggerVoiceDialogues Create(Aki.TDConfigMgr.Action.Fb.ITriggerVoiceDialogues? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITriggerVoiceDialogues
		{
			FbInstance = instance
		};
	}

	public static ITriggerVoiceDialogues CreateFromSetValue(ITriggerVoiceDialogues_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITriggerVoiceDialogues
		{
			PocoInterface = value
		};
	}

	public new ITriggerVoiceDialogues_SetValue ToSetValue()
	{
		return new ITriggerVoiceDialogues_SetValue
		{
			Type = Type,
			DelayTime = DelayTime,
			Flow = Flow,
			ShowTalker = ShowTalker
		};
	}
}
