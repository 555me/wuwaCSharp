namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IElementalWellComponentT
{
	public bool Disabled { get; set; }

	public EElementalWellEntryType WellType { get; set; }

	public IWellStreamingRenderConfigT StreamingRenderConfig { get; set; }

	public IStreamingWaitConfigT StreamWaitConfig { get; set; }

	public string StreamingFinishedToState { get; set; }

	public string LeaveRangeToState { get; set; }

	public string PrefabBindPointKey { get; set; }

	public byte NullMask { get; set; }

	public IElementalWellComponentT()
	{
		Disabled = false;
		WellType = EElementalWellEntryType.Entry;
		StreamingRenderConfig = null;
		StreamWaitConfig = null;
		StreamingFinishedToState = null;
		LeaveRangeToState = null;
		PrefabBindPointKey = null;
		NullMask = 0;
	}
}
