using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IVisionSystemQuestBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IVisionSystemQuestBase? FbInstance;

	protected IVisionSystemQuestBase_SetValue? PocoInterface;

	public virtual EVisionSystemQuestType Type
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

	private IVisionSystemQuestBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisionSystemQuestBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisionSystemQuestBase_SetValue());
	}

	public static IVisionSystemQuestBase Create(Aki.TDConfigMgr.Quest.Fb.IVisionSystemQuestBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisionSystemQuestBase
		{
			FbInstance = instance
		};
	}

	public static IVisionSystemQuestBase CreateFromSetValue(IVisionSystemQuestBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisionSystemQuestBase
		{
			PocoInterface = value
		};
	}

	public IVisionSystemQuestBase_SetValue ToSetValue()
	{
		return new IVisionSystemQuestBase_SetValue
		{
			Type = Type
		};
	}
}
