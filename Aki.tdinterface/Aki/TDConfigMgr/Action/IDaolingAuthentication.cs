using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDaolingAuthentication : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IDaolingAuthentication? FbInstance;

	protected new IDaolingAuthentication_SetValue? PocoInterface;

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

	private IDaolingAuthentication_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDaolingAuthentication 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDaolingAuthentication_SetValue());
	}

	public static IDaolingAuthentication Create(Aki.TDConfigMgr.Action.Fb.IDaolingAuthentication? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDaolingAuthentication
		{
			FbInstance = instance
		};
	}

	public static IDaolingAuthentication CreateFromSetValue(IDaolingAuthentication_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDaolingAuthentication
		{
			PocoInterface = value
		};
	}

	public new IDaolingAuthentication_SetValue ToSetValue()
	{
		return new IDaolingAuthentication_SetValue
		{
			Type = Type
		};
	}
}
