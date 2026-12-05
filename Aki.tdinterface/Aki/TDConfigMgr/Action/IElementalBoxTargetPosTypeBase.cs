using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IElementalBoxTargetPosTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.IElementalBoxTargetPosTypeBase? FbInstance;

	protected IElementalBoxTargetPosTypeBase_SetValue? PocoInterface;

	public virtual EElementalBoxTargetPosType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EElementalBoxTargetPosType.PrefabElementalBoxTargetPos;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IElementalBoxTargetPosTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IElementalBoxTargetPosTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IElementalBoxTargetPosTypeBase_SetValue());
	}

	public static IElementalBoxTargetPosTypeBase Create(Aki.TDConfigMgr.Action.Fb.IElementalBoxTargetPosTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IElementalBoxTargetPosTypeBase
		{
			FbInstance = instance
		};
	}

	public static IElementalBoxTargetPosTypeBase CreateFromSetValue(IElementalBoxTargetPosTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IElementalBoxTargetPosTypeBase
		{
			PocoInterface = value
		};
	}

	public IElementalBoxTargetPosTypeBase_SetValue ToSetValue()
	{
		return new IElementalBoxTargetPosTypeBase_SetValue
		{
			Type = Type
		};
	}
}
