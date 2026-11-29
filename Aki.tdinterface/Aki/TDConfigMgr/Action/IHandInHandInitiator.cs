using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHandInHandInitiator
{
	protected Aki.TDConfigMgr.Action.Fb.IHandInHandInitiator? FbInstance;

	protected IHandInHandInitiator_SetValue? PocoInterface;

	public virtual IHandInHandInitiatorType Initiator
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Initiator;
			}
			return PocoInterface?.Initiator;
		}
		set
		{
			GetOrCreatePoco().Initiator = value;
		}
	}

	public virtual EHandType HandType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HandType;
			}
			if (PocoInterface == null)
			{
				return EHandType.Left;
			}
			return PocoInterface.HandType;
		}
		set
		{
			GetOrCreatePoco().HandType = value;
		}
	}

	private IHandInHandInitiator_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHandInHandInitiator 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHandInHandInitiator_SetValue());
	}

	public static IHandInHandInitiator Create(Aki.TDConfigMgr.Action.Fb.IHandInHandInitiator? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHandInHandInitiator
		{
			FbInstance = instance
		};
	}

	public static IHandInHandInitiator CreateFromSetValue(IHandInHandInitiator_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHandInHandInitiator
		{
			PocoInterface = value
		};
	}

	public IHandInHandInitiator_SetValue ToSetValue()
	{
		return new IHandInHandInitiator_SetValue
		{
			Initiator = Initiator,
			HandType = HandType
		};
	}
}
