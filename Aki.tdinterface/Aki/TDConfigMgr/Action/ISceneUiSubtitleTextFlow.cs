using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitleTextFlow : ISceneUiSubtitleTextBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleTextFlow? FbInstance;

	protected new ISceneUiSubtitleTextFlow_SetValue? PocoInterface;

	private PlayFlow _FlowCache;

	private bool _FlowInited;

	public override ESceneUiSubtitleTextType Type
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

	public virtual PlayFlow Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			if (FbInstance != null)
			{
				_FlowCache = PlayFlow.Create(FbInstance.Flow);
			}
			else
			{
				_FlowCache = PocoInterface?.Flow;
			}
			return _FlowCache;
		}
		set
		{
			GetOrCreatePoco().Flow = value;
			_FlowInited = false;
		}
	}

	private ISceneUiSubtitleTextFlow_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneUiSubtitleTextFlow 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneUiSubtitleTextFlow_SetValue());
	}

	public static ISceneUiSubtitleTextFlow Create(Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleTextFlow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneUiSubtitleTextFlow
		{
			FbInstance = instance
		};
	}

	public static ISceneUiSubtitleTextFlow CreateFromSetValue(ISceneUiSubtitleTextFlow_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneUiSubtitleTextFlow
		{
			PocoInterface = value
		};
	}

	public new ISceneUiSubtitleTextFlow_SetValue ToSetValue()
	{
		return new ISceneUiSubtitleTextFlow_SetValue
		{
			Type = Type,
			Flow = Flow
		};
	}
}
