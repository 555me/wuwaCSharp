using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAnimalEmotionBubbleEntry
{
	protected Aki.TDConfigMgr.Component.Fb.IAnimalEmotionBubbleEntry? FbInstance;

	protected IAnimalEmotionBubbleEntry_SetValue? PocoInterface;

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

	private IAnimalEmotionBubbleEntry_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAnimalEmotionBubbleEntry 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAnimalEmotionBubbleEntry_SetValue());
	}

	public static IAnimalEmotionBubbleEntry Create(Aki.TDConfigMgr.Component.Fb.IAnimalEmotionBubbleEntry? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAnimalEmotionBubbleEntry
		{
			FbInstance = instance
		};
	}

	public static IAnimalEmotionBubbleEntry CreateFromSetValue(IAnimalEmotionBubbleEntry_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAnimalEmotionBubbleEntry
		{
			PocoInterface = value
		};
	}

	public IAnimalEmotionBubbleEntry_SetValue ToSetValue()
	{
		return new IAnimalEmotionBubbleEntry_SetValue
		{
			MontagePath = MontagePath,
			EmotionName = EmotionName
		};
	}
}
