using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelTransitionConfigBase
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelTransitionConfigBase? FbInstance;

	protected IVisualNovelTransitionConfigBase_SetValue? PocoInterface;

	public virtual EVisualNovelTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelTransitionType.Location;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVisualNovelTransitionConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelTransitionConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelTransitionConfigBase_SetValue());
	}

	public static IVisualNovelTransitionConfigBase Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelTransitionConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelTransitionConfigBase
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelTransitionConfigBase CreateFromSetValue(IVisualNovelTransitionConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelTransitionConfigBase
		{
			PocoInterface = value
		};
	}

	public IVisualNovelTransitionConfigBase_SetValue ToSetValue()
	{
		return new IVisualNovelTransitionConfigBase_SetValue
		{
			Type = Type
		};
	}
}
