using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitleOperationBase
{
	protected Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleOperationBase? FbInstance;

	protected ISceneUiSubtitleOperationBase_SetValue? PocoInterface;

	public virtual ESceneUiSubtitleOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneUiSubtitleOperationType.Spawn;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISceneUiSubtitleOperationBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneUiSubtitleOperationBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneUiSubtitleOperationBase_SetValue());
	}

	public static ISceneUiSubtitleOperationBase Create(Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleOperationBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneUiSubtitleOperationBase
		{
			FbInstance = instance
		};
	}

	public static ISceneUiSubtitleOperationBase CreateFromSetValue(ISceneUiSubtitleOperationBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneUiSubtitleOperationBase
		{
			PocoInterface = value
		};
	}

	public ISceneUiSubtitleOperationBase_SetValue ToSetValue()
	{
		return new ISceneUiSubtitleOperationBase_SetValue
		{
			Type = Type
		};
	}
}
