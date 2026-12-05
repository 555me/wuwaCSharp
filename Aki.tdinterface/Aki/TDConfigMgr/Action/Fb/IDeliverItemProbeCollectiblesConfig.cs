using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDeliverItemProbeCollectiblesConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDeliverItemProbeCollectiblesConfig Instance;

	private IHandInItemViewStyle? _ViewStyleCache;

	private bool _ViewStyleInited;

	public virtual IHandInItemViewStyle ViewStyle
	{
		get
		{
			if (_ViewStyleInited)
			{
				return _ViewStyleCache;
			}
			_ViewStyleInited = true;
			_ViewStyleCache = IHandInItemViewStyle.Create(Instance.ViewStyle);
			return _ViewStyleCache;
		}
	}

	public virtual int CollectiblesDetectionId => Instance.CollectiblesDetectionId;

	public static IDeliverItemProbeCollectiblesConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IDeliverItemProbeCollectiblesConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDeliverItemProbeCollectiblesConfig
		{
			Instance = instance.Value
		};
	}
}
