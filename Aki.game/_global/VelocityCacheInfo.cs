using System;

public class VelocityCacheInfo
{
	public long Frame;

	public float? SpeedZ;

	public float? VelocityZ;

	public float? LastZ;

	public Nullable MoveMode;

	public string Context = "";

	public string Dump()
	{
		_ = GlobalData.IsPlayInEditor;
		return string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("" + $"[Frame, {Frame}]", $"[CurZ1, {SpeedZ}]"), $"[CurZ2, {VelocityZ}]"), $"[LastZ, {LastZ}]"), $"[Mode, {MoveMode}]"), "[Context, ", Context, "]"), "，");
	}
}
