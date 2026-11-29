using System.Collections.Generic;

public interface ITermExplanationViewParam
{
	List<string> HyperLinkList { get; set; }

	string? FocusedHyperLink { get; set; }
}
