using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Interaction;

public class InteractionSpotView : UiPanelBase
{
	private class ESpotViewDefine
	{
		public const int NormalSpot = 0;

		public const int QuestSpot = 1;

		public const int SpotProgressItem = 2;

		public const int SpotProgressSprite = 3;
	}

	private const float CENTER_Y = 62.5f;

	[StaticVariableRuleIgnore]
	private static readonly Vector2D center = Vector2D.Create(0.0, 62.5);

	protected Nullable RootActorRotation;

	private UUIItem? NormalSpotItem;

	private UUIItem? QuestSpotItem;

	private UUIItem? SpotProgressItem;

	private UUISprite? SpotProgressSprite;

	private bool IsSelect;

	private bool IsInEntityInteractRange;

	private bool IsTracking;

	private bool IsObstruct;

	private bool SuppressLongPressProgress;

	private LevelSequencePlayer? SeqPlayer;

	private bool? LastShowInner;

	private bool NeedAnimTransition;

	private bool InDestroyAnim;

	private string? DestroyAnimName;

	private Action? DestroyCallback;

	private Entity? OwnerEntity;

	private AActor? OwnerActor;

	private readonly Vector Offset = Vector.Create();

	protected readonly Vector2D ScreenPosition = Vector2D.Create();

	private readonly Vector2D LastScreenPosition = Vector2D.Create();

