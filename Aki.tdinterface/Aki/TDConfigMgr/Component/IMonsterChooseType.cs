using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterChooseType
{
	protected Aki.TDConfigMgr.Component.Fb.IMonsterChooseType? FbInstance;

	protected IMonsterChooseType_SetValue? PocoInterface;

	public virtual EMonsterChooseType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMonsterChooseType.RandomPoolChoose;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMonsterChooseType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterChooseType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterChooseType_SetValue());
	}

	public static IMonsterChooseType Create(Aki.TDConfigMgr.Component.Fb.IMonsterChooseType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterChooseType
		{
			FbInstance = instance
		};
	}

	public static IMonsterChooseType CreateFromSetValue(IMonsterChooseType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterChooseType
		{
			PocoInterface = value
		};
	}

	public IMonsterChooseType_SetValue ToSetValue()
	{
		return new IMonsterChooseType_SetValue
		{
			Type = Type
		};
	}
}
