using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SceneTextComponent : IComponentBase
{
	private ISceneTextComponent Instance;

	private PosAndRot? _RelativeTransformCache;

	private bool _RelativeTransformInited;

	private Aki.TDConfigMgr.Component.ISceneTextTypeBase _TextConfigCache;

	private bool _TextConfigInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual string DisplayState => Instance.DisplayState;

	public virtual PosAndRot? RelativeTransform
	{
		get
		{
			if (_RelativeTransformInited)
			{
				return _RelativeTransformCache;
			}
			_RelativeTransformInited = true;
			_RelativeTransformCache = PosAndRot.Create(Instance.RelativeTransform);
			return _RelativeTransformCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.ISceneTextTypeBase TextConfig
	{
		get
		{
			if (_TextConfigInited)
			{
				return _TextConfigCache;
			}
			_TextConfigInited = true;
			_TextConfigCache = ComponentReadHelper.ReadSceneTextComponent_TextConfig(Instance);
			return _TextConfigCache;
		}
	}

	public static SceneTextComponent Create(ISceneTextComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SceneTextComponent
		{
			Instance = instance.Value
		};
	}
}
