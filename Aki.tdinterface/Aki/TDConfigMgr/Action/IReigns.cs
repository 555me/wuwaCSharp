using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IReigns : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IReigns? FbInstance;

	protected new IReigns_SetValue? PocoInterface;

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

	public virtual int ReignsId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ReignsId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ReignsId;
		}
		set
		{
			GetOrCreatePoco().ReignsId = value;
		}
	}

	private IReigns_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IReigns 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IReigns_SetValue());
	}

	public static IReigns Create(Aki.TDConfigMgr.Action.Fb.IReigns? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IReigns
		{
			FbInstance = instance
		};
	}

	public static IReigns CreateFromSetValue(IReigns_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IReigns
		{
			PocoInterface = value
		};
	}

	public new IReigns_SetValue ToSetValue()
	{
		return new IReigns_SetValue
		{
			Type = Type,
			ReignsId = ReignsId
		};
	}
}
