using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGameplayPose3Interact : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IGameplayPose3Interact? FbInstance;

	protected new IGameplayPose3Interact_SetValue? PocoInterface;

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

	private IGameplayPose3Interact_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGameplayPose3Interact 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGameplayPose3Interact_SetValue());
	}

	public static IGameplayPose3Interact Create(Aki.TDConfigMgr.Action.Fb.IGameplayPose3Interact? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGameplayPose3Interact
		{
			FbInstance = instance
		};
	}

	public static IGameplayPose3Interact CreateFromSetValue(IGameplayPose3Interact_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGameplayPose3Interact
		{
			PocoInterface = value
		};
	}

	public new IGameplayPose3Interact_SetValue ToSetValue()
	{
		return new IGameplayPose3Interact_SetValue
		{
			Type = Type
		};
	}
}
