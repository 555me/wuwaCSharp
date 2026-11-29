using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeActorTalker : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeActorTalker? FbInstance;

	protected ChangeActorTalker_SetValue? PocoInterface;

	public virtual int ActorIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActorIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ActorIndex;
		}
		set
		{
			GetOrCreatePoco().ActorIndex = value;
		}
	}

	public virtual int Talker
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Talker;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Talker;
		}
		set
		{
			GetOrCreatePoco().Talker = value;
		}
	}

	private ChangeActorTalker_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeActorTalker 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeActorTalker_SetValue());
	}

	public static ChangeActorTalker Create(Aki.TDConfigMgr.Action.Fb.ChangeActorTalker? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeActorTalker
		{
			FbInstance = instance
		};
	}

	public static ChangeActorTalker CreateFromSetValue(ChangeActorTalker_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeActorTalker
		{
			PocoInterface = value
		};
	}

	public ChangeActorTalker_SetValue ToSetValue()
	{
		return new ChangeActorTalker_SetValue
		{
			ActorIndex = ActorIndex,
			Talker = Talker
		};
	}
}
