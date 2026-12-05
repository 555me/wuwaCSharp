using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAudioStateGroup
{
	protected Aki.TDConfigMgr.Action.Fb.IAudioStateGroup? FbInstance;

	protected IAudioStateGroup_SetValue? PocoInterface;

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

	public virtual List<string> States
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.States;
			}
			return PocoInterface?.States;
		}
		set
		{
			GetOrCreatePoco().States = value;
		}
	}

	private IAudioStateGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAudioStateGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAudioStateGroup_SetValue());
	}

	public static IAudioStateGroup Create(Aki.TDConfigMgr.Action.Fb.IAudioStateGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAudioStateGroup
		{
			FbInstance = instance
		};
	}

	public static IAudioStateGroup CreateFromSetValue(IAudioStateGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAudioStateGroup
		{
			PocoInterface = value
		};
	}

	public IAudioStateGroup_SetValue ToSetValue()
	{
		return new IAudioStateGroup_SetValue
		{
			Group = Group,
			States = States
		};
	}
}
