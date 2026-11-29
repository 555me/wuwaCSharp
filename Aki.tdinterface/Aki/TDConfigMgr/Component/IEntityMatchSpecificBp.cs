using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityMatchSpecificBp : IEntityMatchConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IEntityMatchSpecificBp? FbInstance;

	protected new IEntityMatchSpecificBp_SetValue? PocoInterface;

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

	public virtual List<string> SpecificBpList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpecificBpList;
			}
			return PocoInterface?.SpecificBpList;
		}
		set
		{
			GetOrCreatePoco().SpecificBpList = value;
		}
	}

	private IEntityMatchSpecificBp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityMatchSpecificBp 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityMatchSpecificBp_SetValue());
	}

	public static IEntityMatchSpecificBp Create(Aki.TDConfigMgr.Component.Fb.IEntityMatchSpecificBp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityMatchSpecificBp
		{
			FbInstance = instance
		};
	}

	public static IEntityMatchSpecificBp CreateFromSetValue(IEntityMatchSpecificBp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityMatchSpecificBp
		{
			PocoInterface = value
		};
	}

	public new IEntityMatchSpecificBp_SetValue ToSetValue()
	{
		return new IEntityMatchSpecificBp_SetValue
		{
			Type = Type,
			SpecificBpList = SpecificBpList
		};
	}
}
