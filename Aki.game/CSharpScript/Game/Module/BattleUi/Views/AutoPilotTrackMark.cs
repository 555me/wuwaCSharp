using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class AutoPilotTrackMark : UiPanelBase
{
	private enum ETrackedMark
	{
		Icon,
		Distance,
		Direction,
		TrackedButton,
		DistanceItem,
		WaveNiagara,
		PanelIcon
	}

	private readonly float LimitA;

	private readonly float LimitB;

	protected FVector2D ScreenPositionRef = new FVector2D();

	protected Vector2D? PointTransport = Vector2D.Create(1.0, -1.0);

	private TimerHandle? DelayTrackSequenceTimerId;

	protected readonly Vector2D ScreenPosition = Vector2D.Create();

	protected readonly Vector2D LastScreenPosition = Vector2D.Create();

	protected bool InRange;

	private int TrackDistanceDisplay = -1;

	private UUIItem? DistanceComp;

	protected UUIItem? DirectionComp;

	private string? IconPath;

	private bool IsIconPathDirty;

	public AutoPilotTrackMark()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null)
		{
			UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
			LimitA = Math.Min(1176f, (((uiRootItem != null) ? uiRootItem.GetWidth() : 0f) - 1008f) / 2f);
			LimitB = Math.Min(712.5f, (((uiRootItem != null) ? uiRootItem.GetHeight() : 0f) - 495f) / 2f);
		}
	}

	public void Initialize(UUIItem parent)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_Mark_Prefab", parent, usePool: true));
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		DistanceComp = GetItem(4);
		DirectionComp = GetItem(2);
		OnUiShow();
	}

	protected override void OnBeforeDestroy()
	{
		PointTransport = null;
		if (TimerSystem.Instance.Has(DelayTrackSequenceTimerId))
		{
			TimerSystem.Instance.Remove(DelayTrackSequenceTimerId);
		}
	}

	public void OnUiShow()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			((USceneComponent)rootItem).SetRelativeScale3D(new FVector(1f, 1f, 1f));
		}
	}

	public void OnUiHide()
	{
	}

	private void UpdateIcon()
	{
		if (IsIconPathDirty)
		{
			TrySetSpriteByPath(IconPath, GetSprite(0), setSize: false);
			IsIconPathDirty = false;
		}
	}

	private void UpdateTrackDistance()
	{
		AutoPilotFindPathResult findPathResult = AutoPilotModel.Instance.GetFindPathResult();
		if (findPathResult == null)
		{
			return;
		}
		Vector playerPoint = findPathResult.PlayerPoint;
		Vector trackingPoint = findPathResult.GetTrackingPoint();
		if (InRange && trackingPoint != null)
		{
			int num = (int)Math.Round(Vector.Distance(playerPoint, trackingPoint) * 0.009999999776482582);
			if (TrackDistanceDisplay != num)
			{
				TrackDistanceDisplay = num;
				LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_Meter_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(TrackDistanceDisplay.ToString()));
			}
			UUIItem? distanceComp = DistanceComp;
			if (distanceComp != null)
			{
				distanceComp.SetUIActive(true);
			}
		}
		else
		{
			UUIItem? distanceComp2 = DistanceComp;
			if (distanceComp2 != null)
			{
				distanceComp2.SetUIActive(false);
			}
		}
	}

	public void Update(float delta)
	{
		if (GlobalData.World != null && UiLayer.Instance.UiRootItem != null && RootItem != null)
		{
			if (!IsShowTrackingMark())
			{
				SetRootItemState(bActive: false);
				return;
			}
			SetRootItemState(bActive: true);
			UpdatePositionAndRotation(delta);
			UpdateTrackDistance();
			UpdateIcon();
		}
	}

	protected void UpdatePositionAndRotation(float delta)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		Vector val = AutoPilotModel.Instance.GetFindPathResult()?.GetTrackingPoint();
		if (val == null)
		{
			return;
		}
		TsCharacterController characterController = Global.CharacterController;
		FVectorDouble val2 = val.ToUeVector(false);
		bool flag = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val2, ref ScreenPositionRef, false);
		if (!flag)
		{
			FTransformDouble value = CameraModel.Instance.MainModel.CameraTransform.Value;
			FVectorDouble val3 = value.InverseTransformPositionNoScale(ref val2);
			val3.X = 0.0 - val3.X;
			FVectorDouble val4 = value.TransformPositionNoScale(ref val3);
			UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val4, ref ScreenPositionRef, false);
		}
		ScreenPosition.Set((double)ScreenPositionRef.X, (double)ScreenPositionRef.Y);
		if (!LastScreenPosition.Equals(ScreenPosition, 1.0))
		{
			LastScreenPosition.DeepCopy(ScreenPosition);
			BattleUiModel instance = BattleUiModel.Instance;
			ScreenPosition.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset).MultiplyEqual(PointTransport);
			InRange = ClampToEllipse(ScreenPosition, flag);
			Vector2D val5 = ScreenPosition.AdditionEqual(TrackDefine.center);
			RootItem.SetAnchorOffset(val5.ToUeVector2D(false));
			if (!InRange)
			{
				UUIItem? directionComp = DirectionComp;
				FRotator val6 = new FRotator
				{
					Yaw = (float)(Math.Atan2(ScreenPosition.Y, ScreenPosition.X) * 57.2957763671875)
				};
				directionComp.SetUIRelativeRotation(ref val6);
				DirectionComp.SetUIActive(true);
			}
			else
			{
				DirectionComp.SetUIActive(false);
			}
		}
	}

	private bool IsShowTrackingMark()
	{
		AutoPilotFindPathResult autoPilotFindPathResult = AutoPilotModel.Instance?.GetFindPathResult();
		if (autoPilotFindPathResult == null)
		{
			return false;
		}
		if (autoPilotFindPathResult.MapId != MapModel.Instance.CurrentWorldMapConfigId || autoPilotFindPathResult.GetTrackingPoint() == null)
		{
			return false;
		}
		string text = (autoPilotFindPathResult.GetIsShowStartPoint() ? AutoPilotDefine.STARTPOPINT_ICONPATH : AutoPilotDefine.ENDPOINT_ICONPATH);
		if (IconPath != text)
		{
			IconPath = text;
			IsIconPathDirty = true;
		}
		return true;
	}

	protected bool ClampToEllipse(Vector2D vector, bool inFront)
	{
		double x = vector.X;
		double y = vector.Y;
		float limitA = LimitA;
		float limitB = LimitB;
		if (inFront && x * x / (double)(limitA * limitA) + y * y / (double)(limitB * limitB) <= 1.0)
		{
			return true;
		}
		double num = (double)(limitA * limitB) / Math.Sqrt((double)(limitB * limitB) * x * x + (double)(limitA * limitA) * y * y);
		vector.MultiplyEqual((double)(float)num);
		return false;
	}

	private void SetRootItemState(bool bActive)
	{
		if (RootItem != null && RootItem.IsUIActiveSelf() != bActive)
		{
			RootItem.SetUIActive(bActive);
		}
	}
}
