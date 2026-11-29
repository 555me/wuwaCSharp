using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IVisionSystemQuestTargetLevel : IVisionSystemQuestBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IVisionSystemQuestTargetLevel? FbInstance;

	protected new IVisionSystemQuestTargetLevel_SetValue? PocoInterface;

	public override EVisionSystemQuestType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisionSystemQuestType.HasVisionGetTargetLevel;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TargetLevel
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetLevel;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetLevel;
		}
		set
		{
			GetOrCreatePoco().TargetLevel = value;
		}
	}

	private IVisionSystemQuestTargetLevel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisionSystemQuestTargetLevel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisionSystemQuestTargetLevel_SetValue());
	}

	public static IVisionSystemQuestTargetLevel Create(Aki.TDConfigMgr.Quest.Fb.IVisionSystemQuestTargetLevel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisionSystemQuestTargetLevel
		{
			FbInstance = instance
		};
	}

	public static IVisionSystemQuestTargetLevel CreateFromSetValue(IVisionSystemQuestTargetLevel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisionSystemQuestTargetLevel
		{
			PocoInterface = value
		};
	}

	public new IVisionSystemQuestTargetLevel_SetValue ToSetValue()
	{
		return new IVisionSystemQuestTargetLevel_SetValue
		{
			Type = Type,
			TargetLevel = TargetLevel
		};
	}
}
