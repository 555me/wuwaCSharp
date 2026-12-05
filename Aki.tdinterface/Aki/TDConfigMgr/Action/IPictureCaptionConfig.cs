using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPictureCaptionConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPictureCaptionConfig? FbInstance;

	protected IPictureCaptionConfig_SetValue? PocoInterface;

	private IUiAnimConfig _UiAnimConfigCache;

	private bool _UiAnimConfigInited;

	public virtual string PictureCaption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PictureCaption;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.PictureCaption;
		}
		set
		{
			GetOrCreatePoco().PictureCaption = value;
		}
	}

	public virtual string? UiPrefabId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiPrefabId;
			}
			return PocoInterface?.UiPrefabId;
		}
		set
		{
			GetOrCreatePoco().UiPrefabId = value;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	public virtual IUiAnimConfig? UiAnimConfig
	{
		get
		{
			if (_UiAnimConfigInited)
			{
				return _UiAnimConfigCache;
			}
			_UiAnimConfigInited = true;
			if (FbInstance != null)
			{
				_UiAnimConfigCache = IUiAnimConfig.Create(FbInstance.UiAnimConfig);
			}
			else
			{
				_UiAnimConfigCache = PocoInterface?.UiAnimConfig;
			}
			return _UiAnimConfigCache;
		}
		set
		{
			GetOrCreatePoco().UiAnimConfig = value;
			_UiAnimConfigInited = false;
		}
	}

	private IPictureCaptionConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPictureCaptionConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPictureCaptionConfig_SetValue());
	}

	public static IPictureCaptionConfig Create(Aki.TDConfigMgr.Action.Fb.IPictureCaptionConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPictureCaptionConfig
		{
			FbInstance = instance
		};
	}

	public static IPictureCaptionConfig CreateFromSetValue(IPictureCaptionConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPictureCaptionConfig
		{
			PocoInterface = value
		};
	}

	public IPictureCaptionConfig_SetValue ToSetValue()
	{
		return new IPictureCaptionConfig_SetValue
		{
			PictureCaption = PictureCaption,
			UiPrefabId = UiPrefabId,
			Duration = Duration,
			UiAnimConfig = UiAnimConfig
		};
	}
}
