using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkBackgroundImageByMcGender : ITalkBackground
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkBackgroundImageByMcGender? FbInstance;

	protected new ITalkBackgroundImageByMcGender_SetValue? PocoInterface;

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

	public virtual string ImageAssetMale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ImageAssetMale;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ImageAssetMale;
		}
		set
		{
			GetOrCreatePoco().ImageAssetMale = value;
		}
	}

	public virtual string ImageAssetFemale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ImageAssetFemale;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ImageAssetFemale;
		}
		set
		{
			GetOrCreatePoco().ImageAssetFemale = value;
		}
	}

	private ITalkBackgroundImageByMcGender_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkBackgroundImageByMcGender 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkBackgroundImageByMcGender_SetValue());
	}

	public static ITalkBackgroundImageByMcGender Create(Aki.TDConfigMgr.Action.Fb.ITalkBackgroundImageByMcGender? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkBackgroundImageByMcGender
		{
			FbInstance = instance
		};
	}

	public static ITalkBackgroundImageByMcGender CreateFromSetValue(ITalkBackgroundImageByMcGender_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkBackgroundImageByMcGender
		{
			PocoInterface = value
		};
	}

	public new ITalkBackgroundImageByMcGender_SetValue ToSetValue()
	{
		return new ITalkBackgroundImageByMcGender_SetValue
		{
			Type = Type,
			ImageAssetMale = ImageAssetMale,
			ImageAssetFemale = ImageAssetFemale
		};
	}
}
