using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityMatchAllCharacter : IEntityMatchConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IEntityMatchAllCharacter? FbInstance;

	protected new IEntityMatchAllCharacter_SetValue? PocoInterface;

	public override EEntityMatchType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEntityMatchType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEntityMatchAllCharacter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityMatchAllCharacter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityMatchAllCharacter_SetValue());
	}

	public static IEntityMatchAllCharacter Create(Aki.TDConfigMgr.Component.Fb.IEntityMatchAllCharacter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityMatchAllCharacter
		{
			FbInstance = instance
		};
	}

	public static IEntityMatchAllCharacter CreateFromSetValue(IEntityMatchAllCharacter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityMatchAllCharacter
		{
			PocoInterface = value
		};
	}

	public new IEntityMatchAllCharacter_SetValue ToSetValue()
	{
		return new IEntityMatchAllCharacter_SetValue
		{
			Type = Type
		};
	}
}
