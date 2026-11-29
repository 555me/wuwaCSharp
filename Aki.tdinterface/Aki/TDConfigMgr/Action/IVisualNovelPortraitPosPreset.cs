using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPortraitPosPreset
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelPortraitPosPreset? FbInstance;

	protected IVisualNovelPortraitPosPreset_SetValue? PocoInterface;

	public virtual string Name
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Name;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Name;
		}
		set
		{
			GetOrCreatePoco().Name = value;
		}
	}

	public virtual int PosX
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PosX;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PosX;
		}
		set
		{
			GetOrCreatePoco().PosX = value;
		}
	}

	public virtual int PosY
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PosY;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PosY;
		}
		set
		{
			GetOrCreatePoco().PosY = value;
		}
	}

	private IVisualNovelPortraitPosPreset_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPortraitPosPreset 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPortraitPosPreset_SetValue());
	}

	public static IVisualNovelPortraitPosPreset Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPortraitPosPreset? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPortraitPosPreset
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPortraitPosPreset CreateFromSetValue(IVisualNovelPortraitPosPreset_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPortraitPosPreset
		{
			PocoInterface = value
		};
	}

	public IVisualNovelPortraitPosPreset_SetValue ToSetValue()
	{
		return new IVisualNovelPortraitPosPreset_SetValue
		{
			Name = Name,
			PosX = PosX,
			PosY = PosY
		};
	}
}
