using System;
using System.Collections.Generic;
using UnrealEngine;

public class BulletTraceElementPool : IStaticVariableResetter
{
	private static List<UTraceBoxElement>? _traceBoxElementList;

	private static List<UTraceLineElement>? _traceLineElementList;

	private static List<UTraceSphereElement>? _traceSphereElementList;

	private static List<UTraceBoxElement> TraceBoxElementList => _traceBoxElementList;

	private static List<UTraceLineElement> TraceLineElementList => _traceLineElementList;

	private static List<UTraceSphereElement> TraceSphereElementList => _traceSphereElementList;

	static BulletTraceElementPool()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static UTraceBoxElement GetTraceBoxElement(TArray<TEnumAsByte<EObjectTypeQuery>> traceObjectType, int attackerId, HashSet<EObjectTypeQuery>? ignoreObjectType = null)
	{
		return GetTraceElement<UTraceBoxElement>(TraceBoxElementList, traceObjectType, attackerId, ignoreObjectType);
	}

	public static UTraceLineElement GetTraceLineElement(TArray<TEnumAsByte<EObjectTypeQuery>> traceObjectType, int attackerId, HashSet<EObjectTypeQuery>? ignoreObjectType = null)
	{
		return GetTraceElement<UTraceLineElement>(TraceLineElementList, traceObjectType, attackerId, ignoreObjectType);
	}

	public static UTraceSphereElement GetTraceSphereElement(TArray<TEnumAsByte<EObjectTypeQuery>> traceObjectType, int attackerId, HashSet<EObjectTypeQuery>? ignoreObjectType = null)
	{
		return GetTraceElement<UTraceSphereElement>(TraceSphereElementList, traceObjectType, attackerId, ignoreObjectType);
	}

	private static T GetTraceElement<T>(List<T> elementList, TArray<TEnumAsByte<EObjectTypeQuery>> traceObjectType, int attackerId, HashSet<EObjectTypeQuery>? ignoreObjectType = null) where T : UTraceBaseElement, new()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (elementList.Count > 0)
		{
			T val = elementList[elementList.Count - 1];
			elementList.RemoveAt(elementList.Count - 1);
			TArray<TEnumAsByte<EObjectTypeQuery>> val2 = new TArray<TEnumAsByte<EObjectTypeQuery>>();
			((UTraceBaseElement)val).SetObjectTypesQuery(ref val2);
			int i = 0;
			for (int num = traceObjectType.Num(); i < num; i++)
			{
				TEnumAsByte<EObjectTypeQuery> val3 = traceObjectType.Get(i);
				if (ignoreObjectType == null || !ignoreObjectType.Contains(TEnumAsByte<EObjectTypeQuery>.op_Implicit(val3)))
				{
					((UTraceBaseElement)val).AddObjectTypeQuery(TEnumAsByte<EObjectTypeQuery>.op_Implicit(val3));
				}
			}
			return val;
		}
		return NewTraceElement<T>(traceObjectType, ignoreObjectType);
	}

	public static void RecycleTraceBoxElement(UTraceBoxElement? traceElement)
	{
		if (traceElement != null)
		{
			((UTraceBaseElement)traceElement).ClearCacheData(false);
			TraceBoxElementList.Add(traceElement);
		}
	}

	public static void RecycleTraceLineElement(UTraceLineElement? traceElement)
	{
		if (traceElement != null)
		{
			((UTraceBaseElement)traceElement).ClearCacheData(false);
			TraceLineElementList.Add(traceElement);
		}
	}

	public static void RecycleTraceSphereElement(UTraceSphereElement? traceElement)
	{
		if (traceElement != null)
		{
			((UTraceBaseElement)traceElement).ClearCacheData(false);
			TraceSphereElementList.Add(traceElement);
		}
	}

	private static T NewTraceElement<T>(TArray<TEnumAsByte<EObjectTypeQuery>> traceObjectType, HashSet<EObjectTypeQuery>? ignoreObjectType = null, bool bIsSingle = false) where T : UTraceBaseElement, new()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		T val = new T();
		((UTraceBaseElement)val).WorldContextObject = (UObject)(object)GlobalData.World;
		int i = 0;
		for (int num = traceObjectType.Num(); i < num; i++)
		{
			TEnumAsByte<EObjectTypeQuery> val2 = traceObjectType.Get(i);
			if (ignoreObjectType == null || !ignoreObjectType.Contains(TEnumAsByte<EObjectTypeQuery>.op_Implicit(val2)))
			{
				((UTraceBaseElement)val).AddObjectTypeQuery(TEnumAsByte<EObjectTypeQuery>.op_Implicit(val2));
			}
		}
		((UTraceBaseElement)val).bTraceComplex = false;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		((UTraceBaseElement)val).bIsSingle = bIsSingle;
		return val;
	}

	public static T NewTraceElementByTraceChannel<T>(ETraceTypeQuery traceChannel, bool bIsSingle = false) where T : UTraceBaseElement, new()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		T val = new T();
		((UTraceBaseElement)val).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)val).SetTraceTypeQuery(traceChannel);
		((UTraceBaseElement)val).bTraceComplex = false;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		((UTraceBaseElement)val).bIsSingle = bIsSingle;
		return val;
	}

	public static void Clear()
	{
		TraceBoxElementList.Clear();
		TraceLineElementList.Clear();
		TraceSphereElementList.Clear();
	}

	public static void CreateStaticDefaultValue()
	{
		_traceBoxElementList = new List<UTraceBoxElement>();
		_traceLineElementList = new List<UTraceLineElement>();
		_traceSphereElementList = new List<UTraceSphereElement>();
	}

	public static void ResetStaticDefaultValue()
	{
		_traceBoxElementList = null;
		_traceLineElementList = null;
		_traceSphereElementList = null;
	}
}
