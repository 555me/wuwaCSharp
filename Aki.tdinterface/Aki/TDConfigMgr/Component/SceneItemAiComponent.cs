using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SceneItemAiComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SceneItemAiComponent? FbInstance;

	protected new SceneItemAiComponent_SetValue? PocoInterface;

	private ISceneItemPatrol _AiConfigCache;

	private bool _AiConfigInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual ISceneItemPatrol AiConfig
	{
		get
		{
			if (_AiConfigInited)
			{
				return _AiConfigCache;
			}
			_AiConfigInited = true;
			if (FbInstance != null)
			{
				_AiConfigCache = ISceneItemPatrol.Create(FbInstance.AiConfig);
			}
			else
			{
				_AiConfigCache = PocoInterface?.AiConfig;
			}
			return _AiConfigCache;
		}
		set
		{
			GetOrCreatePoco().AiConfig = value;
			_AiConfigInited = false;
		}
	}

	private SceneItemAiComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SceneItemAiComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SceneItemAiComponent_SetValue());
	}

	public static SceneItemAiComponent Create(Aki.TDConfigMgr.Component.Fb.SceneItemAiComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SceneItemAiComponent
		{
			FbInstance = instance
		};
	}

	public static SceneItemAiComponent CreateFromSetValue(SceneItemAiComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SceneItemAiComponent
		{
			PocoInterface = value
		};
	}

	public new SceneItemAiComponent_SetValue ToSetValue()
	{
		return new SceneItemAiComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			AiConfig = AiConfig
		};
	}
}
