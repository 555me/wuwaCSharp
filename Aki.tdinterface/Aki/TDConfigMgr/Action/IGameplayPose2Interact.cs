using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGameplayPose2Interact : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IGameplayPose2Interact? FbInstance;

	protected new IGameplayPose2Interact_SetValue? PocoInterface;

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

	private IGameplayPose2Interact_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGameplayPose2Interact 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGameplayPose2Interact_SetValue());
	}

	public static IGameplayPose2Interact Create(Aki.TDConfigMgr.Action.Fb.IGameplayPose2Interact? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGameplayPose2Interact
		{
			FbInstance = instance
		};
	}

	public static IGameplayPose2Interact CreateFromSetValue(IGameplayPose2Interact_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGameplayPose2Interact
		{
			PocoInterface = value
		};
	}

	public new IGameplayPose2Interact_SetValue ToSetValue()
	{
		return new IGameplayPose2Interact_SetValue
		{
			Type = Type
		};
	}
}
