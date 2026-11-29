using System;

public interface IMotorcycleDiyTabViewRegister
{
	Action<int>? OnTabCameraClick { get; set; }

	Action<EOutlookType, int, int>? OnSelectItemClick { get; set; }

	void RefreshItemScrollView();
}
