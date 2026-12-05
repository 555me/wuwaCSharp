using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SceneItemAiComponent : IComponentBase
{
	private ISceneItemAiComponent Instance;

	private ISceneItemPatrol? _AiConfigCache;

	private bool _AiConfigInited;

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

	public virtual ISceneItemPatrol AiConfig
	{
		get
		{
			if (_AiConfigInited)
			{
				return _AiConfigCache;
			}
			_AiConfigInited = true;
			_AiConfigCache = ISceneItemPatrol.Create(Instance.AiConfig);
			return _AiConfigCache;
		}
	}

	public static SceneItemAiComponent Create(ISceneItemAiComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SceneItemAiComponent
		{
			Instance = instance.Value
		};
	}
}
