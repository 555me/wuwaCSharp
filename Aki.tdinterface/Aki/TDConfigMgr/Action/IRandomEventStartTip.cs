using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRandomEventStartTip : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRandomEventStartTip? FbInstance;

	protected new IRandomEventStartTip_SetValue? PocoInterface;

	public override ECommonTipType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ERandomEventType EventType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EventType;
			}
			if (PocoInterface == null)
			{
				return ERandomEventType.Urgent;
			}
			return PocoInterface.EventType;
		}
		set
		{
			GetOrCreatePoco().EventType = value;
		}
	}

	public virtual string TidTitleText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidTitleText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidTitleText;
		}
		set
		{
			GetOrCreatePoco().TidTitleText = value;
		}
	}

	public virtual string? EdTidTitleText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidTitleText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidTitleText = value;
		}
	}

	private IRandomEventStartTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IRandomEventStartTip_SetValue());
	}

	public static IRandomEventStartTip Create(Aki.TDConfigMgr.Action.Fb.IRandomEventStartTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRandomEventStartTip
		{
			FbInstance = instance
		};
	}

	public static IRandomEventStartTip CreateFromSetValue(IRandomEventStartTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRandomEventStartTip
		{
			PocoInterface = value
		};
	}

	public new IRandomEventStartTip_SetValue ToSetValue()
	{
		return new IRandomEventStartTip_SetValue
		{
			Type = Type,
			EventType = EventType,
			TidTitleText = TidTitleText,
			EdTidTitleText = EdTidTitleText
		};
	}
}
