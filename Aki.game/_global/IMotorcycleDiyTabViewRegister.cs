using System;

public interface IMotorcycleDiyTabViewRegister
{
	Func<SkeletalObserverHandle?>? GetModelHandle { get; set; }

	Action<int>? OnTabCameraClick { get; set; }

	Action<EOutlookType, int, int>? OnSelectItemClick { get; set; }

	void RefreshItemScrollView();
}
