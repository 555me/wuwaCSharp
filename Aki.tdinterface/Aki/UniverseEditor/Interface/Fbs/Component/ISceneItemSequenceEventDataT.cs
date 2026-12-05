using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemSequenceEventDataT
{
	public string SeqGuid { get; set; }

	public string SeqPath { get; set; }

	public List<TSceneItemSeqEventCbTypeUnion> EventCallbacks { get; set; }

	public ISceneItemSequenceEventDataT()
	{
		SeqGuid = null;
		SeqPath = null;
		EventCallbacks = null;
	}
}
