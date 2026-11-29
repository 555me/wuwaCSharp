using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPortraitTransform
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelPortraitTransform? FbInstance;

	protected IVisualNovelPortraitTransform_SetValue? PocoInterface;

	public virtual int? PosX
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PosX;
			}
			return PocoInterface?.PosX;
		}
		set
		{
			GetOrCreatePoco().PosX = value;
		}
	}

	public virtual int? PosY
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PosY;
			}
			return PocoInterface?.PosY;
		}
		set
		{
			GetOrCreatePoco().PosY = value;
		}
	}

	public virtual float? Scale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Scale;
			}
			return PocoInterface?.Scale;
		}
		set
		{
			GetOrCreatePoco().Scale = value;
		}
	}

	private IVisualNovelPortraitTransform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPortraitTransform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPortraitTransform_SetValue());
	}

	public static IVisualNovelPortraitTransform Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPortraitTransform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPortraitTransform
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPortraitTransform CreateFromSetValue(IVisualNovelPortraitTransform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPortraitTransform
		{
			PocoInterface = value
		};
	}

	public IVisualNovelPortraitTransform_SetValue ToSetValue()
	{
		return new IVisualNovelPortraitTransform_SetValue
		{
			PosX = PosX,
			PosY = PosY,
			Scale = Scale
		};
	}
}
