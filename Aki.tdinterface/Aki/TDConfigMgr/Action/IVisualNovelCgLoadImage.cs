using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelCgLoadImage : IVisualNovelCgBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelCgLoadImage? FbInstance;

	protected new IVisualNovelCgLoadImage_SetValue? PocoInterface;

	public override EVisualNovelCgType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelCgType.LoadPrefab;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int ImageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ImageId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ImageId;
		}
		set
		{
			GetOrCreatePoco().ImageId = value;
		}
	}

	private IVisualNovelCgLoadImage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelCgLoadImage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelCgLoadImage_SetValue());
	}

	public static IVisualNovelCgLoadImage Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelCgLoadImage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelCgLoadImage
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelCgLoadImage CreateFromSetValue(IVisualNovelCgLoadImage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelCgLoadImage
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelCgLoadImage_SetValue ToSetValue()
	{
		return new IVisualNovelCgLoadImage_SetValue
		{
			Type = Type,
			ImageId = ImageId
		};
	}
}
