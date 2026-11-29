using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFaceToTargetMotorInteractConstraint : IMotorInteractConstraintType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFaceToTargetMotorInteractConstraint Instance;

	private ITargetEntityType _TargetCache;

	private bool _TargetInited;

	public override EMotorInteractConstraintType Type => (EMotorInteractConstraintType)Instance.Type;

	public virtual ITargetEntityType Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ComponentReadHelper.ReadIFaceToTargetMotorInteractConstraint_Target(Instance);
			return _TargetCache;
		}
	}

	public virtual float Angle => Instance.Angle;

	public static IFaceToTargetMotorInteractConstraint Create(Aki.UniverseEditor.Interface.Fbs.Component.IFaceToTargetMotorInteractConstraint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFaceToTargetMotorInteractConstraint
		{
			Instance = instance.Value
		};
	}
}
