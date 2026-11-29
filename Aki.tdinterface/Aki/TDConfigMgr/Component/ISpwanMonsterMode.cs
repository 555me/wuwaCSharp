using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpwanMonsterMode
{
	protected Aki.TDConfigMgr.Component.Fb.ISpwanMonsterMode? FbInstance;

	protected ISpwanMonsterMode_SetValue? PocoInterface;

	public virtual ESpawnMonsterConstraint Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpawnMonsterConstraint.CharacterForwardAnnularSector;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISpwanMonsterMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpwanMonsterMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpwanMonsterMode_SetValue());
	}

	public static ISpwanMonsterMode Create(Aki.TDConfigMgr.Component.Fb.ISpwanMonsterMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpwanMonsterMode
		{
			FbInstance = instance
		};
	}

	public static ISpwanMonsterMode CreateFromSetValue(ISpwanMonsterMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpwanMonsterMode
		{
			PocoInterface = value
		};
	}

	public ISpwanMonsterMode_SetValue ToSetValue()
	{
		return new ISpwanMonsterMode_SetValue
		{
			Type = Type
		};
	}
}
