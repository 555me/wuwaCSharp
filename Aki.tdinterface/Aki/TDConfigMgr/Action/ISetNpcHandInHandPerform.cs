using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetNpcHandInHandPerform : ISetNpcGroupPerformType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetNpcHandInHandPerform? FbInstance;

	protected new ISetNpcHandInHandPerform_SetValue? PocoInterface;

	private IHandInHandInitiator _InitiatorCache;

	private bool _InitiatorInited;

	public override ENpcGroupPerformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcGroupPerformType.HandInHand;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IHandInHandInitiator Initiator
	{
		get
		{
			if (_InitiatorInited)
			{
				return _InitiatorCache;
			}
			_InitiatorInited = true;
			if (FbInstance != null)
			{
				_InitiatorCache = IHandInHandInitiator.Create(FbInstance.Initiator);
			}
			else
			{
				_InitiatorCache = PocoInterface?.Initiator;
			}
			return _InitiatorCache;
		}
		set
		{
			GetOrCreatePoco().Initiator = value;
			_InitiatorInited = false;
		}
	}

	public virtual int Follower
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Follower;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Follower;
		}
		set
		{
			GetOrCreatePoco().Follower = value;
		}
	}

	private ISetNpcHandInHandPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetNpcHandInHandPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetNpcHandInHandPerform_SetValue());
	}

	public static ISetNpcHandInHandPerform Create(Aki.TDConfigMgr.Action.Fb.ISetNpcHandInHandPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetNpcHandInHandPerform
		{
			FbInstance = instance
		};
	}

	public static ISetNpcHandInHandPerform CreateFromSetValue(ISetNpcHandInHandPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetNpcHandInHandPerform
		{
			PocoInterface = value
		};
	}

	public new ISetNpcHandInHandPerform_SetValue ToSetValue()
	{
		return new ISetNpcHandInHandPerform_SetValue
		{
			Type = Type,
			Initiator = Initiator,
			Follower = Follower
		};
	}
}
