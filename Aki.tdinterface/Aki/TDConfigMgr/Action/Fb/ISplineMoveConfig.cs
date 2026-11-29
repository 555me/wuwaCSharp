using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISplineMoveConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISplineMoveConfig Instance;

	private Aki.TDConfigMgr.Action.ITargetEntityType _TargetCache;

	private bool _TargetInited;

	public virtual ESplineMoveConfigType Type => (ESplineMoveConfigType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.ITargetEntityType Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadISplineMoveConfig_Target(Instance);
			return _TargetCache;
		}
	}

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public static ISplineMoveConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISplineMoveConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISplineMoveConfig
		{
			Instance = instance.Value
		};
	}
}
