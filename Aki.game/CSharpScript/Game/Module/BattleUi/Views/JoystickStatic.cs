using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class JoystickStatic : Joystick, IBattleUiCenterPanelOtherMovePanel
{
	private enum EChildType
	{
		AnimOnHover = 8,
		AnimNormal
	}

	private const float INIT_TARGET_VECTOR_Y = 200f;

	private List<ULGUIPlayTweenComponent>? AnimHoverItem;

	private List<ULGUIPlayTweenComponent>? AnimNormalItem;

	private int[]? TagIdVisible;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((8, typeof(UUIItem)));
		ComponentRegisterInfos.Add((9, typeof(UUIItem)));
	}

	protected override void OnAfterShow()
	{
		TagIdVisible = BattleUiModel.Instance.GetTagIdJoystickStaticVisible();
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null)
		{
			if (TagIdVisible == null)
			{
				return;
			}
			BaseTagComponent gameplayTagComponent = curRoleData.GameplayTagComponent;
			if (gameplayTagComponent != null)
			{
				if (gameplayTagComponent.HasAnyTag((IEnumerable<int>)TagIdVisible))
				{
					UUIItem? rootItem = RootItem;
					if (rootItem != null)
					{
						rootItem.SetUIActive(false);
					}
					curRoleData.MorphShowSpecialEnergyBar = true;
					return;
				}
				curRoleData.MorphShowSpecialEnergyBar = false;
				int[] tagIdVisible = TagIdVisible;
				foreach (int tagId in tagIdVisible)
				{
					gameplayTagComponent.AddTagAddOrRemoveListener(tagId, OnTagAddOrRemove);
				}
			}
			else
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "Initialize gamePlayTag 为空", default(ReadOnlySpan<(string, object)>));
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "Initialize roleData 为空", default(ReadOnlySpan<(string, object)>));
		}
	}

	public override void Initialize(object? param = null)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		base.Initialize(param);
		AnimHoverItem = new List<ULGUIPlayTweenComponent>();
		UUIItem? item = GetItem(8);
		object obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			obj = ((owner != null) ? owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
		}
		TArray<UActorComponent> val = (TArray<UActorComponent>)obj;
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			AnimHoverItem.Add((ULGUIPlayTweenComponent)val.Get(i));
		}
		AnimNormalItem = new List<ULGUIPlayTweenComponent>();
		UUIItem? item2 = GetItem(9);
		object obj2;
		if (item2 == null)
		{
			obj2 = null;
		}
		else
		{
			AActor owner2 = ((UActorComponent)item2).GetOwner();
			obj2 = ((owner2 != null) ? owner2.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
		}
		val = (TArray<UActorComponent>)obj2;
		num = val.Num();
		for (int j = 0; j < num; j++)
		{
			AnimNormalItem.Add((ULGUIPlayTweenComponent)val.Get(j));
		}
		TargetVector.Set(0.0, 200.0, 0.0);
		SetHandleOffset(TargetVector);
		SetInputAxis(TargetVector, inTouch: true);
		SetUiOnDrag(onDrag: false);
		IsDynamicJoystick = false;
	}

	protected override void OnHideBattleChildView()
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null)
		{
			curRoleData.MorphShowSpecialEnergyBar = true;
			if (TagIdVisible == null)
			{
				return;
			}
			BaseTagComponent gameplayTagComponent = curRoleData.GameplayTagComponent;
			if (gameplayTagComponent != null)
			{
				int[] tagIdVisible = TagIdVisible;
				foreach (int tagId in tagIdVisible)
				{
					gameplayTagComponent.RemoveTagAddOrRemoveListener(tagId, OnTagAddOrRemove);
				}
			}
			else
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "OnHideBattleChildView gamePlayTag 为空", default(ReadOnlySpan<(string, object)>));
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "OnHideBattleChildView roleData 为空", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void OnTagAddOrRemove(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
			if (curRoleData != null)
			{
				curRoleData.MorphShowSpecialEnergyBar = true;
			}
			else
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "OnTagAddOrRemove roleData 为空", default(ReadOnlySpan<(string, object)>));
			}
			EventSystem.Instance.Emit(EEventName.BattleUiEnergyBarVisible, p1: true);
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
		}
	}

	public override void OnDynamicChanged(bool isDynamic)
	{
	}

	protected override void OnWalk()
	{
		if (CurrentJoystickType != EJoystickType.Walk)
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "控制角色行走", default(ReadOnlySpan<(string, object)>));
			}
			SetUiOnDrag(onDrag: true);
			CurrentJoystickType = EJoystickType.Walk;
		}
	}

	protected override void OnRun()
	{
		if (CurrentJoystickType != EJoystickType.Run)
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "控制角色奔跑", default(ReadOnlySpan<(string, object)>));
			}
			SetUiOnDrag(onDrag: true);
			CurrentJoystickType = EJoystickType.Run;
		}
	}

	protected override void OnStand()
	{
		if (CurrentJoystickType != EJoystickType.Stand)
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "松开摇杆时控制角色站立", default(ReadOnlySpan<(string, object)>));
			}
			if (CurrentJoystickType != EJoystickType.StandInTouch)
			{
				SetUiOnDrag(onDrag: false);
			}
			CurrentJoystickType = EJoystickType.Stand;
		}
	}

	protected override void OnStandInTouch()
	{
		if (CurrentJoystickType != EJoystickType.StandInTouch)
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "按下摇杆时控制角色站立", default(ReadOnlySpan<(string, object)>));
			}
			if (CurrentJoystickType != EJoystickType.Stand)
			{
				SetUiOnDrag(onDrag: false);
			}
			CurrentJoystickType = EJoystickType.StandInTouch;
		}
	}

	protected void SetUiOnDrag(bool onDrag)
	{
		if (onDrag)
		{
			foreach (ULGUIPlayTweenComponent item in AnimNormalItem)
			{
				item.Stop();
			}
			{
				foreach (ULGUIPlayTweenComponent item2 in AnimHoverItem)
				{
					item2.Play();
				}
				return;
			}
		}
		foreach (ULGUIPlayTweenComponent item3 in AnimHoverItem)
		{
			item3.Stop();
		}
		foreach (ULGUIPlayTweenComponent item4 in AnimNormalItem)
		{
			item4.Play();
		}
	}

	protected override void SetHandleOffset(Vector targetVector)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable rotatorMoveArrow = GetRotatorMoveArrow(targetVector);
		if (rotatorMoveArrow.HasValue)
		{
			UUISprite? walkBgItem = WalkBgItem;
			FRotator value = rotatorMoveArrow.Value;
			((UUIItem)walkBgItem).SetUIRelativeRotation(ref value);
		}
	}

	public override void SetVisible(EBattleUiVisibleReason visibleReason, bool bVisible)
	{
		JoystickVisible = bVisible;
	}

	protected override void UpdateJoystickVisible()
	{
	}
}
