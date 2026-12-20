using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SceneRadioEmitComponent : IComponentBase
{
	private ISceneRadioEmitComponent Instance;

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

	public virtual string EmitterId => Instance.EmitterId;

	public virtual bool? UseBubble
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.UseBubble;
		}
	}

	public static SceneRadioEmitComponent Create(ISceneRadioEmitComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SceneRadioEmitComponent
		{
			Instance = instance.Value
		};
	}
}
