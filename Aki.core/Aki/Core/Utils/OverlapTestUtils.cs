using System;
using UnrealEngine;

namespace Aki.Core.Utils;

public class OverlapTestUtils : Singleton
{
	private const bool OPEN_PROFILE_TEST = true;

	private const string NO_PROFILE_KEY = "";

	private static OverlapTestUtils? _instance;

	public static OverlapTestUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new OverlapTestUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public static bool BoxOverlapAnyTestByProfile(UObject worldContextObject, IVector boxPosition, FVector boxHalfExtent, FRotator boxOrientation, FName profileName, bool bTraceComplex, TArray<AActor> actorsToIgnore, string profileKey)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return UKuroOverlapTestLibrary.BoxOverlapAnyTestByProfile(worldContextObject, ((IVector2D)boxPosition).X, ((IVector2D)boxPosition).Y, boxPosition.Z, boxHalfExtent, boxOrientation, profileName, bTraceComplex, ref actorsToIgnore, profileKey);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		OverlapTestUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static OverlapTestUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
