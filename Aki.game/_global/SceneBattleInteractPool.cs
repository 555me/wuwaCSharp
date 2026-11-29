using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Extension;

public class SceneBattleInteractPool : IStaticVariableResetter
{
	private static List<UTraceCapsuleElement>? TraceCapsuleElementList;

	private static List<UTraceLineElement>? TraceLineElementList;

	private static List<UTraceSphereElement>? TraceSphereElementList;

	static SceneBattleInteractPool()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TraceCapsuleElementList = new List<UTraceCapsuleElement>();
		TraceLineElementList = new List<UTraceLineElement>();
		TraceSphereElementList = new List<UTraceSphereElement>();
	}

	public static void ResetStaticDefaultValue()
	{
		TraceCapsuleElementList = null;
		TraceLineElementList = null;
		TraceSphereElementList = null;
	}

	public static UTraceCapsuleElement GetTraceCapsuleElement(ETraceTypeQuery traceChannel)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return GetTraceElement<UTraceCapsuleElement>(ClassExtension.ToClass(UTraceCapsuleElement.StaticClass()), TraceCapsuleElementList, traceChannel, false);
	}

	public static UTraceLineElement GetTraceLineElement(ETraceTypeQuery traceChannel)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return GetTraceElement<UTraceLineElement>(ClassExtension.ToClass(UTraceLineElement.StaticClass()), TraceLineElementList, traceChannel, false);
	}

	public static UTraceSphereElement GetTraceSphereElement(ETraceTypeQuery traceChannel)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return GetTraceElement<UTraceSphereElement>(ClassExtension.ToClass(UTraceSphereElement.StaticClass()), TraceSphereElementList, traceChannel, false);
	}

	private static T GetTraceElement<T>(UClass type, List<T> elementList, ETraceTypeQuery traceChannel, bool bIsSingle = false) where T : UTraceBaseElement
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (elementList.Count > 0)
		{
			int index = elementList.Count - 1;
			T val = elementList[index];
			elementList.RemoveAt(index);
			((UTraceBaseElement)val).SetTraceTypeQuery(traceChannel);
			((UTraceBaseElement)val).bIsSingle = bIsSingle;
			return val;
		}
		T val2 = UE.NewObject<T>((UnrealUObject)(object)type, (string)null, (EObjectFlags)0);
		((UTraceBaseElement)val2).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)val2).SetTraceTypeQuery(traceChannel);
		((UTraceBaseElement)val2).bTraceComplex = false;
		((UTraceBaseElement)val2).bIgnoreSelf = true;
		((UTraceBaseElement)val2).bIsSingle = bIsSingle;
		return val2;
	}

	public static void RecycleTraceCapsuleElement(UTraceCapsuleElement? traceElement)
	{
		if (traceElement != null)
		{
			((UTraceBaseElement)traceElement).ClearCacheData(false);
			TraceCapsuleElementList.Add(traceElement);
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

	public static void Clear()
	{
		TraceCapsuleElementList?.Clear();
		TraceLineElementList?.Clear();
		TraceSphereElementList?.Clear();
	}
}
