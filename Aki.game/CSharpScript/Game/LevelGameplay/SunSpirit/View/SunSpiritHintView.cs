using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritState;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Character.Role.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit.View;

public class SunSpiritHintView : UiPanelBase
{
	public enum EChildType
	{
		NormalTxtNum,
		DefaultBg,
		NotEnoughBgOverlay,
		NotEnoughTxtNum,
		EnoughBgOverlay,
		EnoughTxtNum
	}

	public const int MAX_DELTA_TIME = 200;

	public const float MIN_DELTA_OFFSET = 0.5f;

	public const int MAX_POS_OFFSET = 500;

	private UiSequencePlayer? SequencePlayer;

	private double RemainKeepVisibleTime;

	private readonly Vector2D TargetAnchorOffset = Vector2D.Create();

	private readonly Vector2D CurrentAnchorOffset = Vector2D.Create();

	private readonly Vector2D CurrentSpeed = Vector2D.Create();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.BindOnEndSequenceEvent(OnEndSequenceEvent);
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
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
		RemoveEvents();
	}

	private void AddEvents()
	{
		if (!EventSystem.Instance.Has(EEventName.OnSunSpiritOccupiedByPlayerChanged, OnSunSpiritOccupiedByPlayerChanged))
		{
			EventSystem.Instance.Add(EEventName.OnSunSpiritOccupiedByPlayerChanged, (Action)OnSunSpiritOccupiedByPlayerChanged);
		}
		if (!EventSystem.Instance.Has<SceneItemSunSpiritLauncherComponent, SceneItemSunSpiritLauncherComponent>(EEventName.OnSunSpiritLauncherWatchSelectedChanged, OnSunSpiritLauncherWatchSelectedChanged))
		{
			EventSystem.Instance.Add<SceneItemSunSpiritLauncherComponent, SceneItemSunSpiritLauncherComponent>(EEventName.OnSunSpiritLauncherWatchSelectedChanged, OnSunSpiritLauncherWatchSelectedChanged);
		}
	}

	private void RemoveEvents()
	{
		if (EventSystem.Instance.Has(EEventName.OnSunSpiritOccupiedByPlayerChanged, OnSunSpiritOccupiedByPlayerChanged))
		{
			EventSystem.Instance.Remove(EEventName.OnSunSpiritOccupiedByPlayerChanged, (Action)OnSunSpiritOccupiedByPlayerChanged);
		}
		if (EventSystem.Instance.Has<SceneItemSunSpiritLauncherComponent, SceneItemSunSpiritLauncherComponent>(EEventName.OnSunSpiritLauncherWatchSelectedChanged, OnSunSpiritLauncherWatchSelectedChanged))
		{
			EventSystem.Instance.Remove<SceneItemSunSpiritLauncherComponent, SceneItemSunSpiritLauncherComponent>(EEventName.OnSunSpiritLauncherWatchSelectedChanged, OnSunSpiritLauncherWatchSelectedChanged);
		}
	}

	public void Tick(float delta)
	{
		RemainKeepVisibleTime -= delta;
		CheckAndUpdateVisible();
		UpdateLocation(delta);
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

	private void CheckAndUpdateVisible()
	{
		if (RemainKeepVisibleTime <= 0.0)
		{
			RemainKeepVisibleTime = 0.0;
		}
		if (RemainKeepVisibleTime > 0.0 || GetWatchSelectedLauncherComp() != null)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem == null || !rootItem.IsUIActiveSelf())
			{
				ShowHintView();
				UpdateHint();
			}
		}
		else
		{
			UUIItem? rootItem2 = RootItem;
			if (rootItem2 != null && rootItem2.IsUIActiveSelf())
			{
				HideHintView();
			}
		}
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

	private void OnSunSpiritOccupiedByPlayerChanged()
	{
		double? num = SunSpiritModel.Instance?.GetSunSpiritConfig().CharacterHintUiShowDurationWhenUpdate;
		if (num.HasValue)
		{
			SetVisibleForDuration(num.Value * 1000.0);
		}
		UpdateHint();
	}

	private void OnSunSpiritLauncherWatchSelectedChanged(SceneItemSunSpiritLauncherComponent? oldSunSpiritLauncher, SceneItemSunSpiritLauncherComponent? newSunSpiritLauncher)
	{
		CheckAndUpdateVisible();
	}

	private void SetVisibleForDuration(double duration)
	{
		if (!(duration <= 0.0))
		{
			UUIItem? rootItem = RootItem;
			if (rootItem == null || !rootItem.IsUIActiveSelf())
			{
				ShowHintView();
			}
			RemainKeepVisibleTime = duration;
		}
	}

	private void UpdateHint()
	{
		int num = SunSpiritModel.Instance?.GetSunSpiritNumByPlayerIdAndAreaId(CreatureModel.Instance?.GetPlayerId() ?? 0, AreaModel.Instance?.GetCurrentAreaId() ?? 0, bIncludeParentAreas: true, (SunSpiritData sunSpiritData) => sunSpiritData.GetSunSpiritState() is SunSpiritOccupiedByPlayerState { IsFinished: false }) ?? 0;
		UpdateTxtNum(num);
		UpdateLocation(0f);
	}

	private void UpdateTxtNum(int num)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
	}

	private void UpdateLocation(float delta)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		Nullable val = ((baseCharacter != null) ? new Nullable(((AActor)baseCharacter).D_K2_GetActorLocation()) : ((Nullable)null));
		if (!val.HasValue)
		{
			return;
		}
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
		FVector2D val2 = default;
		FVectorDouble value = val.Value;
		if (!UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref value, ref val2, false))
		{
			return;
		}
		TargetAnchorOffset.FromUeVector2D((IVector2D)(object)val2);
		TargetAnchorOffset.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset);
		Vector2D targetAnchorOffset = TargetAnchorOffset;
		targetAnchorOffset.Y *= -1.0;
		TargetAnchorOffset.AdditionEqual(sunSpiritConfig.CharacterHintUiAnchorOffset);
		if (RootItem == null)
		{
			return;
		}
		if (Math.Abs(TargetAnchorOffset.X - CurrentAnchorOffset.X) > 500.0 || Math.Abs(TargetAnchorOffset.Y - CurrentAnchorOffset.Y) > 500.0)
		{
			CurrentAnchorOffset.X = TargetAnchorOffset.X;
			CurrentAnchorOffset.Y = TargetAnchorOffset.Y;
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAnchorOffset(CurrentAnchorOffset.ToUeVector2D(false));
			}
			return;
		}
		CurrentSpeed.X = GetSpeed(delta, TargetAnchorOffset.X, CurrentAnchorOffset.X, CurrentSpeed.X);
		CurrentSpeed.Y = GetSpeed(delta, TargetAnchorOffset.Y, CurrentAnchorOffset.Y, CurrentSpeed.Y);
		double num = CurrentSpeed.X * (double)delta;
		double num2 = CurrentSpeed.Y * (double)delta;
		if (!(Math.Abs(num) < 0.5) || !(Math.Abs(num2) < 0.5))
		{
			Vector2D currentAnchorOffset = CurrentAnchorOffset;
			currentAnchorOffset.X += num;
			Vector2D currentAnchorOffset2 = CurrentAnchorOffset;
			currentAnchorOffset2.Y += num2;
			UUIItem? rootItem2 = RootItem;
			if (rootItem2 != null)
			{
				rootItem2.SetAnchorOffset(CurrentAnchorOffset.ToUeVector2D(false));
			}
		}
	}

	private double GetSpeed(double delta, double target, double cur, double lastSpeed)
	{
		double num = target - cur;
		bool flag = false;
		if (num < 0.0)
		{
			num = 0.0 - num;
			flag = true;
		}
		if (num < 1.0)
		{
			return 0.0;
		}
		double num2 = 0.0;
		num2 = ((!(delta >= 200.0)) ? (num / 200.0) : (num / delta));
		if (flag)
		{
			num2 = 0.0 - num2;
		}
		return MathUtils.Instance.Lerp(lastSpeed, num2, 0.5);
	}
}
