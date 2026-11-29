using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IPhotographTargetRolesOnScene : IPhotographTarget
{
	protected new Aki.TDConfigMgr.Quest.Fb.IPhotographTargetRolesOnScene? FbInstance;

	protected new IPhotographTargetRolesOnScene_SetValue? PocoInterface;

	public override EPhotographTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPhotographTargetType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPhotographTargetRolesOnScene_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhotographTargetRolesOnScene 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhotographTargetRolesOnScene_SetValue());
	}

	public static IPhotographTargetRolesOnScene Create(Aki.TDConfigMgr.Quest.Fb.IPhotographTargetRolesOnScene? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhotographTargetRolesOnScene
		{
			FbInstance = instance
		};
	}

	public static IPhotographTargetRolesOnScene CreateFromSetValue(IPhotographTargetRolesOnScene_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhotographTargetRolesOnScene
		{
			PocoInterface = value
		};
	}

	public new IPhotographTargetRolesOnScene_SetValue ToSetValue()
	{
		return new IPhotographTargetRolesOnScene_SetValue
		{
			Type = Type
		};
	}
}
