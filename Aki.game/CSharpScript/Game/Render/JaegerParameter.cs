using System;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public struct JaegerParameter : IEquatable<JaegerParameter>
{
	public FLinearColor DyeColor0;

	public FLinearColor DyeColor1;

	public FLinearColor DyeColor2;

	public FLinearColor DyeColor3;

	public JaegerParameter()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		DyeColor0 = FLinearColor.White;
		DyeColor1 = FLinearColor.White;
		DyeColor2 = FLinearColor.White;
		DyeColor3 = FLinearColor.White;
	}

	public void Reset()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		DyeColor0 = FLinearColor.White;
		DyeColor1 = FLinearColor.White;
		DyeColor2 = FLinearColor.White;
		DyeColor3 = FLinearColor.White;
	}

	public JaegerParameter(FLinearColor InDyeColor0, FLinearColor InDyeColor1, FLinearColor InDyeColor2, FLinearColor InDyeColor3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		DyeColor0 = InDyeColor0;
		DyeColor1 = InDyeColor1;
		DyeColor2 = InDyeColor2;
		DyeColor3 = InDyeColor3;
	}

	public bool Equals(JaegerParameter other)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (DyeColor0 == other.DyeColor0 && DyeColor1 == other.DyeColor1 && DyeColor2 == other.DyeColor2)
		{
			return DyeColor3 == other.DyeColor3;
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<FLinearColor, FLinearColor, FLinearColor, FLinearColor>(DyeColor0, DyeColor1, DyeColor2, DyeColor3);
	}

	public override bool Equals(object? obj)
	{
		if (obj is JaegerParameter other)
		{
			return Equals(other);
		}
		return false;
	}
}
