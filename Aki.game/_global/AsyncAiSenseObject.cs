using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Core.Model;
using UnrealEngine;
using UnrealEngine.Utils;

public class AsyncAiSenseObject
{
	public unsafe FAiSenseObject* AiSenseObjectData;

	public int AiPerceptionDataHandle;

	private const float MINUS_HALF = -180f;

	private const float MINUS_QUATER = -90f;

	public readonly AiSense AiSense;

	public static int Size => Unsafe.SizeOf<FAiSenseObject>();

	public static int MinAlignment => 4;

	public unsafe AsyncAiSenseObject(AiSense AiSense)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		AiSenseObjectData = (FAiSenseObject*)BuiltinUtils.Malloc((nuint)Size, (uint)MinAlignment);
		this.AiSense = AiSense;
		((FAiSenseObject)AiSenseObjectData).AiSenseId = AiSense.Id;
		FAiSenseObject* aiSenseObjectData = AiSenseObjectData;
		FloatRange value = AiSense.HorizontalAngle.Value;
		float min = value.Min;
		value = AiSense.HorizontalAngle.Value;
		Unsafe.Write(&((FAiSenseObject)aiSenseObjectData).AiSenseHorizontalAngle, new FVector2D(min, value.Max));
		FAiSenseObject* aiSenseObjectData2 = AiSenseObjectData;
		value = AiSense.VerticalAngle.Value;
		float min2 = value.Min;
		value = AiSense.VerticalAngle.Value;
		Unsafe.Write(&((FAiSenseObject)aiSenseObjectData2).AiSenseVerticalAngle, new FVector2D(min2, value.Max));
		((FAiSenseObject)AiSenseObjectData).AiSenseCantBeBlock = AiSense.CantBeBlock;
		((FAiSenseObject)AiSenseObjectData).AiSenseBlockType = AiSense.BlockType;
		FAiSenseObject* aiSenseObjectData3 = AiSenseObjectData;
		value = AiSense.HorizontalAngle.Value;
		int withAngleHorizontal;
		if (!(value.Min > -180f))
		{
			value = AiSense.HorizontalAngle.Value;
			withAngleHorizontal = ((value.Max < 180f) ? 1 : 0);
		}
		else
		{
			withAngleHorizontal = 1;
		}
		((FAiSenseObject)aiSenseObjectData3).WithAngleHorizontal = (byte)withAngleHorizontal != 0;
		FAiSenseObject* aiSenseObjectData4 = AiSenseObjectData;
		value = AiSense.VerticalAngle.Value;
		int withAngleVertical;
		if (!(value.Min > -90f))
		{
			value = AiSense.VerticalAngle.Value;
			withAngleVertical = ((value.Max < 90f) ? 1 : 0);
		}
		else
		{
			withAngleVertical = 1;
		}
		((FAiSenseObject)aiSenseObjectData4).WithAngleVertical = (byte)withAngleVertical != 0;
		FAiSenseObject* aiSenseObjectData5 = AiSenseObjectData;
		value = AiSense.SenseDistanceRange.Value;
		((FAiSenseObject)aiSenseObjectData5).SenseDistanceRangeMin = value.Min;
		FAiSenseObject* aiSenseObjectData6 = AiSenseObjectData;
		value = AiSense.SenseDistanceRange.Value;
		((FAiSenseObject)aiSenseObjectData6).SenseDistanceRangeMax = value.Max;
		((FAiSenseObject)AiSenseObjectData).SquaredWalkSenseRate = AiSense.WalkSenseRate * AiSense.WalkSenseRate;
		((FAiSenseObject)AiSenseObjectData).SquaredAirSenseRate = AiSense.AirSenseRate * AiSense.AirSenseRate;
	}

	unsafe ~AsyncAiSenseObject()
	{
		if (AiSenseObjectData != null)
		{
			BuiltinUtils.Free((void*)AiSenseObjectData);
			AiSenseObjectData = null;
		}
	}

	public unsafe void Clear()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (AiPerceptionDataHandle != 0)
		{
			int aiPerceptionDataHandle = AiPerceptionDataHandle;
			AiSense aiSense = AiSense;
			FKuroJsModelCSharpInterface.RemoveActivateAiSenseObjects(aiPerceptionDataHandle, (byte)aiSense.SenseTarget, (void*)AiSenseObjectData);
			AiPerceptionDataHandle = 0;
		}
	}
}
