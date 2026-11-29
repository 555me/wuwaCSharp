using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetAnimSequenceBlendAnimType : IBlendAnimTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetAnimSequenceBlendAnimType Instance;

	public override EBlendAnimType Type => (EBlendAnimType)Instance.Type;

	public virtual string AnimSequence => Instance.AnimSequence;

	public virtual float? ProtectTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ProtectTime;
		}
	}

	public static ISetAnimSequenceBlendAnimType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetAnimSequenceBlendAnimType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetAnimSequenceBlendAnimType
		{
			Instance = instance.Value
		};
	}
}
