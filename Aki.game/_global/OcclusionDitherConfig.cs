using System;
using AkiClient.Game.Aki.Data.Fight.Struct;
using UnrealEngine;

public class OcclusionDitherConfig
{
	public bool IsEnableOcclusionDither;

	public float OcclusionDitherValue;

	public float OcclusionDitherInterpSpeed;

	public Nullable IgnoreOcclusionDitherTag;

	public OcclusionDitherConfig(SOcclusionDitherConfig config)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		IsEnableOcclusionDither = config.bEnableOcclusionDither;
		OcclusionDitherValue = config.OcclusionDitherValue;
		OcclusionDitherInterpSpeed = config.OcclusionDitherInterpSpeed;
		IgnoreOcclusionDitherTag = ((config.IgnoreOcclusionDitherTag.TagName == FName.op_Implicit("None")) ? ((Nullable)null) : new Nullable(config.IgnoreOcclusionDitherTag));
	}
}
