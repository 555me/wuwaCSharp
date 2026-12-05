using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SceneTextComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SceneTextComponent? FbInstance;

	protected new SceneTextComponent_SetValue? PocoInterface;

	private PosAndRot _RelativeTransformCache;

	private bool _RelativeTransformInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual string DisplayState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisplayState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.DisplayState;
		}
		set
		{
			GetOrCreatePoco().DisplayState = value;
		}
	}

	public virtual PosAndRot? RelativeTransform
	{
		get
		{
			if (_RelativeTransformInited)
			{
				return _RelativeTransformCache;
			}
			_RelativeTransformInited = true;
			if (FbInstance != null)
			{
				_RelativeTransformCache = PosAndRot.Create(FbInstance.RelativeTransform);
			}
			else
			{
				_RelativeTransformCache = PocoInterface?.RelativeTransform;
			}
			return _RelativeTransformCache;
		}
		set
		{
			GetOrCreatePoco().RelativeTransform = value;
			_RelativeTransformInited = false;
		}
	}

	public virtual ISceneTextTypeBase TextConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextConfig;
			}
			return PocoInterface?.TextConfig;
		}
		set
		{
			GetOrCreatePoco().TextConfig = value;
		}
	}

	private SceneTextComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SceneTextComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SceneTextComponent_SetValue());
	}

	public static SceneTextComponent Create(Aki.TDConfigMgr.Component.Fb.SceneTextComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SceneTextComponent
		{
			FbInstance = instance
		};
	}

	public static SceneTextComponent CreateFromSetValue(SceneTextComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SceneTextComponent
		{
			PocoInterface = value
		};
	}

	public new SceneTextComponent_SetValue ToSetValue()
	{
		return new SceneTextComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			DisplayState = DisplayState,
			RelativeTransform = RelativeTransform,
			TextConfig = TextConfig
		};
	}
}
