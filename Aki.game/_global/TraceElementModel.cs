using System;
using System.Collections.Generic;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;

[Model(0)]
public class TraceElementModel : ModelBase
{
	private UTraceSphereElement? ActorTrace;

	private UTraceLineElement? LineTrace;

	public Vector CommonStartLocation = Vector.Create();

	public Vector CommonEndLocation = Vector.Create();

	public Vector CommonHitLocation = Vector.Create();

	private UTraceBoxElement? BoxTrace;

	private UTraceCapsuleElement? CapsuleTrace;

	private Dictionary<Type, UTraceBaseElement>? SpecificTraceTypeElement;

	public bool ShowDebugTrace;

	private static TraceElementModel? _Instance;

	public static TraceElementModel Instance => _Instance;

	protected override bool OnClear()
	{
		if (SpecificTraceTypeElement != null)
		{
			foreach (UTraceBaseElement value in SpecificTraceTypeElement.Values)
			{
				value.Dispose();
			}
			SpecificTraceTypeElement.Clear();
			SpecificTraceTypeElement = null;
		}
		if (ActorTrace != null)
		{
			((UTraceBaseElement)ActorTrace).Dispose();
			ActorTrace = null;
		}
		if (BoxTrace != null)
		{
			((UTraceBaseElement)BoxTrace).Dispose();
			BoxTrace = null;
		}
		if (CapsuleTrace != null)
		{
			((UTraceBaseElement)CapsuleTrace).Dispose();
			CapsuleTrace = null;
		}
		return true;
	}

	[Obsolete]
	public UTraceSphereElement? GetActorTrace()
	{
		if (ActorTrace == null)
		{
			InitActorTraceInternal();
		}
		return ActorTrace;
	}

	[Obsolete]
	public void ClearActorTrace()
	{
		if (ActorTrace != null)
		{
			((UTraceBaseElement)ActorTrace).WorldContextObject = null;
			((UTraceBaseElement)ActorTrace).ActorsToIgnore.Empty(true);
		}
	}

