using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Define;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;

[Model(0)]
public class SplineConstrainedDragModel : ModelBase
{
	private bool DragActorPlayActive;

	private readonly Dictionary<string, IKuroSplineConstrainedDrag> KuroSplineConstrainedDrags = new Dictionary<string, IKuroSplineConstrainedDrag>();

	private IKuroSplineConstrainedDrag? ActiveDrag;

	private EDragSource ActiveDragSource;

	private readonly Dictionary<string, ISelectionMatCacheEntry> SelectionMatDataCache = new Dictionary<string, ISelectionMatCacheEntry>();

	private int? SelectionMatHandle;

	private float GamepadAxisX;

	private float GamepadAxisY;

	private bool GamepadDragPaused;

	private string? TitleTid;

	private string? DescTid;

	private string? HintTid;

	private int ForbidEvalDisableRefCount;

	public readonly UKuroHitResult KuroHitResult = new UKuroHitResult();

	public readonly Vector TempPointerPosition = Vector.Create();

	public readonly Vector TempBeginScreenPosition = Vector.Create();

	public readonly Vector LastPointerPosition = Vector.Create();

	public readonly Vector TempPointerScreenDelta = Vector.Create();

	public readonly Vector TempGamepadScreenDelta = Vector.Create();

	public FVector2D TempActorScreenPos2D = new FVector2D();

	private bool DisableExit;

	private static SplineConstrainedDragModel? _Instance;

