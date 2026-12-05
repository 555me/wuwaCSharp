using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientModifySelfTarget : IClientModifyTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientModifySelfTarget? FbInstance;

	protected new IClientModifySelfTarget_SetValue? PocoInterface;

	public override EClientModifyTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientModifyTargetType.Self;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IClientModifySelfTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientModifySelfTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientModifySelfTarget_SetValue());
	}

	public static IClientModifySelfTarget Create(Aki.TDConfigMgr.Action.Fb.IClientModifySelfTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientModifySelfTarget
		{
			FbInstance = instance
		};
	}

	public static IClientModifySelfTarget CreateFromSetValue(IClientModifySelfTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientModifySelfTarget
		{
			PocoInterface = value
		};
	}

	public new IClientModifySelfTarget_SetValue ToSetValue()
	{
		return new IClientModifySelfTarget_SetValue
		{
			Type = Type
		};
	}
}
