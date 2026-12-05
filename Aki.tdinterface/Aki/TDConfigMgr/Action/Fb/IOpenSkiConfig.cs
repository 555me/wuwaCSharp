using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOpenSkiConfig : ISkiConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOpenSkiConfig Instance;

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
			_TargetCache = ActionReadHelper.ReadIOpenSkiConfig_Target(Instance);
			return _TargetCache;
		}
	}

	public virtual string SkiConfig => Instance.SkiConfig;

	public static IOpenSkiConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IOpenSkiConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOpenSkiConfig
		{
			Instance = instance.Value
		};
	}
}
