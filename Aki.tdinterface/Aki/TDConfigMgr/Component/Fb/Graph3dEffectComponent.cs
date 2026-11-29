using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class Graph3dEffectComponent : IComponentBase
{
	private IGraph3dEffectComponent Instance;

	private IFireBoxFishEffect? _EffectTypeCache;

	private bool _EffectTypeInited;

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

	public virtual int Graph3dEntityId => Instance.Graph3dEntityId;

	public virtual IFireBoxFishEffect EffectType
	{
		get
		{
			if (_EffectTypeInited)
			{
				return _EffectTypeCache;
			}
			_EffectTypeInited = true;
			_EffectTypeCache = IFireBoxFishEffect.Create(Instance.EffectType);
			return _EffectTypeCache;
		}
	}

	public static Graph3dEffectComponent Create(IGraph3dEffectComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new Graph3dEffectComponent
		{
			Instance = instance.Value
		};
	}
}
