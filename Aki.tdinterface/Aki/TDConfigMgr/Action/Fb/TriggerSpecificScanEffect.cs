using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TriggerSpecificScanEffect : ActionParams
{
	private ITriggerSpecificScanEffect Instance;

	private Aki.TDConfigMgr.Action.ISpecificScanEffect _ScanEffectCache;

	private bool _ScanEffectInited;

	public virtual Aki.TDConfigMgr.Action.ISpecificScanEffect ScanEffect
	{
		get
		{
			if (_ScanEffectInited)
			{
				return _ScanEffectCache;
			}
			_ScanEffectInited = true;
			_ScanEffectCache = ActionReadHelper.ReadTriggerSpecificScanEffect_ScanEffect(Instance);
			return _ScanEffectCache;
		}
	}

	public static TriggerSpecificScanEffect Create(ITriggerSpecificScanEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TriggerSpecificScanEffect
		{
			Instance = instance.Value
		};
	}
}
