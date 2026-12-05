using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICustomShowUi
{
	protected Aki.TDConfigMgr.Action.Fb.ICustomShowUi? FbInstance;

	protected ICustomShowUi_SetValue? PocoInterface;

	private ICustomScreenTextSetting _TextSettingCache;

	private bool _TextSettingInited;

	public virtual ICustomScreenTextSetting? TextSetting
	{
		get
		{
			if (_TextSettingInited)
			{
				return _TextSettingCache;
			}
			_TextSettingInited = true;
			if (FbInstance != null)
			{
				_TextSettingCache = ICustomScreenTextSetting.Create(FbInstance.TextSetting);
			}
			else
			{
				_TextSettingCache = PocoInterface?.TextSetting;
			}
			return _TextSettingCache;
		}
		set
		{
			GetOrCreatePoco().TextSetting = value;
			_TextSettingInited = false;
		}
	}

	public virtual bool? IsHideCircle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsHideCircle;
			}
			return PocoInterface?.IsHideCircle;
		}
		set
		{
			GetOrCreatePoco().IsHideCircle = value;
		}
	}

	private ICustomShowUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomShowUi 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomShowUi_SetValue());
	}

	public static ICustomShowUi Create(Aki.TDConfigMgr.Action.Fb.ICustomShowUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomShowUi
		{
			FbInstance = instance
		};
	}

	public static ICustomShowUi CreateFromSetValue(ICustomShowUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomShowUi
		{
			PocoInterface = value
		};
	}

	public ICustomShowUi_SetValue ToSetValue()
	{
		return new ICustomShowUi_SetValue
		{
			TextSetting = TextSetting,
			IsHideCircle = IsHideCircle
		};
	}
}
