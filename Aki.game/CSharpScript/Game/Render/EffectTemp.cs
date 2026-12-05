using System;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class EffectTemp : IStaticVariableResetter
{
	public static double FloatRef;

	public static double FloatXRef;

	public static double FloatYRef;

	public static double FloatZRef;

	public static FVector VectorRef;

	public static FVector2D Vector2dRef;

	public static FLinearColor ColorRef;

	public static FTransform Transform;

	public static Vector TsVector;

	public static FRotator Rotator;

	public static double Index;

	public static double Number;

	public static string Key;

	static EffectTemp()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		FloatRef = 0.0;
		FloatXRef = 0.0;
		FloatYRef = 0.0;
		FloatZRef = 0.0;
		VectorRef = new FVector();
		Vector2dRef = new FVector2D();
		ColorRef = new FLinearColor();
		Transform = new FTransform();
		TsVector = Vector.Create(0.0, 0.0, 0.0);
		Rotator = new FRotator();
		Index = 0.0;
		Number = 0.0;
		Key = null;
	}

	public static void ResetStaticDefaultValue()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		FloatRef = 0.0;
		FloatXRef = 0.0;
		FloatYRef = 0.0;
		FloatZRef = 0.0;
		VectorRef = default;
		Vector2dRef = default;
		ColorRef = default;
		Transform = default;
		TsVector = null;
		Rotator = default;
		Index = 0.0;
		Number = 0.0;
		Key = null;
	}

	public static void Initialize()
	{
	}

	public static void StartStat()
	{
	}

	public static void StopStat()
	{
	}
}
