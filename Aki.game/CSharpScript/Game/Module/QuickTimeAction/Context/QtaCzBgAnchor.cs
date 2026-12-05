using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickTimeAction.Context;

public class QtaCzBgAnchor
{
	private List<float> Segments = new List<float>();

	private float BgPctMax;

	private readonly float BgOffset = 0.25f;

	private float AngleOffset;

	private float AngleScale = 1f;

	public void InitParam(QtaCzBgBarValue bgValue, float angleScale = 1f)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		List<float> list = new List<float>
		{
			bgValue.Anchor.Value.R,
			bgValue.Anchor.Value.G,
			bgValue.Anchor.Value.B,
			bgValue.Anchor.Value.A
		};
		float val = 0f;
		for (int i = 0; i < list.Count - 1; i++)
		{
			val = Math.Max(Math.Abs(list[i] - list[i + 1]) * 0.5f, val);
		}
		val = Math.Max(list[0] * 0.5f, val);
		val = Math.Max((1f - list[list.Count - 1]) * 0.5f, val);
		BgPctMax = val;
		Segments = list;
		AngleOffset = bgValue.Angle % 360f;
		AngleScale = angleScale;
	}

	public bool CheckIsValid(float mainPct, float bgPct)
	{
		if (bgPct >= 1f)
		{
			return true;
		}
		float num = mainPct - AngleOffset * AngleScale;
		float num2 = 0f;
		float num3 = 0f;
		foreach (float segment in Segments)
		{
			num2 = segment - BgPctMax * bgPct;
			num3 = segment + BgPctMax * bgPct;
			num2 = (num2 + BgOffset) % 1f;
			num3 = (num3 + BgOffset) % 1f;
			if ((num2 <= num && num <= num3) || (num3 < num2 && (num >= num2 || num <= num3)))
			{
				return true;
			}
		}
		return false;
	}
}
