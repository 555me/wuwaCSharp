using System;
using System.Collections.Generic;

public interface IVisionRefineTabViewParam
{
	ERefineViewState ViewState { get; set; }

	EVisionRefineRefineType? RefineType { get; set; }

	int? UniqueId { get; set; }

	bool? ActiveCaptionItem { get; set; }

	bool? SlotInteractive { get; set; }

	bool? ResultShowTips { get; set; }

	bool? IsSingleMode { get; set; }

	Action<int[]>? CurrencyChangeCallback { get; set; }

	List<AttrRecommendInfo>? RecommendRefineSubList { get; set; }
}
