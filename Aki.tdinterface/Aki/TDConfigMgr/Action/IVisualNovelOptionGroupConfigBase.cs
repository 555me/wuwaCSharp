using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelOptionGroupConfigBase
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelOptionGroupConfigBase? FbInstance;

	protected IVisualNovelOptionGroupConfigBase_SetValue? PocoInterface;

	public virtual EVisualNovelOptionGroupType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelOptionGroupType.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVisualNovelOptionGroupConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelOptionGroupConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelOptionGroupConfigBase_SetValue());
	}

	public static IVisualNovelOptionGroupConfigBase Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelOptionGroupConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelOptionGroupConfigBase
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelOptionGroupConfigBase CreateFromSetValue(IVisualNovelOptionGroupConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelOptionGroupConfigBase
		{
			PocoInterface = value
		};
	}

	public IVisualNovelOptionGroupConfigBase_SetValue ToSetValue()
	{
		return new IVisualNovelOptionGroupConfigBase_SetValue
		{
			Type = Type
		};
	}
}
