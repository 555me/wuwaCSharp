using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SceneItemDurabilityStatePanel : BattleChildViewPanel
{
	private enum EChildComponentType
	{
		NameText,
		BarSprite,
		BarBufferCanvas,
		BarBufferSprite,
		Light,
		AnimSmallHit,
		AnimBigHit
	}

	private class SceneItemDurabilityStateInfo
	{
		public required int Durability;

		public required int MaxDurability;

		public required string TidName;
	}

	private const int SHOW_VIEW_ANIM_TIME = 667;

	private const int CLOSE_VIEW_ANIM_TIME = 167;

	private readonly Dictionary<int, SceneItemDurabilityStateInfo> CandidateMap = new Dictionary<int, SceneItemDurabilityStateInfo>();

	private int CurrentEntityId = -1;

	private readonly HpBufferStateMachine DurabilityStateMachine = new HpBufferStateMachine();

	private float CurrentPercent = 1f;

	private int MaxDurability;

	private float DurabilityParentWidth;

	private bool IsPlayingDurabilityBarAnim;

	private float HitLargePercent;

	private ULGUIPlayTweenComponent? DurabilityLightTweenComponent;

	private LevelSequencePlayer? SequencePlayer;

	private VisibleAnimMachine? VisibleMachine;

	private readonly Dictionary<int, List<ULGUIPlayTweenComponent>> TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void InitializeTemp()
	{
		HitLargePercent = (float)ConfigCommonParamById.GetIntConfig("HitLargeBufferPercent").Value / 10000f;
		InitDurabilityParentWidth();
		InitDurabilityLightTween();
		InitTweenAnim(5);
		InitTweenAnim(6);
		SequencePlayer = new LevelSequencePlayer(RootItem);
		VisibleMachine = new VisibleAnimMachine();
		VisibleMachine.InitCallback(OnRealVisibleChanged, OnPlayVisibleAnim, OnStopVisibleAnim);
		VisibleMachine.InitVisible(value: false);
	}

	public override void Reset()
	{
		CandidateMap.Clear();
		CurrentEntityId = -1;
		StopBarLerpAnimation();
		StopDurabilityLight();
		VisibleMachine?.Reset();
		VisibleMachine = null;
		SequencePlayer?.Clear();
		SequencePlayer = null;
		base.Reset();
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add<EntityHandle, int, int>(EEventName.OnAnySceneItemDurabilityChange, OnAnySceneItemDurabilityChange);
		EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, OnLanguageChange);
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Add<Entity>(EEventName.OnSceneItemDurabilityEmpty, OnSceneItemDurabilityEmpty);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnAnySceneItemDurabilityChange, (Delegate)new Action<EntityHandle, int, int>(OnAnySceneItemDurabilityChange));
		EventSystem.Instance.Remove(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(OnLanguageChange));
		EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		EventSystem.Instance.Remove(EEventName.OnSceneItemDurabilityEmpty, (Delegate)new Action<Entity>(OnSceneItemDurabilityEmpty));
	}

	public void OnEnableSceneItemDurabilityUI(int entityId, bool enable, int? durability, int? maxDurability, string? tidName)
	{
		if (enable)
		{
			RegisterEntity(entityId, durability.Value, maxDurability.Value, tidName);
		}
		else
		{
			UnregisterEntity(entityId);
		}
	}

	private void RegisterEntity(int entityId, int durability, int maxDurability, string tidName)
	{
		CandidateMap[entityId] = new SceneItemDurabilityStateInfo
		{
			Durability = durability,
			MaxDurability = maxDurability,
			TidName = tidName
		};
		if (CurrentEntityId == -1)
		{
			ActivateDurabilityView(entityId);
		}
	}

	private void UnregisterEntity(int entityId)
	{
		CandidateMap.Remove(entityId);
		if (entityId == CurrentEntityId)
		{
			if (CandidateMap.Count > 0)
			{
				Dictionary<int, SceneItemDurabilityStateInfo>.KeyCollection.Enumerator enumerator = CandidateMap.Keys.GetEnumerator();
				enumerator.MoveNext();
				int current = enumerator.Current;
				SwitchToEntity(current);
			}
			else
			{
				DeactivateDurabilityView();
			}
		}
	}

	private void OnAnySceneItemDurabilityChange(EntityHandle entityHandle, int newDurability, int _curDurability)
	{
		int id = entityHandle.Id;
		if (CandidateMap.ContainsKey(id))
		{
			CandidateMap[id].Durability = newDurability;
			if (id != CurrentEntityId)
			{
				SwitchToEntity(id);
			}
			else
			{
				UpdateDurabilityBar(newDurability);
			}
		}
	}

	private void OnRemoveEntity(ERemoveEntityType _removeType, EntityHandle handle)
	{
		if (handle != null && handle.Valid)
		{
			int id = handle.Id;
			if (CandidateMap.ContainsKey(id))
			{
				UnregisterEntity(id);
			}
		}
	}

	private void OnSceneItemDurabilityEmpty(Entity entity)
	{
		int id = ((ObjectBase)entity).Id;
		if (CandidateMap.ContainsKey(id))
		{
			UnregisterEntity(id);
		}
	}

	private void ActivateDurabilityView(int entityId)
	{
		if (CandidateMap.TryGetValue(entityId, out SceneItemDurabilityStateInfo value))
		{
			CurrentEntityId = entityId;
			MaxDurability = value.MaxDurability;
			CurrentPercent = ((value.MaxDurability > 0) ? ((float)value.Durability / (float)value.MaxDurability) : 0f);
			SetDurabilityBarPercent(CurrentPercent);
			StopBarLerpAnimation();
			RefreshName(value.TidName);
			ShowBattleChildViewPanel();
			VisibleMachine.SetVisible(value: true, 667f);
		}
	}

	private void DeactivateDurabilityView()
	{
		CurrentEntityId = -1;
		StopBarLerpAnimation();
		StopDurabilityLight();
		VisibleMachine.SetVisible(value: false, 167f);
	}

	private void SwitchToEntity(int entityId)
	{
		StopBarLerpAnimation();
		StopDurabilityLight();
		ActivateDurabilityView(entityId);
	}

	private void UpdateDurabilityBar(int newDurability)
	{
		float currentPercent = CurrentPercent;
		CurrentPercent = ((MaxDurability > 0) ? ((float)newDurability / (float)MaxDurability) : 0f);
		SetDurabilityBarPercent(CurrentPercent);
		if (CurrentPercent < currentPercent)
		{
			PlayBarAnimation(CurrentPercent, currentPercent);
		}
	}

	private void SetDurabilityBarPercent(float percent)
	{
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			sprite.SetFillAmount(percent);
		}
	}

	private void PlayBarAnimation(float durabilityPercent, float oldPercent)
	{
		bool flag = DurabilityStateMachine.IsOriginState();
		DurabilityStateMachine.GetHit(durabilityPercent, oldPercent);
		if (flag && !DurabilityStateMachine.IsOriginState())
		{
			SetBarBufferPercent(oldPercent, oldPercent);
		}
		IsPlayingDurabilityBarAnim = true;
		if (oldPercent - durabilityPercent < HitLargePercent)
		{
			PlayTweenAnim(5);
			return;
		}
		PlayTweenAnim(6);
		PlayDurabilityLight();
	}

	private void SetBarBufferPercent(float pctBuffer, float pctReal)
	{
		float num = DurabilityParentWidth * pctReal;
		float num2 = DurabilityParentWidth * pctBuffer;
		float num3 = num2 - num;
		float num4 = num2 - (DurabilityParentWidth + num3) / 2f;
		UUIItem? item = GetItem(2);
		item.SetAnchorOffsetX(num4);
		item.SetWidth(num3);
		item.SetUIActive(true);
		((UUIItem)GetSprite(3)).SetAnchorOffsetX(0f - num4);
	}

	private void StopBarLerpAnimation()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		DurabilityStateMachine.Reset();
		IsPlayingDurabilityBarAnim = false;
	}

	private void InitDurabilityLightTween()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(4);
		if (item != null)
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
			DurabilityLightTweenComponent = (ULGUIPlayTweenComponent?)(object)((obj is ULGUIPlayTweenComponent) ? obj : null);
		}
	}

	private void PlayDurabilityLight()
	{
		UUIItem item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(true);
			ULGUIPlayTweenComponent? durabilityLightTweenComponent = DurabilityLightTweenComponent;
			if (durabilityLightTweenComponent != null)
			{
				durabilityLightTweenComponent.Play();
			}
		}
	}

	private void StopDurabilityLight()
	{
		UUIItem item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
			ULGUIPlayTweenComponent? durabilityLightTweenComponent = DurabilityLightTweenComponent;
			if (durabilityLightTweenComponent != null)
			{
				durabilityLightTweenComponent.Stop();
			}
		}
	}

	private void InitDurabilityParentWidth()
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			UUIItem parentAsUIItem = item.GetParentAsUIItem();
			if (parentAsUIItem != null)
			{
				DurabilityParentWidth = parentAsUIItem.GetWidth();
			}
		}
	}

	private void OnRealVisibleChanged(bool visible)
	{
		if (!visible)
		{
			HideBattleChildViewPanel();
		}
	}

	private void OnPlayVisibleAnim(bool visible)
	{
		if (visible)
		{
			SequencePlayer.PlaySequencePurely("ShowView");
		}
		else
		{
			SequencePlayer.PlaySequencePurely("CloseView");
		}
	}

	private void OnStopVisibleAnim(bool _visible)
	{
		SequencePlayer.StopCurrentSequence();
	}

	private void RefreshName(string tidName)
	{
		UUIText text = GetText(0);
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(tidName);
		if (text != null)
		{
			text.SetText(configTextByKey, true);
		}
	}

	private void OnLanguageChange(string _oldLang, string _newLang)
	{
		if (CurrentEntityId != -1 && CandidateMap.TryGetValue(CurrentEntityId, out SceneItemDurabilityStateInfo value))
		{
			RefreshName(value.TidName);
		}
	}

	private void InitTweenAnim(int componentType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		TArray<UActorComponent> val = ((UActorComponent)GetItem(componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>(val.Count);
		Enumerator<UActorComponent> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				UActorComponent current = enumerator.Current;
				list.Add((ULGUIPlayTweenComponent)current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		TweenAnimMap[componentType] = list;
	}

	private void PlayTweenAnim(int componentType)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Play();
		}
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		if (CurrentEntityId != -1 && IsPlayingDurabilityBarAnim)
		{
			float num = DurabilityStateMachine.UpdatePercent(delta);
			if (num < 0f)
			{
				StopBarLerpAnimation();
			}
			else if (num <= 1f)
			{
				SetBarBufferPercent(num, CurrentPercent);
			}
		}
	}
}
