using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelDisplayItemImage : IVisualNovelDisplayItemBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelDisplayItemImage? FbInstance;

	protected new IVisualNovelDisplayItemImage_SetValue? PocoInterface;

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

	public virtual int DisplayImageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisplayImageId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DisplayImageId;
		}
		set
		{
			GetOrCreatePoco().DisplayImageId = value;
		}
	}

	private IVisualNovelDisplayItemImage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelDisplayItemImage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelDisplayItemImage_SetValue());
	}

	public static IVisualNovelDisplayItemImage Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelDisplayItemImage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelDisplayItemImage
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelDisplayItemImage CreateFromSetValue(IVisualNovelDisplayItemImage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelDisplayItemImage
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelDisplayItemImage_SetValue ToSetValue()
	{
		return new IVisualNovelDisplayItemImage_SetValue
		{
			Type = Type,
			DisplayImageId = DisplayImageId
		};
	}
}