	private bool TickEnabled;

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
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		RootActorRotation = ((AActor)RootActor).K2_GetActorRotation();
		NormalSpotItem = GetItem(0);
		QuestSpotItem = GetItem(1);
		SpotProgressItem = GetItem(2);
		SpotProgressSprite = GetSprite(3);
		NormalSpotItem.SetUIActive(true);
		QuestSpotItem.SetUIActive(false);
		SpotProgressItem.SetUIActive(false);
		SeqPlayer = new LevelSequencePlayer(RootItem);
		SeqPlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		if (Info.Instance.IsMobileInputModel())
		{
			IsSelect = true;
		}
	}

	protected override void OnBeforeShow()
	{
		TickEnabled = true;
		OnAddEventListener();
	}

	protected override void OnBeforeHide()
	{
		TickEnabled = false;
		OnRemoveEventListener();
	}

	protected override void OnAfterShow()
	{
		UpdateInteractionSpotPerform();
	}

	protected void OnAddEventListener()
	{
		if (OwnerEntity != null && ((ObjectBase)OwnerEntity).Valid)
		{
			EventSystem.Instance.AddWithTarget<float>(OwnerEntity, EEventName.OnInteractionLongPressProgressChange, OnInteractionLongPressProgressChange);
		}
	}

	protected void OnRemoveEventListener()
	{
		if (OwnerEntity != null && ((ObjectBase)OwnerEntity).Valid)
		{
			EventSystem.Instance.RemoveWithTarget((object)OwnerEntity, EEventName.OnInteractionLongPressProgressChange, (Delegate)new Action<float>(OnInteractionLongPressProgressChange));
		}
	}

	public void DestroySelf(Action? callback)
	{
		TickEnabled = false;
		InDestroyAnim = true;
		DestroyCallback = callback;
		SeqPlayer?.StopCurrentSequence();
		if (SeqPlayer == null)
		{
			Destroy(DestroyCallback);
		}
		else if (LastShowInner == true)
		{
			DestroyAnimName = "SetOut";
			SeqPlayer.PlayLevelSequenceByName("SetOut");
		}
		else
		{
			DestroyAnimName = "NorOut";
			SeqPlayer.PlayLevelSequenceByName("NorOut");
		}
	}

	public void Update()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerActor == null || !TickEnabled || InDestroyAnim)
		{
			return;
		}
		TsCharacterController? characterController = Global.CharacterController;
		FTransformDouble val = OwnerActor.D_GetTransform();
		FVectorDouble val2 = Offset.ToUeVector(false);
		FVectorDouble val3 = val.TransformPositionNoScale(ref val2);
		FVector val4 = FVectorDouble.op_Implicit(ref val3);
		FVector2D val5 = new FVector2D();
		val2 = FVectorDouble.op_Implicit(ref val4);
		if (!UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val2, ref val5, false))
		{
			RootItem.SetUIActive(false);
			return;
		}
		RootItem.SetUIActive(true);
		ScreenPosition.Set((double)val5.X, (double)val5.Y);
		if (!LastScreenPosition.Equals(ScreenPosition, 1.0))
		{
			LastScreenPosition.DeepCopy(ScreenPosition);
			Vector2D val6 = Vector2D.Create((double)val5.X, (double)val5.Y);
			BattleUiModel instance = BattleUiModel.Instance;
			val6.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset).MultiplyEqual(Vector2D.Create(1.0, -1.0))
				.AdditionEqual(center);
			RootItem.SetAnchorOffset(val6.ToUeVector2D(false));
		}
	}

	public void SetOwnerEntity(Entity? entity)
	{
		OwnerEntity = entity;
	}

	public void SetOwnerActor(AActor? ownerActor)
	{
		OwnerActor = ownerActor;
	}

	public void SetIsSelect(bool isSelect)
	{
		if (!InDestroyAnim)
		{
			IsSelect = isSelect;
			UpdateInteractionSpotPerform();
		}
	}

	public void SetIsInEntityInteractRange(bool isInEntityInteractRange)
	{
		if (!InDestroyAnim)
		{
			IsInEntityInteractRange = isInEntityInteractRange;
			UpdateInteractionSpotPerform();
		}
	}

	public void SetIsTracking(bool isTracking)
	{
		if (!InDestroyAnim)
		{
			IsTracking = isTracking;
			UpdateInteractionSpotPerform();
		}
	}

	public void SetIsObstruct(bool isObstruct)
	{
		if (!InDestroyAnim)
		{
			IsObstruct = isObstruct;
			UpdateInteractionSpotPerform();
		}
	}

	public void SetOffset(Vector offset)
	{
		Offset.DeepCopy(offset);
	}

	public void SetSuppressLongPressProgress(bool suppress)
	{
		if (InDestroyAnim)
		{
			return;
		}
		SuppressLongPressProgress = suppress;
		if (suppress)
		{
			UUIItem? spotProgressItem = SpotProgressItem;
			if (spotProgressItem != null)
			{
				spotProgressItem.SetUIActive(false);
			}
		}
	}

	private void OnInteractionLongPressProgressChange(float progress)
	{
		if (SuppressLongPressProgress)
		{
			SpotProgressItem.SetUIActive(false);
		}
		else if (progress > 0f)
		{
			SpotProgressSprite.SetFillAmount(progress);
			SpotProgressItem.SetUIActive(true);
		}
		else
		{
			SpotProgressItem.SetUIActive(false);
		}
	}

	private void UpdateInteractionSpotPerform()
	{
		if (!InDestroyAnim)
		{
			bool flag = IsSelect && IsInEntityInteractRange;
			if (IsTracking)
			{
				NormalSpotItem.SetUIActive(false);
				QuestSpotItem.SetUIActive(true);
			}
			else
			{
				NormalSpotItem.SetUIActive(true);
				QuestSpotItem.SetUIActive(false);
			}
			if (LastShowInner != flag)
			{
				OnShowInnerChange(flag);
				LastShowInner = flag;
			}
			NormalSpotItem.SetAlpha(IsObstruct ? 0.3f : 1f);
			QuestSpotItem.SetAlpha(IsObstruct ? 0.3f : 1f);
			((UUIItem)SpotProgressSprite).SetAlpha(IsObstruct ? 0.3f : 1f);
		}
	}

	private void OnShowInnerChange(bool showInner)
	{
		if (InDestroyAnim)
		{
			return;
		}
		NeedAnimTransition = false;
		SeqPlayer?.StopCurrentSequence();
		if (!LastShowInner.HasValue)
		{
			if (!showInner)
			{
				SeqPlayer?.PlayLevelSequenceByName("Start");
				NeedAnimTransition = IsTracking;
			}
			else
			{
				SeqPlayer?.PlayLevelSequenceByName("Select");
			}
		}
		else if (LastShowInner == false)
		{
			SeqPlayer?.PlayLevelSequenceByName("Select");
		}
		else if (LastShowInner == true)
		{
			NeedAnimTransition = IsTracking;
			SeqPlayer?.PlayLevelSequenceByName("UnSelect");
		}
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (InDestroyAnim && DestroyAnimName == sequenceName)
		{
			Action destroyCallback = DestroyCallback;
			DestroyCallback = null;
			Destroy(destroyCallback);
		}
		else if (!InDestroyAnim && NeedAnimTransition)
		{
			NeedAnimTransition = false;
			switch (sequenceName)
			{
			case "NorOut":
				SeqPlayer?.PlayLevelSequenceByName("Select");
				break;
			case "Start":
			case "UnSelect":
				SeqPlayer?.PlayLevelSequenceByName("Loop");
				break;
			}
		}
	}
}
