using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitleConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleConfig? FbInstance;

	protected ISceneUiSubtitleConfig_SetValue? PocoInterface;

	private ISceneUiSubtitleLocalizationConfig _LocalizationConfigCache;

	private bool _LocalizationConfigInited;

	public virtual ISceneUiSubtitlePositionBase Position
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Position;
			}
			return PocoInterface?.Position;
		}
		set
		{
			GetOrCreatePoco().Position = value;
		}
	}

	public virtual bool? LockFacingCamera
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LockFacingCamera;
			}
			return PocoInterface?.LockFacingCamera;
		}
		set
		{
			GetOrCreatePoco().LockFacingCamera = value;
		}
	}

	public virtual bool? IsOccluded
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsOccluded;
			}
			return PocoInterface?.IsOccluded;
		}
		set
		{
			GetOrCreatePoco().IsOccluded = value;
		}
	}

	public virtual ISceneUiSubtitleLocalizationConfig? LocalizationConfig
	{
		get
		{
			if (_LocalizationConfigInited)
			{
				return _LocalizationConfigCache;
			}
			_LocalizationConfigInited = true;
			if (FbInstance != null)
			{
				_LocalizationConfigCache = ISceneUiSubtitleLocalizationConfig.Create(FbInstance.LocalizationConfig);
			}
			else
			{
				_LocalizationConfigCache = PocoInterface?.LocalizationConfig;
			}
			return _LocalizationConfigCache;
		}
		set
		{
			GetOrCreatePoco().LocalizationConfig = value;
			_LocalizationConfigInited = false;
		}
	}

	private ISceneUiSubtitleConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneUiSubtitleConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneUiSubtitleConfig_SetValue());
	}

	public static ISceneUiSubtitleConfig Create(Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneUiSubtitleConfig
		{
			FbInstance = instance
		};
	}

	public static ISceneUiSubtitleConfig CreateFromSetValue(ISceneUiSubtitleConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneUiSubtitleConfig
		{
			PocoInterface = value
		};
	}

	public ISceneUiSubtitleConfig_SetValue ToSetValue()
	{
		return new ISceneUiSubtitleConfig_SetValue
		{
			Position = Position,
			LockFacingCamera = LockFacingCamera,
			IsOccluded = IsOccluded,
			LocalizationConfig = LocalizationConfig
		};
	}
}
