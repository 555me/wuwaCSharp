using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMoveSceneItemType
{
	protected Aki.TDConfigMgr.Action.Fb.IMoveSceneItemType? FbInstance;

	protected IMoveSceneItemType_SetValue? PocoInterface;

	public virtual EMoveSceneItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMoveSceneItemType.MoveToPoint;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMoveSceneItemType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMoveSceneItemType_SetValue());
	}

	public static IMoveSceneItemType Create(Aki.TDConfigMgr.Action.Fb.IMoveSceneItemType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMoveSceneItemType
		{
			FbInstance = instance
		};
	}

	public static IMoveSceneItemType CreateFromSetValue(IMoveSceneItemType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMoveSceneItemType
		{
			PocoInterface = value
		};
	}

	public IMoveSceneItemType_SetValue ToSetValue()
	{
		return new IMoveSceneItemType_SetValue
		{
			Type = Type
		};
	}
}
