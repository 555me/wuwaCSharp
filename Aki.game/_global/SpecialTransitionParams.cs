using System;

public class SpecialTransitionParams : ISpecialTransitionParams
{
	public ISpecialTransitionViewParams ViewParams { get; set; }

	public ISpecialTransitionFlowParams FlowParams { get; set; }

	public Nullable LoadingType { get; set; }
}
