using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IThrowDestroyCondition : ITeleControlDestroyCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IThrowDestroyCondition? FbInstance;

	protected new IThrowDestroyCondition_SetValue? PocoInterface;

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

	private IThrowDestroyCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IThrowDestroyCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IThrowDestroyCondition_SetValue());
	}

	public static IThrowDestroyCondition Create(Aki.TDConfigMgr.Component.Fb.IThrowDestroyCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IThrowDestroyCondition
		{
			FbInstance = instance
		};
	}

	public static IThrowDestroyCondition CreateFromSetValue(IThrowDestroyCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IThrowDestroyCondition
		{
			PocoInterface = value
		};
	}

	public new IThrowDestroyCondition_SetValue ToSetValue()
	{
		return new IThrowDestroyCondition_SetValue
		{
			Type = Type,
			DelayTime = DelayTime
		};
	}
}
