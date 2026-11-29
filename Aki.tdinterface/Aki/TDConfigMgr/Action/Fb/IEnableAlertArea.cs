using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableAlertArea : IAlertSystemOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableAlertArea Instance;

	private Aki.TDConfigMgr.Action.IDisableAlertAreaCondition _AutoDisableConditionCache;

	private bool _AutoDisableConditionInited;

	public override EAlertSystemOption Type => (EAlertSystemOption)Instance.Type;

	public override int AreaId => Instance.AreaId;

	public virtual bool IsEnable => Instance.IsEnable;

	public virtual Aki.TDConfigMgr.Action.IDisableAlertAreaCondition AutoDisableCondition
	{
		get
		{
			if (_AutoDisableConditionInited)
			{
				return _AutoDisableConditionCache;
			}
			_AutoDisableConditionInited = true;
			_AutoDisableConditionCache = ActionReadHelper.ReadIEnableAlertArea_AutoDisableCondition(Instance);
			return _AutoDisableConditionCache;
		}
	}

	public static IEnableAlertArea Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableAlertArea? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableAlertArea
		{
			Instance = instance.Value
		};
	}
}
