using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDollGrabStageAudioState
{
	protected Aki.TDConfigMgr.Component.Fb.IDollGrabStageAudioState? FbInstance;

	protected IDollGrabStageAudioState_SetValue? PocoInterface;

	public virtual string Group
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Group;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Group;
		}
		set
		{
			GetOrCreatePoco().Group = value;
		}
	}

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

	private IDollGrabStageAudioState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDollGrabStageAudioState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDollGrabStageAudioState_SetValue());
	}

	public static IDollGrabStageAudioState Create(Aki.TDConfigMgr.Component.Fb.IDollGrabStageAudioState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDollGrabStageAudioState
		{
			FbInstance = instance
		};
	}

	public static IDollGrabStageAudioState CreateFromSetValue(IDollGrabStageAudioState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDollGrabStageAudioState
		{
			PocoInterface = value
		};
	}

	public IDollGrabStageAudioState_SetValue ToSetValue()
	{
		return new IDollGrabStageAudioState_SetValue
		{
			Group = Group,
			State = State
		};
	}
}
