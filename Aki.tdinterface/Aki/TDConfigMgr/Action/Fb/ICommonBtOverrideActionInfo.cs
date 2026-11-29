using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonBtOverrideActionInfo : ICommonBtOverrideTaskInfoBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtOverrideActionInfo Instance;

	private ActionInfo? _ActionCache;

	private bool _ActionInited;

	public override ECommonBtPlaceholderTargetType Type => (ECommonBtPlaceholderTargetType)Instance.Type;

	public virtual ActionInfo Action
	{
		get
		{
			if (_ActionInited)
			{
				return _ActionCache;
			}
			_ActionInited = true;
			_ActionCache = ActionInfo.Create(Instance.Action);
			return _ActionCache;
		}
	}

	public static ICommonBtOverrideActionInfo Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtOverrideActionInfo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonBtOverrideActionInfo
		{
			Instance = instance.Value
		};
	}
}
