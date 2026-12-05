using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAutoGenSequenceConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAutoGenSequenceConfig Instance;

	private PlayLevelSequence? _SequenceConfigCache;

	private bool _SequenceConfigInited;

	public virtual string? SequencePath => Instance.SequencePath;

	public virtual PlayLevelSequence SequenceConfig
	{
		get
		{
			if (_SequenceConfigInited)
			{
				return _SequenceConfigCache;
			}
			_SequenceConfigInited = true;
			_SequenceConfigCache = PlayLevelSequence.Create(Instance.SequenceConfig);
			return _SequenceConfigCache;
		}
	}

	public virtual int Count => Instance.Count;

	public static IAutoGenSequenceConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IAutoGenSequenceConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAutoGenSequenceConfig
		{
			Instance = instance.Value
		};
	}
}
