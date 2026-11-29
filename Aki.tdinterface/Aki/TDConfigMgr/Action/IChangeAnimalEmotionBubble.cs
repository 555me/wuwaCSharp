using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChangeAnimalEmotionBubble : IExecClientBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IChangeAnimalEmotionBubble? FbInstance;

	protected new IChangeAnimalEmotionBubble_SetValue? PocoInterface;

	public override EExecClientBattleActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> AnimalEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AnimalEntityIds;
			}
			return PocoInterface?.AnimalEntityIds;
		}
		set
		{
			GetOrCreatePoco().AnimalEntityIds = value;
		}
	}

	public virtual string MontagePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontagePath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MontagePath;
		}
		set
		{
			GetOrCreatePoco().MontagePath = value;
		}
	}

	public virtual string EmotionName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EmotionName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EmotionName;
		}
		set
		{
			GetOrCreatePoco().EmotionName = value;
		}
	}

	private IChangeAnimalEmotionBubble_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChangeAnimalEmotionBubble 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChangeAnimalEmotionBubble_SetValue());
	}

	public static IChangeAnimalEmotionBubble Create(Aki.TDConfigMgr.Action.Fb.IChangeAnimalEmotionBubble? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChangeAnimalEmotionBubble
		{
			FbInstance = instance
		};
	}

	public static IChangeAnimalEmotionBubble CreateFromSetValue(IChangeAnimalEmotionBubble_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChangeAnimalEmotionBubble
		{
			PocoInterface = value
		};
	}

	public new IChangeAnimalEmotionBubble_SetValue ToSetValue()
	{
		return new IChangeAnimalEmotionBubble_SetValue
		{
			Type = Type,
			AnimalEntityIds = AnimalEntityIds,
			MontagePath = MontagePath,
			EmotionName = EmotionName
		};
	}
}
