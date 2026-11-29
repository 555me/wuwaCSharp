using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class UsePhantomSkill : ActionParams
{
	private IUsePhantomSkill Instance;

	private ISkillBlackboardVector? _BlackboardPosCache;

	private bool _BlackboardPosInited;

	private ISkillBlackboardVector? _BlackboardRotCache;

	private bool _BlackboardRotInited;

	public virtual EPhantomSkillType SkillType => (EPhantomSkillType)Instance.SkillType;

	public virtual ISkillBlackboardVector? BlackboardPos
	{
		get
		{
			if (_BlackboardPosInited)
			{
				return _BlackboardPosCache;
			}
			_BlackboardPosInited = true;
			_BlackboardPosCache = ISkillBlackboardVector.Create(Instance.BlackboardPos);
			return _BlackboardPosCache;
		}
	}

	public virtual ISkillBlackboardVector? BlackboardRot
	{
		get
		{
			if (_BlackboardRotInited)
			{
				return _BlackboardRotCache;
			}
			_BlackboardRotInited = true;
			_BlackboardRotCache = ISkillBlackboardVector.Create(Instance.BlackboardRot);
			return _BlackboardRotCache;
		}
	}

	public static UsePhantomSkill Create(IUsePhantomSkill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new UsePhantomSkill
		{
			Instance = instance.Value
		};
	}
}
