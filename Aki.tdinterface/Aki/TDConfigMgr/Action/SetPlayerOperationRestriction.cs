using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(SetPlayerOperationRestrictionConverter))]
public class SetPlayerOperationRestriction : ActionParams
{
	public string Json = "";

	protected new Aki.TDConfigMgr.Action.Fb.SetPlayerOperationRestriction? FbInstance;

	protected SetPlayerOperationRestriction_SetValue? PocoInterface;

	public virtual EPlayerOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayerOperationType.EnableAll;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private SetPlayerOperationRestriction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetPlayerOperationRestriction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetPlayerOperationRestriction_SetValue());
	}

	public static SetPlayerOperationRestriction Create(Aki.TDConfigMgr.Action.Fb.SetPlayerOperationRestriction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetPlayerOperationRestriction
		{
			FbInstance = instance
		};
	}

	public static SetPlayerOperationRestriction CreateFromSetValue(SetPlayerOperationRestriction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetPlayerOperationRestriction
		{
			PocoInterface = value
		};
	}

	public SetPlayerOperationRestriction_SetValue ToSetValue()
	{
		return new SetPlayerOperationRestriction_SetValue
		{
			Type = Type
		};
	}
}
