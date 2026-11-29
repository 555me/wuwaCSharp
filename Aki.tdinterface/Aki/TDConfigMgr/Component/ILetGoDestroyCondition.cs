using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILetGoDestroyCondition : ITeleControlDestroyCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.ILetGoDestroyCondition? FbInstance;

	protected new ILetGoDestroyCondition_SetValue? PocoInterface;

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

	private ILetGoDestroyCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILetGoDestroyCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILetGoDestroyCondition_SetValue());
	}

	public static ILetGoDestroyCondition Create(Aki.TDConfigMgr.Component.Fb.ILetGoDestroyCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILetGoDestroyCondition
		{
			FbInstance = instance
		};
	}

	public static ILetGoDestroyCondition CreateFromSetValue(ILetGoDestroyCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILetGoDestroyCondition
		{
			PocoInterface = value
		};
	}

	public new ILetGoDestroyCondition_SetValue ToSetValue()
	{
		return new ILetGoDestroyCondition_SetValue
		{
			Type = Type
		};
	}
}
