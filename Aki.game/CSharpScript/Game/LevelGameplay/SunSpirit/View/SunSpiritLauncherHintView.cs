using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Character.Role.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit.View;

public class SunSpiritLauncherHintView : UiPanelBase
{
	private SceneItemSunSpiritLauncherComponent? TargetLauncherComp;

	private SceneItemSunSpiritGearComponent? TargetGearComp;

	private UiSequencePlayer? SequencePlayer;

	private readonly Vector2D TargetAnchorOffset = Vector2D.Create();

	private readonly Vector2D CurrentAnchorOffset = Vector2D.Create();

	private readonly Vector TmpVector = Vector.Create();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.BindOnEndSequenceEvent(OnEndSequenceEvent);
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIText? text3 = GetText(5);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(false);
		}
		SetUiActive(visibility: false);
		AddEvents();
	}

	protected override void OnBeforeDestroy()
	{
		ClearTargetLauncherComp();
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		RemoveEvents();
	}

	private void AddEvents()
	{
		if (!EventSystem.Instance.Has<SceneItemSunSpiritLauncherComponent, SceneItemSunSpiritLauncherComponent>(EEventName.OnSunSpiritLauncherWatchSelectedChanged, OnSunSpiritLauncherWatchSelectedChanged))
		{
			EventSystem.Instance.Add<SceneItemSunSpiritLauncherComponent, SceneItemSunSpiritLauncherComponent>(EEventName.OnSunSpiritLauncherWatchSelectedChanged, OnSunSpiritLauncherWatchSelectedChanged);
		}
		ChangeTargetLauncherComp(GetWatchSelectedLauncherComp());
	}

	private void RemoveEvents()
	{
		if (EventSystem.Instance.Has<SceneItemSunSpiritLauncherComponent, SceneItemSunSpiritLauncherComponent>(EEventName.OnSunSpiritLauncherWatchSelectedChanged, OnSunSpiritLauncherWatchSelectedChanged))
		{
			EventSystem.Instance.Remove<SceneItemSunSpiritLauncherComponent, SceneItemSunSpiritLauncherComponent>(EEventName.OnSunSpiritLauncherWatchSelectedChanged, OnSunSpiritLauncherWatchSelectedChanged);
		}
	}

	public void Tick(double delta)
	{
		CheckAndUpdateVisible();
		UpdateLocation(delta);
	}

	private void OnSunSpiritLauncherWatchSelectedChanged(SceneItemSunSpiritLauncherComponent? oldSunSpiritLauncher, SceneItemSunSpiritLauncherComponent? newSunSpiritLauncher)
	{
		ChangeTargetLauncherComp(GetWatchSelectedLauncherComp());
	}

	private void ShowHintView()
	{
		SetUiActive(visibility: true);
		if (SequencePlayer == null)
		{
			OnEndSequenceEvent("Start");
		}
		else if (SequencePlayer.IsSequenceFinish("Start"))
		{
			SequencePlayer.PlaySequence("Start");
		}
	}

	private void HideHintView()
	{
		if (SequencePlayer == null)
		{
			OnEndSequenceEvent("Close");
		}
		else if (SequencePlayer.IsSequenceFinish("Close"))
		{
			ToggleLoopSequence(bEnable: false);
			SequencePlayer.PlaySequence("Close");
		}
	}

	private void ToggleLoopSequence(bool bEnable)
	{
		if (SequencePlayer == null)
		{
			return;
		}
		if (SequencePlayer.IsSequenceFinish("Loop"))
		{
			if (bEnable)
			{
				SequencePlayer.PlaySequence("Loop");
			}
		}
		else if (!bEnable)
		{
			SequencePlayer.StopSequenceByKey("Loop");
		}
	}

	private void OnEndSequenceEvent(string seqName)
	{
		if (seqName == "Start")
		{
			ToggleLoopSequence(bEnable: true);
		}
		else if (seqName == "Close")
		{
			SetUiActive(visibility: false);
		}
	}

	private void OnSunSpiritOccupiedByGearChanged()
	{
		UpdateHint();
	}

	private void OnSunSpiritOccupiedByPlayerChanged()
	{
		UpdateHint();
	}

	private SceneItemSunSpiritLauncherComponent? GetWatchSelectedLauncherComp()
	{
		Entity val = Global.BaseCharacter?.GetEntityNoBlueprint();
		if (val == null || !((ObjectBase)val).Valid)
		{
			return null;
		}
		if (val == null)
		{
			return null;
		}
		return val.GetComponent<RoleSceneInteractComponent>()?.GetSunSpiritLauncherUiTarget();
	}

	private void ChangeTargetLauncherComp(SceneItemSunSpiritLauncherComponent? newSunSpiritLauncher)
	{
		if (newSunSpiritLauncher != TargetLauncherComp)
		{
			ClearTargetLauncherComp();
			if (newSunSpiritLauncher != null)
			{
				SetupTargetLauncherComp(newSunSpiritLauncher);
			}
			CheckAndUpdateVisible();
			UpdateHint();
		}
	}

	private void ClearTargetLauncherComp()
	{
		if (TargetGearComp != null && EventSystem.Instance.HasWithTarget(((EntityComponent)TargetGearComp).Entity, EEventName.OnSunSpiritOccupiedByGearChanged, OnSunSpiritOccupiedByGearChanged))
		{
			EventSystem.Instance.RemoveWithTargetUseKey(this, ((EntityComponent)TargetGearComp).Entity, EEventName.OnSunSpiritOccupiedByGearChanged, new Action(OnSunSpiritOccupiedByGearChanged));
		}
		if (EventSystem.Instance.Has(EEventName.OnSunSpiritOccupiedByPlayerChanged, OnSunSpiritOccupiedByPlayerChanged))
		{
			EventSystem.Instance.Remove(EEventName.OnSunSpiritOccupiedByPlayerChanged, (Action)OnSunSpiritOccupiedByPlayerChanged);
		}
		TargetLauncherComp = null;
		TargetGearComp = null;
	}

	private void SetupTargetLauncherComp(SceneItemSunSpiritLauncherComponent newSunSpiritLauncher)
	{
		if (newSunSpiritLauncher != null && newSunSpiritLauncher.GetTargetGear() != null)
		{
			TargetLauncherComp = newSunSpiritLauncher;
			TargetGearComp = newSunSpiritLauncher.GetTargetGear();
			if (!EventSystem.Instance.HasWithTarget(((EntityComponent)TargetGearComp).Entity, EEventName.OnSunSpiritOccupiedByGearChanged, OnSunSpiritOccupiedByGearChanged))
			{
				EventSystem.Instance.AddWithTargetUseHoldKey(this, ((EntityComponent)TargetGearComp).Entity, EEventName.OnSunSpiritOccupiedByGearChanged, OnSunSpiritOccupiedByGearChanged);
			}
			if (!EventSystem.Instance.Has(EEventName.OnSunSpiritOccupiedByPlayerChanged, OnSunSpiritOccupiedByPlayerChanged))
			{
				EventSystem.Instance.Add(EEventName.OnSunSpiritOccupiedByPlayerChanged, (Action)OnSunSpiritOccupiedByPlayerChanged);
			}
		}
	}

	private void CheckAndUpdateVisible()
	{
		if (TargetLauncherComp != null)
		{
			if (RootItem != null && !RootItem.IsUIActiveSelf())
			{
				ShowHintView();
				UpdateHint();
			}
		}
		else
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null && rootItem.IsUIActiveSelf())
			{
				HideHintView();
			}
		}
	}

	private void SwitchToEnough()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
	}

	private void SwitchToNotEnough()
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
	}

	private void UpdateHint()
	{
		if (TargetLauncherComp != null)
		{
			int numOfNeededSunSpirit = TargetLauncherComp.GetNumOfNeededSunSpirit();
			int numOfSunSpiritRelatedToLauncher = TargetLauncherComp.GetNumOfSunSpiritRelatedToLauncher(bIncludeSunSpiritOccupiedByTargetGear: true, bIncludeSunSpiritOccupiedByPlayer: true, bIncludeSunSpiritFlyingFromPlayerToTargetGear: true, bIncludeSunSpiritFlyingFromTargetGearToPlayer: true);
			if (numOfNeededSunSpirit > numOfSunSpiritRelatedToLauncher)
			{
				SwitchToNotEnough();
			}
			else
			{
				SwitchToEnough();
			}
			UpdateTxtNum(numOfNeededSunSpirit);
			UpdateLocation(0.0);
		}
	}

	private void UpdateTxtNum(int num)
	{
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(num.ToString(), true);
		}
	}

	private void UpdateLocation(double delta)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		SceneItemSunSpiritLauncherComponent? targetLauncherComp = TargetLauncherComp;
		if (targetLauncherComp == null || !targetLauncherComp.GetHintViewLocation(TmpVector))
		{
			return;
		}
		Vector tmpVector = TmpVector;
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return;
		}
		BattleUiModel instance = BattleUiModel.Instance;
		if (instance == null)
		{
			return;
		}
		SunSpiritConfig sunSpiritConfig = SunSpiritModel.Instance?.GetSunSpiritConfig();
		if (sunSpiritConfig == null)
		{
			return;
		}
		FVector2D val = default;
		FVectorDouble val2 = tmpVector.ToUeVector(false);
		if (!UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val2, ref val, false))
		{
			return;
		}
		TargetAnchorOffset.FromUeVector2D((IVector2D)(object)val);
		TargetAnchorOffset.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset);
		Vector2D targetAnchorOffset = TargetAnchorOffset;
		targetAnchorOffset.Y *= -1.0;
		TargetAnchorOffset.AdditionEqual(sunSpiritConfig.LauncherHintUiAnchorOffset);
		if (RootItem == null)
		{
			return;
		}
		CurrentAnchorOffset.FromUeVector2D((IVector2D)(object)RootItem.GetAnchorOffset());
		double num = TargetAnchorOffset.X - CurrentAnchorOffset.X;
		double num2 = TargetAnchorOffset.Y - CurrentAnchorOffset.Y;
		if (!(Math.Abs(num) < 0.5) || !(Math.Abs(num2) < 0.5))
		{
			if (delta != 0.0 && !sunSpiritConfig.LauncherHintUiPosLerpSpeed.IsNearlyZero(9.999999747378752E-05) && Math.Abs(num) <= 500.0 && Math.Abs(num2) <= 500.0)
			{
				double num3 = sunSpiritConfig.LauncherHintUiPosLerpSpeed.X * 1000.0;
				double num4 = sunSpiritConfig.LauncherHintUiPosLerpSpeed.Y * 1000.0;
				double num5 = ((delta > 200.0) ? 200.0 : delta);
				double num6 = MathUtils.Instance.Clamp(Math.Abs(num3 * num5 / num), 0.0, 1.0);
				double num7 = MathUtils.Instance.Clamp(Math.Abs(num4 * num5 / num2), 0.0, 1.0);
				CurrentAnchorOffset.X = MathUtils.Instance.Lerp(CurrentAnchorOffset.X, TargetAnchorOffset.X, num6);
				CurrentAnchorOffset.Y = MathUtils.Instance.Lerp(CurrentAnchorOffset.Y, TargetAnchorOffset.Y, num7);
			}
			else
			{
				CurrentAnchorOffset.DeepCopy(TargetAnchorOffset);
			}
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAnchorOffset(CurrentAnchorOffset.ToUeVector2D(false));
			}
		}
	}
}
