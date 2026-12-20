using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRotateSceneItemType
{
	protected Aki.TDConfigMgr.Action.Fb.IRotateSceneItemType? FbInstance;

	protected IRotateSceneItemType_SetValue? PocoInterface;

	public virtual ERotateSceneItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERotateSceneItemType.RotateLimitedByAxis;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRotateSceneItemType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IRotateSceneItemType_SetValue());
	}

	public static IRotateSceneItemType Create(Aki.TDConfigMgr.Action.Fb.IRotateSceneItemType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRotateSceneItemType
		{
			FbInstance = instance
		};
	}

	public static IRotateSceneItemType CreateFromSetValue(IRotateSceneItemType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRotateSceneItemType
		{
			PocoInterface = value
		};
	}

	public IRotateSceneItemType_SetValue ToSetValue()
	{
		return new IRotateSceneItemType_SetValue
		{
			Type = Type
		};
	}
}
