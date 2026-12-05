using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IUseSkillCheckByVisionShowId : IUseSkillCheckBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IUseSkillCheckByVisionShowId? FbInstance;

	protected new IUseSkillCheckByVisionShowId_SetValue? PocoInterface;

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

	private IUseSkillCheckByVisionShowId_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUseSkillCheckByVisionShowId 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUseSkillCheckByVisionShowId_SetValue());
	}

	public static IUseSkillCheckByVisionShowId Create(Aki.TDConfigMgr.Quest.Fb.IUseSkillCheckByVisionShowId? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUseSkillCheckByVisionShowId
		{
			FbInstance = instance
		};
	}

	public static IUseSkillCheckByVisionShowId CreateFromSetValue(IUseSkillCheckByVisionShowId_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUseSkillCheckByVisionShowId
		{
			PocoInterface = value
		};
	}

	public new IUseSkillCheckByVisionShowId_SetValue ToSetValue()
	{
		return new IUseSkillCheckByVisionShowId_SetValue
		{
			Type = Type,
			VisionId = VisionId
		};
	}
}
