using System;
using System.Collections.Generic;

public class VisionRefineTabViewParam : IVisionRefineTabViewParam
{
	public ERefineViewState ViewState { get; set; }

	public EVisionRefineRefineType? RefineType { get; set; }

	public int? UniqueId { get; set; }

	public bool? ActiveCaptionItem { get; set; }

	public bool? SlotInteractive { get; set; }

	public bool? ResultShowTips { get; set; }

	public bool? IsSingleMode { get; set; }

	public Action<int[]>? CurrencyChangeCallback { get; set; }

	public List<AttrRecommendInfo>? RecommendRefineSubList { get; set; }
}
