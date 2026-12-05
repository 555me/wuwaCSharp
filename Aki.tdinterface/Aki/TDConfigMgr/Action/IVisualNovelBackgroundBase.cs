using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelBackgroundBase
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelBackgroundBase? FbInstance;

	protected IVisualNovelBackgroundBase_SetValue? PocoInterface;

	public virtual EVisualNovelBackgroundType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelBackgroundType.Load;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVisualNovelBackgroundBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelBackgroundBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelBackgroundBase_SetValue());
	}

	public static IVisualNovelBackgroundBase Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelBackgroundBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelBackgroundBase
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelBackgroundBase CreateFromSetValue(IVisualNovelBackgroundBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelBackgroundBase
		{
			PocoInterface = value
		};
	}

	public IVisualNovelBackgroundBase_SetValue ToSetValue()
	{
		return new IVisualNovelBackgroundBase_SetValue
		{
			Type = Type
		};
	}
}
