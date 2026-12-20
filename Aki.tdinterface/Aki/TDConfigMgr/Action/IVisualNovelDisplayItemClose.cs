using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelDisplayItemClose : IVisualNovelDisplayItemBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelDisplayItemClose? FbInstance;

	protected new IVisualNovelDisplayItemClose_SetValue? PocoInterface;

	public override EVisualNovelDisplayItemType Type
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

	private IVisualNovelDisplayItemClose_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelDisplayItemClose_SetValue());
	}

	public static IVisualNovelDisplayItemClose Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelDisplayItemClose? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelDisplayItemClose
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelDisplayItemClose CreateFromSetValue(IVisualNovelDisplayItemClose_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelDisplayItemClose
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelDisplayItemClose_SetValue ToSetValue()
	{
		return new IVisualNovelDisplayItemClose_SetValue
		{
			Type = Type
		};
	}
}
