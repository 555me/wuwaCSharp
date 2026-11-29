using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitleScatter : ISceneUiSubtitleStyleBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleScatter? FbInstance;

	protected new ISceneUiSubtitleScatter_SetValue? PocoInterface;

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

	public override ESceneUiSubtitleStyleType Type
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

	private ISceneUiSubtitleScatter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneUiSubtitleScatter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneUiSubtitleScatter_SetValue());
	}

	public static ISceneUiSubtitleScatter Create(Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleScatter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneUiSubtitleScatter
		{
			FbInstance = instance
		};
	}

	public static ISceneUiSubtitleScatter CreateFromSetValue(ISceneUiSubtitleScatter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneUiSubtitleScatter
		{
			PocoInterface = value
		};
	}

	public new ISceneUiSubtitleScatter_SetValue ToSetValue()
	{
		return new ISceneUiSubtitleScatter_SetValue
		{
			Position = Position,
			LockFacingCamera = LockFacingCamera,
			IsOccluded = IsOccluded,
			LocalizationConfig = LocalizationConfig,
			Type = Type
		};
	}
}
