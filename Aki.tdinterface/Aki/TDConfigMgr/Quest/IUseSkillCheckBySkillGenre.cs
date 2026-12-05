using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IUseSkillCheckBySkillGenre : IUseSkillCheckBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IUseSkillCheckBySkillGenre? FbInstance;

	protected new IUseSkillCheckBySkillGenre_SetValue? PocoInterface;

	public override EUseSkillCheckType Type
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

	public virtual ESkillCategory SkillGenre
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkillGenre;
			}
			if (PocoInterface == null)
			{
				return ESkillCategory.Normal;
			}
			return PocoInterface.SkillGenre;
		}
		set
		{
			GetOrCreatePoco().SkillGenre = value;
		}
	}

	private IUseSkillCheckBySkillGenre_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUseSkillCheckBySkillGenre 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUseSkillCheckBySkillGenre_SetValue());
	}

	public static IUseSkillCheckBySkillGenre Create(Aki.TDConfigMgr.Quest.Fb.IUseSkillCheckBySkillGenre? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUseSkillCheckBySkillGenre
		{
			FbInstance = instance
		};
	}

	public static IUseSkillCheckBySkillGenre CreateFromSetValue(IUseSkillCheckBySkillGenre_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUseSkillCheckBySkillGenre
		{
			PocoInterface = value
		};
	}

	public new IUseSkillCheckBySkillGenre_SetValue ToSetValue()
	{
		return new IUseSkillCheckBySkillGenre_SetValue
		{
			Type = Type,
			SkillGenre = SkillGenre
		};
	}
}
