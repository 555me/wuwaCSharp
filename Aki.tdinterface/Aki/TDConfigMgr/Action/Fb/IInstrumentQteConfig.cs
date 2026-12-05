using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInstrumentQteConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentQteConfig Instance;

	private List<IInstrumentQteConfig_QteSequenceRow> _QteSequenceCache;

	private bool _QteSequenceInited;

	public virtual int Id => Instance.Id;

	public virtual EInstrumentType InstrumentType => (EInstrumentType)Instance.InstrumentType;

	public virtual string Description => Instance.Description;

	public virtual List<IInstrumentQteConfig_QteSequenceRow> QteSequence
	{
		get
		{
			if (_QteSequenceInited)
			{
				return _QteSequenceCache;
			}
			_QteSequenceInited = true;
			int qteSequenceLength = Instance.QteSequenceLength;
			_QteSequenceCache = new List<IInstrumentQteConfig_QteSequenceRow>(qteSequenceLength);
			for (int i = 0; i < qteSequenceLength; i++)
			{
				_QteSequenceCache.Add(IInstrumentQteConfig_QteSequenceRow.Create(Instance.QteSequence(i)));
			}
			return _QteSequenceCache;
		}
	}

	public virtual string PreludeAsset => Instance.PreludeAsset;

	public static IInstrumentQteConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentQteConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInstrumentQteConfig
		{
			Instance = instance.Value
		};
	}
}
