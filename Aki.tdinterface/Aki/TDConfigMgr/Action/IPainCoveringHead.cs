using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPainCoveringHead : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPainCoveringHead? FbInstance;

	protected new IPainCoveringHead_SetValue? PocoInterface;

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

	private IPainCoveringHead_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPainCoveringHead 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPainCoveringHead_SetValue());
	}

	public static IPainCoveringHead Create(Aki.TDConfigMgr.Action.Fb.IPainCoveringHead? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPainCoveringHead
		{
			FbInstance = instance
		};
	}

	public static IPainCoveringHead CreateFromSetValue(IPainCoveringHead_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPainCoveringHead
		{
			PocoInterface = value
		};
	}

	public new IPainCoveringHead_SetValue ToSetValue()
	{
		return new IPainCoveringHead_SetValue
		{
			Type = Type
		};
	}
}
