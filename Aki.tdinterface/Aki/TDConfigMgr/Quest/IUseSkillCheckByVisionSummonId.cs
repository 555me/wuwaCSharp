using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IUseSkillCheckByVisionSummonId : IUseSkillCheckBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IUseSkillCheckByVisionSummonId? FbInstance;

	protected new IUseSkillCheckByVisionSummonId_SetValue? PocoInterface;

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

	public virtual int VisionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VisionId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.VisionId;
		}
		set
		{
			GetOrCreatePoco().VisionId = value;
		}
	}

	private IUseSkillCheckByVisionSummonId_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUseSkillCheckByVisionSummonId 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUseSkillCheckByVisionSummonId_SetValue());
	}

	public static IUseSkillCheckByVisionSummonId Create(Aki.TDConfigMgr.Quest.Fb.IUseSkillCheckByVisionSummonId? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUseSkillCheckByVisionSummonId
		{
			FbInstance = instance
		};
	}

	public static IUseSkillCheckByVisionSummonId CreateFromSetValue(IUseSkillCheckByVisionSummonId_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUseSkillCheckByVisionSummonId
		{
			PocoInterface = value
		};
	}

	public new IUseSkillCheckByVisionSummonId_SetValue ToSetValue()
	{
		return new IUseSkillCheckByVisionSummonId_SetValue
		{
			Type = Type,
			VisionId = VisionId
		};
	}
}
