using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlaySequenceDataT
{
	public string Path { get; set; }

	public bool ResetCamera { get; set; }

	public bool KeepCamera { get; set; }

	public bool PreLoadRenderAssets { get; set; }

	public List<ISequenceFrameEventT> FrameEvents { get; set; }

	public bool SaveFinalPos { get; set; }

	public ISetBlendAnimT SeqBlendAnim { get; set; }

	public byte NullMask { get; set; }

	public IPlaySequenceDataT()
	{
		Path = null;
		ResetCamera = false;
		KeepCamera = false;
		PreLoadRenderAssets = false;
		FrameEvents = null;
		SaveFinalPos = false;
		SeqBlendAnim = null;
		NullMask = 0;
	}
}
