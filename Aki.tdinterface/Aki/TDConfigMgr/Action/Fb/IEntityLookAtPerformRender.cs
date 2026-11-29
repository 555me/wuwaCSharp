using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEntityLookAtPerformRender
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEntityLookAtPerformRender Instance;

	private IMontageId? _OverlapMontageIdCache;

	private bool _OverlapMontageIdInited;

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

	public virtual IMontageId? OverlapMontageId
	{
		get
		{
			if (_OverlapMontageIdInited)
			{
				return _OverlapMontageIdCache;
			}
			_OverlapMontageIdInited = true;
			_OverlapMontageIdCache = IMontageId.Create(Instance.OverlapMontageId);
			return _OverlapMontageIdCache;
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

	public static IEntityLookAtPerformRender Create(Aki.UniverseEditor.Interface.Fbs.Action.IEntityLookAtPerformRender? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityLookAtPerformRender
		{
			Instance = instance.Value
		};
	}
}
