using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IWriteLetter : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IWriteLetter? FbInstance;

	protected new IWriteLetter_SetValue? PocoInterface;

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

	private IWriteLetter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWriteLetter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWriteLetter_SetValue());
	}

	public static IWriteLetter Create(Aki.TDConfigMgr.Action.Fb.IWriteLetter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWriteLetter
		{
			FbInstance = instance
		};
	}

	public static IWriteLetter CreateFromSetValue(IWriteLetter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWriteLetter
		{
			PocoInterface = value
		};
	}

	public new IWriteLetter_SetValue ToSetValue()
	{
		return new IWriteLetter_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
