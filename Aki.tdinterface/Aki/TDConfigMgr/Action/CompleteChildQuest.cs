using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class CompleteChildQuest : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.CompleteChildQuest? FbInstance;

	protected CompleteChildQuest_SetValue? PocoInterface;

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

	public virtual int NodeId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NodeId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.NodeId;
		}
		set
		{
			GetOrCreatePoco().NodeId = value;
		}
	}

	private CompleteChildQuest_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CompleteChildQuest 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CompleteChildQuest_SetValue());
	}

	public static CompleteChildQuest Create(Aki.TDConfigMgr.Action.Fb.CompleteChildQuest? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CompleteChildQuest
		{
			FbInstance = instance
		};
	}

	public static CompleteChildQuest CreateFromSetValue(CompleteChildQuest_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CompleteChildQuest
		{
			PocoInterface = value
		};
	}

	public CompleteChildQuest_SetValue ToSetValue()
	{
		return new CompleteChildQuest_SetValue
		{
			QuestId = QuestId,
			NodeId = NodeId
		};
	}
}
