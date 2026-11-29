using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractPlayerDiractionToNpc : IInteractPlayerDiractionType
{
	protected new Aki.TDConfigMgr.Component.Fb.IInteractPlayerDiractionToNpc? FbInstance;

	protected new IInteractPlayerDiractionToNpc_SetValue? PocoInterface;

	public override EInteractPlayerDiractionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractPlayerDiractionType.Npc;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInteractPlayerDiractionToNpc_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractPlayerDiractionToNpc 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractPlayerDiractionToNpc_SetValue());
	}

	public static IInteractPlayerDiractionToNpc Create(Aki.TDConfigMgr.Component.Fb.IInteractPlayerDiractionToNpc? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractPlayerDiractionToNpc
		{
			FbInstance = instance
		};
	}

	public static IInteractPlayerDiractionToNpc CreateFromSetValue(IInteractPlayerDiractionToNpc_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractPlayerDiractionToNpc
		{
			PocoInterface = value
		};
	}

	public new IInteractPlayerDiractionToNpc_SetValue ToSetValue()
	{
		return new IInteractPlayerDiractionToNpc_SetValue
		{
			Type = Type
		};
	}
}
