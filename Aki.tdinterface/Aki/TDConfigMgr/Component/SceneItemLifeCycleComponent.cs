using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SceneItemLifeCycleComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SceneItemLifeCycleComponent? FbInstance;

	protected new SceneItemLifeCycleComponent_SetValue? PocoInterface;

	private ICreateStageConfig _CreateStageConfigCache;

	private bool _CreateStageConfigInited;

	private IDestroyStageConfig _DestroyStageConfigCache;

	private bool _DestroyStageConfigInited;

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

	public virtual ICreateStageConfig CreateStageConfig
	{
		get
		{
			if (_CreateStageConfigInited)
			{
				return _CreateStageConfigCache;
			}
			_CreateStageConfigInited = true;
			if (FbInstance != null)
			{
				_CreateStageConfigCache = ICreateStageConfig.Create(FbInstance.CreateStageConfig);
			}
			else
			{
				_CreateStageConfigCache = PocoInterface?.CreateStageConfig;
			}
			return _CreateStageConfigCache;
		}
		set
		{
			GetOrCreatePoco().CreateStageConfig = value;
			_CreateStageConfigInited = false;
		}
	}

	public virtual IDestroyStageConfig DestroyStageConfig
	{
		get
		{
			if (_DestroyStageConfigInited)
			{
				return _DestroyStageConfigCache;
			}
			_DestroyStageConfigInited = true;
			if (FbInstance != null)
			{
				_DestroyStageConfigCache = IDestroyStageConfig.Create(FbInstance.DestroyStageConfig);
			}
			else
			{
				_DestroyStageConfigCache = PocoInterface?.DestroyStageConfig;
			}
			return _DestroyStageConfigCache;
		}
		set
		{
			GetOrCreatePoco().DestroyStageConfig = value;
			_DestroyStageConfigInited = false;
		}
	}

	private SceneItemLifeCycleComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SceneItemLifeCycleComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SceneItemLifeCycleComponent_SetValue());
	}

	public static SceneItemLifeCycleComponent Create(Aki.TDConfigMgr.Component.Fb.SceneItemLifeCycleComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SceneItemLifeCycleComponent
		{
			FbInstance = instance
		};
	}

	public static SceneItemLifeCycleComponent CreateFromSetValue(SceneItemLifeCycleComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SceneItemLifeCycleComponent
		{
			PocoInterface = value
		};
	}

	public new SceneItemLifeCycleComponent_SetValue ToSetValue()
	{
		return new SceneItemLifeCycleComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			CreateStageConfig = CreateStageConfig,
			DestroyStageConfig = DestroyStageConfig
		};
	}
}
