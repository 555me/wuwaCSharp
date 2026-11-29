using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFocusOnQuestMapMark : IFocusOnMapMark
{
	protected new Aki.TDConfigMgr.Action.Fb.IFocusOnQuestMapMark? FbInstance;

	protected new IFocusOnQuestMapMark_SetValue? PocoInterface;

	public override EMapMarkType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMapMarkType.Custom;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int QuestId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.QuestId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.QuestId;
		}
		set
		{
			GetOrCreatePoco().QuestId = value;
		}
	}

	private IFocusOnQuestMapMark_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFocusOnQuestMapMark 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFocusOnQuestMapMark_SetValue());
	}

	public static IFocusOnQuestMapMark Create(Aki.TDConfigMgr.Action.Fb.IFocusOnQuestMapMark? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFocusOnQuestMapMark
		{
			FbInstance = instance
		};
	}

	public static IFocusOnQuestMapMark CreateFromSetValue(IFocusOnQuestMapMark_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFocusOnQuestMapMark
		{
			PocoInterface = value
		};
	}

	public new IFocusOnQuestMapMark_SetValue ToSetValue()
	{
		return new IFocusOnQuestMapMark_SetValue
		{
			Type = Type,
			QuestId = QuestId
		};
	}
}
