using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkBackgroundImage : ITalkBackground
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkBackgroundImage? FbInstance;

	protected new ITalkBackgroundImage_SetValue? PocoInterface;

	public override ETalkBackgroundType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkBackgroundType.Clean;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string ImageAsset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ImageAsset;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ImageAsset;
		}
		set
		{
			GetOrCreatePoco().ImageAsset = value;
		}
	}

	private ITalkBackgroundImage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkBackgroundImage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkBackgroundImage_SetValue());
	}

	public static ITalkBackgroundImage Create(Aki.TDConfigMgr.Action.Fb.ITalkBackgroundImage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkBackgroundImage
		{
			FbInstance = instance
		};
	}

	public static ITalkBackgroundImage CreateFromSetValue(ITalkBackgroundImage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkBackgroundImage
		{
			PocoInterface = value
		};
	}

	public new ITalkBackgroundImage_SetValue ToSetValue()
	{
		return new ITalkBackgroundImage_SetValue
		{
			Type = Type,
			ImageAsset = ImageAsset
		};
	}
}
