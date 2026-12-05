using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorCatapult : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorCatapult Instance;

	private IMotorCatapultParam? _ParamCache;

	private bool _ParamInited;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual IMotorCatapultParam Param
	{
		get
		{
			if (_ParamInited)
			{
				return _ParamCache;
			}
			_ParamInited = true;
			_ParamCache = IMotorCatapultParam.Create(Instance.Param);
			return _ParamCache;
		}
	}

	public virtual EMotorCatapultSkillType? SkillType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EMotorCatapultSkillType)Instance.SkillType;
		}
	}

	public static IMotorCatapult Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorCatapult? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorCatapult
		{
			Instance = instance.Value
		};
	}
}
