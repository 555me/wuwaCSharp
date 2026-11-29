using System;

public interface IMotorcycleDiyEditTabViewRegister : IMotorcycleDiyTabViewRegister
{
	Func<MotorcycleDiyPresetData?>? GetLocalPresetData { get; set; }

	Action<EOutlookType, bool>? OnEditPresetChanged { get; set; }
}
