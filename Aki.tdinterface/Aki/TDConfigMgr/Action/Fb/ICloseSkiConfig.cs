using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICloseSkiConfig : ISkiConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICloseSkiConfig Instance;

	private Aki.TDConfigMgr.Action.ITargetEntityType _TargetCache;

	private bool _TargetInited;

	public override ESkiConfig Type => (ESkiConfig)Instance.Type;

	public override Aki.TDConfigMgr.Action.ITargetEntityType Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadICloseSkiConfig_Target(Instance);
			return _TargetCache;
		}
	}

	public static ICloseSkiConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ICloseSkiConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICloseSkiConfig
		{
			Instance = instance.Value
		};
	}
}
