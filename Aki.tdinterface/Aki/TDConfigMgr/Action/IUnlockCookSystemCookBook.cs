using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUnlockCookSystemCookBook : IUnlockCookSystemType
{
	protected new Aki.TDConfigMgr.Action.Fb.IUnlockCookSystemCookBook? FbInstance;

	protected new IUnlockCookSystemCookBook_SetValue? PocoInterface;

	public override EUnlockCookSystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EUnlockCookSystemType.UnlockCookBook;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int CookBookId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CookBookId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CookBookId;
		}
		set
		{
			GetOrCreatePoco().CookBookId = value;
		}
	}

	private IUnlockCookSystemCookBook_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUnlockCookSystemCookBook 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUnlockCookSystemCookBook_SetValue());
	}

	public static IUnlockCookSystemCookBook Create(Aki.TDConfigMgr.Action.Fb.IUnlockCookSystemCookBook? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUnlockCookSystemCookBook
		{
			FbInstance = instance
		};
	}

	public static IUnlockCookSystemCookBook CreateFromSetValue(IUnlockCookSystemCookBook_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUnlockCookSystemCookBook
		{
			PocoInterface = value
		};
	}

	public new IUnlockCookSystemCookBook_SetValue ToSetValue()
	{
		return new IUnlockCookSystemCookBook_SetValue
		{
			Type = Type,
			CookBookId = CookBookId
		};
	}
}
