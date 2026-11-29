using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInstrumentKeyAttribute
{
	protected Aki.TDConfigMgr.Action.Fb.IInstrumentKeyAttribute? FbInstance;

	protected IInstrumentKeyAttribute_SetValue? PocoInterface;

	public virtual string? FundamentalToneAssetPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FundamentalToneAssetPath;
			}
			return PocoInterface?.FundamentalToneAssetPath;
		}
		set
		{
			GetOrCreatePoco().FundamentalToneAssetPath = value;
		}
	}

	public virtual string? OverToneAssetPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OverToneAssetPath;
			}
			return PocoInterface?.OverToneAssetPath;
		}
		set
		{
			GetOrCreatePoco().OverToneAssetPath = value;
		}
	}

	public virtual string? TextureAssetPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextureAssetPath;
			}
			return PocoInterface?.TextureAssetPath;
		}
		set
		{
			GetOrCreatePoco().TextureAssetPath = value;
		}
	}

	private IInstrumentKeyAttribute_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInstrumentKeyAttribute 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInstrumentKeyAttribute_SetValue());
	}

	public static IInstrumentKeyAttribute Create(Aki.TDConfigMgr.Action.Fb.IInstrumentKeyAttribute? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInstrumentKeyAttribute
		{
			FbInstance = instance
		};
	}

	public static IInstrumentKeyAttribute CreateFromSetValue(IInstrumentKeyAttribute_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInstrumentKeyAttribute
		{
			PocoInterface = value
		};
	}

	public IInstrumentKeyAttribute_SetValue ToSetValue()
	{
		return new IInstrumentKeyAttribute_SetValue
		{
			FundamentalToneAssetPath = FundamentalToneAssetPath,
			OverToneAssetPath = OverToneAssetPath,
			TextureAssetPath = TextureAssetPath
		};
	}
}
