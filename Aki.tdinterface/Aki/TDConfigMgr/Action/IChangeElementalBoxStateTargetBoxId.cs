using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChangeElementalBoxStateTargetBoxId : IChangeElementalBoxStateTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.IChangeElementalBoxStateTargetBoxId? FbInstance;

	protected new IChangeElementalBoxStateTargetBoxId_SetValue? PocoInterface;

	public override EChangeElementalBoxStateTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EChangeElementalBoxStateTargetType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TargetBoxId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetBoxId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetBoxId;
		}
		set
		{
			GetOrCreatePoco().TargetBoxId = value;
		}
	}

	private IChangeElementalBoxStateTargetBoxId_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChangeElementalBoxStateTargetBoxId 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChangeElementalBoxStateTargetBoxId_SetValue());
	}

	public static IChangeElementalBoxStateTargetBoxId Create(Aki.TDConfigMgr.Action.Fb.IChangeElementalBoxStateTargetBoxId? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChangeElementalBoxStateTargetBoxId
		{
			FbInstance = instance
		};
	}

	public static IChangeElementalBoxStateTargetBoxId CreateFromSetValue(IChangeElementalBoxStateTargetBoxId_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChangeElementalBoxStateTargetBoxId
		{
			PocoInterface = value
		};
	}

	public new IChangeElementalBoxStateTargetBoxId_SetValue ToSetValue()
	{
		return new IChangeElementalBoxStateTargetBoxId_SetValue
		{
			Type = Type,
			TargetBoxId = TargetBoxId
		};
	}
}
