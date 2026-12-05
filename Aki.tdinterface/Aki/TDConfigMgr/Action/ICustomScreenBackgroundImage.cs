using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICustomScreenBackgroundImage : ICustomScreenTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ICustomScreenBackgroundImage? FbInstance;

	protected new ICustomScreenBackgroundImage_SetValue? PocoInterface;

	public override ECustomScreenType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECustomScreenType.Spine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string BackgroundImagePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BackgroundImagePath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.BackgroundImagePath;
		}
		set
		{
			GetOrCreatePoco().BackgroundImagePath = value;
		}
	}

	private ICustomScreenBackgroundImage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomScreenBackgroundImage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomScreenBackgroundImage_SetValue());
	}

	public static ICustomScreenBackgroundImage Create(Aki.TDConfigMgr.Action.Fb.ICustomScreenBackgroundImage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomScreenBackgroundImage
		{
			FbInstance = instance
		};
	}

	public static ICustomScreenBackgroundImage CreateFromSetValue(ICustomScreenBackgroundImage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomScreenBackgroundImage
		{
			PocoInterface = value
		};
	}

	public new ICustomScreenBackgroundImage_SetValue ToSetValue()
	{
		return new ICustomScreenBackgroundImage_SetValue
		{
			Type = Type,
			BackgroundImagePath = BackgroundImagePath
		};
	}
}
