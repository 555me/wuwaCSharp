using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcGroupSequenceStaticEntityBinding : INpcGroupSequenceBindingBase
{
	protected new Aki.TDConfigMgr.Action.Fb.INpcGroupSequenceStaticEntityBinding? FbInstance;

	protected new INpcGroupSequenceStaticEntityBinding_SetValue? PocoInterface;

	public override ENpcGroupSequenceBindingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcGroupSequenceBindingType.StaticEntity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> Actors
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Actors;
			}
			return PocoInterface?.Actors;
		}
		set
		{
			GetOrCreatePoco().Actors = value;
		}
	}

	private INpcGroupSequenceStaticEntityBinding_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcGroupSequenceStaticEntityBinding 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcGroupSequenceStaticEntityBinding_SetValue());
	}

	public static INpcGroupSequenceStaticEntityBinding Create(Aki.TDConfigMgr.Action.Fb.INpcGroupSequenceStaticEntityBinding? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcGroupSequenceStaticEntityBinding
		{
			FbInstance = instance
		};
	}

	public static INpcGroupSequenceStaticEntityBinding CreateFromSetValue(INpcGroupSequenceStaticEntityBinding_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcGroupSequenceStaticEntityBinding
		{
			PocoInterface = value
		};
	}

	public new INpcGroupSequenceStaticEntityBinding_SetValue ToSetValue()
	{
		return new INpcGroupSequenceStaticEntityBinding_SetValue
		{
			Type = Type,
			Actors = Actors
		};
	}
}
