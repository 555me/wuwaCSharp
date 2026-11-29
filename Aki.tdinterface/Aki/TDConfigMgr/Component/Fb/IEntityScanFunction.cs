using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityScanFunction
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityScanFunction Instance;

	private IScanTraceEffect? _TraceEffectCache;

	private bool _TraceEffectInited;

	public virtual int ScanId => Instance.ScanId;

	public virtual bool IsConcealed => Instance.IsConcealed;

	public virtual IScanTraceEffect? TraceEffect
	{
		get
		{
			if (_TraceEffectInited)
			{
				return _TraceEffectCache;
			}
			_TraceEffectInited = true;
			_TraceEffectCache = IScanTraceEffect.Create(Instance.TraceEffect);
			return _TraceEffectCache;
		}
	}

	public virtual ESpecificScanType? SpecificScanType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (ESpecificScanType)Instance.SpecificScanType;
		}
	}

	public static IEntityScanFunction Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityScanFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityScanFunction
		{
			Instance = instance.Value
		};
	}
}
