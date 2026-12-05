using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class AlterMarksView : BattleChildView
{
	private enum EOperationType
	{
		Add,
		Delete
	}

	private class WaitOperationUnit
	{
		public EOperationType Type;

		public Vector? OriginPosition;

		public AActor? TrackActor;
	}

	[StaticVariableRuleIgnore]
	private static readonly Stat ListenTagStat = Stat.Create("[AlterMarksView]ListenTag", "", "");

	private readonly Dictionary<int, AlterMark> AlterMarks = new Dictionary<int, AlterMark>();

	private readonly Dictionary<int, AlterTipMark> AlterTipMarks = new Dictionary<int, AlterTipMark>();

	private readonly Dictionary<int, StalkAlertMark> StalkAlertMarks = new Dictionary<int, StalkAlertMark>();

	private readonly Dictionary<int, EavesdropMark> EavesdropMarks = new Dictionary<int, EavesdropMark>();

	private readonly Dictionary<int, WaitOperationUnit> WaitOperationMarks = new Dictionary<int, WaitOperationUnit>();

	private bool IsCountdown;

	private long EndTimeStamp;

	private double CountdownTime;

	private double CurTimeStamp;

	private UUIItem? MaskItem;

	private AlterTime? TimeItem;

	private ITagTask? ListenTagTask;

	private EntityHandle? CurPlayerEntity;

	private bool IsBindMarkEvent;

	public override void Initialize(object? param = null)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		base.Initialize(param);
		BindMarksEvents();
		BindStalkEvents();
		BindEavesdropEvents();
		ProcessPendingMarkInfo();
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRole);
		EventSystem.Instance.Add<bool, long>(EEventName.OnSneakFoundChange, OnFoundStateChange);
		EventSystem.Instance.Add(EEventName.SneakStart, (Action)OnSneakStart);
		EventSystem.Instance.Add(EEventName.SneakEnd, (Action)OnSneakEnd);
		AlertMarkModel.Instance.AlertMarkInit = true;
		if (ConfigCommonParamById.GetBoolConfig("ShowSneakMask") == true)
		{
			UUIItem layerRootUiItem = UiLayer.Instance.GetLayerRootUiItem(ELayerType.HUD);
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<AActor>(LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_Sneakzhezhao", layerRootUiItem, null, (EResourceLoadPriority)100), (Action<AActor>)((AActor actor) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				if (actor != null)
				{
					UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					MaskItem = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
					UUIItem? maskItem = MaskItem;
					if (maskItem != null)
					{
						maskItem.SetHierarchyIndex(0);
					}
					UUIItem? maskItem2 = MaskItem;
					if (maskItem2 != null)
					{
						maskItem2.SetUIActive(false);
					}
				}
			})));
		}
		TimeItem = new AlterTime();
		UniTaskExtensions.Forget(TimeItem.CreateByResourceIdAsync("UiItem_Sneakshijian", RootItem));
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		UpdateListenTagTask(curRoleData);
		SetActive(visibility: false);
	}

	private void UpdateListenTagTask(BattleUiRoleData? roleData)
	{
		ListenTagTask?.EndTask();
		BaseTagComponent baseTagComponent = roleData?.GameplayTagComponent;
		if (baseTagComponent == null)
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)32, "获取当前角色BaseTagComponent失败", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ListenTagTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.潜行状态"], OnTagChange, ListenTagStat);
		}
	}

	public override void Reset()
	{
		base.Reset();
		UnbindMarksEvents();
		UnbindStalkEvents();
		UnbindEavesdropEvents();
		EventSystem.Instance.Remove(EEventName.BattleUiCurRoleDataChanged, (Delegate)new Action<int, int>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.OnSneakFoundChange, (Delegate)new Action<bool, long>(OnFoundStateChange));
		EventSystem.Instance.Remove(EEventName.SneakStart, (Action)OnSneakStart);
		EventSystem.Instance.Remove(EEventName.SneakEnd, (Action)OnSneakEnd);
		if (EventSystem.Instance.Has(EEventName.OnChildQuestNodeFinish, OnFinish))
		{
			EventSystem.Instance.Remove(EEventName.OnChildQuestNodeFinish, (Action)OnFinish);
		}
		if (CurPlayerEntity != null)
		{
			EventSystem.Instance.RemoveWithTarget((object)CurPlayerEntity.Entity, EEventName.AiHateAddOrRemove, (Delegate)new Action<bool, AiController>(OnAiHateChanged));
			CurPlayerEntity = null;
		}
		foreach (AlterMark value in AlterMarks.Values)
		{
			value.Destroy();
		}
		AlterMarks.Clear();
		foreach (StalkAlertMark value2 in StalkAlertMarks.Values)
		{
			value2.Destroy();
		}
		StalkAlertMarks.Clear();
	}

	public void Update(float delta)
	{
		UpdateAddMark();
		foreach (AlterMark value in AlterMarks.Values)
		{
			value.Update();
		}
		foreach (AlterTipMark value2 in AlterTipMarks.Values)
		{
			value2.Update();
		}
		foreach (EavesdropMark value3 in EavesdropMarks.Values)
		{
			value3.Update();
		}
		foreach (StalkAlertMark value4 in StalkAlertMarks.Values)
		{
			if (value4.CheckShowUiCondition())
			{
				value4.Update();
			}
		}
		if (IsCountdown)
		{
			CurTimeStamp = TimeUtil.Instance.GetServerTimeStamp() / (double)TimeUtil.Instance.InverseMillisecond;
			CountdownTime = ((double)EndTimeStamp - CurTimeStamp) * (double)TimeUtil.Instance.InverseMillisecond;
			if (CountdownTime < 0.0)
			{
				HideCountdown();
			}
			else
			{
				TimeItem.SetCountdownText(CountdownTime);
			}
		}
	}

	private void UpdateAddMark()
	{
		foreach (var (num2, waitOperationUnit2) in WaitOperationMarks)
		{
			if (waitOperationUnit2.Type == EOperationType.Add)
			{
				AlterMark value = new AlterMark(RootItem, waitOperationUnit2.OriginPosition ?? Vector.Create(), waitOperationUnit2.TrackActor);
				AlterMarks[num2] = value;
				AddStalkAlertMark(num2, waitOperationUnit2.TrackActor);
				continue;
			}
			if (AlterMarks.Remove(num2, out AlterMark value2))
			{
				value2.Destroy();
			}
			RemoveStalkAlertMark(num2);
		}
		WaitOperationMarks.Clear();
	}

	private void AddMark(int id, Vector originPosition, AActor trackActor)
	{
		if (AlterMarks.ContainsKey(id))
		{
			return;
		}
		if (WaitOperationMarks.TryGetValue(id, out WaitOperationUnit value))
		{
			if (value.Type == EOperationType.Delete)
			{
				WaitOperationMarks.Remove(id);
			}
		}
		else
		{
			WaitOperationMarks[id] = new WaitOperationUnit
			{
				Type = EOperationType.Add,
				OriginPosition = originPosition,
				TrackActor = trackActor
			};
		}
	}

	private void RemoveMark(int id)
	{
		bool flag = AlterMarks.ContainsKey(id);
		bool flag2 = WaitOperationMarks.ContainsKey(id);
		if (flag || flag2)
		{
			if (flag2)
			{
				WaitOperationMarks.Remove(id);
			}
			else if (flag)
			{
				WaitOperationMarks[id] = new WaitOperationUnit
				{
					Type = EOperationType.Delete,
					OriginPosition = null,
					TrackActor = null
				};
			}
		}
	}

	private void AddStalkAlertMark(int id, AActor trackActor)
	{
		if (!StalkAlertMarks.ContainsKey(id))
		{
			StalkAlertMark stalkAlertMark = new StalkAlertMark(RootItem, trackActor);
			stalkAlertMark.InitEntityId(id);
			if (StalkAlertMarks.Count == 0)
			{
				SetActive(visibility: true);
			}
			StalkAlertMarks[id] = stalkAlertMark;
		}
	}

	private void RemoveStalkAlertMark(int id)
	{
		if (StalkAlertMarks.TryGetValue(id, out StalkAlertMark value))
		{
			value.Destroy();
			StalkAlertMarks.Remove(id);
			if (StalkAlertMarks.Count == 0 && !SneakController.Instance.IsSneaking)
			{
				SetActive(visibility: false);
			}
		}
	}

	private void AddEavesdropMark(int id, AActor trackActor, float showDist)
	{
		if (!EavesdropMarks.ContainsKey(id))
		{
			EavesdropMark eavesdropMark = new EavesdropMark(trackActor, id);
			eavesdropMark.Initialize(UiLayer.Instance.WorldSpaceUiRootItem, showDist);
			EavesdropMarks[id] = eavesdropMark;
		}
	}

	private void RemoveEavesdropMark(int id)
	{
		if (EavesdropMarks.TryGetValue(id, out EavesdropMark value))
		{
			value.Destroy();
			EavesdropMarks.Remove(id);
		}
	}

	private void OnEavesdropFound(int id)
	{
		foreach (var (num2, eavesdropMark2) in EavesdropMarks)
		{
			if (num2 == id)
			{
				eavesdropMark2.PlayFoundSeq();
			}
			else
			{
				eavesdropMark2.PlayEndSeq();
			}
		}
	}

	private void HideCountdown()
	{
		if (IsCountdown)
		{
			IsCountdown = false;
			TimeItem.SetUiActive(IsCountdown);
		}
	}

	private void OnFoundStateChange(bool isFound, long endTimeStamp)
	{
		if (isFound)
		{
			if (!IsCountdown)
			{
				UnbindMarksEvents();
			}
			foreach (AlterMark value in AlterMarks.Values)
			{
				value.Destroy();
			}
			foreach (StalkAlertMark value2 in StalkAlertMarks.Values)
			{
				value2.Destroy();
			}
			AlterMarks.Clear();
			StalkAlertMarks.Clear();
			IsCountdown = true;
			EndTimeStamp = endTimeStamp;
			if (!EventSystem.Instance.Has(EEventName.OnChildQuestNodeFinish, OnFinish))
			{
				EventSystem.Instance.Add(EEventName.OnChildQuestNodeFinish, (Action)OnFinish);
			}
		}
		else
		{
			if (!IsBindMarkEvent)
			{
				BindMarksEvents();
			}
			IsCountdown = false;
		}
		TimeItem.SetUiActive(IsCountdown);
		OnBattleStateChanged(isFound);
	}

	private void OnFinish()
	{
		HideCountdown();
	}

	private void BindEavesdropEvents()
	{
		EventSystem.Instance.Add(EEventName.AddEavesdropMark, (Delegate)new Action<int, AActor, float>(AddEavesdropMark));
		EventSystem.Instance.Add(EEventName.RemoveEavesdropMark, (Delegate)new Action<int>(RemoveEavesdropMark));
		EventSystem.Instance.Add(EEventName.OnEavesdropFound, (Delegate)new Action<int>(OnEavesdropFound));
	}

	private void UnbindEavesdropEvents()
	{
		EventSystem.Instance.Remove(EEventName.AddEavesdropMark, (Delegate)new Action<int, AActor, float>(AddEavesdropMark));
		EventSystem.Instance.Remove(EEventName.RemoveEavesdropMark, (Delegate)new Action<int>(RemoveEavesdropMark));
		EventSystem.Instance.Remove(EEventName.OnEavesdropFound, (Delegate)new Action<int>(OnEavesdropFound));
	}

	private void BindStalkEvents()
	{
		EventSystem.Instance.Add(EEventName.AddStalkAlertMark, (Delegate)new Action<int, AActor>(AddStalkAlertMark));
		EventSystem.Instance.Add(EEventName.RemoveStalkAlertMark, (Delegate)new Action<int>(RemoveStalkAlertMark));
		EventSystem.Instance.Add(EEventName.OnStalkFound, (Delegate)new Action<int>(OnStalkFound));
		EventSystem.Instance.Add(EEventName.OnStalkFailed, (Action)OnStalkFailed);
	}

	private void UnbindStalkEvents()
	{
		EventSystem.Instance.Remove(EEventName.AddStalkAlertMark, (Delegate)new Action<int, AActor>(AddStalkAlertMark));
		EventSystem.Instance.Remove(EEventName.RemoveStalkAlertMark, (Delegate)new Action<int>(RemoveStalkAlertMark));
		EventSystem.Instance.Remove(EEventName.OnStalkFound, (Delegate)new Action<int>(OnStalkFound));
		EventSystem.Instance.Remove(EEventName.OnStalkFailed, (Action)OnStalkFailed);
	}

	private void BindMarksEvents()
	{
		EventSystem.Instance.Add(EEventName.AddAlterMark, (Delegate)new Action<int, Vector, AActor>(AddMark));
		EventSystem.Instance.Add(EEventName.RemoveAlterMark, (Delegate)new Action<int>(RemoveMark));
		IsBindMarkEvent = true;
	}

	private void UnbindMarksEvents()
	{
		EventSystem.Instance.Remove(EEventName.AddAlterMark, (Delegate)new Action<int, Vector, AActor>(AddMark));
		EventSystem.Instance.Remove(EEventName.RemoveAlterMark, (Delegate)new Action<int>(RemoveMark));
		IsBindMarkEvent = false;
	}

	private void OnTagChange(int tagId, bool tagExists)
	{
		UUIItem? maskItem = MaskItem;
		if (maskItem != null)
		{
			maskItem.SetUIActive(tagExists);
		}
	}

	private void OnChangeRole(int i, int i1)
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		UpdateListenTagTask(curRoleData);
		if (CurPlayerEntity != null)
		{
			UpdateAiHateChangedEvent(curRoleData.EntityHandle);
		}
	}

	private void OnSneakStart()
	{
		SetActive(visibility: true);
	}

	private void OnSneakEnd()
	{
		if (StalkAlertMarks.Count == 0)
		{
			SetActive(visibility: false);
		}
	}

	private void OnBattleStateChanged(bool isInBattleState)
	{
		foreach (AlterTipMark value in AlterTipMarks.Values)
		{
			value.Destroy();
		}
		AlterTipMarks.Clear();
		if (isInBattleState)
		{
			if (!IsCountdown)
			{
				return;
			}
			if (CurPlayerEntity != null)
			{
				EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
				if (getCurrentEntity != CurPlayerEntity)
				{
					UpdateAiHateChangedEvent(getCurrentEntity);
				}
			}
			else
			{
				CurPlayerEntity = SceneTeamModel.Instance.GetCurrentEntity;
				EventSystem.Instance.AddWithTarget((object)CurPlayerEntity.Entity, EEventName.AiHateAddOrRemove, (Delegate)new Action<bool, AiController>(OnAiHateChanged));
			}
			{
				foreach (int item in ((Entity)CurPlayerEntity.Entity).CheckGetComponent<CharacterUnifiedStateComponent>().GetAggroSet())
				{
					AActor owner = ((Entity)CreatureModel.Instance.GetEntityById(item).Entity).CheckGetComponent<BaseActorComponent>().Owner;
					if (!AlterTipMarks.ContainsKey(item))
					{
						AlterTipMark alterTipMark = new AlterTipMark(RootItem, owner, isBattle: true);
						AlterTipMarks[item] = alterTipMark;
						alterTipMark.ChangeToError();
					}
				}
				return;
			}
		}
		if (CurPlayerEntity != null)
		{
			EventSystem.Instance.RemoveWithTarget((object)CurPlayerEntity.Entity, EEventName.AiHateAddOrRemove, (Delegate)new Action<bool, AiController>(OnAiHateChanged));
			CurPlayerEntity = null;
		}
	}

	private void OnAiHateChanged(bool addOrRemove, AiController from)
	{
		AActor owner = from.CharActorComp.Owner;
		int id = ((ObjectBase)((EntityComponent)from.CharActorComp).Entity).Id;
		if ((!AlterTipMarks.ContainsKey(id) & addOrRemove) && IsCountdown)
		{
			AlterTipMark alterTipMark = new AlterTipMark(RootItem, owner, isBattle: true);
			AlterTipMarks[id] = alterTipMark;
			alterTipMark.ChangeToError();
		}
	}

	private void UpdateAiHateChangedEvent(EntityHandle newEntityHandle)
	{
		if (EventSystem.Instance.HasWithTarget((object)CurPlayerEntity.Entity, EEventName.AiHateAddOrRemove, (Delegate)new Action<bool, AiController>(OnAiHateChanged)))
		{
			EventSystem.Instance.RemoveWithTarget((object)CurPlayerEntity.Entity, EEventName.AiHateAddOrRemove, (Delegate)new Action<bool, AiController>(OnAiHateChanged));
			CurPlayerEntity = newEntityHandle;
			EventSystem.Instance.AddWithTarget((object)CurPlayerEntity.Entity, EEventName.AiHateAddOrRemove, (Delegate)new Action<bool, AiController>(OnAiHateChanged));
		}
	}

	private void OnStalkFound(int id)
	{
		if (StalkAlertMarks.TryGetValue(id, out StalkAlertMark value))
		{
			value.SetAlertIcon("/Game/Aki/UI/UIResources/Common/Atlas/SP_ComIconSign.SP_ComIconSign");
			value.StopUpdateAlertValue();
			value.ActivateAlertEffect();
		}
	}

	private void OnStalkFailed()
	{
		foreach (StalkAlertMark value in StalkAlertMarks.Values)
		{
			value.Destroy();
		}
		StalkAlertMarks.Clear();
	}

	public void ProcessPendingMarkInfo()
	{
		if (AlertMarkModel.Instance.PendingMarkInfos.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, (AActor, EAlertnessType, float)> pendingMarkInfo in AlertMarkModel.Instance.PendingMarkInfos)
		{
			pendingMarkInfo.Deconstruct(out var key, out var value);
			(AActor, EAlertnessType, float) tuple = value;
			int id = key;
			var (trackActor, eAlertnessType, showDist) = tuple;
			switch (eAlertnessType)
			{
			case EAlertnessType.Stalk:
				AddStalkAlertMark(id, trackActor);
				break;
			case EAlertnessType.Eavesdrop:
				AddEavesdropMark(id, trackActor, showDist);
				break;
			}
		}
		AlertMarkModel.Instance.PendingMarkInfos.Clear();
	}

	public void OnBattleHudVisibleChanged(bool visible)
	{
		if (SneakController.Instance.IsSneaking)
		{
			SetActive(visible);
		}
	}
}
