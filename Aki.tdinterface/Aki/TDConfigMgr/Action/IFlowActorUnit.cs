using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowActorUnit
{
	protected Aki.TDConfigMgr.Action.Fb.IFlowActorUnit? FbInstance;

	protected IFlowActorUnit_SetValue? PocoInterface;

	private IActorInitialState _InitialStateCache;

	private bool _InitialStateInited;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual int TalkerId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TalkerId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TalkerId;
		}
		set
		{
			GetOrCreatePoco().TalkerId = value;
		}
	}

	public virtual bool IsPlayer
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsPlayer;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsPlayer;
		}
		set
		{
			GetOrCreatePoco().IsPlayer = value;
		}
	}

	public virtual bool IsResetPosition
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsResetPosition;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsResetPosition;
		}
		set
		{
			GetOrCreatePoco().IsResetPosition = value;
		}
	}

	public virtual string? SeqFacePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SeqFacePath;
			}
			return PocoInterface?.SeqFacePath;
		}
		set
		{
			GetOrCreatePoco().SeqFacePath = value;
		}
	}

	public virtual IActorInitialState? InitialState
	{
		get
		{
			if (_InitialStateInited)
			{
				return _InitialStateCache;
			}
			_InitialStateInited = true;
			if (FbInstance != null)
			{
				_InitialStateCache = IActorInitialState.Create(FbInstance.InitialState);
			}
			else
			{
				_InitialStateCache = PocoInterface?.InitialState;
			}
			return _InitialStateCache;
		}
		set
		{
			GetOrCreatePoco().InitialState = value;
			_InitialStateInited = false;
		}
	}

	public virtual string? EdTrialCharacterTemplate
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTrialCharacterTemplate;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTrialCharacterTemplate = value;
		}
	}

	private IFlowActorUnit_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowActorUnit 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowActorUnit_SetValue());
	}

	public static IFlowActorUnit Create(Aki.TDConfigMgr.Action.Fb.IFlowActorUnit? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowActorUnit
		{
			FbInstance = instance
		};
	}

	public static IFlowActorUnit CreateFromSetValue(IFlowActorUnit_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowActorUnit
		{
			PocoInterface = value
		};
	}

	public IFlowActorUnit_SetValue ToSetValue()
	{
		return new IFlowActorUnit_SetValue
		{
			EntityId = EntityId,
			TalkerId = TalkerId,
			IsPlayer = IsPlayer,
			IsResetPosition = IsResetPosition,
			SeqFacePath = SeqFacePath,
			InitialState = InitialState,
			EdTrialCharacterTemplate = EdTrialCharacterTemplate
		};
	}
}
