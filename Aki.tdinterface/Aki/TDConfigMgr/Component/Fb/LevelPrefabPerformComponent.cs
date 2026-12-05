using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class LevelPrefabPerformComponent : IComponentBase
{
	private ILevelPrefabPerformComponent Instance;

	private List<ITowardEntityConfig>? _TowardEntityCache;

	private bool _TowardEntityInited;

	private ILevelPrefabParamsConfig? _PrefabParamsCache;

	private bool _PrefabParamsInited;

	private List<IPrefabCompTransform>? _CompTransformCache;

	private bool _CompTransformInited;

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

	public virtual List<ITowardEntityConfig>? TowardEntity
	{
		get
		{
			if (_TowardEntityInited)
			{
				return _TowardEntityCache;
			}
			_TowardEntityInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int towardEntityLength = Instance.TowardEntityLength;
			_TowardEntityCache = new List<ITowardEntityConfig>(towardEntityLength);
			for (int i = 0; i < towardEntityLength; i++)
			{
				_TowardEntityCache.Add(ITowardEntityConfig.Create(Instance.TowardEntity(i)));
			}
			return _TowardEntityCache;
		}
	}

	public virtual ILevelPrefabParamsConfig? PrefabParams
	{
		get
		{
			if (_PrefabParamsInited)
			{
				return _PrefabParamsCache;
			}
			_PrefabParamsInited = true;
			_PrefabParamsCache = ILevelPrefabParamsConfig.Create(Instance.PrefabParams);
			return _PrefabParamsCache;
		}
	}

	public virtual List<IPrefabCompTransform>? CompTransform
	{
		get
		{
			if (_CompTransformInited)
			{
				return _CompTransformCache;
			}
			_CompTransformInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int compTransformLength = Instance.CompTransformLength;
			_CompTransformCache = new List<IPrefabCompTransform>(compTransformLength);
			for (int i = 0; i < compTransformLength; i++)
			{
				_CompTransformCache.Add(IPrefabCompTransform.Create(Instance.CompTransform(i)));
			}
			return _CompTransformCache;
		}
	}

	public static LevelPrefabPerformComponent Create(ILevelPrefabPerformComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new LevelPrefabPerformComponent
		{
			Instance = instance.Value
		};
	}
}
