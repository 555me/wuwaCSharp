using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientModifyPlayerTarget : IClientModifyTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientModifyPlayerTarget? FbInstance;

	protected new IClientModifyPlayerTarget_SetValue? PocoInterface;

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

	private IClientModifyPlayerTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IClientModifyPlayerTarget_SetValue());
	}

	public static IClientModifyPlayerTarget Create(Aki.TDConfigMgr.Action.Fb.IClientModifyPlayerTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientModifyPlayerTarget
		{
			FbInstance = instance
		};
	}

	public static IClientModifyPlayerTarget CreateFromSetValue(IClientModifyPlayerTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientModifyPlayerTarget
		{
			PocoInterface = value
		};
	}

	public new IClientModifyPlayerTarget_SetValue ToSetValue()
	{
		return new IClientModifyPlayerTarget_SetValue
		{
			Type = Type
		};
	}
}
