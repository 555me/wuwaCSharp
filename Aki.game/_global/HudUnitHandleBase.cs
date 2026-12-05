using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public abstract class HudUnitHandleBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewHudUnit_003Ed__31<T> : IAsyncStateMachine where T : notnull, HudUnitBase
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public Type hudUnitClass;

		public string resourceId;

		public bool showAfterCreate;

		public bool needSafeZone;

		public HudUnitHandleBase _003C_003E4__this;

		private HudUnitBase _003ChudUnit_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HudUnitHandleBase hudUnitHandleBase = _003C_003E4__this;
			T result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003ChudUnit_003E5__2 = Activator.CreateInstance(hudUnitClass) as HudUnitBase;
					UniTask val = _003ChudUnit_003E5__2.Initialize(resourceId, showAfterCreate, needSafeZone);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewHudUnit_003Ed__31<T>>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				if (hudUnitHandleBase.IsDestroyed)
				{
					_003ChudUnit_003E5__2.Destroy();
					result = null;
				}
				else
				{
					hudUnitHandleBase.HudUnitSet.Add(_003ChudUnit_003E5__2);
					result = _003ChudUnit_003E5__2 as T;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ChudUnit_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ChudUnit_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const float CenterY = 62.5f;

	private readonly HashSet<HudUnitBase> HudUnitSet = new HashSet<HudUnitBase>();

	protected HudEntitySet? HudEntitySet;

	private APlayerController? PlayerController;

	private APlayerCameraManager? PlayerCameraManager;

	private FVector2D ScreenPositionRef = new FVector2D();

	private UUIItem? HudItem;

	private readonly Vector TargetLocation = Vector.Create();

	private int ViewportSizeX;

	private readonly FVector2D PointTransport = new FVector2D(1f, -1f);

	private float MajorAxis;

	private float MinorAxis;

	private readonly FVector2D Center = new FVector2D(0f, 62.5f);

	private readonly Vector TargetToPlayerVector = Vector.Create();

	private readonly Vector ProjectScreenLocation = Vector.Create();

	protected bool IsHudVisible;

	protected bool IsDestroyed;

	public void Initialize()
	{
		PlayerController = (APlayerController?)(object)Global.CharacterController;
		PlayerCameraManager = Global.CharacterCameraManager;
		HudItem = UiLayer.Instance.GetBattleViewUnit(1);
		OnAddEvents();
		OnInitialize();
	}

	protected void InitCursorAxis()
	{
		float num = (float)ConfigCommonParamById.GetIntConfig("MonsterCursorWidthToScreenPercent").Value / 100f;
		float num2 = (float)ConfigCommonParamById.GetIntConfig("MonsterCursorHeightToScreenPercent").Value / 100f;
		MajorAxis = HudItem.GetWidth() * num;
		MinorAxis = HudItem.GetHeight() * num2;
	}

	public void Destroy()
	{
		OnDestroyed();
		OnRemoveEvents();
		DestroyAllHudUnit();
		IsDestroyed = true;
		HudEntitySet?.Clear();
		HudEntitySet = null;
	}

	public void Tick(float delta)
	{
		OnTick(delta);
		foreach (HudUnitBase item in HudUnitSet)
		{
			item.Tick(delta);
		}
	}

	public void AfterTick(float delta)
	{
		OnAfterTick(delta);
		foreach (HudUnitBase item in HudUnitSet)
		{
			item.AfterTick(delta);
		}
	}

	protected virtual void OnInitialize()
	{
	}

	protected virtual void OnDestroyed()
	{
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnAfterTick(float delta)
	{
	}

	public virtual void OnShowHud()
	{
		IsHudVisible = true;
	}

	public void OnHideHud()
	{
		IsHudVisible = false;
	}

	public virtual void OnInputControllerChanged(EInputControllerType last, EInputControllerType now)
	{
	}

	protected abstract void OnAddEvents();

	protected abstract void OnRemoveEvents();

	[AsyncStateMachine(typeof(_003CNewHudUnit_003Ed__31<>))]
	protected unsafe UniTask<T?> NewHudUnit<T>(Type hudUnitClass, string resourceId, bool showAfterCreate = true, bool needSafeZone = false) where T : HudUnitBase
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CNewHudUnit_003Ed__31<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj._003C_003E4__this = this;
		obj.hudUnitClass = hudUnitClass;
		obj.resourceId = resourceId;
		obj.showAfterCreate = showAfterCreate;
		obj.needSafeZone = needSafeZone;
		obj._003C_003E1__state = -1;
		((AsyncUniTaskMethodBuilder<_003CNewHudUnit_003Ed__31<T>>*)(&obj._003C_003Et__builder))->Start<_003CNewHudUnit_003Ed__31<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void NewHudUnitWithReturn<T>(Type hudUnitClass, string resourceId, out T outHudUnit, bool showAfterCreate = true, Action<T>? onLoadedFinished = null, bool needSafeZone = false) where T : HudUnitBase
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		HudUnitBase hudUnitBase = Activator.CreateInstance(hudUnitClass) as HudUnitBase;
		T result = hudUnitBase as T;
		outHudUnit = result;
		UniTaskExtensions.ContinueWith(hudUnitBase.Initialize(resourceId, showAfterCreate, needSafeZone), (Action)(() =>
		{
			if (onLoadedFinished != null)
			{
				onLoadedFinished(result);
			}
		}));
		HudUnitSet.Add(hudUnitBase);
	}

	protected void DestroyHudUnit(HudUnitBase hudUnit)
	{
		if (hudUnit != null)
		{
			hudUnit.Destroy();
			HudUnitSet.Remove(hudUnit);
		}
	}

	protected void DestroyAllHudUnit()
	{
		foreach (HudUnitBase item in HudUnitSet)
		{
			item.Destroy();
		}
		HudUnitSet.Clear();
	}

	protected void NewHudEntitySet()
	{
		HudEntitySet = new HudEntitySet();
		HudEntitySet.Initialize();
	}

	private float GetViewportSizeX()
	{
		int num = 0;
		PlayerController.GetViewportSize(ref ViewportSizeX, ref num);
		return ViewportSizeX;
	}

	private FVector2D GetUiRootItemSize()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return new FVector2D(HudItem.GetWidth(), HudItem.GetHeight());
	}

	private FVector2D ClampToEllipse(FVector2D vector, float majorAxis, float minorAxis, bool isInScreen)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		float x = vector.X;
		float y = vector.Y;
		if (isInScreen && x * x / (majorAxis * majorAxis) + y * y / (minorAxis * minorAxis) <= 1f)
		{
			return vector;
		}
		float num = majorAxis * minorAxis / (float)Math.Sqrt(minorAxis * minorAxis * x * x + majorAxis * majorAxis * y * y);
		return (ref vector) * num;
	}

	protected FVector2D ScreenPositionToEllipsePosition(FVector2D screenPosition, bool isInScreen)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		float viewportSizeX = GetViewportSizeX();
		FVector2D uiRootItemSize = GetUiRootItemSize();
		FVector2D val = (ref screenPosition) * (uiRootItemSize.X / viewportSizeX);
		FVector2D val2 = (ref uiRootItemSize) * 0.5f;
		val = (ref val) - (ref val2);
		val = (ref val) * (ref PointTransport);
		FVector2D val3 = ClampToEllipse(val, MajorAxis, MinorAxis, isInScreen);
		return (ref val3) + (ref Center);
	}

	private Vector GetTargetToPlayerVector(Vector playerLocation, Vector targetLocation)
	{
		targetLocation.Subtraction(playerLocation, TargetToPlayerVector);
		return TargetToPlayerVector;
	}

	private FVectorDouble GetCameraForwardVector()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		FRotator cameraRotation = PlayerCameraManager.GetCameraRotation();
		return cameraRotation.VectorDouble();
	}

	protected Vector GetProjectionToFrontPosition(Vector playerLocation, FVectorDouble targetLocation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		TargetLocation.Set(targetLocation.X, targetLocation.Y, targetLocation.Z);
		Vector targetToPlayerVector = GetTargetToPlayerVector(playerLocation, TargetLocation);
		FVectorDouble cameraForwardVector = GetCameraForwardVector();
		FVectorDouble val = UKismetMathLibrary.D_ProjectVectorOnToVector(targetToPlayerVector.ToUeVector(false), cameraForwardVector);
		FVectorDouble val2 = (ref val) * 2.0;
		ProjectScreenLocation.Set(val2.X, val2.Y, val2.Z);
		targetToPlayerVector.SubtractionEqual(ProjectScreenLocation);
		playerLocation.Addition(targetToPlayerVector, TargetLocation);
		return TargetLocation;
	}

	protected Nullable ProjectWorldToScreen(FVectorDouble worldLocation)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!UGameplayStatics.D_ProjectWorldToScreen(PlayerController, ref worldLocation, ref ScreenPositionRef, false))
		{
			return null;
		}
		return HudItem.GetCanvasScaler().ConvertPositionFromViewportToLGUICanvas(ref ScreenPositionRef);
	}

	protected (FVector2D, Nullable) GetInEllipsePosition(Vector playerLocation, FVectorDouble entityLocation)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		bool flag = UGameplayStatics.D_ProjectWorldToScreen(PlayerController, ref entityLocation, ref ScreenPositionRef, false);
		FVector val = FVector.op_Implicit(ref ScreenPositionRef);
		FVector2D screenPosition = new FVector2D(ref val);
		if (flag)
		{
			return (ScreenPositionToEllipsePosition(screenPosition, isInScreen: true), ScreenPositionRef);
		}
		Vector projectionToFrontPosition = GetProjectionToFrontPosition(playerLocation, entityLocation);
		APlayerController? playerController = PlayerController;
		FVectorDouble val2 = projectionToFrontPosition.ToUeVector(false);
		UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val2, ref ScreenPositionRef, false);
		return (ScreenPositionToEllipsePosition(screenPosition, isInScreen: false), null);
	}

	protected HudUnitHandleBase()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
	}
}
