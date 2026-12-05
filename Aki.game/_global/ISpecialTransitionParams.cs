using System;

public interface ISpecialTransitionParams
{
	ISpecialTransitionViewParams ViewParams { get; set; }

	ISpecialTransitionFlowParams FlowParams { get; set; }

	Nullable LoadingType { get; set; }
}