	private void InitActorTraceInternal()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UTraceSphereElement val = new UTraceSphereElement();
		((UTraceBaseElement)val).bIsSingle = false;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		((UTraceBaseElement)val).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)val, ColorUtils.LinearGreen);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)val, ColorUtils.LinearRed);
		ActorTrace = val;
	}

	[Obsolete]
	public UTraceLineElement? GetLineTrace()
	{
		if (LineTrace == null)
		{
			InitLineTraceInternal();
		}
		return LineTrace;
	}

	[Obsolete]
	public void ClearLineTrace()
	{
		if (LineTrace != null)
		{
			((UTraceBaseElement)LineTrace).WorldContextObject = null;
			((UTraceBaseElement)LineTrace).ActorsToIgnore.Empty(true);
		}
	}

	private void InitLineTraceInternal()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UTraceLineElement val = new UTraceLineElement();
		((UTraceBaseElement)val).bIsSingle = true;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		((UTraceBaseElement)val).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)val, ColorUtils.LinearGreen);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)val, ColorUtils.LinearRed);
		LineTrace = val;
	}

	[Obsolete]
	public UTraceBoxElement? GetBoxTrace()
	{
		if (BoxTrace == null)
		{
			InitBoxTraceInternal();
		}
		return BoxTrace;
	}

	[Obsolete]
	public void ClearBoxTrace()
	{
		if (BoxTrace != null)
		{
			((UTraceBaseElement)BoxTrace).WorldContextObject = null;
			((UTraceBaseElement)BoxTrace).ActorsToIgnore.Empty(true);
		}
	}

	private void InitBoxTraceInternal()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UTraceBoxElement val = new UTraceBoxElement();
		((UTraceBaseElement)val).bIsSingle = true;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		((UTraceBaseElement)val).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)val, ColorUtils.LinearGreen);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)val, ColorUtils.LinearRed);
		BoxTrace = val;
	}

	[Obsolete]
	public UTraceCapsuleElement? GetCapsuleTrace()
	{
		if (CapsuleTrace == null)
		{
			InitCapsuleTraceInternal();
		}
		return CapsuleTrace;
	}

	[Obsolete]
	public void ClearCapsuleTrace()
	{
		if (CapsuleTrace != null)
		{
			((UTraceBaseElement)CapsuleTrace).WorldContextObject = null;
			((UTraceBaseElement)CapsuleTrace).ActorsToIgnore.Empty(true);
		}
	}

	private void InitCapsuleTraceInternal()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UTraceCapsuleElement val = new UTraceCapsuleElement();
		((UTraceBaseElement)val).bIsSingle = true;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		((UTraceBaseElement)val).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)val, ColorUtils.LinearGreen);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)val, ColorUtils.LinearRed);
		CapsuleTrace = val;
	}

	private T GetElement<T>(UObject worldContextObject, bool isSingle, bool ignoreSelf) where T : UTraceBaseElement, IUnrealUObject
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (SpecificTraceTypeElement == null)
		{
			SpecificTraceTypeElement = new Dictionary<Type, UTraceBaseElement>();
		}
		Type typeFromHandle = typeof(T);
		if (!SpecificTraceTypeElement.ContainsKey(typeFromHandle))
		{
			T val = UE.NewObject<T>((UnrealUObject)null, (string)null, (EObjectFlags)0);
			TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)val, ColorUtils.LinearGreen);
			TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)val, ColorUtils.LinearRed);
			SpecificTraceTypeElement[typeFromHandle] = (UTraceBaseElement)(object)val;
		}
		T val2 = (T)(object)SpecificTraceTypeElement[typeFromHandle];
		((UTraceBaseElement)val2).ClearCacheData(true);
		((UTraceBaseElement)val2).ActorsToIgnore.Empty(true);
		((UTraceBaseElement)val2).bIsSingle = isSingle;
		((UTraceBaseElement)val2).bIgnoreSelf = ignoreSelf;
		((UTraceBaseElement)val2).WorldContextObject = worldContextObject;
		if (ShowDebugTrace)
		{
			((UTraceBaseElement)val2).SetDrawDebugTrace((EDrawDebugTrace)2);
		}
		return val2;
	}

	public T GetTraceTypeElement<T>(ETraceTypeQuery traceTypeQuery, UObject worldContextObject, bool isSingle = true, bool ignoreSelf = true) where T : UTraceBaseElement, IUnrealUObject
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		T element = GetElement<T>(worldContextObject, isSingle, ignoreSelf);
		((UTraceBaseElement)element).SetTraceTypeQuery(traceTypeQuery);
		return element;
	}

	public T GetObjectTypeElement<T>(EObjectTypeQuery[] objectTypeQueries, UObject worldContextObject, bool isSingle = true, bool ignoreSelf = true) where T : UTraceBaseElement, IUnrealUObject
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		T element = GetElement<T>(worldContextObject, isSingle, ignoreSelf);
		TArray<TEnumAsByte<EObjectTypeQuery>> val = new TArray<TEnumAsByte<EObjectTypeQuery>>();
		foreach (EObjectTypeQuery val2 in objectTypeQueries)
		{
			val.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(val2));
		}
		((UTraceBaseElement)element).SetObjectTypesQuery(ref val);
		return element;
	}

	public T GetObjectTypeElement<T>(EObjectTypeQuery objectTypeQuery, UObject worldContextObject, bool isSingle = true, bool ignoreSelf = true) where T : UTraceBaseElement, IUnrealUObject
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected I4, but got Unknown
		return GetObjectTypeElement<T>(new EObjectTypeQuery[1] { (EObjectTypeQuery)(int)objectTypeQuery }, worldContextObject, isSingle, ignoreSelf);
	}

	public static TraceElementModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new TraceElementModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TraceElementModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
