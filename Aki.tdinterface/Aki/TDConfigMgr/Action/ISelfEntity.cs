using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISelfEntity : ITargetEntityType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISelfEntity? FbInstance;

	protected new ISelfEntity_SetValue? PocoInterface;

	public override ETargetEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetEntityType.Target;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISelfEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISelfEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISelfEntity_SetValue());
	}

	public static ISelfEntity Create(Aki.TDConfigMgr.Action.Fb.ISelfEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISelfEntity
		{
			FbInstance = instance
		};
	}

	public static ISelfEntity CreateFromSetValue(ISelfEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISelfEntity
		{
			PocoInterface = value
		};
	}

	public new ISelfEntity_SetValue ToSetValue()
	{
		return new ISelfEntity_SetValue
		{
			Type = Type
		};
	}
}
