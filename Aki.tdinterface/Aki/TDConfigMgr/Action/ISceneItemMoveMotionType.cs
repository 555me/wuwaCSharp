using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneItemMoveMotionType
{
	protected Aki.TDConfigMgr.Action.Fb.ISceneItemMoveMotionType? FbInstance;

	protected ISceneItemMoveMotionType_SetValue? PocoInterface;

	public virtual EMoveMotion Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMoveMotion.UniformMotion;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISceneItemMoveMotionType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneItemMoveMotionType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneItemMoveMotionType_SetValue());
	}

	public static ISceneItemMoveMotionType Create(Aki.TDConfigMgr.Action.Fb.ISceneItemMoveMotionType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneItemMoveMotionType
		{
			FbInstance = instance
		};
	}

	public static ISceneItemMoveMotionType CreateFromSetValue(ISceneItemMoveMotionType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneItemMoveMotionType
		{
			PocoInterface = value
		};
	}

	public ISceneItemMoveMotionType_SetValue ToSetValue()
	{
		return new ISceneItemMoveMotionType_SetValue
		{
			Type = Type
		};
	}
}
