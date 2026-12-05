using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEntityLookAtPerform
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEntityLookAtPerform Instance;

	private ILookAtPerformOverlapMontageConfig? _OverlapMontageConfigCache;

	private bool _OverlapMontageConfigInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual int? FaceExpressionId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.FaceExpressionId;
		}
	}

	public virtual int? OverlapMontageId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.OverlapMontageId;
		}
	}

	public virtual ILookAtPerformOverlapMontageConfig? OverlapMontageConfig
	{
		get
		{
			if (_OverlapMontageConfigInited)
			{
				return _OverlapMontageConfigCache;
			}
			_OverlapMontageConfigInited = true;
			_OverlapMontageConfigCache = ILookAtPerformOverlapMontageConfig.Create(Instance.OverlapMontageConfig);
			return _OverlapMontageConfigCache;
		}
	}

	public static IEntityLookAtPerform Create(Aki.UniverseEditor.Interface.Fbs.Action.IEntityLookAtPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityLookAtPerform
		{
			Instance = instance.Value
		};
	}
}
