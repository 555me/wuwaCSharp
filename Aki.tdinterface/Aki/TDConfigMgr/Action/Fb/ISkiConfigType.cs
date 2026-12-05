using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISkiConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISkiConfigType Instance;

	private Aki.TDConfigMgr.Action.ITargetEntityType _TargetCache;

	private bool _TargetInited;

	public virtual ESkiConfig Type => (ESkiConfig)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.ITargetEntityType Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadISkiConfigType_Target(Instance);
			return _TargetCache;
		}
	}

	public static ISkiConfigType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISkiConfigType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISkiConfigType
		{
			Instance = instance.Value
		};
	}
}