	public static SplineConstrainedDragModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		foreach (KeyValuePair<string, IKuroSplineConstrainedDrag> kuroSplineConstrainedDrag in KuroSplineConstrainedDrags)
		{
			kuroSplineConstrainedDrag.Deconstruct(out var _, out var value);
			value.Clear();
		}
		KuroSplineConstrainedDrags.Clear();
		ActiveDrag = null;
		ActiveDragSource = EDragSource.None;
		SelectionMatDataCache.Clear();
		SelectionMatHandle = null;
		GamepadAxisX = 0f;
		GamepadAxisY = 0f;
		GamepadDragPaused = false;
		TitleTid = null;
		DescTid = null;
		HintTid = null;
		LastPointerPosition.Reset();
		DragActorPlayActive = false;
		if (ForbidEvalDisableRefCount > 0)
		{
			ForbidEvalDisableRefCount = 0;
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 1", (APlayerController)null);
		}
		DisableExit = false;
		return true;
	}

	public bool GetDragActorPlayActive()
	{
		return DragActorPlayActive;
	}

	public void SetDragActorPlayActive(bool active)
	{
		if (DragActorPlayActive != active)
		{
			DragActorPlayActive = active;
			EventSystem.Instance.Emit(EEventName.DragActorPlayActivationChanged, active);
		}
	}

	public void BroadcastDragActorPlayConditionRecheck()
	{
		if (DragActorPlayActive)
		{
			EventSystem.Instance.Emit(EEventName.DragActorPlayConditionRecheck);
		}
	}

	public void RegisterKuroSplineConstrainedDrag(string key, IKuroSplineConstrainedDrag kuroSplineConstrainedDrag)
	{
		KuroSplineConstrainedDrags[key] = kuroSplineConstrainedDrag;
	}

	public void UnregisterKuroSplineConstrainedDrag(string key)
	{
		IKuroSplineConstrainedDrag valueOrDefault = KuroSplineConstrainedDrags.GetValueOrDefault(key);
		if (valueOrDefault != null)
		{
			if (ActiveDrag == valueOrDefault)
			{
				ActiveDrag = null;
				ActiveDragSource = EDragSource.None;
			}
			valueOrDefault.Clear();
			KuroSplineConstrainedDrags.Remove(key);
		}
	}

	public IKuroSplineConstrainedDrag? GetKuroSplineConstrainedDrag(string key)
	{
		return KuroSplineConstrainedDrags.GetValueOrDefault(key);
	}

	public IReadOnlyDictionary<string, IKuroSplineConstrainedDrag> GetAllKuroSplineConstrainedDrags()
	{
		return KuroSplineConstrainedDrags;
	}

	public IKuroSplineConstrainedDrag? GetActiveSplineConstrainedDrag()
	{
		return ActiveDrag;
	}

	public EDragSource GetActiveDragSource()
	{
		return ActiveDragSource;
	}

	public string? GetActiveDragActorKey()
	{
		return ActiveDrag?.GetActorKey();
	}

	public void SetActiveSplineConstrainedDrag(IKuroSplineConstrainedDrag? drag, EDragSource source)
	{
		ActiveDrag = drag;
		ActiveDragSource = ((drag != null) ? source : EDragSource.None);
	}

	public ISelectionMatCacheEntry? GetSelectionMatCacheEntry(string daPath)
	{
		return SelectionMatDataCache.GetValueOrDefault(daPath);
	}

	public bool AddSelectionMatRef(string daPath, int holderId)
	{
		ISelectionMatCacheEntry valueOrDefault = SelectionMatDataCache.GetValueOrDefault(daPath);
		if (valueOrDefault != null)
		{
			valueOrDefault.RefHolders.Add(holderId);
			return false;
		}
		ISelectionMatCacheEntry value = new SelectionMatCacheEntry
		{
			Asset = null,
			RefHolders = new HashSet<int> { holderId }
		};
		SelectionMatDataCache[daPath] = value;
		return true;
	}

	public void SetSelectionMatAsset(string daPath, ItemMaterialControllerActorData? asset)
	{
		ISelectionMatCacheEntry valueOrDefault = SelectionMatDataCache.GetValueOrDefault(daPath);
		if (valueOrDefault != null)
		{
			valueOrDefault.Asset = asset;
		}
	}

	public void RemoveSelectionMatRefByHolder(int holderId)
	{
		foreach (var (key, selectionMatCacheEntry2) in SelectionMatDataCache)
		{
			if (selectionMatCacheEntry2.RefHolders.Remove(holderId) && selectionMatCacheEntry2.RefHolders.Count == 0)
			{
				SelectionMatDataCache.Remove(key);
			}
		}
	}

	public int? GetSelectionMatHandle()
	{
		return SelectionMatHandle;
	}

	public void SetSelectionMatHandle(int? handle)
	{
		SelectionMatHandle = handle;
	}

	public string? GetTitleTid()
	{
		return TitleTid;
	}

	public string? GetDescTid()
	{
		return DescTid;
	}

	public void SetTitleTid(string? tid)
	{
		TitleTid = tid;
	}

	public void SetDescTid(string? tid)
	{
		DescTid = tid;
	}

	public string? GetHintTid()
	{
		return HintTid;
	}

	public void SetHintTid(string? tid)
	{
		HintTid = tid;
	}

	public float GetGamepadAxisX()
	{
		return GamepadAxisX;
	}

	public float GetGamepadAxisY()
	{
		return GamepadAxisY;
	}

	public void SetGamepadAxisX(float value)
	{
		GamepadAxisX = value;
	}

	public void SetGamepadAxisY(float value)
	{
		GamepadAxisY = value;
	}

	public bool GetGamepadDragPaused()
	{
		return GamepadDragPaused;
	}

	public void SetGamepadDragPaused(bool paused)
	{
		GamepadDragPaused = paused;
	}

	public void AcquireForbidEvalDisable()
	{
		ForbidEvalDisableRefCount++;
		if (ForbidEvalDisableRefCount == 1)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 0", (APlayerController)null);
		}
	}

	public void ReleaseForbidEvalDisable()
	{
		if (ForbidEvalDisableRefCount > 0)
		{
			ForbidEvalDisableRefCount--;
			if (ForbidEvalDisableRefCount == 0)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 1", (APlayerController)null);
			}
		}
	}

	public void SetDisableExit(bool disable)
	{
		DisableExit = disable;
	}

	public bool GetDisableExit()
	{
		return DisableExit;
	}

	public static SplineConstrainedDragModel GetOrCreateInstance()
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
		_Instance = new SplineConstrainedDragModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SplineConstrainedDragModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public SplineConstrainedDragModel()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
	}
}
