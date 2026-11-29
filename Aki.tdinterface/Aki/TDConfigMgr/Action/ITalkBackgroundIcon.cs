using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkBackgroundIcon : ITalkBackground
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkBackgroundIcon? FbInstance;

	protected new ITalkBackgroundIcon_SetValue? PocoInterface;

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

	private ITalkBackgroundIcon_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkBackgroundIcon 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkBackgroundIcon_SetValue());
	}

	public static ITalkBackgroundIcon Create(Aki.TDConfigMgr.Action.Fb.ITalkBackgroundIcon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkBackgroundIcon
		{
			FbInstance = instance
		};
	}

	public static ITalkBackgroundIcon CreateFromSetValue(ITalkBackgroundIcon_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkBackgroundIcon
		{
			PocoInterface = value
		};
	}

	public new ITalkBackgroundIcon_SetValue ToSetValue()
	{
		return new ITalkBackgroundIcon_SetValue
		{
			Type = Type,
			ImageAsset = ImageAsset
		};
	}
}
