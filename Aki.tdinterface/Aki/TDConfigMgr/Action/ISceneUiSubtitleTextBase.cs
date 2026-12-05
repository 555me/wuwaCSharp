using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitleTextBase
{
	protected Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleTextBase? FbInstance;

	protected ISceneUiSubtitleTextBase_SetValue? PocoInterface;

	public virtual ESceneUiSubtitleTextType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneUiSubtitleTextType.Flow;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISceneUiSubtitleTextBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneUiSubtitleTextBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneUiSubtitleTextBase_SetValue());
	}

	public static ISceneUiSubtitleTextBase Create(Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleTextBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneUiSubtitleTextBase
		{
			FbInstance = instance
		};
	}

	public static ISceneUiSubtitleTextBase CreateFromSetValue(ISceneUiSubtitleTextBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneUiSubtitleTextBase
		{
			PocoInterface = value
		};
	}

	public ISceneUiSubtitleTextBase_SetValue ToSetValue()
	{
		return new ISceneUiSubtitleTextBase_SetValue
		{
			Type = Type
		};
	}
}
