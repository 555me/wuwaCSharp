using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IVisionSystemQuestDoIdentify : IVisionSystemQuestBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IVisionSystemQuestDoIdentify? FbInstance;

	protected new IVisionSystemQuestDoIdentify_SetValue? PocoInterface;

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

	private IVisionSystemQuestDoIdentify_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisionSystemQuestDoIdentify 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisionSystemQuestDoIdentify_SetValue());
	}

	public static IVisionSystemQuestDoIdentify Create(Aki.TDConfigMgr.Quest.Fb.IVisionSystemQuestDoIdentify? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisionSystemQuestDoIdentify
		{
			FbInstance = instance
		};
	}

	public static IVisionSystemQuestDoIdentify CreateFromSetValue(IVisionSystemQuestDoIdentify_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisionSystemQuestDoIdentify
		{
			PocoInterface = value
		};
	}

	public new IVisionSystemQuestDoIdentify_SetValue ToSetValue()
	{
		return new IVisionSystemQuestDoIdentify_SetValue
		{
			Type = Type
		};
	}
}
