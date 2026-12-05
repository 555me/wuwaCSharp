using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHandInHandInitiatorType
{
	protected Aki.TDConfigMgr.Action.Fb.IHandInHandInitiatorType? FbInstance;

	protected IHandInHandInitiatorType_SetValue? PocoInterface;

	public virtual EHandInHandInitiatorType Type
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

	private IHandInHandInitiatorType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHandInHandInitiatorType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHandInHandInitiatorType_SetValue());
	}

	public static IHandInHandInitiatorType Create(Aki.TDConfigMgr.Action.Fb.IHandInHandInitiatorType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHandInHandInitiatorType
		{
			FbInstance = instance
		};
	}

	public static IHandInHandInitiatorType CreateFromSetValue(IHandInHandInitiatorType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHandInHandInitiatorType
		{
			PocoInterface = value
		};
	}

	public IHandInHandInitiatorType_SetValue ToSetValue()
	{
		return new IHandInHandInitiatorType_SetValue
		{
			Type = Type
		};
	}
}
