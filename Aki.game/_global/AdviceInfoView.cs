using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceInfoView : UiViewBase
{
	private static class EComponents
	{
		public const int ContentItem = 0;

		public const int EmojiTexture = 1;

		public const int NameText = 2;

		public const int TextLayout = 3;

		public const int ContentText = 4;

		public const int LikeNumText = 5;

		public const int DislikeToggle = 6;

		public const int LikeToggle = 7;

		public const int ContentText2 = 8;
	}

	private const int CHECKTIMEGAP = 500;

	private const int ROLEMOVERAGE = 3;

	private TimerHandle? TimerId;

	private AdviceData? AdviceDataInstance;

	private object? EnterFightTask;

	private bool IsPlayerEnterFight;

	private Vector? ActorStartPosition;

	public AdviceInfoView(UiViewInfo uiViewInfo)
		: base(uiViewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIExtendToggle)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action<EToggleState>(OnClickDisLikeBtn)),
			(7, new Action<EToggleState>(OnClickLikeBtn))
		};
	}

	protected override void OnStart()
	{
		TimerId = null;
		UUIExtendToggle? extendToggle = GetExtendToggle(6);
		if (extendToggle != null)
		{
			extendToggle.SetToggleGroup((AActor)null);
		}
		UUIExtendToggle extendToggle2 = GetExtendToggle(7);
		if (extendToggle2 != null)
		{
			((FScriptDelegate)extendToggle2.CanExecuteChange).Unbind();
			extendToggle2.CanExecuteChange.Bind((Func<bool>)CanClickLikeToggle);
			extendToggle2.SetToggleGroup((AActor)null);
		}
		UUIText? text = GetText(8);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		ListCurrentEntityBattleTag();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAdviceEntityNotify, (Action)OnReceiveEntityRefresh);
		EventSystem.Instance.Add(EEventName.OnAdviceVoteNotify, (Action)OnReceiveEntityRefresh);
		EventSystem.Instance.Add(EEventName.CreateViewInstance, (Delegate)new Action<UiViewBase>(OnCreateViewInstance));
		EventSystem.Instance.Add(EEventName.UiSceneStartLoad, (Action)OnShowUiScene);
		EventSystem.Instance.Add(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRoleCompleted));
		EventSystem.Instance.Add(EEventName.RefreshAdviceInfoView, (Action)RefreshAdviceInfoView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRoleCompleted));
		EventSystem.Instance.Remove(EEventName.OnAdviceEntityNotify, (Action)OnReceiveEntityRefresh);
		EventSystem.Instance.Remove(EEventName.OnAdviceVoteNotify, (Action)OnReceiveEntityRefresh);
		EventSystem.Instance.Remove(EEventName.CreateViewInstance, (Delegate)new Action<UiViewBase>(OnCreateViewInstance));
		EventSystem.Instance.Remove(EEventName.UiSceneStartLoad, (Action)OnShowUiScene);
		EventSystem.Instance.Remove(EEventName.RefreshAdviceInfoView, (Action)RefreshAdviceInfoView);
	}

	private void OnChangeRoleCompleted(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		ListCurrentEntityBattleTag();
	}

	private void ListCurrentEntityBattleTag()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent != null)
		{
			IsPlayerEnterFight = baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]);
			RemoveEnterFightTask();
			if (IsPlayerEnterFight)
			{
				CloseMe();
			}
			else
			{
				ListenPlayerEnterFight(getCurrentEntity);
			}
		}
	}

	private void ListenPlayerEnterFight(EntityHandle playerEntityHandle)
	{
		WorldEntity? entity = playerEntityHandle.Entity;
		BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent != null)
		{
			EnterFightTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnPlayerEnterFight);
		}
	}

	private void RemoveEnterFightTask()
	{
		if (EnterFightTask != null)
		{
			((ITagTask)EnterFightTask).EndTask();
			EnterFightTask = null;
		}
	}

	private void OnPlayerEnterFight(int tagId, bool tagExists)
	{
		IsPlayerEnterFight = tagExists;
		if (tagExists)
		{
			CloseMe();
		}
	}

	private bool CanClickLikeToggle()
	{
		return true;
	}

	private void OnClickDisLikeBtn(EToggleState state)
	{
		int currentEntityId = AdviceModel.Instance.GetCurrentEntityId();
		Entity val = EntitySystem.Instance.Get(currentEntityId);
		long valueOrDefault = ((val == null) ? ((long?)null) : val.GetComponent<CreatureDataComponent>()?.GetCreatureDataId()).GetValueOrDefault();
		AdviceEntityData currentEntityAdviceData = AdviceModel.Instance.GetCurrentEntityAdviceData();
		if (currentEntityAdviceData == null)
		{
			return;
		}
		AdviceData? adviceData = currentEntityAdviceData.GetAdviceData();
		if (adviceData == null || !adviceData.GetAdviceBigId().HasValue)
		{
			return;
		}
		long value = currentEntityAdviceData.GetAdviceData().GetAdviceBigId().Value;
		long[] upVoteIds = AdviceModel.Instance.GetUpVoteIds();
		bool flag = false;
		long[] array = upVoteIds;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == value)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			long entityId = MathUtils.Instance.NumberToLong(valueOrDefault);
			UUIExtendToggle? extendToggle = GetExtendToggle(6);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
			}
			AdviceController.Instance.RequestVote(entityId, value, (PbAdviceVoteType)1);
		}
	}

	private void OnClickLikeBtn(EToggleState state)
	{
		int currentEntityId = AdviceModel.Instance.GetCurrentEntityId();
		Entity val = EntitySystem.Instance.Get(currentEntityId);
		long valueOrDefault = ((val == null) ? ((long?)null) : val.GetComponent<CreatureDataComponent>()?.GetCreatureDataId()).GetValueOrDefault();
		AdviceEntityData currentEntityAdviceData = AdviceModel.Instance.GetCurrentEntityAdviceData();
		if (currentEntityAdviceData == null)
		{
			return;
		}
		AdviceData? adviceData = currentEntityAdviceData.GetAdviceData();
		if (adviceData == null || !adviceData.GetAdviceBigId().HasValue)
		{
			return;
		}
		long value = currentEntityAdviceData.GetAdviceData().GetAdviceBigId().Value;
		long entityId = MathUtils.Instance.NumberToLong(valueOrDefault);
		UUIExtendToggle? extendToggle = GetExtendToggle(7);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		long[] upVoteIds = AdviceModel.Instance.GetUpVoteIds();
		bool flag = false;
		long[] array = upVoteIds;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == value)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			AdviceController.Instance.RequestVote(entityId, value, (PbAdviceVoteType)1);
		}
		else
		{
			AdviceController.Instance.RequestVote(entityId, value, (PbAdviceVoteType)0);
		}
	}

	private void RefreshAdviceInfoView()
	{
		InitView();
	}

	private void OnReceiveEntityRefresh()
	{
		RefreshLikeToggle();
		RefreshLikeNum();
	}

	private void RefreshLikeToggle()
	{
		long[] upVoteIds = AdviceModel.Instance.GetUpVoteIds();
		AdviceEntityData currentEntityAdviceData = AdviceModel.Instance.GetCurrentEntityAdviceData();
		if (currentEntityAdviceData == null)
		{
			return;
		}
		AdviceData? adviceData = currentEntityAdviceData.GetAdviceData();
		if (adviceData == null || !adviceData.GetAdviceBigId().HasValue)
		{
			return;
		}
		long value = currentEntityAdviceData.GetAdviceData().GetAdviceBigId().Value;
		bool flag = false;
		long[] array = upVoteIds;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == value)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(7);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
			}
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(7);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleStateForce((EToggleState)1, false, false, false);
			}
		}
	}

	protected override void OnAfterShow()
	{
		InitView();
	}

	private void InitView()
	{
		InitTimer();
		ActorStartPosition = null;
		InteractionModel.Instance.SetInteractionHintDisable(value: true);
		AdviceEntityData currentEntityAdviceData = AdviceModel.Instance.GetCurrentEntityAdviceData();
		if (currentEntityAdviceData != null)
		{
			AdviceDataInstance = currentEntityAdviceData.GetAdviceData();
		}
		RefreshView();
	}

	private void InitTimer()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		RemoveTimer();
		if (TimerId == null)
		{
			TimerId = TimerSystem.Instance.Forever((TTimerAction)TimerCheck, 500f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void RemoveTimer()
	{
		if (TimerId != null)
		{
			TimerSystem.Instance.Remove(TimerId);
			TimerId = null;
		}
	}

	private void CachePlayerCurrentPosition()
	{
		if (ActorStartPosition == null)
		{
			Vector val = Vector.Create();
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			if (baseCharacter?.CharacterActorComponent != null)
			{
				val.DeepCopy(baseCharacter.CharacterActorComponent.ActorLocationProxy);
			}
			ActorStartPosition = val;
		}
	}

	private void RefreshView()
	{
		RefreshLikeNum();
		RefreshText();
		RefreshEmojiTexture();
		RefreshLikeToggle();
		RefreshPlayerName();
	}

	private void RefreshLikeNum()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (AdviceDataInstance != null)
		{
			long vote = AdviceDataInstance.GetVote();
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(vote.ToString(), true);
			}
			FColor color = FColor.FromHex((vote >= AdviceConfig.Instance.GetAdviceHighNum()) ? "F9D751" : "FFFFFF");
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				((UUIItem)text2).SetColor(color);
			}
		}
	}

	private void RefreshText()
	{
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(AdviceDataInstance.GetAdviceShowText(), true);
		}
	}

	private void RefreshPlayerName()
	{
		string text = AdviceModel.Instance.GetCurrentEntityAdviceData()?.GetPlayerName() ?? "";
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void RefreshEmojiTexture()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (AdviceDataInstance == null)
		{
			return;
		}
		if (AdviceDataInstance.GetAdviceExpressionId() > 0)
		{
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			Nullable expressionConfig = ChatConfig.Instance.GetExpressionConfig(AdviceDataInstance.GetAdviceExpressionId());
			if (expressionConfig.HasValue)
			{
				ChatExpression value = expressionConfig.Value;
				SetTextureByPath(value.ExpressionTexturePath, GetTexture(1));
			}
		}
		else
		{
			UUITexture? texture2 = GetTexture(1);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
		}
	}

	private void TimerCheck(float deltaTime)
	{
		CachePlayerCurrentPosition();
		CheckEntityDistanceIfNeedClose();
		CheckPlayerIfMoveAndSetInteractState();
	}

	private void CheckPlayerIfMoveAndSetInteractState()
	{
		if (!InteractionModel.Instance.IsHideInteractHint || ActorStartPosition == null)
		{
			return;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter?.CharacterActorComponent != null)
		{
			Vector actorLocationProxy = baseCharacter.CharacterActorComponent.ActorLocationProxy;
			if (!CheckPositionInRange(actorLocationProxy.X, ActorStartPosition.X, 3) || !CheckPositionInRange(actorLocationProxy.Y, ActorStartPosition.Y, 3) || !CheckPositionInRange(actorLocationProxy.Z, ActorStartPosition.Z, 3))
			{
				InteractionModel.Instance.SetInteractionHintDisable(value: false);
			}
		}
	}

	private bool CheckPositionInRange(double current, double target, int off)
	{
		int num = (int)Math.Ceiling(current) - (int)Math.Ceiling(target);
		if (num < off)
		{
			return num > -1 * off;
		}
		return false;
	}

	private void CheckEntityDistanceIfNeedClose()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		int currentEntityId = AdviceModel.Instance.GetCurrentEntityId();
		Entity val = EntitySystem.Instance.Get(currentEntityId);
		if (val == null)
		{
			CloseMe();
			return;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		AActor val2 = val.GetComponent<BaseActorComponent>()?.Owner;
		if (baseCharacter != null && val2 != null)
		{
			FVectorDouble val3 = val2.D_K2_GetActorLocation();
			FVectorDouble val4 = ((AActor)baseCharacter).D_K2_GetActorLocation();
			double num = UKismetMathLibrary.D_Vector_Distance(val3, val4);
			int adviceViewCloseDistance = AdviceConfig.Instance.GetAdviceViewCloseDistance();
			if (num > (double)adviceViewCloseDistance)
			{
				CloseMe();
			}
		}
	}

	private void OnCreateViewInstance(UiViewBase view)
	{
		UiViewInfo? uiViewInfo = UiConfig.Instance.TryGetViewInfo(view.ViewInfo.Name);
		if (uiViewInfo != null && uiViewInfo.Type == ELayerType.Normal)
		{
			CloseMe();
		}
	}

	private void OnShowUiScene()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTimer();
		RemoveEnterFightTask();
		InteractionModel.Instance.SetInteractionHintDisable(value: false);
	}
}
