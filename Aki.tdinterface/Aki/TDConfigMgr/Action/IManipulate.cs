using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IManipulate : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IManipulate? FbInstance;

	protected new IManipulate_SetValue? PocoInterface;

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

	public virtual int TargetEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetEntityId;
		}
		set
		{
			GetOrCreatePoco().TargetEntityId = value;
		}
	}

	private IManipulate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IManipulate 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IManipulate_SetValue());
	}

	public static IManipulate Create(Aki.TDConfigMgr.Action.Fb.IManipulate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IManipulate
		{
			FbInstance = instance
		};
	}

	public static IManipulate CreateFromSetValue(IManipulate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IManipulate
		{
			PocoInterface = value
		};
	}

	public new IManipulate_SetValue ToSetValue()
	{
		return new IManipulate_SetValue
		{
			Type = Type,
			TargetEntityId = TargetEntityId
		};
	}
}
