using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAudioState
{
	protected Aki.TDConfigMgr.Action.Fb.IAudioState? FbInstance;

	protected IAudioState_SetValue? PocoInterface;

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

	private IAudioState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAudioState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAudioState_SetValue());
	}

	public static IAudioState Create(Aki.TDConfigMgr.Action.Fb.IAudioState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAudioState
		{
			FbInstance = instance
		};
	}

	public static IAudioState CreateFromSetValue(IAudioState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAudioState
		{
			PocoInterface = value
		};
	}

	public IAudioState_SetValue ToSetValue()
	{
		return new IAudioState_SetValue
		{
			Group = Group,
			State = State
		};
	}
}
