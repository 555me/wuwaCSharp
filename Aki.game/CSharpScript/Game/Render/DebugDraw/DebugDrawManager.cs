using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Render.DebugDraw;

public class DebugDrawManager : IStaticVariableResetter
{
	public enum EEffectDebugDrawType
	{
		LineFromPlayer,
		Box
	}

	public class EffectDebugDrawInfo
	{
		public int Index;

		public EEffectDebugDrawType? Type;

		public Vector? VectorA;

		public Nullable ColorA;

		public float NumberA;

		public Nullable BoxA;
	}

	protected Dictionary<int, EffectDebugDrawInfo>? DebugDrawMap;

	protected int Counter;

	protected static DebugDrawManager? Instance;

	protected static void EnsureInstance()
	{
		if (Instance == null)
		{
			Instance = new DebugDrawManager();
			Instance.Counter = 0;
			Instance.DebugDrawMap = new Dictionary<int, EffectDebugDrawInfo>();
		}
	}

	public static int AddDebugLineFromPlayer(Vector toLocation, FLinearColor color, float width)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		EnsureInstance();
		EffectDebugDrawInfo effectDebugDrawInfo = new EffectDebugDrawInfo();
		effectDebugDrawInfo.Index = Instance.Counter;
		effectDebugDrawInfo.Type = EEffectDebugDrawType.LineFromPlayer;
		effectDebugDrawInfo.VectorA = toLocation;
		effectDebugDrawInfo.ColorA = color;
		effectDebugDrawInfo.NumberA = width;
		Instance.DebugDrawMap.Add(effectDebugDrawInfo.Index, effectDebugDrawInfo);
		Instance.Counter++;
		return effectDebugDrawInfo.Index;
	}

	public static int AddDebugBox(FBox box, FLinearColor color, float width)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		EnsureInstance();
		EffectDebugDrawInfo effectDebugDrawInfo = new EffectDebugDrawInfo();
		effectDebugDrawInfo.Index = Instance.Counter;
		effectDebugDrawInfo.Type = EEffectDebugDrawType.Box;
		effectDebugDrawInfo.ColorA = color;
		effectDebugDrawInfo.NumberA = width;
		effectDebugDrawInfo.BoxA = box;
		Instance.DebugDrawMap.Add(effectDebugDrawInfo.Index, effectDebugDrawInfo);
		Instance.Counter++;
		return effectDebugDrawInfo.Index;
	}

	public static void RemoveDebugDraw(int index)
	{
		if (Instance != null)
		{
			Instance.DebugDrawMap.Remove(index);
		}
	}

	public static void ClearDebugDraw()
	{
		if (Instance != null)
		{
			Instance.DebugDrawMap.Clear();
		}
	}

	public static void Initialize()
	{
	}

	public static void Tick(float delta)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (Instance == null)
		{
			return;
		}
		float num = 0.01f;
		foreach (KeyValuePair<int, EffectDebugDrawInfo> item in Instance.DebugDrawMap)
		{
			EffectDebugDrawInfo value = item.Value;
			switch (value.Type.Value)
			{
			case EEffectDebugDrawType.LineFromPlayer:
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetCurrentCharacterPosition().ToUeVector(false), value.VectorA.ToUeVector(false), value.ColorA.Value, num, value.NumberA);
				break;
			case EEffectDebugDrawType.Box:
			{
				UWorld? world = GlobalData.World;
				FBox value2 = value.BoxA.Value;
				ref FVector min = ref value2.Min;
				FBox value3 = value.BoxA.Value;
				FVector val = (ref min) + (ref value3.Max);
				FVectorDouble val2 = UKismetMathLibrary.Conv_VectorToVectorDouble((ref val) / 2f);
				FBox value4 = value.BoxA.Value;
				ref FVector max = ref value4.Max;
				FBox value5 = value.BoxA.Value;
				FVector val3 = (ref max) - (ref value5.Min);
				UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)world, val2, UKismetMathLibrary.Conv_VectorToVectorDouble((ref val3) / 2f), value.ColorA.Value, default(FRotator), num, value.NumberA);
				break;
			}
			}
		}
	}

	public static void Destroy()
	{
		if (Instance != null)
		{
			Instance = null;
		}
	}

	static DebugDrawManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Instance = null;
	}

	public static void ResetStaticDefaultValue()
	{
		Instance = null;
	}
}
