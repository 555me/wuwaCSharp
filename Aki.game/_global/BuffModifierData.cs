using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;

public class BuffModifierData : IBuffModifierData
{
	public EAttributeType AttributeId
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float[] Value1 { get; set; } = Array.Empty<float>();

	public float[] Value2 { get; set; } = Array.Empty<float>();

	public int[] CalculationPolicy { get; set; } = Array.Empty<int>();
}
