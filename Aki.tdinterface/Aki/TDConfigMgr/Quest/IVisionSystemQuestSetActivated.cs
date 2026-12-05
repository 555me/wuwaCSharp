using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IVisionSystemQuestSetActivated : IVisionSystemQuestBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IVisionSystemQuestSetActivated? FbInstance;

	protected new IVisionSystemQuestSetActivated_SetValue? PocoInterface;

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

	public virtual EVisionSetType SetType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SetType;
			}
			if (PocoInterface == null)
			{
				return (EVisionSetType)0;
			}
			return PocoInterface.SetType;
		}
		set
		{
			GetOrCreatePoco().SetType = value;
		}
	}

	private IVisionSystemQuestSetActivated_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisionSystemQuestSetActivated 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisionSystemQuestSetActivated_SetValue());
	}

	public static IVisionSystemQuestSetActivated Create(Aki.TDConfigMgr.Quest.Fb.IVisionSystemQuestSetActivated? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisionSystemQuestSetActivated
		{
			FbInstance = instance
		};
	}

	public static IVisionSystemQuestSetActivated CreateFromSetValue(IVisionSystemQuestSetActivated_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisionSystemQuestSetActivated
		{
			PocoInterface = value
		};
	}

	public new IVisionSystemQuestSetActivated_SetValue ToSetValue()
	{
		return new IVisionSystemQuestSetActivated_SetValue
		{
			Type = Type,
			SetType = SetType
		};
	}
}
