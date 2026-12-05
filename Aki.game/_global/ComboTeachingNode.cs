using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ComboTeachingNode(AActor? uiItem = null) : AutoAttachItem<IComboTeachingInfo>(uiItem)
{
	private enum EComboTeachingNodeDefine
	{
		ActionIcon,
		SuccessTexture,
		FailTexture,
		CdSprite,
		TopTagItem,
		TopTagText,
		SelectedItem,
		DescriptionText,
		HoldEffectItem,
		KeyItem,
		CdItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComboTeachingNode _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComboTeachingNode comboTeachingNode = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				}
				if (num != 1)
				{
					comboTeachingNode.LevelSequencePlayer = new LevelSequencePlayer(comboTeachingNode.RootItem);
					comboTeachingNode.GetItem(9).SetUIActive(Info.Instance.IsInKeyBoard());
					comboTeachingNode.KeyComponent = new InputMultiKeyItem();
					UniTask val2;
					if (Info.Instance.IsInTouch())
					{
						val2 = comboTeachingNode.KeyComponent.CreateByActorAsync(((UActorComponent)comboTeachingNode.GetItem(9)).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_00c8;
					}
					val2 = comboTeachingNode.KeyComponent.CreateThenShowByActorAsync(((UActorComponent)comboTeachingNode.GetItem(9)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__12>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto end_IL_000e;
				IL_00c8:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private EInputAction CheckAction = EInputAction.None;

	private IComboTeachingInfo? Data;

	public float HoldTime;

	protected bool HasInit;

	protected bool HasAdd;

	private LevelSequencePlayer? LevelSequencePlayer;

	public InputMultiKeyItem? KeyComponent;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
	}

	protected override void OnBeforeShow()
	{
		if (HasInit && !HasAdd)
		{
			HasAdd = true;
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		}
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		HasAdd = false;
	}

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__12))]
	protected UniTask InitAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
		KeyComponent = null;
	}

	public override void OnSelect()
	{
	}

	protected override void OnUnSelect()
	{
	}

	protected override void OnMoveItem()
	{
	}

	protected override void OnRefreshItem(IComboTeachingInfo? data)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		if (LevelSequencePlayer == null)
		{
			UniTaskExtensions.ContinueWith(InitAsync(), (Action)(() =>
			{
				InitNode();
				Refresh();
			}));
		}
		else
		{
			InitNode();
			Refresh();
		}
	}

	public void InitNode()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		if (!HasInit && !HasAdd)
		{
			HasAdd = true;
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		}
		HasInit = true;
		int index = Data.Index;
		ComboTeaching config = Data.Config;
		bool isHoldAction = Data.IsHoldAction;
		if (index >= config.KeyIDLength || string.IsNullOrEmpty(config.KeyID(index)))
		{
			RootItem.SetAlpha(0f);
			return;
		}
		string[] array = config.KeyID(index).Split(';');
		string obj = array[0];
		string text = ((array.Length > 1) ? array[1] : null);
		string key = obj.Split('#')[0];
		ComboTeachingNodeDefine.KeyMap.TryGetValue(key, out var value);
		CheckAction = value;
		ComboTeachingNodeDefine.ActionMap.TryGetValue(key, out string value2);
		if (value2 == null)
		{
			value2 = "";
		}
		value2 = ApplySpecialIcon((index < config.SpecialIconIDLength) ? config.SpecialIconID(index) : null, value2);
		InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
		{
			ActionOrAxisName = value2
		};
		KeyComponent?.RefreshByActionOrAxis(actionOrAxisKeyItem);
		if (isHoldAction)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("AutoLoop");
		}
		LevelSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
		if (text != null && text.Length > 0)
		{
			int entityIdNoBlueprint = Global.BaseCharacter.GetEntityIdNoBlueprint();
			SSkillInfo skillInfo = EntitySystem.Instance.Get(entityIdNoBlueprint).GetComponent<CharacterSkillComponent>().GetSkillInfo(int.Parse(text));
			if ((UnrealScriptStructProxy)(object)skillInfo != (UnrealScriptStructProxy)null)
			{
				FSoftObjectPath skillIcon = skillInfo.SkillIcon;
				SetSpriteByPath((skillIcon != null) ? ((object)skillIcon.AssetPathName/*cast due to constrained. prefix*/).ToString() : null, GetSprite(0), setSize: false, EUiViewName.ComboTeachingView);
			}
		}
		if (config.IconTagTextLength > index && config.IconTagText(index) != "")
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), config.IconTagText(index));
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(7), (index < config.IconTextLength) ? config.IconText(index) : null);
		LguiUtil.Instance.ReplaceWildCard(GetText(7));
		GetSprite(3).SetFillAmount(0f);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(Data.IsShowTag);
		}
		((UUIItem)GetSprite(3)).SetUIActive(isHoldAction);
		GetItem(10).SetUIActive(isHoldAction);
	}

	public void Refresh()
	{
		if (Data != null)
		{
			int currentNodeIndex = ComboTeachingModel.Instance.CurrentNodeIndex;
			if (currentNodeIndex == Data.Index)
			{
				((UUIItem)GetSprite(1)).SetUIActive(false);
				((UUIItem)GetSprite(2)).SetUIActive(false);
				GetItem(6).SetUIActive(true);
			}
			else if (currentNodeIndex < Data.Index)
			{
				((UUIItem)GetSprite(1)).SetUIActive(false);
				((UUIItem)GetSprite(2)).SetUIActive(false);
				GetItem(6).SetUIActive(false);
			}
			else if (currentNodeIndex > Data.Index)
			{
				((UUIItem)GetSprite(1)).SetUIActive(true);
				((UUIItem)GetSprite(2)).SetUIActive(false);
				GetItem(6).SetUIActive(false);
			}
		}
	}

	public void PlayFailAnimation()
	{
		((UUIItem)GetSprite(2)).SetUIActive(true);
		LevelSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer.PlayLevelSequenceByName("ClickRigMIs");
	}

	public void PlaySuccessAnimation()
	{
		((UUIItem)GetSprite(1)).SetUIActive(true);
		LevelSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer.PlayLevelSequenceByName("ClickRigMIs");
	}

	public void OnPress(EInputAction action, float time)
	{
		CheckKeyCondition param = new CheckKeyCondition
		{
			ActionKey = action,
			ActionType = EComboKeyType.Press
		};
		if (Data.SuccessCondition.GetConditionType() == 10)
		{
			CheckSuccessDelay(param);
		}
		if (ComboTeachingModel.Instance.CheckFailCondition(Data, EComboTeachingFailCondition.PressKey))
		{
			CheckFailDelay(param);
		}
	}

	public void OnRelease(EInputAction action, float time)
	{
		HoldTime = 0f;
		GetSprite(3).SetFillAmount(0f);
		LevelSequencePlayer.StopSequenceByKey("LongPress");
		if (Data.IsHoldAction)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("AutoLoop");
		}
		if (!Data.IsEmit && Data.IsHoldAction)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(Data.IsShowTag);
			}
		}
		GetItem(8).SetUIActive(false);
		GetItem(6).SetUIActive(true);
		CheckKeyCondition param = new CheckKeyCondition
		{
			ActionKey = action,
			ActionType = EComboKeyType.Release
		};
		if (Data.SuccessCondition.GetConditionType() == 10)
		{
			CheckSuccessDelay(param);
		}
		if (ComboTeachingModel.Instance.CheckFailCondition(Data, EComboTeachingFailCondition.PressKey))
		{
			CheckFailDelay(param);
		}
	}

	public void OnHold(EInputAction action, float time)
	{
		if (Data.IsHoldAction && action == CheckAction)
		{
			if (HoldTime < Data.HoldTotalTime)
			{
				_ = Data.HoldTotalTime;
			}
			HoldTime = time;
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(Data.IsShowTag);
			}
			GetSprite(3).SetFillAmount(HoldTime / Data.HoldTotalTime);
			if (LevelSequencePlayer.GetCurrentSequence() != "LongPress")
			{
				LevelSequencePlayer.PlayLevelSequenceByName("LongPress");
				GetItem(8).SetUIActive(true);
				GetItem(6).SetUIActive(false);
			}
			CheckKeyCondition param = new CheckKeyCondition
			{
				ActionKey = action,
				ActionType = EComboKeyType.Hold,
				HoldTime = time
			};
			if (Data.SuccessCondition.GetConditionType() == 11)
			{
				CheckSuccessDelay(param);
			}
			if (ComboTeachingModel.Instance.CheckFailCondition(Data, EComboTeachingFailCondition.HoldKey))
			{
				CheckFailDelay(param);
			}
		}
	}

	public void OnUseSkill(int skillId)
	{
		EComboTeachingFailCondition condition = EComboTeachingFailCondition.SkillIdChecker;
		if (Data.IsHoldAction)
		{
			condition = EComboTeachingFailCondition.HoldSkillIdChecker;
		}
		if (ComboTeachingModel.Instance.CheckFailCondition(Data, condition))
		{
			CheckFailDelay();
		}
	}

	public void OnTick(float delta)
	{
		if (!Data.IsEmit)
		{
			if (Data.NeedTickSummon)
			{
				ComboTeachingModel.Instance.CheckSummonBuffAdd(Data);
			}
			if (Data.SuccessCondition != null && (Data.SuccessCondition.Type != EComboTeachingCheckType.Update || !CheckSuccessCondition()))
			{
				CheckFailCondition();
			}
		}
	}

	public void CheckSuccessDelay(IBaseCheckConditionInfo? param = null)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		if (Data.SuccessDelay == 0f)
		{
			CheckSuccessCondition(param);
			return;
		}
		if (Data.SuccessHandle != null)
		{
			if (TimerSystem.Instance.Has(Data.SuccessHandle))
			{
				TimerSystem.Instance.Remove(Data.SuccessHandle);
			}
			Data.SuccessHandle = null;
		}
		Data.SuccessHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			CheckSuccessCondition(param);
		}), Data.SuccessDelay, (Stat)null, (string)null, true, 1f);
	}

	public bool CheckSuccessCondition(IBaseCheckConditionInfo? param = null)
	{
		if (Data.SuccessCondition.Check(Data, param) && !Data.IsEmit)
		{
			if (!EventSystem.Instance.Emit(EEventName.ComboTeachingNodeEnd, this, p2: true))
			{
				return false;
			}
			LevelSequencePlayer.StopSequenceByKey("LongPress");
			LevelSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			LevelSequencePlayer.PlayLevelSequenceByName("ClickRigMIs");
			GetItem(8).SetUIActive(false);
			Data.IsEmit = true;
			return true;
		}
		return false;
	}

	public void CheckFailCondition()
	{
		if (Data.IsEmit)
		{
			return;
		}
		bool flag = false;
		string text = "";
		foreach (BaseCheckCondition item in Data.FailUpdateCondition)
		{
			bool flag2 = item.Check(Data);
			if (flag2)
			{
				text += $"{(EComboTeachingFailCondition)item.GetConditionType()}={item.OriginString};";
			}
			flag = flag2 | flag;
		}
		if (flag && EventSystem.Instance.Emit(EEventName.ComboTeachingNodeEnd, this, p2: false))
		{
			LevelSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			LevelSequencePlayer.PlayLevelSequenceByName("ClickRigMIs");
			Data.IsEmit = true;
		}
	}

	public void CheckFailDelay(IBaseCheckConditionInfo? param = null)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		if (Data.FailDelay == 0f)
		{
			CheckFailEventCondition(param);
			return;
		}
		if (Data.FailHandle != null)
		{
			if (TimerSystem.Instance.Has(Data.FailHandle))
			{
				TimerSystem.Instance.Remove(Data.FailHandle);
			}
			Data.FailHandle = null;
		}
		Data.FailHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			CheckFailEventCondition(param);
		}), Data.FailDelay, (Stat)null, (string)null, true, 1f);
	}

	public void CheckFailEventCondition(IBaseCheckConditionInfo? param = null)
	{
		if (Data.IsEmit)
		{
			return;
		}
		bool flag = false;
		string text = "";
		foreach (BaseCheckCondition item in Data.FailEventCondition)
		{
			bool flag2 = item.Check(Data, param);
			if (flag2)
			{
				text += $"{(EComboTeachingFailCondition)item.GetConditionType()}={item.OriginString};";
			}
			flag = flag2 | flag;
		}
		if (flag && EventSystem.Instance.Emit(EEventName.ComboTeachingNodeEnd, this, p2: false))
		{
			LevelSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			LevelSequencePlayer.PlayLevelSequenceByName("ClickRigMIs");
			Data.IsEmit = true;
		}
	}

	public void OnBulletHit(HitInformation hitInfo)
	{
		int conditionType = Data.SuccessCondition.GetConditionType();
		if (conditionType == 9 || conditionType == 1)
		{
			CharacterSkillComponent component = hitInfo.Attacker.GetComponent<CharacterSkillComponent>();
			CheckSkillHitCondition param = new CheckSkillHitCondition
			{
				HitSkillId = (component?.CurrentSkill?.SkillId).GetValueOrDefault(),
				BulletId = hitInfo.BulletId
			};
			CheckSuccessDelay(param);
		}
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int index = Data.Index;
		ComboTeaching config = Data.Config;
		if (index < config.KeyIDLength && !string.IsNullOrEmpty(config.KeyID(index)))
		{
			string key = config.KeyID(index).Split(';')[0].Split('#')[0];
			ComboTeachingNodeDefine.KeyMap.TryGetValue(key, out var value);
			CheckAction = value;
			ComboTeachingNodeDefine.ActionMap.TryGetValue(key, out string value2);
			if (value2 == null)
			{
				value2 = "";
			}
			value2 = ApplySpecialIcon((index < config.SpecialIconIDLength) ? config.SpecialIconID(index) : null, value2);
			InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
			{
				ActionOrAxisName = value2
			};
			KeyComponent?.RefreshByActionOrAxis(actionOrAxisKeyItem);
		}
	}

	private string ApplySpecialIcon(string special, string defaultKeyName)
	{
		if (string.IsNullOrEmpty(special) || special == "0")
		{
			return defaultKeyName;
		}
		string[] array = special.Split('#');
		int num = (Info.Instance.IsInGamepad() ? 1 : (Info.Instance.IsInTouch() ? 2 : 0));
		if (array.Length <= num)
		{
			return defaultKeyName;
		}
		string text = array[num];
		if (string.IsNullOrEmpty(text) || text == "0")
		{
			return defaultKeyName;
		}
		return text;
	}
}
