namespace Aki.TDConfigMgr.Component;

public class ElementalWellComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public EElementalWellEntryType WellType;

	public IWellStreamingRenderConfig StreamingRenderConfig;

	public IStreamingWaitConfig StreamWaitConfig;

	public string? StreamingFinishedToState;

	public string? LeaveRangeToState;

	public string? PrefabBindPointKey;
}
