using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpawnMonsterPreConditonType
{
	protected Aki.TDConfigMgr.Component.Fb.ISpawnMonsterPreConditonType? FbInstance;

	protected ISpawnMonsterPreConditonType_SetValue? PocoInterface;

	public virtual ESpawnMonsterPreCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpawnMonsterPreCondition.DependOnPreceding;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISpawnMonsterPreConditonType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpawnMonsterPreConditonType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpawnMonsterPreConditonType_SetValue());
	}

	public static ISpawnMonsterPreConditonType Create(Aki.TDConfigMgr.Component.Fb.ISpawnMonsterPreConditonType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpawnMonsterPreConditonType
		{
			FbInstance = instance
		};
	}

	public static ISpawnMonsterPreConditonType CreateFromSetValue(ISpawnMonsterPreConditonType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpawnMonsterPreConditonType
		{
			PocoInterface = value
		};
	}

	public ISpawnMonsterPreConditonType_SetValue ToSetValue()
	{
		return new ISpawnMonsterPreConditonType_SetValue
		{
			Type = Type
		};
	}
}
