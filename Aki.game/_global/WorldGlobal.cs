using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Render;
using CSharpScript.Game.World.Controller;
using UnrealEngine;

public class WorldGlobal : IStaticVariableResetter
{
	public const float RAY_DISTANCE = 200f;

	public const int ONE_SECOND_FOR_MILLISECOND = 1000;

	public const int ONE_METER_FOR_CENTIMETER = 100;

	private static FBeginTravelLoadMapDelegate? BeginTravelLoadMapDelegate;

	private static FEndLoadTransitionMapDelegate? EndLoadTransitionMapHandler;

	private static FBeginLoadMapDelegate? BeginLoadMapHandler;

	private static FEndLoadMapDelegate? EndLoadMapHandler;

	private static FLoadStreamLevelDelegate? LoadStreamLevelHandler;

	private static FUnLoadStreamLevelDelegate? UnLoadStreamLevelHandler;

	public static FHitResult? SweepHitResult;

	static WorldGlobal()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		SweepHitResult = null;
	}

	public static void ResetStaticDefaultValue()
	{
		BeginTravelLoadMapDelegate = null;
		EndLoadTransitionMapHandler = null;
		BeginLoadMapHandler = null;
		EndLoadMapHandler = null;
		LoadStreamLevelHandler = null;
		UnLoadStreamLevelHandler = null;
		SweepHitResult = null;
	}

	public static void Initialize()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		GlobalData.GameInstance.场景加载通知器 = new ULoadMapNotify((UnrealUObject)(object)GlobalData.GameInstance, (string)null, (EObjectFlags)0);
		GlobalData.GameInstance.场景加载通知器.Clear();
		BeginTravelLoadMapDelegate = DelegateUtils.ToManualReleaseDelegate<FBeginTravelLoadMapDelegate>((Delegate)new Action<string>(BeginTravelLoadMap));
		GlobalData.GameInstance.场景加载通知器.BindBeginTravelLoadMap(BeginTravelLoadMapDelegate);
		EndLoadTransitionMapHandler = DelegateUtils.ToManualReleaseDelegate<FEndLoadTransitionMapDelegate>((Delegate)new Action<string>(AfterEnterTransitionMap));
		GlobalData.GameInstance.场景加载通知器.BindEndLoadTransitionMap(EndLoadTransitionMapHandler);
		BeginLoadMapHandler = DelegateUtils.ToManualReleaseDelegate<FBeginLoadMapDelegate>((Delegate)new Action<string>(BeginLoadMap));
		GlobalData.GameInstance.场景加载通知器.BindBeginLoadMap(BeginLoadMapHandler);
		EndLoadMapHandler = DelegateUtils.ToManualReleaseDelegate<FEndLoadMapDelegate>((Delegate)new Action<string>(EndLoadMap));
		GlobalData.GameInstance.场景加载通知器.BindEndLoadMap(EndLoadMapHandler);
		LoadStreamLevelHandler = DelegateUtils.ToManualReleaseDelegate<FLoadStreamLevelDelegate>((Delegate)new Action<int, FName, ULevelStreaming>(LoadSubLevel));
		GlobalData.GameInstance.场景加载通知器.BindLoadStreamLevel(LoadStreamLevelHandler);
		UnLoadStreamLevelHandler = DelegateUtils.ToManualReleaseDelegate<FUnLoadStreamLevelDelegate>((Delegate)new Action<int, FName>(UnLoadSubLevel));
		GlobalData.GameInstance.场景加载通知器.BindUnLoadStreamLevel(UnLoadStreamLevelHandler);
	}

	public static void Clear()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<string>(BeginTravelLoadMap));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<string>(AfterEnterTransitionMap));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<string>(BeginLoadMap));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<string>(EndLoadMap));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int, FName, ULevelStreaming>(LoadSubLevel));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int, FName>(UnLoadSubLevel));
		GlobalData.GameInstance.场景加载通知器.Clear();
	}

	public static void LoadFromMap(int id)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Nullable akiMapSourceConfig = WorldMapConfig.Instance.GetAkiMapSourceConfig(id);
		if (!akiMapSourceConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)3, "[WorldGlobal.LoadFromMap] 不存在Id:的AkiMapSourceConfig。", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return;
		}
		AkiMapSource value = akiMapSourceConfig.Value;
		OpenLevel(value.MapPath);
	}

	public static void OpenLevel(string levelName)
	{
		if (!SeamlessTravelModel.Instance.IsSeamlessTravel || !SeamlessTravelController.Instance.StartTravel(levelName))
		{
			if (!GameModeModel.Instance.ForceClientTravel && GameModeModel.Instance.IsSameMapTraveling)
			{
				GameModeModel.Instance.FlushTempDataLayers();
				RenderModuleModel.Instance?.FlushTempDependenciesNotMatchDataLayers();
				BeginLoadMap(levelName);
				EndLoadMap(levelName);
			}
			else
			{
				PlayerClientTravel(Global.PlayerController, levelName);
			}
		}
	}

	public static void PlayerClientTravel(APlayerController playerController, string url)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		playerController.ClientTravel(url, (ETravelType)2, true, default(FGuid));
	}

	public static void ToUeInt32Array(IList<int>? inItems, TArray<int> outItems)
	{
		outItems.Empty(true);
		if (inItems == null)
		{
			return;
		}
		foreach (int inItem in inItems)
		{
			outItems.Add(inItem);
		}
	}

	public static void ToUeInt64Array(IList<long>? inItems, TArray<long> outItems)
	{
		outItems.Empty(true);
		if (inItems == null)
		{
			return;
		}
		foreach (long inItem in inItems)
		{
			outItems.Add(inItem);
		}
	}

	public static void ToUeFloatArray(IList<float>? inItems, TArray<float> outItems)
	{
		outItems.Empty(true);
		if (inItems == null)
		{
			return;
		}
		foreach (float inItem in inItems)
		{
			outItems.Add(inItem);
		}
	}

	public static void ToUeStringArray(IList<string>? inItems, TArray<string> outItems)
	{
		outItems.Empty(true);
		if (inItems == null)
		{
			return;
		}
		foreach (string inItem in inItems)
		{
			outItems.Add(inItem);
		}
	}

	public static void ToTsArray<T>(TArray<T>? inItems, IList<T> outItems)
	{
		if (inItems == null)
		{
			outItems.Clear();
			return;
		}
		int num = inItems.Num();
		outItems.Clear();
		for (int i = 0; i < num; i++)
		{
			outItems.Add(inItems.Get(i));
		}
	}

	public static void ResetArraySize<T>(TArray<T> items, int newSize, T defaultValue)
	{
		while (items.Num() > newSize)
		{
			items.RemoveAt(items.Num() - 1);
		}
		while (items.Num() < newSize)
		{
			items.Add(defaultValue);
		}
	}

	public static void ResetTsArraySize<T>(List<T> items, int newSize, T defaultValue)
	{
		while (items.Count > newSize)
		{
			items.RemoveAt(items.Count - 1);
		}
		while (items.Count < newSize)
		{
			items.Add(defaultValue);
		}
	}

	public static Vector ToTsVector(FVectorDouble value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		return new Vector
		{
			X = (float)value.X,
			Y = (float)value.Y,
			Z = (float)value.Z
		};
	}

	public static Vector ToTsVector(IVector value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		return new Vector
		{
			X = (float)((IVector2D)value).X,
			Y = (float)((IVector2D)value).Y,
			Z = (float)value.Z
		};
	}

	public static FVector ToUeVectorOld(Vector? value)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (value == null)
		{
			return Vector.ZeroVector;
		}
		return new FVector(value.X, value.Y, value.Z);
	}

	public static FVectorDouble ToUeVector(IVector? value)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (value == null)
		{
			return Vector.ZeroVectorDouble;
		}
		return new FVectorDouble(((IVector2D)value).X, ((IVector2D)value).Y, value.Z);
	}

	public static Rotator ToTsRotator(FRotator value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Rotator val = Rotator.Create();
		val.Pitch = value.Pitch;
		val.Yaw = value.Yaw;
		val.Roll = value.Roll;
		return val;
	}

	public static FRotator ToUeRotator(Rotator? value)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (value == null)
		{
			return new FRotator();
		}
		return new FRotator(value.Pitch, value.Yaw, value.Roll);
	}

	public static FGameplayAttributeData ToUeGameplayAttribute(GameplayAttributeData? attribute)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		FGameplayAttributeData val = new FGameplayAttributeData();
		if (attribute == null)
		{
			return val;
		}
		val.AttributeType = attribute.AttributeType;
		val.BaseValue = attribute.BaseValue;
		val.CurrentValue = attribute.CurrentValue;
		return val;
	}

	public static void OnStatStart()
	{
		_ = GlobalData.World;
	}

	public static void OnStatStop()
	{
		_ = GlobalData.World;
	}

	public static void ResetLoadTime()
	{
		_ = GlobalData.World;
	}

	public static float GetLoadTime()
	{
		return 0f;
	}

	public static void LoadTimesCheckBegin(string groupName = "default")
	{
		_ = GlobalData.World;
	}

	public static void LoadTimesCheckEnd()
	{
		_ = GlobalData.World;
	}

	private static void BeginTravelLoadMap(string mapName)
	{
		EventSystem.Instance.Emit(EEventName.BeforeTravelMap);
	}

	private static void AfterEnterTransitionMap(string mapName)
	{
		EventSystem.Instance.Emit(EEventName.OnEnterTransitionMap);
	}

	private static void BeginLoadMap(string mapName)
	{
		if (!(GameModeModel.Instance.MapPath != mapName))
		{
			GameModeController.Instance.BeforeLoadMap();
		}
	}

	private static void EndLoadMap(string mapName)
	{
		if (GlobalData.World == null || !((UnrealObject)GlobalData.World).IsValid())
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)3, "加载地图失败，因为World为空。", new ReadOnlySpan<(string, object)>(("MapName", (object)mapName)));
		}
		else if (!(GameModeModel.Instance.MapPath != mapName))
		{
			GameModeController.Instance.AfterLoadMap();
			EventSystem.Instance.Emit(EEventName.EndTravelMap);
		}
	}

	private static void LoadSubLevel(int linkId, FName levelName, ULevelStreaming? level)
	{
		Log.Instance.Info((ELogModule)83, (ELogAuthor)3, "LoadStream完成。", new ReadOnlySpan<(string, object)>(("LevelName", (object)((object)levelName/*cast due to constrained. prefix*/).ToString())));
		if (GlobalData.World != null && ((UnrealObject)GlobalData.World).IsValid())
		{
			SubLevelController.Instance.OnLoadSubLevel(linkId, ((object)levelName/*cast due to constrained. prefix*/).ToString(), level);
		}
	}

	private static void UnLoadSubLevel(int linkId, FName levelName)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("LinkId", linkId);
		buffer[1] = ("LevelName", ((object)levelName/*cast due to constrained. prefix*/).ToString());
		instance.Info((ELogModule)83, (ELogAuthor)3, "UnLoadStream完成。", (ReadOnlySpan<(string, object)>)buffer);
		if (GlobalData.World != null && ((UnrealObject)GlobalData.World).IsValid())
		{
			SubLevelController.Instance.OnUnLoadSubLevel(linkId, ((object)levelName/*cast due to constrained. prefix*/).ToString());
		}
	}
}
