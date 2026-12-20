using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitlePositionBase
{
	protected Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitlePositionBase? FbInstance;

	protected ISceneUiSubtitlePositionBase_SetValue? PocoInterface;

	public virtual ESceneUiSubtitlePositionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneUiSubtitlePositionType.Position;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISceneUiSubtitlePositionBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISceneUiSubtitlePositionBase_SetValue());
	}

	public static ISceneUiSubtitlePositionBase Create(Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitlePositionBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneUiSubtitlePositionBase
		{
			FbInstance = instance
		};
	}

	public static ISceneUiSubtitlePositionBase CreateFromSetValue(ISceneUiSubtitlePositionBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneUiSubtitlePositionBase
		{
			PocoInterface = value
		};
	}

	public ISceneUiSubtitlePositionBase_SetValue ToSetValue()
	{
		return new ISceneUiSubtitlePositionBase_SetValue
		{
			Type = Type
		};
	}
}
