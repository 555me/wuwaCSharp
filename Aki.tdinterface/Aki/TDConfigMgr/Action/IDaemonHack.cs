using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDaemonHack : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IDaemonHack? FbInstance;

	protected new IDaemonHack_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> Ids
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Ids;
			}
			return PocoInterface?.Ids;
		}
		set
		{
			GetOrCreatePoco().Ids = value;
		}
	}

	public virtual bool? FinishOnClose
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FinishOnClose;
			}
			return PocoInterface?.FinishOnClose;
		}
		set
		{
			GetOrCreatePoco().FinishOnClose = value;
		}
	}

	private IDaemonHack_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDaemonHack 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDaemonHack_SetValue());
	}

	public static IDaemonHack Create(Aki.TDConfigMgr.Action.Fb.IDaemonHack? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDaemonHack
		{
			FbInstance = instance
		};
	}

	public static IDaemonHack CreateFromSetValue(IDaemonHack_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDaemonHack
		{
			PocoInterface = value
		};
	}

	public new IDaemonHack_SetValue ToSetValue()
	{
		return new IDaemonHack_SetValue
		{
			Type = Type,
			Ids = Ids,
			FinishOnClose = FinishOnClose
		};
	}
}
