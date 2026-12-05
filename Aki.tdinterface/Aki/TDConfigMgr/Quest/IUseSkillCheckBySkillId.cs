using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IUseSkillCheckBySkillId : IUseSkillCheckBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IUseSkillCheckBySkillId? FbInstance;

	protected new IUseSkillCheckBySkillId_SetValue? PocoInterface;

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

	public virtual int SkillId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkillId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SkillId;
		}
		set
		{
			GetOrCreatePoco().SkillId = value;
		}
	}

	private IUseSkillCheckBySkillId_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUseSkillCheckBySkillId 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUseSkillCheckBySkillId_SetValue());
	}

	public static IUseSkillCheckBySkillId Create(Aki.TDConfigMgr.Quest.Fb.IUseSkillCheckBySkillId? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUseSkillCheckBySkillId
		{
			FbInstance = instance
		};
	}

	public static IUseSkillCheckBySkillId CreateFromSetValue(IUseSkillCheckBySkillId_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUseSkillCheckBySkillId
		{
			PocoInterface = value
		};
	}

	public new IUseSkillCheckBySkillId_SetValue ToSetValue()
	{
		return new IUseSkillCheckBySkillId_SetValue
		{
			Type = Type,
			SkillId = SkillId
		};
	}
}
