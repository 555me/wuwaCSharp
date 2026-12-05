using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcGroupSequenceBlendAnim
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupSequenceBlendAnim Instance;

	private INpcGroupSequenceMontageBlendAnimType? _BlendTypeCache;

	private bool _BlendTypeInited;

	public virtual int Target => Instance.Target;

	public virtual INpcGroupSequenceMontageBlendAnimType BlendType
	{
		get
		{
			if (_BlendTypeInited)
			{
				return _BlendTypeCache;
			}
			_BlendTypeInited = true;
			_BlendTypeCache = INpcGroupSequenceMontageBlendAnimType.Create(Instance.BlendType);
			return _BlendTypeCache;
		}
	}

	public static INpcGroupSequenceBlendAnim Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupSequenceBlendAnim? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcGroupSequenceBlendAnim
		{
			Instance = instance.Value
		};
	}
}
