using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneItemRoadNetworkNavigation : IRoadNetworkNavigationTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.ISceneItemRoadNetworkNavigation? FbInstance;

	protected new ISceneItemRoadNetworkNavigation_SetValue? PocoInterface;

	public override ERoadNetworkNavigationTarget Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERoadNetworkNavigationTarget.SceneItem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TargetId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetId;
		}
		set
		{
			GetOrCreatePoco().TargetId = value;
		}
	}

	private ISceneItemRoadNetworkNavigation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneItemRoadNetworkNavigation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneItemRoadNetworkNavigation_SetValue());
	}

	public static ISceneItemRoadNetworkNavigation Create(Aki.TDConfigMgr.Action.Fb.ISceneItemRoadNetworkNavigation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneItemRoadNetworkNavigation
		{
			FbInstance = instance
		};
	}

	public static ISceneItemRoadNetworkNavigation CreateFromSetValue(ISceneItemRoadNetworkNavigation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneItemRoadNetworkNavigation
		{
			PocoInterface = value
		};
	}

	public new ISceneItemRoadNetworkNavigation_SetValue ToSetValue()
	{
		return new ISceneItemRoadNetworkNavigation_SetValue
		{
			Type = Type,
			TargetId = TargetId
		};
	}
}
