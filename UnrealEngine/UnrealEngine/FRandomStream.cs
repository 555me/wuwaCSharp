using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 8)]
[UnrealObjectPath("/Script/CoreUObject.RandomStream")]
public struct FRandomStream : IEquatable<FRandomStream>, IEqualityOperators<FRandomStream, FRandomStream, bool>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	private int InitialSeed;

	[FieldOffset(4)]
	private uint Seed;

	public const string __ObjectPath = "/Script/CoreUObject.RandomStream";

	private static nint _ScriptStructPtr;

	public FRandomStream()
	{
		InitialSeed = 0;
		Seed = 0u;
	}

	public FRandomStream(int inSeed)
	{
		InitialSeed = inSeed;
		Seed = (uint)inSeed;
	}

	public FRandomStream(FName inName)
	{
		this = default;
		Initialize(inName);
	}

	public void Initialize(int inSeed)
	{
		InitialSeed = inSeed;
		Seed = (uint)inSeed;
	}

	public void Initialize(FName inName)
	{
		if (!inName.IsNone())
		{
			InitialSeed = inName.ToString().GetHashCode();
		}
		else
		{
			InitialSeed = Environment.TickCount;
		}
		Seed = (uint)InitialSeed;
	}

	public void Reset()
	{
		Seed = (uint)InitialSeed;
	}

	public int GetInitialSeed()
	{
		return InitialSeed;
	}

	public void GenerateNewSeed()
	{
		Initialize(new Random().Next());
	}

	public float GetFraction()
	{
		MutateSeed();
		return BitConverter.UInt32BitsToSingle(0x3F800000 | (Seed >> 9)) - 1f;
	}

	public uint GetUnsignedInt()
	{
		MutateSeed();
		return Seed;
	}

	public FVector GetUnitVector()
	{
		FVector fVector = default;
		float num;
		do
		{
			fVector.X = GetFraction() * 2f - 1f;
			fVector.Y = GetFraction() * 2f - 1f;
			fVector.Z = GetFraction() * 2f - 1f;
			num = fVector.SizeSquared();
		}
		while (num > 1f || num < 0.0001f);
		return fVector.GetUnsafeNormal();
	}

	public int GetCurrentSeed()
	{
		return (int)Seed;
	}

	public float FRand()
	{
		return GetFraction();
	}

	public int RandHelper(int a)
	{
		if (a <= 0)
		{
			return 0;
		}
		return (int)(GetFraction() * (float)a);
	}

	public int RandRange(int min, int max)
	{
		return min + RandHelper(max - min + 1);
	}

	public float FRandRange(float min, float max)
	{
		return min + (max - min) * FRand();
	}

	public FVector VRand()
	{
		return GetUnitVector();
	}

	public FVector VRandCone(FVector dir, float coneHalfAngleRad)
	{
		if (coneHalfAngleRad <= 0f)
		{
			return dir.GetSafeNormal();
		}
		float num = FRand();
		float num2 = FRand();
		float num3 = (float)Math.PI * 2f * num;
		float num4 = FMath.Acos(2f * num2 - 1f);
		num4 %= coneHalfAngleRad;
		FMatrix fMatrix = FRotationMatrix.Make(dir.Rotation());
		FVector axis = fMatrix.GetUnitAxis(EAxis.X);
		FVector axis2 = fMatrix.GetUnitAxis(EAxis.Y);
		return dir.RotateAngleAxis(num4 * 180f / (float)Math.PI, in axis2).RotateAngleAxis(num3 * 180f / (float)Math.PI, in axis).GetSafeNormal();
	}

	public FVector VRandCone(FVector dir, float horizontalConeHalfAngleRad, float verticalConeHalfAngleRad)
	{
		if (horizontalConeHalfAngleRad <= 0f || verticalConeHalfAngleRad <= 0f)
		{
			return dir.GetSafeNormal();
		}
		float num = FRand();
		float num2 = FRand();
		float num3 = (float)Math.PI * 2f * num;
		float num4 = FMath.Acos(2f * num2 - 1f);
		float num5 = FMath.Cos(num3);
		float num6 = FMath.Sin(num3);
		float num7 = MathF.Sqrt(1f / (num5 * num5 / (verticalConeHalfAngleRad * verticalConeHalfAngleRad) + num6 * num6 / (horizontalConeHalfAngleRad * horizontalConeHalfAngleRad)));
		num4 %= num7;
		FMatrix fMatrix = FRotationMatrix.Make(dir.Rotation());
		FVector axis = fMatrix.GetUnitAxis(EAxis.X);
		FVector axis2 = fMatrix.GetUnitAxis(EAxis.Y);
		return dir.RotateAngleAxis(num4 * 180f / (float)Math.PI, in axis2).RotateAngleAxis(num3 * 180f / (float)Math.PI, in axis).GetSafeNormal();
	}

	public bool ExportTextItem(out string valueStr, FRandomStream defaultValue, UObject parent, int portFlags, UObject exportRootScope)
	{
		valueStr = ToString();
		return true;
	}

	public override string ToString()
	{
		return $"FRandomStream(InitialSeed={InitialSeed}, Seed={Seed})";
	}

	private void MutateSeed()
	{
		Seed = Seed * 196314165 + 907633515;
	}

	public static bool operator ==(FRandomStream left, FRandomStream right)
	{
		if (left.InitialSeed == right.InitialSeed)
		{
			return left.Seed == right.Seed;
		}
		return false;
	}

	public static bool operator !=(FRandomStream left, FRandomStream right)
	{
		return !(left == right);
	}

	public bool Equals(FRandomStream other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FRandomStream other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(InitialSeed, Seed);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.RandomStream", ref _ScriptStructPtr);
	}
}
