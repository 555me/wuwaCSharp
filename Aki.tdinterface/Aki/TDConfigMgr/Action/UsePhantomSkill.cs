using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class UsePhantomSkill : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.UsePhantomSkill? FbInstance;

	protected UsePhantomSkill_SetValue? PocoInterface;

	private ISkillBlackboardVector _BlackboardPosCache;

	private bool _BlackboardPosInited;

	private ISkillBlackboardVector _BlackboardRotCache;

	private bool _BlackboardRotInited;

	public virtual EPhantomSkillType SkillType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkillType;
			}
			if (PocoInterface == null)
			{
				return EPhantomSkillType.ChallengeSuccess;
			}
			return PocoInterface.SkillType;
		}
		set
		{
			GetOrCreatePoco().SkillType = value;
		}
	}

	public virtual ISkillBlackboardVector? BlackboardPos
	{
		get
		{
			if (_BlackboardPosInited)
			{
				return _BlackboardPosCache;
			}
			_BlackboardPosInited = true;
			if (FbInstance != null)
			{
				_BlackboardPosCache = ISkillBlackboardVector.Create(FbInstance.BlackboardPos);
			}
			else
			{
				_BlackboardPosCache = PocoInterface?.BlackboardPos;
			}
			return _BlackboardPosCache;
		}
		set
		{
			GetOrCreatePoco().BlackboardPos = value;
			_BlackboardPosInited = false;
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
			if (FbInstance != null)
			{
				_BlackboardRotCache = ISkillBlackboardVector.Create(FbInstance.BlackboardRot);
			}
			else
			{
				_BlackboardRotCache = PocoInterface?.BlackboardRot;
			}
			return _BlackboardRotCache;
		}
		set
		{
			GetOrCreatePoco().BlackboardRot = value;
			_BlackboardRotInited = false;
		}
	}

	private UsePhantomSkill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("UsePhantomSkill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new UsePhantomSkill_SetValue());
	}

	public static UsePhantomSkill Create(Aki.TDConfigMgr.Action.Fb.UsePhantomSkill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new UsePhantomSkill
		{
			FbInstance = instance
		};
	}

	public static UsePhantomSkill CreateFromSetValue(UsePhantomSkill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new UsePhantomSkill
		{
			PocoInterface = value
		};
	}

	public UsePhantomSkill_SetValue ToSetValue()
	{
		return new UsePhantomSkill_SetValue
		{
			SkillType = SkillType,
			BlackboardPos = BlackboardPos,
			BlackboardRot = BlackboardRot
		};
	}
}
