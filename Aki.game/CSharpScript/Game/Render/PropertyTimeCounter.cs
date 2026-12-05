using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class PropertyTimeCounter
{
	public int Id;

	public float Factor;

	public float WholeTime;

	public float Counter;

	public ECharacterBodySpecifiedType BodyType;

	public int SectionIndex;

	public ECharacterSlotSpecifiedType SlotType;

	public Nullable PropertyName;

	public FKuroCurveFloat? CurveFloatData;

	public FKuroCurveLinearColor? CurveColorData;

	public EPropertyCurveDataType DataType;

	public void Init(int id, ECharacterBodySpecifiedType bodyType, int sectionIndex, ECharacterSlotSpecifiedType slotType, FName propertyName, FKuroCurveFloat? curveFloatData, FKuroCurveLinearColor? curveColorData, float wholeTime, EPropertyCurveDataType dataType)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		BodyType = bodyType;
		SectionIndex = sectionIndex;
		SlotType = slotType;
		PropertyName = propertyName;
		WholeTime = wholeTime;
		DataType = dataType;
		Counter = 0f;
		switch (DataType)
		{
		case EPropertyCurveDataType.Float:
			CurveFloatData = curveFloatData;
			CurveColorData = null;
			break;
		case EPropertyCurveDataType.Color:
			CurveColorData = curveColorData;
			CurveFloatData = null;
			break;
		}
	}
}
