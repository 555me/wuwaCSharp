using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneItemNewSplineMoveTarget : INewSplineMoveTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.ISceneItemNewSplineMoveTarget? FbInstance;

	protected new ISceneItemNewSplineMoveTarget_SetValue? PocoInterface;

	public override ENewSplineMoveTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENewSplineMoveTargetType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual bool? IsLookDir
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLookDir;
			}
			return PocoInterface?.IsLookDir;
		}
		set
		{
			GetOrCreatePoco().IsLookDir = value;
		}
	}

	private ISceneItemNewSplineMoveTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneItemNewSplineMoveTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneItemNewSplineMoveTarget_SetValue());
	}

	public static ISceneItemNewSplineMoveTarget Create(Aki.TDConfigMgr.Action.Fb.ISceneItemNewSplineMoveTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneItemNewSplineMoveTarget
		{
			FbInstance = instance
		};
	}

	public static ISceneItemNewSplineMoveTarget CreateFromSetValue(ISceneItemNewSplineMoveTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneItemNewSplineMoveTarget
		{
			PocoInterface = value
		};
	}

	public new ISceneItemNewSplineMoveTarget_SetValue ToSetValue()
	{
		return new ISceneItemNewSplineMoveTarget_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			IsLookDir = IsLookDir
		};
	}
}
