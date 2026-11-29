using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IParticipateGroupPatrol : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IParticipateGroupPatrol? FbInstance;

	protected new IParticipateGroupPatrol_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int GroupAiEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GroupAiEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.GroupAiEntityId;
		}
		set
		{
			GetOrCreatePoco().GroupAiEntityId = value;
		}
	}

	private IParticipateGroupPatrol_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IParticipateGroupPatrol 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IParticipateGroupPatrol_SetValue());
	}

	public static IParticipateGroupPatrol Create(Aki.TDConfigMgr.Action.Fb.IParticipateGroupPatrol? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IParticipateGroupPatrol
		{
			FbInstance = instance
		};
	}

	public static IParticipateGroupPatrol CreateFromSetValue(IParticipateGroupPatrol_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IParticipateGroupPatrol
		{
			PocoInterface = value
		};
	}

	public new IParticipateGroupPatrol_SetValue ToSetValue()
	{
		return new IParticipateGroupPatrol_SetValue
		{
			Type = Type,
			GroupAiEntityId = GroupAiEntityId
		};
	}
}
