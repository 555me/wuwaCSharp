using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITeleControlDestroyCondition
{
	protected Aki.TDConfigMgr.Component.Fb.ITeleControlDestroyCondition? FbInstance;

	protected ITeleControlDestroyCondition_SetValue? PocoInterface;

	public virtual ETeleControlDestroyCondition Type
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

	private ITeleControlDestroyCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleControlDestroyCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleControlDestroyCondition_SetValue());
	}

	public static ITeleControlDestroyCondition Create(Aki.TDConfigMgr.Component.Fb.ITeleControlDestroyCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleControlDestroyCondition
		{
			FbInstance = instance
		};
	}

	public static ITeleControlDestroyCondition CreateFromSetValue(ITeleControlDestroyCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleControlDestroyCondition
		{
			PocoInterface = value
		};
	}

	public ITeleControlDestroyCondition_SetValue ToSetValue()
	{
		return new ITeleControlDestroyCondition_SetValue
		{
			Type = Type
		};
	}
}
