using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFaithJump : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFaithJump? FbInstance;

	protected new IFaithJump_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFaithJump_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IFaithJump_SetValue());
	}

	public static IFaithJump Create(Aki.TDConfigMgr.Action.Fb.IFaithJump? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFaithJump
		{
			FbInstance = instance
		};
	}

	public static IFaithJump CreateFromSetValue(IFaithJump_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFaithJump
		{
			PocoInterface = value
		};
	}

	public new IFaithJump_SetValue ToSetValue()
	{
		return new IFaithJump_SetValue
		{
			Type = Type
		};
	}
}
