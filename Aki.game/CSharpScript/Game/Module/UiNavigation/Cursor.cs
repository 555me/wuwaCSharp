using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class Cursor : IStaticVariableResetter
{
	public const float SPEED = 0.05f;

	public const float ALLOW_MOVE_TICK_LIMIT = 2000f;

	private UUIItem? OriginalParentItem;

	private UUIItem? OriginalItem;

	private UUIItem? UseItem;

	private UUIItem? FollowItem;

	private TsUiNavigationBehaviorListener? Listener;

	private int AsyncLoadId = LguiResourceManager.Instance.InvalidId;

	private float TotalSpeed;

	private bool IsNeedMove;

	private bool IsCursorOpen = true;

	private bool IsUseMouse;

	private bool IsInFloat;

	private float RotationTransitionRemaining;

	private int AppliedRotation;

	public bool IsMoveInstantly;

	private static Vector? _tempLocation;

	private static Rotator? _oriRotator;

	private static Rotator? _tempRotator;

	private static Vector? _tempFollowLocation;

	private static float TempOffsetX;

	private static float TempOffsetY;

	private int TempRotation;

	private static Vector? _tempThirdLocation;

	private static float TempWidth;

	private static float TempHeight;

	private float MoveTickTime;

	private TimerHandle? CursorActiveHandle;

	private bool IsUseItemActive;

	private float CursorActiveDelayTime;

	private static Vector TempLocation
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			if (_tempLocation == null)
			{
				_tempLocation = new Vector();
			}
			return _tempLocation;
		}
	}

	private static Rotator OriRotator
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			if (_oriRotator == null)
			{
				_oriRotator = new Rotator();
			}
			return _oriRotator;
		}
	}

	private static Rotator TempRotator
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			if (_tempRotator == null)
			{
				_tempRotator = new Rotator();
			}
			return _tempRotator;
		}
	}

	private static Vector TempFollowLocation
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			if (_tempFollowLocation == null)
			{
				_tempFollowLocation = new Vector();
			}
			return _tempFollowLocation;
		}
	}

	private static Vector TempThirdLocation
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			if (_tempThirdLocation == null)
			{
				_tempThirdLocation = new Vector();
			}
			return _tempThirdLocation;
		}
	}

	static Cursor()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private void CreateOriginalItem()
	{
		if ((OriginalParentItem == null || !((UnrealObject)OriginalParentItem).IsValid()) && AsyncLoadId == LguiResourceManager.Instance.InvalidId)
		{
			AsyncLoadId = LguiResourceManager.Instance.LoadPrefabByResourceId("UiItem_Cursor_Prefab", UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pool), (AActor? actor, string assetPath, ELguiLoadResultType loadResultType) =>
			{
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				AsyncLoadId = LguiResourceManager.Instance.InvalidId;
				LguiUtil.Instance.SetActorIsPermanent(actor, isPermanent: true, hasChild: true);
				UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				OriginalParentItem = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
				OriginalItem = OriginalParentItem.UIChildren.Get(0);
				OriginalItem.SetUIActive(false);
			}, "Ui.CommonUi");
		}
	}

	protected void RefreshUseItem()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		if (UseItem != null && ((UnrealObject)UseItem).IsValid())
		{
			return;
		}
		CreateOriginalItem();
		if (OriginalParentItem != null && ((UnrealObject)OriginalParentItem).IsValid())
		{
			if (OriginalItem == null || !((UnrealObject)OriginalItem).IsValid())
			{
				Log.Instance.Error((ELogModule)149, (ELogAuthor)10, "光标原始节点出现问题", default(ReadOnlySpan<(string, object)>));
				return;
			}
			UseItem = LguiUtil.Instance.CopyItem(OriginalItem, (USceneComponent?)(object)OriginalParentItem);
			LguiUtil.Instance.SetActorIsPermanent(((UActorComponent)UseItem).GetOwner(), isPermanent: true, hasChild: true);
			IsInFloat = false;
			UpdateCursorItemAttachParent();
			IsUseItemActive = UseItem.IsUIActiveSelf();
			bool value = FollowItem != null;
			TrySetUseItemUiActive(value);
			TempLocation.Set(0.0, 0.0, 0.0);
			TempRotator.Set(0f, 0f, 0f);
			FRotator val = ((UActorComponent)UseItem).GetOwner().K2_GetActorRotation();
			OriRotator.Set(val.Pitch, val.Yaw, val.Roll);
		}
	}

	private void SetUseItemMoveInstantly()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (UseItem != null && FollowItem != null)
		{
			FVectorDouble val = ((USceneComponent)FollowItem).D_K2_GetComponentLocation();
			FVector val2 = FVectorDouble.op_Implicit(ref val);
			val = ((USceneComponent)FollowItem).D_K2_GetComponentScale();
			FVector val3 = FVectorDouble.op_Implicit(ref val);
			TempFollowLocation.Set((double)(val2.X + TempOffsetX * val3.X), 0.0, (double)(val2.Z + TempOffsetY * val3.Y));
			TempThirdLocation.DeepCopy(TempFollowLocation);
			TempLocation.DeepCopy(TempFollowLocation);
			TempRotator.DeepCopy(OriRotator);
			Rotator tempRotator = TempRotator;
			tempRotator.Pitch += (float)TempRotation;
			AppliedRotation = TempRotation;
			RotationTransitionRemaining = 0f;
			FHitResult val4 = new FHitResult();
			((UActorComponent)UseItem).GetOwner().D_K2_SetActorLocationAndRotation(TempFollowLocation.ToUeVector(false), TempRotator.ToUeRotator(), false, ref val4, false);
		}
	}

	private void UpdateCursorItemAttachParent()
	{
		if (UseItem == null)
		{
			return;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.VideoView) || UiManager.Instance.IsViewOpen(EUiViewName.NetWorkConfirmBoxView) || UiManager.Instance.IsViewOpen(EUiViewName.SubPackageDownLoadView) || UiManager.Instance.IsViewOpen(EUiViewName.SubPackageDownLoadFreeSpaceTipsView) || UiManager.Instance.IsViewOpen(EUiViewName.SubPackageDownLoadMobileClearPopView))
		{
			if (IsInFloat)
			{
				UseItem.SetUIParent(UiLayer.Instance.GetLayerRootUiItem(ELayerType.Mask), false);
				IsInFloat = false;
			}
		}
		else if (!IsInFloat)
		{
			UseItem.SetUIParent(UiLayer.Instance.GetLayerRootUiItem(ELayerType.Float), false);
			IsInFloat = true;
		}
	}

	public void SetFollowItem(TsUiNavigationBehaviorListener listener)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Listener = listener;
		Nullable val = ((listener != null) ? new Nullable(((ULGUIBehaviour)listener).RootUIComp) : ((Nullable)null));
		FollowItem = (val.HasValue ? TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault()) : null);
		TotalSpeed = 0f;
		MoveTickTime = 0f;
		TempWidth = 0f;
		TempHeight = 0f;
		if (listener == null)
		{
			TrySetUseItemUiActive(value: false);
		}
		else
		{
			IsNeedMove = true;
			IsCursorOpen = listener.Cursor.Switch;
			CacheFollowOffsetValue();
			TrySetUseItemUiActive(value: true);
			HandleMoveInstantly();
		}
		UpdateCursorItemAttachParent();
	}

	public void RepeatMove()
	{
		IsNeedMove = true;
		MoveTickTime = 0f;
	}

	private void CacheFollowOffsetValue()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		float width = FollowItem.GetWidth();
		float height = FollowItem.GetHeight();
		int cursorRotation = Listener.GetCursorRotation();
		if (TempWidth != width || TempHeight != height || TempRotation != cursorRotation)
		{
			FVector2D pivot = FollowItem.GetPivot();
			FVector val = FVector.op_Implicit(ref pivot);
			pivot = Listener.GetCursorOffset();
			FVector val2 = FVector.op_Implicit(ref pivot);
			pivot = Listener.GetBoundOffset();
			FVector val3 = FVector.op_Implicit(ref pivot);
			float num = val2.X - MathUtils.Instance.Clamp(val.X, 0f, 1f);
			float num2 = val2.Y - MathUtils.Instance.Clamp(val.Y, 0f, 1f);
			TempOffsetX = num * width + val3.X;
			TempOffsetY = num2 * height + val3.Y;
			TempRotation = cursorRotation;
			TempWidth = width;
			TempHeight = height;
		}
	}

	private void UpdateCursorAlpha()
	{
		if (IsUseItemActive)
		{
			UseItem.SetAlpha(FollowItem.GetCalculatedParentAlpha());
		}
	}

	public void SetIsUseMouse(bool value)
	{
		if (IsUseMouse != value)
		{
			IsUseMouse = value;
			UUIItem? followItem = FollowItem;
			bool value2 = followItem != null && followItem.bIsUIActive;
			TrySetUseItemUiActive(value2);
			Log.Instance.Info((ELogModule)149, (ELogAuthor)10, "[InputChange]使用鼠标标记发生变更!", new ReadOnlySpan<(string, object)>(("使用鼠标", (object)value)));
		}
	}

	private void HandleMoveInstantly()
	{
		if (IsMoveInstantly)
		{
			IsMoveInstantly = false;
			SetUseItemMoveInstantly();
			UpdateCursorAlpha();
		}
	}

	private bool CheckMoveCondition()
	{
		if (!UiManager.Instance.IsInited)
		{
			return false;
		}
		RefreshUseItem();
		if (OriginalParentItem == null)
		{
			return false;
		}
		if (FollowItem == null || !((UnrealObject)FollowItem).IsValid())
		{
			return false;
		}
		if (Listener == null)
		{
			Log.Instance.Error((ELogModule)149, (ELogAuthor)10, "光标, 找不到导航对象", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!IsNeedMove)
		{
			return false;
		}
		return true;
	}

	private void HandleMove(float delta)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((USceneComponent)FollowItem).D_K2_GetComponentLocation();
		FVector val2 = FVectorDouble.op_Implicit(ref val);
		val = ((USceneComponent)FollowItem).D_K2_GetComponentScale();
		FVector val3 = FVectorDouble.op_Implicit(ref val);
		TempFollowLocation.Set((double)(val2.X + TempOffsetX * val3.X), 0.0, (double)(val2.Z + TempOffsetY * val3.Y));
		Vector.Lerp(TempLocation, TempFollowLocation, (double)TotalSpeed, TempThirdLocation);
		TotalSpeed += 0.05f;
		if (Vector.PointsAreSame(TempThirdLocation, TempFollowLocation))
		{
			TempThirdLocation.DeepCopy(TempFollowLocation);
			SetMoveTickTime();
		}
		TempLocation.DeepCopy(TempThirdLocation);
		CacheFollowOffsetValue();
		FHitResult val4 = new FHitResult();
		AActor owner = ((UActorComponent)UseItem).GetOwner();
		owner.D_K2_SetActorLocation(TempThirdLocation.ToUeVector(false), false, ref val4, false);
		HandleRotationTransition(delta, owner);
	}

	private void HandleRotationTransition(float delta, AActor useItemOwner)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		int tempRotation = TempRotation;
		float calculatedParentAlpha = FollowItem.GetCalculatedParentAlpha();
		if (RotationTransitionRemaining == 0f)
		{
			if (Math.Abs(tempRotation - AppliedRotation) <= 1)
			{
				UpdateCursorAlpha();
				return;
			}
			RotationTransitionRemaining = 0.2f;
		}
		RotationTransitionRemaining -= delta / (float)TimeUtil.Instance.InverseMillisecond;
		float num = 0.1f;
		if (RotationTransitionRemaining > num)
		{
			float num2 = (num * 2f - RotationTransitionRemaining) / num;
			UseItem.SetAlpha(calculatedParentAlpha * (1f - num2));
			return;
		}
		if (Math.Abs(tempRotation - AppliedRotation) > 1)
		{
			AppliedRotation = tempRotation;
			TempRotator.DeepCopy(OriRotator);
			Rotator tempRotator = TempRotator;
			tempRotator.Pitch += (float)tempRotation;
			useItemOwner.K2_SetActorRotation(TempRotator.ToUeRotator(), false);
		}
		if (RotationTransitionRemaining > 0f)
		{
			float num3 = (num - RotationTransitionRemaining) / num;
			UseItem.SetAlpha(calculatedParentAlpha * num3);
		}
		else
		{
			UseItem.SetAlpha(calculatedParentAlpha);
			RotationTransitionRemaining = 0f;
		}
	}

	public void Tick(float delta)
	{
		if (CheckMoveCondition())
		{
			HandleMove(delta);
			TickMoveTickTime(delta);
		}
	}

	public void Clear()
	{
		LguiResourceManager.Instance.CancelLoadPrefab(AsyncLoadId);
		if (OriginalParentItem != null && ((UnrealObject)OriginalParentItem).IsValid())
		{
			ActorSystem.Instance.Put("Cursor.Clear1", ((UActorComponent)OriginalParentItem).GetOwner(), (TClearFunction)null);
		}
		if (UseItem != null && ((UnrealObject)UseItem).IsValid())
		{
			ActorSystem.Instance.Put("Cursor.Clear2", ((UActorComponent)UseItem).GetOwner(), (TClearFunction)null);
		}
		RemoveCursorActiveHandle();
		AsyncLoadId = LguiResourceManager.Instance.InvalidId;
		CursorActiveDelayTime = 0f;
		OriginalParentItem = null;
		OriginalItem = null;
		UseItem = null;
		FollowItem = null;
		Listener = null;
		IsNeedMove = false;
		TotalSpeed = 0f;
		RotationTransitionRemaining = 0f;
		AppliedRotation = 0;
	}

	private void SetMoveTickTime()
	{
		if (MoveTickTime <= 0f)
		{
			MoveTickTime = 2000f;
		}
	}

	private void TickMoveTickTime(float delta)
	{
		if (!(MoveTickTime <= 0f))
		{
			MoveTickTime -= delta;
			if (MoveTickTime <= 0f)
			{
				IsNeedMove = false;
			}
		}
	}

	public void TrySetUseItemUiActive(bool value)
	{
		if (UseItem == null || !((UnrealObject)UseItem).IsValid())
		{
			return;
		}
		bool flag = value && IsCursorOpen && !IsUseMouse;
		if (IsUseItemActive != flag)
		{
			RemoveCursorActiveHandle();
			IsUseItemActive = flag;
			if (!flag)
			{
				SetUseItemUiActive(flag);
			}
			else
			{
				AddCursorActiveHandle();
			}
		}
	}

	private void SetUseItemUiActive(bool active)
	{
		UseItem.SetUIActive(active);
		Log.Instance.Info((ELogModule)149, (ELogAuthor)10, "[InputChange]鼠标显隐发生变更!", new ReadOnlySpan<(string, object)>(("active", (object)IsUseItemActive)));
	}

	private void AddCursorActiveHandle()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		if (CursorActiveDelayTime == 0f)
		{
			SetUseItemUiActive(active: true);
			return;
		}
		SetUseItemUiActive(active: false);
		CursorActiveHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float delta) =>
		{
			CursorActiveHandle = null;
			SetUseItemUiActive(active: true);
		}), CursorActiveDelayTime, (Stat)null, (string)null, true, 1f);
		CursorActiveDelayTime = 0f;
	}

	private void RemoveCursorActiveHandle()
	{
		if (CursorActiveHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(CursorActiveHandle);
			CursorActiveHandle = null;
		}
	}

	public void SetCursorActiveDelayTime(float time)
	{
		CursorActiveDelayTime = time;
	}

	public void RefreshCursorActive()
	{
		if (Listener != null)
		{
			IsCursorOpen = Listener.Cursor.Switch;
			TrySetUseItemUiActive(value: true);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_tempLocation = Vector.Create();
		_tempFollowLocation = Vector.Create();
		_tempThirdLocation = Vector.Create();
	}

	public static void ResetStaticDefaultValue()
	{
		TempOffsetX = 0f;
		TempOffsetY = 0f;
		TempWidth = 0f;
		TempHeight = 0f;
		_tempLocation = null;
		_tempFollowLocation = null;
		_tempThirdLocation = null;
		_tempRotator = null;
		_oriRotator = null;
	}
}
