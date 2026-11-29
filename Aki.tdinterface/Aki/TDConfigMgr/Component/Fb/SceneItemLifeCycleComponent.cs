using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SceneItemLifeCycleComponent : IComponentBase
{
	private ISceneItemLifeCycleComponent Instance;

	private ICreateStageConfig? _CreateStageConfigCache;

	private bool _CreateStageConfigInited;

	private IDestroyStageConfig? _DestroyStageConfigCache;

	private bool _DestroyStageConfigInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual ICreateStageConfig CreateStageConfig
	{
		get
		{
			if (_CreateStageConfigInited)
			{
				return _CreateStageConfigCache;
			}
			_CreateStageConfigInited = true;
			_CreateStageConfigCache = ICreateStageConfig.Create(Instance.CreateStageConfig);
			return _CreateStageConfigCache;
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
			_DestroyStageConfigCache = IDestroyStageConfig.Create(Instance.DestroyStageConfig);
			return _DestroyStageConfigCache;
		}
	}

	public static SceneItemLifeCycleComponent Create(ISceneItemLifeCycleComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SceneItemLifeCycleComponent
		{
			Instance = instance.Value
		};
	}
}
