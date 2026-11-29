using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPointChooseType
{
	protected Aki.TDConfigMgr.Component.Fb.IPointChooseType? FbInstance;

	protected IPointChooseType_SetValue? PocoInterface;

	public virtual EPointChooseType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPointChooseType.SpawnMonsterPoint;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPointChooseType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPointChooseType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPointChooseType_SetValue());
	}

	public static IPointChooseType Create(Aki.TDConfigMgr.Component.Fb.IPointChooseType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPointChooseType
		{
			FbInstance = instance
		};
	}

	public static IPointChooseType CreateFromSetValue(IPointChooseType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPointChooseType
		{
			PocoInterface = value
		};
	}

	public IPointChooseType_SetValue ToSetValue()
	{
		return new IPointChooseType_SetValue
		{
			Type = Type
		};
	}
}
