using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGameplayPose1Interact : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IGameplayPose1Interact? FbInstance;

	protected new IGameplayPose1Interact_SetValue? PocoInterface;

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

	private IGameplayPose1Interact_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGameplayPose1Interact 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGameplayPose1Interact_SetValue());
	}

	public static IGameplayPose1Interact Create(Aki.TDConfigMgr.Action.Fb.IGameplayPose1Interact? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGameplayPose1Interact
		{
			FbInstance = instance
		};
	}

	public static IGameplayPose1Interact CreateFromSetValue(IGameplayPose1Interact_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGameplayPose1Interact
		{
			PocoInterface = value
		};
	}

	public new IGameplayPose1Interact_SetValue ToSetValue()
	{
		return new IGameplayPose1Interact_SetValue
		{
			Type = Type
		};
	}
}
