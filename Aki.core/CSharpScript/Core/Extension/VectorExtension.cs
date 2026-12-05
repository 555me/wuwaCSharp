using System;
using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Core.Extension;

public static class VectorExtension
{
	public static bool ContainsNaN(this IVector value)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (value is Vector vector)
		{
			return vector.ContainsNaN();
		}
		if (value is FVector val)
		{
			return val.ContainsNaN();
		}
		if (value is FVectorDouble val2)
		{
			return val2.ContainsNaN();
		}
		return false;
	}

	public static Vector? ToProtocolVector(Nullable vector)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		if (!vector.HasValue)
		{
			return null;
		}
		Vector val = new Vector();
		Vector value = vector.Value;
		val.X = value.X;
		value = vector.Value;
		val.Y = value.Y;
		value = vector.Value;
		val.Z = value.Z;
		return val;
	}
}
