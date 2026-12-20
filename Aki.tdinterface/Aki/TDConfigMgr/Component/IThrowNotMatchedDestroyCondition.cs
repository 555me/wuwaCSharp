using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IThrowNotMatchedDestroyCondition : ITeleControlDestroyCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IThrowNotMatchedDestroyCondition? FbInstance;

	protected new IThrowNotMatchedDestroyCondition_SetValue? PocoInterface;

	public override ETeleControlDestroyCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleControlDestroyCondition.LetGo;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	private IThrowNotMatchedDestroyCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IThrowNotMatchedDestroyCondition_SetValue());
	}

	public static IThrowNotMatchedDestroyCondition Create(Aki.TDConfigMgr.Component.Fb.IThrowNotMatchedDestroyCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IThrowNotMatchedDestroyCondition
		{
			FbInstance = instance
		};
	}

	public static IThrowNotMatchedDestroyCondition CreateFromSetValue(IThrowNotMatchedDestroyCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IThrowNotMatchedDestroyCondition
		{
			PocoInterface = value
		};
	}

	public new IThrowNotMatchedDestroyCondition_SetValue ToSetValue()
	{
		return new IThrowNotMatchedDestroyCondition_SetValue
		{
			Type = Type,
			DelayTime = DelayTime
		};
	}
}
