using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IModifyAlertValue : IAlertSystemOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IModifyAlertValue Instance;

	private Aki.TDConfigMgr.Action.ISetAlertValueType _SetTypeCache;

	private bool _SetTypeInited;

	private Aki.TDConfigMgr.Action.IAlertValueSpeedChangeType _ChangeSpeedCache;

	private bool _ChangeSpeedInited;

	public override EAlertSystemOption Type => (EAlertSystemOption)Instance.Type;

	public override int AreaId => Instance.AreaId;

	public virtual Aki.TDConfigMgr.Action.ISetAlertValueType SetType
	{
		get
		{
			if (_SetTypeInited)
			{
				return _SetTypeCache;
			}
			_SetTypeInited = true;
			_SetTypeCache = ActionReadHelper.ReadIModifyAlertValue_SetType(Instance);
			return _SetTypeCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IAlertValueSpeedChangeType ChangeSpeed
	{
		get
		{
			if (_ChangeSpeedInited)
			{
				return _ChangeSpeedCache;
			}
			_ChangeSpeedInited = true;
			_ChangeSpeedCache = ActionReadHelper.ReadIModifyAlertValue_ChangeSpeed(Instance);
			return _ChangeSpeedCache;
		}
	}

	public static IModifyAlertValue Create(Aki.UniverseEditor.Interface.Fbs.Action.IModifyAlertValue? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IModifyAlertValue
		{
			Instance = instance.Value
		};
	}
}
