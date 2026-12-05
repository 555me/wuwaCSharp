using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDisableAlertAreaQuestCondition : IDisableAlertAreaCondition
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableAlertAreaQuestCondition? FbInstance;

	protected new IDisableAlertAreaQuestCondition_SetValue? PocoInterface;

	public override EDisableAlertAreaCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDisableAlertAreaCondition.DungeonCondition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int RelatedQuestId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelatedQuestId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RelatedQuestId;
		}
		set
		{
			GetOrCreatePoco().RelatedQuestId = value;
		}
	}

	private IDisableAlertAreaQuestCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableAlertAreaQuestCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableAlertAreaQuestCondition_SetValue());
	}

	public static IDisableAlertAreaQuestCondition Create(Aki.TDConfigMgr.Action.Fb.IDisableAlertAreaQuestCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableAlertAreaQuestCondition
		{
			FbInstance = instance
		};
	}

	public static IDisableAlertAreaQuestCondition CreateFromSetValue(IDisableAlertAreaQuestCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableAlertAreaQuestCondition
		{
			PocoInterface = value
		};
	}

	public new IDisableAlertAreaQuestCondition_SetValue ToSetValue()
	{
		return new IDisableAlertAreaQuestCondition_SetValue
		{
			Type = Type,
			RelatedQuestId = RelatedQuestId
		};
	}
}
