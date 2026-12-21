using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ComboTeachingView(UiViewInfo viewInfo) : RoleTeachingViewBase(viewInfo), IPanelTickInterface
{
	private enum EComboTeachingViewDefine
	{
		DragPanel = 0,
		TextMain = 1,
		TextSub = 2,
		NodeItem = 3,
		MaskItem = 4,
		DragContent = 5,
		NamePanel = 6,
		NameText = 7,
		InfoScrollView = 8,
		StepPanel = 10,
		PnlFull = 12
	}

	private const int DRAGITEM_INTERVAL = 20;

	private const string SHOW_TIP_ID = "12900001";

	private const int BEFORE_JUMP_TIME = 100;

	private ComboTeachingInputHandler? InputHandler;

	private int NextGuideId = -1;

	private NoCircleAttachView<IComboTeachingInfo, ComboTeachingNode>? NoCircleAttachView;

	private int DefaultShowItemNum;

	private bool IsSuccess;

	public List<IComboTeachingInfo> NodeList = new List<IComboTeachingInfo>();

	private bool TeachingEventAdded;

	private int CurComboId = -1;

	private bool TeachingStopped;

	private bool TeachingGroupFinished;

	private TimerHandle? TransitionTimer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		RegisterDetailsButton();
	}

	protected override void OnStart()
	{
		GetItem(4).SetUIActive(false);
		ComboTeachingModel.Instance.IsClose = false;
		bool initStart = ComboTeachingModel.Instance.InitStart;
		UiViewSequence.StartSequenceName = (initStart ? "Start_Teach" : "UI_In");
		InitDraggablePanel();
		RefreshComboList((int)OpenParam);
		InitComboInputHandler();
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		TryFinishTeaching();
		if (!TeachingStopped)
		{
			UiManager.Instance.AddTickView(this);
			OnSelectedUpdate();
		}
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add(EEventName.OnDungeonFinish, (Action)TryFinishTeaching);
		if (!TeachingStopped)
		{
			AddTeachingEventListener();
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnDungeonFinish, (Action)TryFinishTeaching);
		RemoveTeachingEventListener();
		base.OnRemoveEventListener();
	}

	protected void AddTeachingEventListener()
	{
		EventSystem.Instance.Add<EInputAction, float>(EEventName.ComboTeachingPress, OnPress);
		EventSystem.Instance.Add<EInputAction, float>(EEventName.ComboTeachingRelease, OnRelease);
		EventSystem.Instance.Add<EInputAction, float>(EEventName.ComboTeachingHold, OnHold);
		EventSystem.Instance.Add<ComboTeachingNode, bool>(EEventName.ComboTeachingNodeEnd, OnNodeEnd);
		EventSystem.Instance.Add(EEventName.ComboTeachingIndexUpdate, (Action)OnSelectedUpdate);
		EventSystem.Instance.Add<int, int, bool>(EEventName.CharUseSkill, OnCharUseSkill);
		EventSystem.Instance.Add<int, int>(EEventName.OnSkillEnd, OnCharEndSkill);
		EventSystem.Instance.Add<int, int, bool>(EEventName.SkillAcceptChanged, OnNextAttrChanged);
		EventSystem.Instance.Add<HitInformation, IAttributeSet>(EEventName.BulletHit, OnHit);
		TeachingEventAdded = true;
	}

	protected void RemoveTeachingEventListener()
	{
		if (TeachingEventAdded)
		{
			TeachingEventAdded = false;
			EventSystem.Instance.Remove<EInputAction, float>(EEventName.ComboTeachingPress, OnPress);
			EventSystem.Instance.Remove<EInputAction, float>(EEventName.ComboTeachingRelease, OnRelease);
			EventSystem.Instance.Remove<EInputAction, float>(EEventName.ComboTeachingHold, OnHold);
			EventSystem.Instance.Remove<ComboTeachingNode, bool>(EEventName.ComboTeachingNodeEnd, OnNodeEnd);
			EventSystem.Instance.Remove(EEventName.ComboTeachingIndexUpdate, (Action)OnSelectedUpdate);
			EventSystem.Instance.Remove<int, int, bool>(EEventName.CharUseSkill, OnCharUseSkill);
			EventSystem.Instance.Remove<int, int, bool>(EEventName.SkillAcceptChanged, OnNextAttrChanged);
			EventSystem.Instance.Remove<HitInformation, IAttributeSet>(EEventName.BulletHit, OnHit);
			EventSystem.Instance.Remove<int, int>(EEventName.OnSkillEnd, OnCharEndSkill);
		}
	}

	protected override void OnBeforeHide()
	{
		if (LastHide)
		{
			StopTeaching();
		}
		UiManager.Instance.RemoveTickView(this);
		base.OnBeforeHide();
	}

	protected override void OnBeforeDestroy()
	{
		StopTeaching();
	}

	private void FinishTeachingGroup()
	{
		TeachingGroupFinished = true;
		StopTeaching();
		GetItem(12).SetUIActive(false);
		GetItem(0).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		TryFinishTeaching();
	}

	private void TryFinishTeaching()
	{
		if (TeachingGroupFinished && !TeachingFinished && InstanceDungeonModel.Instance.InstanceFinishSuccess == EInstanceFinishState.Success)
		{
			base.FinishTeaching();
		}
	}

	private void StopTeaching()
	{
		if (TeachingStopped)
		{
			return;
		}
		TeachingStopped = true;
		GetItem(6).SetUIActive(false);
		UiManager.Instance.RemoveTickView(this);
		RemoveTeachingEventListener();
		if (InputHandler != null)
		{
			InputController.Instance.RemoveInputHandler(InputHandler);
			InputHandler = null;
		}
		TimerHandle? transitionTimer = TransitionTimer;
		if (transitionTimer != null)
		{
			transitionTimer.Remove();
		}
		TransitionTimer = null;
		foreach (IComboTeachingInfo node in NodeList)
		{
			TimerHandle? successHandle = node.SuccessHandle;
			if (successHandle != null)
			{
				successHandle.Remove();
			}
			node.SuccessHandle = null;
			TimerHandle? failHandle = node.FailHandle;
			if (failHandle != null)
			{
				failHandle.Remove();
			}
			node.FailHandle = null;
		}
		NoCircleAttachView?.Clear();
		NoCircleAttachView = null;
		NodeList.Clear();
		ComboTeachingModel.Instance.OnComboListEnd();
	}

	private void InitDraggablePanel()
	{
		UUIItem item = GetItem(0);
		item.SetUIActive(true);
		GetItem(6).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		UUIItem item2 = GetItem(5);
		AActor owner = ((UActorComponent)item).GetOwner();
		NoCircleAttachView = new NoCircleAttachView<IComboTeachingInfo, ComboTeachingNode>((owner is AUIBaseActor) ? owner : null);
		NoCircleAttachView.SetControllerItem(item2);
		NoCircleAttachView<IComboTeachingInfo, ComboTeachingNode>? noCircleAttachView = NoCircleAttachView;
		AActor owner2 = ((UActorComponent)GetItem(3)).GetOwner();
		noCircleAttachView.CreateItems((owner2 is AUIBaseActor) ? owner2 : null, 20f, CreateNoCircleAttachItem);
		DefaultShowItemNum = NoCircleAttachView.GetShowItemNum();
		GetItem(3).SetUIActive(false);
	}

	protected void RefreshComboList(int comboId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		ComboTeaching value = ComboTeachingConfig.Instance.GetComboTeachingConfig(comboId).Value;
		NextGuideId = value.NextRoleGuideID;
		foreach (int item2 in value.GuideIDIter())
		{
			GuideController.Instance.TryStartGuide(item2);
		}
		_ = CurComboId;
		if (comboId != CurComboId)
		{
			CurComboId = comboId;
			foreach (IComboTeachingInfo node in NodeList)
			{
				if (node.SuccessHandle != null)
				{
					if (TimerSystem.Instance.Has(node.SuccessHandle))
					{
						TimerSystem.Instance.Remove(node.SuccessHandle);
					}
					node.SuccessHandle = null;
				}
				if (node.FailHandle != null)
				{
					if (TimerSystem.Instance.Has(node.FailHandle))
					{
						TimerSystem.Instance.Remove(node.FailHandle);
					}
					node.FailHandle = null;
				}
			}
			NodeList.Clear();
			for (int i = 0; i < value.CommandIDLength; i++)
			{
				IComboTeachingInfo item = ComboTeachingModel.Instance.CreateComboNodeInfo(i, value);
				NodeList.Add(item);
			}
		}
		else
		{
			foreach (IComboTeachingInfo node2 in NodeList)
			{
				node2.IsEmit = false;
				node2.NeedTickSummon = true;
				if (node2.SuccessHandle != null)
				{
					if (TimerSystem.Instance.Has(node2.SuccessHandle))
					{
						TimerSystem.Instance.Remove(node2.SuccessHandle);
					}
					node2.SuccessHandle = null;
				}
				if (node2.FailHandle != null)
				{
					if (TimerSystem.Instance.Has(node2.FailHandle))
					{
						TimerSystem.Instance.Remove(node2.FailHandle);
					}
					node2.FailHandle = null;
				}
			}
		}
		int num = ComboTeachingModel.Instance.PrepareNodeGroups(value, NodeList);
		int num2 = DefaultShowItemNum + 2 * (num - 1);
		List<ComboTeachingNode> items = NoCircleAttachView.GetItems();
		for (int j = num2 + 1; j < items.Count; j++)
		{
			items[j].SetUiActive(visibility: false);
		}
		NoCircleAttachView.SetShowItemNum(num2);
		NoCircleAttachView.ReloadView(NodeList.Count, NodeList.ToArray());
		ComboTeachingModel.Instance.RefreshComboList(comboId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.DescriptionTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.DescriptionContent);
	}

	protected void InitComboInputHandler()
	{
		InputHandler = new ComboTeachingInputHandler();
		InputController.Instance.AddInputHandler(InputHandler);
	}

	protected void OnPress(EInputAction action, float time)
	{
		NoCircleAttachView.GetItemByShowIndex(ComboTeachingModel.Instance.CurrentNodeIndex)?.OnPress(action, time);
	}

	protected void OnRelease(EInputAction action, float time)
	{
		NoCircleAttachView.GetItemByShowIndex(ComboTeachingModel.Instance.CurrentNodeIndex)?.OnRelease(action, time);
	}

	protected void OnHold(EInputAction action, float time)
	{
		NoCircleAttachView.GetItemByShowIndex(ComboTeachingModel.Instance.CurrentNodeIndex)?.OnHold(action, time);
	}

	protected void OnNodeEnd(ComboTeachingNode node, bool isSuccess)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		ComboTeachingModel.Instance.IsEmit = true;
		if (isSuccess)
		{
			ComboTeachingModel.Instance.CurrentNodeIndex = ComboTeachingModel.Instance.CurrentNodeIndex + 1;
			if (NodeList.Count > ComboTeachingModel.Instance.CurrentNodeIndex)
			{
				NoCircleAttachView.AttachToIndex(ComboTeachingModel.Instance.CurrentNodeIndex);
			}
			else if (NextGuideId > 0)
			{
				UiViewSequence.CloseSequenceName = "Close01";
				ComboTeaching value = ComboTeachingConfig.Instance.GetComboTeachingConfig(NextGuideId).Value;
				if (value.KeyIDLength == 0)
				{
					TransitionTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						TransitionTimer = null;
						OpenNextGuideView();
					}), 200f, (Stat)null, (string)null, true, 1f);
				}
				else
				{
					OpenNextGuideView();
				}
			}
			else
			{
				if (IsSuccess)
				{
					return;
				}
				IsSuccess = true;
				ComboTeachingModel.Instance.ResetComboConfig();
				TransitionTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					//IL_003f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0044: Unknown result type (might be due to invalid IL or missing references)
					TransitionTimer = null;
					GetItem(6).SetUIActive(false);
					NoCircleAttachView.Clear();
					GetItem(10).SetUIActive(false);
					GenericPrompt value2 = GenericPromptConfig.Instance.GetPromptInfoByRawId("12900001").Value;
					TableTextArgNew promptMainTextObjByRawId = GenericPromptConfig.Instance.GetPromptMainTextObjByRawId("12900001");
					GenericPromptController.Instance.ShowPromptByItsType<object>((EPromptSubViewType)value2.TypeId, promptMainTextObjByRawId, null, null, null, int.Parse("12900001"), () =>
					{
						if (!TeachingStopped)
						{
							FinishTeachingGroup();
							EventSystem.Instance.Emit(EEventName.ComboTeachingFinish);
							ComboTeachingModel.Instance.IsClose = true;
							EventSystem.Instance.Emit(EEventName.ComboTeachingCloseGuide);
						}
					});
				}), 1000f, (Stat)null, (string)null, true, 1f);
			}
		}
		else
		{
			node.PlayFailAnimation();
			RemoveTeachingEventListener();
			TransitionTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				TransitionTimer = null;
				ComboTeachingModel.Instance.ResetComboConfig();
				ComboTeachingModel.Instance.IsClose = true;
				EventSystem.Instance.Emit(EEventName.ComboTeachingCloseGuide);
				ComboTeachingModel.Instance.OnComboListEnd();
				RefreshComboList(ComboTeachingModel.Instance.RecoveryComboId);
				AddTeachingEventListener();
				OnSelectedUpdate();
			}), 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	protected void OnSelectedUpdate()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (NoCircleAttachView == null)
		{
			return;
		}
		foreach (ComboTeachingNode item in NoCircleAttachView.GetItems())
		{
			item.Refresh();
		}
		int currentNodeIndex = ComboTeachingModel.Instance.CurrentNodeIndex;
		if (currentNodeIndex < NodeList.Count)
		{
			IComboTeachingInfo comboTeachingInfo = NodeList[currentNodeIndex];
			ComboTeaching config = comboTeachingInfo.Config;
			string text = ((currentNodeIndex < config.KeyIDLength && !string.IsNullOrEmpty(config.KeyID(currentNodeIndex)) && currentNodeIndex < config.IconTextLength) ? config.IconText(currentNodeIndex) : null);
			GetItem(6).SetUIActive(!string.IsNullOrEmpty(text));
			UUIText text2 = GetText(7);
			LguiUtil.Instance.TrySetLocalTextNew(text2, text);
			LguiUtil.Instance.ReplaceWildCard(text2);
			ComboTeachingModel.Instance.OnCurIndexChanged(comboTeachingInfo);
		}
	}

	protected void OnCharUseSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		if (IsSuccess)
		{
			return;
		}
		Entity val = EntitySystem.Instance.Get(charId);
		if (val != null)
		{
			CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
			if (component == null || (int)component.GetEntityType() > 0)
			{
				return;
			}
		}
		ComboTeachingModel.Instance.IsEmit = false;
		ComboTeachingModel.Instance.UseSkillId = skillId;
		ComboTeachingModel.Instance.PreNextAttr = false;
		ComboTeachingModel.Instance.NextAttr = false;
		NoCircleAttachView.GetItemByShowIndex(ComboTeachingModel.Instance.CurrentNodeIndex)?.OnUseSkill(skillId);
	}

	protected void OnCharEndSkill(int charId, int skillId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		Entity val = EntitySystem.Instance.Get(charId);
		if (val != null)
		{
			CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
			if (component == null || (int)component.GetEntityType() > 0)
			{
				return;
			}
		}
		ComboTeachingModel.Instance.UseSkillId = 0L;
		ComboTeachingModel.Instance.UseSkillTime = 0f;
	}

	protected void OnNextAttrChanged(int entityId, int skillId, bool nextAttr)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		if (IsSuccess)
		{
			return;
		}
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null)
		{
			CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
			if (component == null || (int)component.GetEntityType() > 0)
			{
				return;
			}
		}
		ComboTeachingModel.Instance.NextAttr = nextAttr;
		ComboTeachingModel.Instance.NextAttrSkillId = skillId;
	}

	public void Tick(float delta)
	{
		if (!TeachingStopped)
		{
			OnTick(delta);
		}
	}

	public void AfterTick(float delta)
	{
	}

	private void OnTick(float delta)
	{
		if (ComboTeachingModel.Instance.UseSkillId != 0L)
		{
			ComboTeachingModel.Instance.UseSkillTime += delta;
		}
		ComboTeachingModel.Instance.BeforeJumpTime -= delta;
		if (ComboTeachingModel.Instance.BeforeJumpTime < 0f)
		{
			ComboTeachingModel.Instance.BeforeJumpTime = 0f;
		}
		if (Global.BaseCharacter != null)
		{
			int entityIdNoBlueprint = Global.BaseCharacter.GetEntityIdNoBlueprint();
			Entity val = EntitySystem.Instance.Get(entityIdNoBlueprint);
			if (((val != null) ? val.GetComponent<CharacterMoveComponent>() : null).IsJump && ComboTeachingModel.Instance.BeforeJumpTime == 0f)
			{
				ComboTeachingModel.Instance.BeforeJumpTime = 100f;
			}
		}
		NoCircleAttachView.GetItemByShowIndex(ComboTeachingModel.Instance.CurrentNodeIndex)?.OnTick(delta);
	}

	public void OnHit(HitInformation hitData, IAttributeSet? attackerAttribute)
	{
		if (!IsSuccess)
		{
			NoCircleAttachView.GetItemByShowIndex(ComboTeachingModel.Instance.CurrentNodeIndex)?.OnBulletHit(hitData);
		}
	}

	private ComboTeachingNode CreateNoCircleAttachItem(AActor actor, int index, int showNum)
	{
		return new ComboTeachingNode(actor);
	}

	private void OpenNextGuideView()
	{
		ComboTeachingModel.Instance.IsClose = true;
		EventSystem.Instance.Emit(EEventName.ComboTeachingCloseGuide);
		ComboTeachingController.Instance.OpenTeachingView(NextGuideId);
	}
}
