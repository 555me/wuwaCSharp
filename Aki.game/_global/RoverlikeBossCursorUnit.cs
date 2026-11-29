using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoverlikeBossCursorUnit : HudUnitBase
{
	protected enum EState
	{
		Normal,
		Skill,
		FallDown
	}

	private static class EChildType
	{
		public const int DirectionArrow = 0;

		public const int BgLightItem = 1;

		public const int BgTex = 2;

		public const int DirectionArrowRed = 3;
	}

	private const float MAX_A = 1176f;

	private const float MARGIN_A = 1008f;

	private const float MAX_B = 712.5f;

	private const float MARGIN_B = 495f;

	private const float RAD_2_DEG = 180f / (float)Math.PI;

	protected UUIItem? DirectionArrow;

	protected UUIItem? DirectionArrowRed;

	protected FVector2D ScreenPositionRef;

	protected Vector2D ScreenPosition = Vector2D.Create();

	protected Vector2D LastScreenPosition = Vector2D.Create();

	protected readonly Vector2D PointTransport = new Vector2D(1.0, -1.0);

	protected bool InRange;

	protected Rotator TempRotator = Rotator.Create();

	protected float LimitA;

	protected float LimitB;

	protected bool TickEnabled;

	protected EntityHandle? EntityHandle;

	protected BaseActorComponent? ActorComp;

	protected BaseTagComponent? TagComp;

	protected readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	protected EState CurState;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		LimitA = Math.Min(1176f, (((uiRootItem != null) ? uiRootItem.GetWidth() : 0f) - 1008f) / 2f);
		LimitB = Math.Min(712.5f, (((uiRootItem != null) ? uiRootItem.GetHeight() : 0f) - 495f) / 2f);
		DirectionArrow = GetItem(0);
		DirectionArrowRed = GetItem(3);
	}

	protected override void OnBeforeShow()
	{
		TickEnabled = true;
	}

	protected override void OnBeforeHide()
	{
		TickEnabled = false;
	}

	public void Activate(EntityHandle entityHandle)
	{
		if (entityHandle == null || !entityHandle.Valid)
		{
			Deactivate();
			return;
		}
		EntityHandle = entityHandle;
		WorldEntity? entity = EntityHandle.Entity;
		ActorComp = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		WorldEntity? entity2 = EntityHandle.Entity;
		TagComp = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseTagComponent>() : null);
		AddEntityEvents();
		RefreshState();
		SetVisible(bVisible: true);
	}

	public void Deactivate()
	{
		RemoveEntityEvents();
		EntityHandle = null;
		ActorComp = null;
		SetVisible(bVisible: false);
	}

	public override void Tick(float deltaTime)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (TickEnabled && ActorComp != null)
		{
			EntityHandle? entityHandle = EntityHandle;
			if (entityHandle == null || !entityHandle.Valid)
			{
				Deactivate();
			}
			else
			{
				UpdateTargetPosition(ActorComp.ActorLocation);
			}
		}
	}

	public void UpdateTargetPosition(FVectorDouble targetPosition)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		bool flag = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref targetPosition, ref ScreenPositionRef, false);
		if (!flag)
		{
			Nullable cameraTransform = CameraModel.Instance.MainModel.CameraTransform;
			FTransformDouble value = cameraTransform.Value;
			FVectorDouble val = value.InverseTransformPositionNoScale(ref targetPosition);
			val.X = 0.0 - val.X;
			value = cameraTransform.Value;
			FVectorDouble val2 = value.TransformPositionNoScale(ref val);
			UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val2, ref ScreenPositionRef, false);
		}
		ScreenPosition.Set((double)ScreenPositionRef.X, (double)ScreenPositionRef.Y);
		if (!LastScreenPosition.Equals(ScreenPosition, 1.0))
		{
			LastScreenPosition.DeepCopy(ScreenPosition);
			BattleUiModel instance = BattleUiModel.Instance;
			ScreenPosition.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset).MultiplyEqual(PointTransport);
			InRange = ClampToEllipse(ScreenPosition, flag);
			RootItem.SetAnchorOffset(ScreenPosition.ToUeVector2D(false));
			if (!InRange)
			{
				TempRotator.Reset();
				TempRotator.Yaw = (float)(Math.Atan2(ScreenPosition.Y, ScreenPosition.X) * 57.2957763671875 - 90.0);
				FRotator val3 = TempRotator.ToUeRotator();
				DirectionArrow.SetUIRelativeRotation(ref val3);
				DirectionArrowRed.SetUIRelativeRotation(ref val3);
				SetUiActive(visibility: true);
			}
			else
			{
				SetUiActive(visibility: false);
			}
		}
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
		vector.MultiplyEqual(num);
		return false;
	}

	protected void AddEntityEvents()
	{
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"], OnTagRefresh);
	}

	protected void OnTagRefresh(int tagId, bool tagExist)
	{
		RefreshState();
	}

	protected void RefreshState(bool bForce = false)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		BaseTagComponent? tagComp = TagComp;
		num = ((tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"])) ? 1 : 0);
		if (CurState != (EState)num || bForce)
		{
			CurState = (EState)num;
			UUITexture texture = GetTexture(2);
			if (num == 1)
			{
				GetItem(1).SetUIActive(true);
				Nullable val = ((UUIItem)texture).changeColor;
				((UUIItem)texture).SetChangeColor(true, ref val);
				DirectionArrow.SetUIActive(false);
				DirectionArrowRed.SetUIActive(true);
			}
			else
			{
				GetItem(1).SetUIActive(false);
				Nullable val = ((UUIItem)texture).changeColor;
				((UUIItem)texture).SetChangeColor(false, ref val);
				DirectionArrow.SetUIActive(true);
				DirectionArrowRed.SetUIActive(false);
			}
		}
	}

	protected void RemoveEntityEvents()
	{
		ClearAllTagTask();
	}

	protected void ListenForTagAddOrRemoveChanged(int tagId, Action<int, bool> onTagChange)
	{
		BaseTagComponent tagComp = TagComp;
		if (tagComp != null)
		{
			ITagTask tagTask = tagComp.ListenForTagAddOrRemove(tagId, onTagChange.Invoke);
			if (tagTask != null)
			{
				TagTaskList.Add(tagTask);
			}
		}
	}

	protected void ClearAllTagTask()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
	}

	public RoverlikeBossCursorUnit()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
	}
}
