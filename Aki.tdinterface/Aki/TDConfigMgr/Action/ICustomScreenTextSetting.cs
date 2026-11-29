using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICustomScreenTextSetting
{
	protected Aki.TDConfigMgr.Action.Fb.ICustomScreenTextSetting? FbInstance;

	protected ICustomScreenTextSetting_SetValue? PocoInterface;

	public virtual bool? IsShowTextInfo
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsShowTextInfo;
			}
			return PocoInterface?.IsShowTextInfo;
		}
		set
		{
			GetOrCreatePoco().IsShowTextInfo = value;
		}
	}

	public virtual string? TidTextContent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidTextContent;
			}
			return PocoInterface?.TidTextContent;
		}
		set
		{
			GetOrCreatePoco().TidTextContent = value;
		}
	}

	public virtual string? EdTidTextContent
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidTextContent;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidTextContent = value;
		}
	}

	private ICustomScreenTextSetting_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomScreenTextSetting 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomScreenTextSetting_SetValue());
	}

	public static ICustomScreenTextSetting Create(Aki.TDConfigMgr.Action.Fb.ICustomScreenTextSetting? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomScreenTextSetting
		{
			FbInstance = instance
		};
	}

	public static ICustomScreenTextSetting CreateFromSetValue(ICustomScreenTextSetting_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomScreenTextSetting
		{
			PocoInterface = value
		};
	}

	public ICustomScreenTextSetting_SetValue ToSetValue()
	{
		return new ICustomScreenTextSetting_SetValue
		{
			IsShowTextInfo = IsShowTextInfo,
			TidTextContent = TidTextContent,
			EdTidTextContent = EdTidTextContent
		};
	}
}
