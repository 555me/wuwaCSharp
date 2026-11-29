using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitleStyleBase : ISceneUiSubtitleConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleStyleBase? FbInstance;

	protected new ISceneUiSubtitleStyleBase_SetValue? PocoInterface;

	private ISceneUiSubtitleLocalizationConfig _LocalizationConfigCache;

	private bool _LocalizationConfigInited;

	public override ISceneUiSubtitlePositionBase Position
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

	public override bool? LockFacingCamera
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

	public override bool? IsOccluded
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

	public override ISceneUiSubtitleLocalizationConfig? LocalizationConfig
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

	public virtual ESceneUiSubtitleStyleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneUiSubtitleStyleType.SceneUiSubtitleScatter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISceneUiSubtitleStyleBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneUiSubtitleStyleBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneUiSubtitleStyleBase_SetValue());
	}

	public static ISceneUiSubtitleStyleBase Create(Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleStyleBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneUiSubtitleStyleBase
		{
			FbInstance = instance
		};
	}

	public static ISceneUiSubtitleStyleBase CreateFromSetValue(ISceneUiSubtitleStyleBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneUiSubtitleStyleBase
		{
			PocoInterface = value
		};
	}

	public new ISceneUiSubtitleStyleBase_SetValue ToSetValue()
	{
		return new ISceneUiSubtitleStyleBase_SetValue
		{
			Position = Position,
			LockFacingCamera = LockFacingCamera,
			IsOccluded = IsOccluded,
			LocalizationConfig = LocalizationConfig,
			Type = Type
		};
	}
}
