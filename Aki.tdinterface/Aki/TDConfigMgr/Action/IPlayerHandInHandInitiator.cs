using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerHandInHandInitiator : IHandInHandInitiatorType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayerHandInHandInitiator? FbInstance;

	protected new IPlayerHandInHandInitiator_SetValue? PocoInterface;

	public override EHandInHandInitiatorType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHandInHandInitiatorType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPlayerHandInHandInitiator_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerHandInHandInitiator_SetValue());
	}

	public static IPlayerHandInHandInitiator Create(Aki.TDConfigMgr.Action.Fb.IPlayerHandInHandInitiator? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerHandInHandInitiator
		{
			FbInstance = instance
		};
	}

	public static IPlayerHandInHandInitiator CreateFromSetValue(IPlayerHandInHandInitiator_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerHandInHandInitiator
		{
			PocoInterface = value
		};
	}

	public new IPlayerHandInHandInitiator_SetValue ToSetValue()
	{
		return new IPlayerHandInHandInitiator_SetValue
		{
			Type = Type
		};
	}
}
