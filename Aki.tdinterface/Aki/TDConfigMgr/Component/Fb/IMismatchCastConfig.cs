using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMismatchCastConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMismatchCastConfig Instance;

	private List<IMismatchSequence>? _MismatchSequenceCache;

	private bool _MismatchSequenceInited;

	public virtual List<IMismatchSequence>? MismatchSequence
	{
		get
		{
			if (_MismatchSequenceInited)
			{
				return _MismatchSequenceCache;
			}
			_MismatchSequenceInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int mismatchSequenceLength = Instance.MismatchSequenceLength;
			_MismatchSequenceCache = new List<IMismatchSequence>(mismatchSequenceLength);
			for (int i = 0; i < mismatchSequenceLength; i++)
			{
				_MismatchSequenceCache.Add(IMismatchSequence.Create(Instance.MismatchSequence(i)));
			}
			return _MismatchSequenceCache;
		}
	}

	public static IMismatchCastConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMismatchCastConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMismatchCastConfig
		{
			Instance = instance.Value
		};
	}
}
