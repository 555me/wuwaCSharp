using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelDisplayItemBase
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelDisplayItemBase? FbInstance;

	protected IVisualNovelDisplayItemBase_SetValue? PocoInterface;

	public virtual EVisualNovelDisplayItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelDisplayItemType.Image;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVisualNovelDisplayItemBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelDisplayItemBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelDisplayItemBase_SetValue());
	}

	public static IVisualNovelDisplayItemBase Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelDisplayItemBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelDisplayItemBase
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelDisplayItemBase CreateFromSetValue(IVisualNovelDisplayItemBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelDisplayItemBase
		{
			PocoInterface = value
		};
	}

	public IVisualNovelDisplayItemBase_SetValue ToSetValue()
	{
		return new IVisualNovelDisplayItemBase_SetValue
		{
			Type = Type
		};
	}
}
