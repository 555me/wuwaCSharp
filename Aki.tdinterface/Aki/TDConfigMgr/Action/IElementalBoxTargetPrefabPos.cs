using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IElementalBoxTargetPrefabPos : IElementalBoxTargetPosTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IElementalBoxTargetPrefabPos? FbInstance;

	protected new IElementalBoxTargetPrefabPos_SetValue? PocoInterface;

	public override EElementalBoxTargetPosType Type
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

	public virtual string TargetKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TargetKey;
		}
		set
		{
			GetOrCreatePoco().TargetKey = value;
		}
	}

	private IElementalBoxTargetPrefabPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IElementalBoxTargetPrefabPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IElementalBoxTargetPrefabPos_SetValue());
	}

	public static IElementalBoxTargetPrefabPos Create(Aki.TDConfigMgr.Action.Fb.IElementalBoxTargetPrefabPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IElementalBoxTargetPrefabPos
		{
			FbInstance = instance
		};
	}

	public static IElementalBoxTargetPrefabPos CreateFromSetValue(IElementalBoxTargetPrefabPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IElementalBoxTargetPrefabPos
		{
			PocoInterface = value
		};
	}

	public new IElementalBoxTargetPrefabPos_SetValue ToSetValue()
	{
		return new IElementalBoxTargetPrefabPos_SetValue
		{
			Type = Type,
			TargetKey = TargetKey
		};
	}
}
