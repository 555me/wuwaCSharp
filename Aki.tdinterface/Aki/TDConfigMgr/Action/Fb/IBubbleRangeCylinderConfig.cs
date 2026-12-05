using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBubbleRangeCylinderConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBubbleRangeCylinderConfig Instance;

	private IBubbleCylinderConfig? _InnerConfigCache;

	private bool _InnerConfigInited;

	private IBubbleCylinderConfig? _OuterConfigCache;

	private bool _OuterConfigInited;

	public virtual IBubbleCylinderConfig InnerConfig
	{
		get
		{
			if (_InnerConfigInited)
			{
				return _InnerConfigCache;
			}
			_InnerConfigInited = true;
			_InnerConfigCache = IBubbleCylinderConfig.Create(Instance.InnerConfig);
			return _InnerConfigCache;
		}
	}

	public virtual IBubbleCylinderConfig OuterConfig
	{
		get
		{
			if (_OuterConfigInited)
			{
				return _OuterConfigCache;
			}
			_OuterConfigInited = true;
			_OuterConfigCache = IBubbleCylinderConfig.Create(Instance.OuterConfig);
			return _OuterConfigCache;
		}
	}

	public static IBubbleRangeCylinderConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IBubbleRangeCylinderConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBubbleRangeCylinderConfig
		{
			Instance = instance.Value
		};
	}
}
