using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDartGameplay : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IDartGameplay? FbInstance;

	protected new IDartGameplay_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int MachineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MachineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MachineEntityId;
		}
		set
		{
			GetOrCreatePoco().MachineEntityId = value;
		}
	}

	public virtual IDartInteractTypeBase InteractType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InteractType;
			}
			return PocoInterface?.InteractType;
		}
		set
		{
			GetOrCreatePoco().InteractType = value;
		}
	}

	private IDartGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDartGameplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDartGameplay_SetValue());
	}

	public static IDartGameplay Create(Aki.TDConfigMgr.Action.Fb.IDartGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDartGameplay
		{
			FbInstance = instance
		};
	}

	public static IDartGameplay CreateFromSetValue(IDartGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDartGameplay
		{
			PocoInterface = value
		};
	}

	public new IDartGameplay_SetValue ToSetValue()
	{
		return new IDartGameplay_SetValue
		{
			Type = Type,
			MachineEntityId = MachineEntityId,
			InteractType = InteractType
		};
	}
}
