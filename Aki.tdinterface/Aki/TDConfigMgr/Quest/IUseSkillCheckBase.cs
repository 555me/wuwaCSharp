using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IUseSkillCheckBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IUseSkillCheckBase? FbInstance;

	protected IUseSkillCheckBase_SetValue? PocoInterface;

	public virtual EUseSkillCheckType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EUseSkillCheckType.CheckSkillGenre;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IUseSkillCheckBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUseSkillCheckBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUseSkillCheckBase_SetValue());
	}

	public static IUseSkillCheckBase Create(Aki.TDConfigMgr.Quest.Fb.IUseSkillCheckBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUseSkillCheckBase
		{
			FbInstance = instance
		};
	}

	public static IUseSkillCheckBase CreateFromSetValue(IUseSkillCheckBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUseSkillCheckBase
		{
			PocoInterface = value
		};
	}

	public IUseSkillCheckBase_SetValue ToSetValue()
	{
		return new IUseSkillCheckBase_SetValue
		{
			Type = Type
		};
	}
}
