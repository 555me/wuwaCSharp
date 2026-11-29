using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DestroyQuest : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DestroyQuest? FbInstance;

	protected DestroyQuest_SetValue? PocoInterface;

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

	public virtual bool? IsDestroy
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDestroy;
			}
			return PocoInterface?.IsDestroy;
		}
		set
		{
			GetOrCreatePoco().IsDestroy = value;
		}
	}

	private DestroyQuest_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DestroyQuest 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DestroyQuest_SetValue());
	}

	public static DestroyQuest Create(Aki.TDConfigMgr.Action.Fb.DestroyQuest? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DestroyQuest
		{
			FbInstance = instance
		};
	}

	public static DestroyQuest CreateFromSetValue(DestroyQuest_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DestroyQuest
		{
			PocoInterface = value
		};
	}

	public DestroyQuest_SetValue ToSetValue()
	{
		return new DestroyQuest_SetValue
		{
			QuestId = QuestId,
			IsDestroy = IsDestroy
		};
	}
}
