using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBrokenRock : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IBrokenRock? FbInstance;

	protected new IBrokenRock_SetValue? PocoInterface;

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

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private IBrokenRock_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBrokenRock 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBrokenRock_SetValue());
	}

	public static IBrokenRock Create(Aki.TDConfigMgr.Action.Fb.IBrokenRock? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBrokenRock
		{
			FbInstance = instance
		};
	}

	public static IBrokenRock CreateFromSetValue(IBrokenRock_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBrokenRock
		{
			PocoInterface = value
		};
	}

	public new IBrokenRock_SetValue ToSetValue()
	{
		return new IBrokenRock_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
