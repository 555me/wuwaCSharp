using UnrealEngine;

public class FoleySynthModel2Config : FoleySynthModelConfig
{
	public float Ceil;

	public string CeilEvent = "";

	public float Floor;

	public string FloorEvent = "";

	public float FloorPrecent;

	public UAkRtpc? RtpcVelMax;

	public UAkRtpc? RtpcAccMax;

	public UAkRtpc? RtpcVelDur;

	public float CeilInterpolation;

	public float FloorInterpolation;
}
