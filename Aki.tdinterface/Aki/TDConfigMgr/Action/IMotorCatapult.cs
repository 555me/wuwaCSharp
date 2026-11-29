using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorCatapult : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMotorCatapult? FbInstance;

	protected new IMotorCatapult_SetValue? PocoInterface;

	private IMotorCatapultParam _ParamCache;

	private bool _ParamInited;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IMotorCatapultParam Param
	{
		get
		{
			if (_ParamInited)
			{
				return _ParamCache;
			}
			_ParamInited = true;
			if (FbInstance != null)
			{
				_ParamCache = IMotorCatapultParam.Create(FbInstance.Param);
			}
			else
			{
				_ParamCache = PocoInterface?.Param;
			}
			return _ParamCache;
		}
		set
		{
			GetOrCreatePoco().Param = value;
			_ParamInited = false;
		}
	}

	public virtual EMotorCatapultSkillType? SkillType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkillType;
			}
			return PocoInterface?.SkillType;
		}
		set
		{
			GetOrCreatePoco().SkillType = value;
		}
	}

	private IMotorCatapult_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorCatapult 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorCatapult_SetValue());
	}

	public static IMotorCatapult Create(Aki.TDConfigMgr.Action.Fb.IMotorCatapult? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorCatapult
		{
			FbInstance = instance
		};
	}

	public static IMotorCatapult CreateFromSetValue(IMotorCatapult_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorCatapult
		{
			PocoInterface = value
		};
	}

	public new IMotorCatapult_SetValue ToSetValue()
	{
		return new IMotorCatapult_SetValue
		{
			Type = Type,
			Param = Param,
			SkillType = SkillType
		};
	}
}
