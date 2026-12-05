using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Common.CardDetail;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;

public class PhantomArenaBattleDetailsTips : UiPanelBase
{
	private class EComponentDefine
	{
		public const int DescRootItem = 0;

		public const int EntryRootItem = 1;

		public const int CardDetailsItem = 2;

		public const int EntryDescLayout = 3;

		public const int EntryDescLayoutItem = 4;

		public const int CardDescBtn = 5;

		public const int BtnMask = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitDetailsItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsTips phantomArenaBattleDetailsTips = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleDetailsTips.DetailItem = new CardDetailItem();
					UniTask val = phantomArenaBattleDetailsTips.DetailItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaBattleDetailsTips.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDetailsItem_003Ed__15>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitMaskButton_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsTips phantomArenaBattleDetailsTips = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleDetailsTips.MaskButton = new DynamicMaskButton();
					phantomArenaBattleDetailsTips.MaskButton.SetButtonFunction(phantomArenaBattleDetailsTips.OnMaskBtnClick);
					UniTask val = phantomArenaBattleDetailsTips.MaskButton.Init(phantomArenaBattleDetailsTips.MaskAttach);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMaskButton_003Ed__16>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				phantomArenaBattleDetailsTips.MaskButton.GetRootItem().SetAsFirstHierarchy();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsTips phantomArenaBattleDetailsTips = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleDetailsTips.MaskButton = new DynamicMaskButton();
					phantomArenaBattleDetailsTips.MaskButton.SetButtonFunction(phantomArenaBattleDetailsTips.OnMaskBtnClick);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						phantomArenaBattleDetailsTips.InitDetailsItem(),
						phantomArenaBattleDetailsTips.InitMaskButton()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				phantomArenaBattleDetailsTips.IsEntryShow = false;
				phantomArenaBattleDetailsTips.RefreshEntryShowState();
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

	protected CardDetailItem DetailItem;

	protected CardDetailEntryDescLayoutItem EntryDescLayoutItem;

	protected UiSequencePlayer Sequence;

	protected DynamicMaskButton MaskButton;

	protected UUIItem MaskAttach;

	protected bool IsEntryShow;

	public EPhantomArenaBattleShowTipsType ShowTipsType;

	public bool IsInActive;

	public EPhantomArenaBattleDetailsTipsShowType ShowType;

	protected Action BtnBottomCb;

	protected readonly Vector TempWorldPos = Vector.Create();

	protected readonly Transform ItemWorldTrans = Transform.Create();

	protected TimerHandle TimerHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUILayoutBase)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnCardDescBtnClick)),
			(6, new Action(OnClickBottomMask))
		};
	}

	[AsyncStateMachine(typeof(_003CInitDetailsItem_003Ed__15))]
	protected UniTask InitDetailsItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDetailsItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDetailsItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitMaskButton_003Ed__16))]
	protected UniTask InitMaskButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMaskButton_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMaskButton_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		Sequence = new UiSequencePlayer(RootItem);
		Sequence.BindOnEndSequenceEvent(SequenceEnd);
		EntryDescLayoutItem = new CardDetailEntryDescLayoutItem(GetLayoutBase(3), GetItem(4));
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
		MaskButton?.Destroy();
		RemoveTimeHandler();
	}

	private void SequenceEnd(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			SetActive(visibility: false);
		}
	}

	public void RefreshByTaskData(PhantomArenaCardTaskData taskData)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(taskData.TaskCardConfigId);
		Dictionary<int, int> dictionary = phantomBattleCardConfig.InitAttack();
		int attack = (dictionary.TryGetValue(0, out var value) ? value : 0);
		int life = (dictionary.TryGetValue(1, out var value2) ? value2 : 0);
		List<CardDetailFactorDescItemData> list = new List<CardDetailFactorDescItemData>();
		Span<int> cardFactorIdBytes = phantomBattleCardConfig.GetCardFactorIdBytes();
		for (int i = 0; i < cardFactorIdBytes.Length; i++)
		{
			int factorConfigId = cardFactorIdBytes[i];
			CardDetailFactorDescItemData cardDetailFactorDescItemData = new CardDetailFactorDescItemData();
			cardDetailFactorDescItemData.FactorConfigId = factorConfigId;
			cardDetailFactorDescItemData.IsActive = false;
			list.Add(cardDetailFactorDescItemData);
		}
		PhantomBattleFourCTask phantomArenaFourTask = PhantomArenaConfig.Instance.GetPhantomArenaFourTask(taskData.TaskCardConfigId);
		int conditionDescCurrentProgress = taskData.GetConditionDescCurrentProgress(phantomArenaFourTask.TaskDescConditionId);
		CardDetailTaskData taskData2 = new CardDetailTaskData
		{
			Desc = phantomArenaFourTask.TaskDesc,
			CurrentProgress = conditionDescCurrentProgress
		};
		CardAttributeData attributeData = new CardAttributeData
		{
			Cost = phantomBattleCardConfig.Cost,
			Attack = attack,
			Life = life
		};
		CardDescriptionData cardDescriptionData = new CardDescriptionData
		{
			Description = phantomBattleCardConfig.CardEffectDescription,
			DescriptionParams = new List<string>(phantomBattleCardConfig.CardEffectDescriptionParams())
		};
		CardDetailItemData data = new CardDetailItemData
		{
			Name = phantomBattleCardConfig.Name,
			AttributeData = attributeData,
			CardDescriptionData = cardDescriptionData,
			FactorDataList = list,
			TaskData = taskData2
		};
		DetailItem.Refresh(data);
		EntryDescLayoutItem.RefreshByCardConfig(phantomBattleCardConfig);
	}

	private List<CardDetailFactorDescItemData> GetFactorDataList(PhantomCardData cardData)
	{
		if (cardData.IsTool)
		{
			return new List<CardDetailFactorDescItemData>();
		}
		List<CardDetailFactorDescItemData> list = new List<CardDetailFactorDescItemData>();
		foreach (int extraFactor in cardData.ExtraFactors)
		{
			CardDetailFactorDescItemData cardDetailFactorDescItemData = new CardDetailFactorDescItemData();
			cardDetailFactorDescItemData.FactorConfigId = extraFactor;
			cardDetailFactorDescItemData.IsActive = true;
			list.Add(cardDetailFactorDescItemData);
		}
		foreach (int unActiveFactor in cardData.UnActiveFactors)
		{
			CardDetailFactorDescItemData cardDetailFactorDescItemData2 = new CardDetailFactorDescItemData();
			cardDetailFactorDescItemData2.FactorConfigId = unActiveFactor;
			cardDetailFactorDescItemData2.IsActive = false;
			list.Add(cardDetailFactorDescItemData2);
		}
		return list;
	}

	private CardAttributeData GetAttributeData(PhantomCardData cardData)
	{
		if (cardData.IsTool)
		{
			return null;
		}
		int fightValueByAttr = cardData.GetFightValueByAttr((PhantomBattleCardAttr)0);
		int fightValueByAttr2 = cardData.GetFightValueByAttr((PhantomBattleCardAttr)1);
		int fightValueByAttr3 = cardData.GetFightValueByAttr((PhantomBattleCardAttr)2);
		return new CardAttributeData
		{
			Cost = fightValueByAttr3,
			Attack = fightValueByAttr,
			Life = fightValueByAttr2
		};
	}

	private CardDescriptionData GetCardDescriptionData(PhantomCardData cardData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (cardData.IsTool)
		{
			return null;
		}
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardData.ConfigId);
		return new CardDescriptionData
		{
			Description = phantomBattleCardConfig.CardEffectDescription,
			DescriptionParams = new List<string>(phantomBattleCardConfig.CardEffectDescriptionParams())
		};
	}

	private CardDetailDurationData GetDurationData(PhantomCardData cardData)
	{
		if (cardData.HasDurability)
		{
			return new CardDetailDurationData
			{
				DurationDesc = cardData.Durable + "/" + cardData.DurableMax
			};
		}
		return null;
	}

	private CardDetailActiveSkillData GetActiveSkillData(PhantomCardData cardData)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (cardData.HasClickActiveSkill)
		{
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardData.ConfigId);
			return new CardDetailActiveSkillData
			{
				Desc = phantomBattleCardConfig.DurableSkillDescription,
				Params = new List<string>(phantomBattleCardConfig.DurableSkillDescriptionParams())
			};
		}
		return null;
	}

	private CardDetailPassiveSkillData GetPassiveSkillData(PhantomCardData cardData)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (cardData.IsField)
		{
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardData.ConfigId);
			string textKey = ((!(cardData.IsNpcCard ? PhantomArenaBattleModel.Instance.OpponentData.IsFieldActive : PhantomArenaBattleModel.Instance.OwnData.IsFieldActive)) ? "PhantomBattle_1143" : "PhantomBattle_1144");
			CardDetailConditionInData inData = new CardDetailConditionInData
			{
				TextArg = new TableTextArgNew(textKey)
			};
			CardDetailPassiveSkillFieldData fieldData = new CardDetailPassiveSkillFieldData
			{
				InData = inData
			};
			CardDetailEffectCountData effectCountData = null;
			if (cardData.HasCountSkill)
			{
				effectCountData = new CardDetailEffectCountData
				{
					CurrentEffectCount = cardData.CurEffectCount,
					TotalEffectCount = cardData.MaxEffectCount
				};
			}
			return new CardDetailPassiveSkillData
			{
				Desc = (cardData.HasCountSkill ? phantomBattleCardConfig.CountSkillDescription : phantomBattleCardConfig.CardEffectDescription),
				Params = (cardData.HasCountSkill ? new List<string>(phantomBattleCardConfig.CountSkillDescriptionParams()) : new List<string>(phantomBattleCardConfig.CardEffectDescriptionParams())),
				FieldData = fieldData,
				EffectCountData = effectCountData
			};
		}
		return null;
	}

	private CardDetailPassiveSkillData GetCountSkillData(PhantomCardData cardData)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (cardData.HasCountSkill)
		{
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardData.ConfigId);
			CardDetailEffectCountData effectCountData = new CardDetailEffectCountData
			{
				CurrentEffectCount = cardData.CurEffectCount,
				TotalEffectCount = cardData.MaxEffectCount
			};
			return new CardDetailPassiveSkillData
			{
				Desc = phantomBattleCardConfig.CountSkillDescription,
				Params = new List<string>(phantomBattleCardConfig.CountSkillDescriptionParams()),
				EffectCountData = effectCountData
			};
		}
		return null;
	}

	private CardDetailRemainRoundData GetRemainRoundData(PhantomCardData cardData)
	{
		if (cardData.IsCopy)
		{
			return new CardDetailRemainRoundData
			{
				RemainRound = 1
			};
		}
		return null;
	}

	private void RefreshByNormalCardData(PhantomCardData cardData)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		List<CardDetailFactorDescItemData> factorDataList = GetFactorDataList(cardData);
		CardAttributeData attributeData = GetAttributeData(cardData);
		CardDescriptionData cardDescriptionData = GetCardDescriptionData(cardData);
		CardDetailDurationData durationData = GetDurationData(cardData);
		CardDetailActiveSkillData activeSkillData = GetActiveSkillData(cardData);
		CardDetailPassiveSkillData countSkillData = GetCountSkillData(cardData);
		CardDetailRemainRoundData remainRoundData = GetRemainRoundData(cardData);
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardData.ConfigId);
		CardDetailItemData data = new CardDetailItemData
		{
			Name = phantomBattleCardConfig.Name,
			AttributeData = attributeData,
			CardDescriptionData = cardDescriptionData,
			FactorDataList = factorDataList,
			DurationData = durationData,
			ActiveSkillData = activeSkillData,
			PassiveSkillData = countSkillData,
			RemainRoundData = remainRoundData
		};
		DetailItem.Refresh(data);
		EntryDescLayoutItem.RefreshByCardConfig(phantomBattleCardConfig);
	}

	private void RefreshByFieldCardData(PhantomCardData cardData)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		CardDetailActiveSkillData activeSkillData = GetActiveSkillData(cardData);
		CardDetailPassiveSkillData passiveSkillData = GetPassiveSkillData(cardData);
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardData.ConfigId);
		CardDetailItemData data = new CardDetailItemData
		{
			Name = phantomBattleCardConfig.Name,
			ActiveSkillData = activeSkillData,
			PassiveSkillData = passiveSkillData
		};
		DetailItem.Refresh(data);
		EntryDescLayoutItem.RefreshByCardConfig(phantomBattleCardConfig);
	}

	private void CalculateTriggerItemPosition(UUIItem triggerItem)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (triggerItem != null)
		{
			Vector tempWorldPos = TempWorldPos;
			FVectorDouble val = ((USceneComponent)triggerItem).D_K2_GetComponentLocation();
			tempWorldPos.FromUeVector(ref val);
			Transform itemWorldTrans = ItemWorldTrans;
			FTransform val2 = ((USceneComponent)ParentUiItem).K2_GetComponentToWorld();
			itemWorldTrans.FromUeTransform(ref val2);
			ItemWorldTrans.InverseTransformPosition(TempWorldPos, TempWorldPos);
			UUIItem? originalItem = GetOriginalItem();
			if (originalItem != null)
			{
				originalItem.SetUIRelativeLocation(TempWorldPos.ToUeVectorOld());
			}
		}
	}

	private void RefreshPivotAndOffset(IPhantomArenaBattleDetailsTipsData tipsData)
	{
		ShowType = tipsData.ShowType;
		if (tipsData.PositionType == EPhantomArenaBattleDetailsPositionType.LeftTop)
		{
			GetItem(0).SetHierarchyIndex(0);
			SetPivotAndResetOffset(0f, 1f);
		}
		else if (tipsData.PositionType == EPhantomArenaBattleDetailsPositionType.RightTop)
		{
			GetItem(1).SetHierarchyIndex(0);
			SetPivotAndResetOffset(1f, 1f);
		}
		else if (tipsData.PositionType == EPhantomArenaBattleDetailsPositionType.LeftBottom)
		{
			GetItem(0).SetHierarchyIndex(0);
			SetPivotAndResetOffset(0f, 0f);
		}
		else
		{
			GetItem(1).SetHierarchyIndex(0);
			SetPivotAndResetOffset(1f, 0f);
		}
	}

	private void AddTimeHandler()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RemoveTimeHandler();
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			CheckMouseInTip();
		}), 100f, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimeHandler()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void ShowTips()
	{
		RemoveTimeHandler();
		SetActive(visibility: true);
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		Sequence.PlaySequence("Start");
	}

	private void HideTips()
	{
		RemoveTimeHandler();
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		Sequence.PlaySequence("Close");
		ShowType = EPhantomArenaBattleDetailsTipsShowType.None;
	}

	private void CheckMouseInTip()
	{
		if (RootItem == null)
		{
			RemoveTimeHandler();
			return;
		}
		ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0, createIfNotExist: true);
		if (pointerEventData == null || !pointerEventData.enterComponentStack.Contains((USceneComponent)(object)RootItem))
		{
			HideTips();
		}
	}

	public void RefreshByCardData(PhantomCardData cardData)
	{
		if (cardData.IsField)
		{
			RefreshByFieldCardData(cardData);
		}
		else
		{
			RefreshByNormalCardData(cardData);
		}
	}

	public void SetTipsPositionByAttachItem(IPhantomArenaBattleDetailsTipsData tipsData)
	{
		UUIItem? originalItem = GetOriginalItem();
		if (originalItem != null)
		{
			originalItem.SetUIParent(tipsData.AttachItem, false);
		}
		RefreshPivotAndOffset(tipsData);
	}

	public void SetTipsPositionByTriggerItem(IPhantomArenaBattleDetailsTipsData tipsData)
	{
		RefreshPivotAndOffset(tipsData);
		CalculateTriggerItemPosition(tipsData.TriggerItem);
	}

	public void SetTipsActive(EPhantomArenaBattleShowTipsType showType)
	{
		bool flag = showType == EPhantomArenaBattleShowTipsType.DetailsTips || showType == EPhantomArenaBattleShowTipsType.FieldDetailsTips;
		if (IsInActive == flag)
		{
			return;
		}
		IsInActive = flag;
		EPhantomArenaBattleShowTipsType showTipsType = ShowTipsType;
		ShowTipsType = showType;
		if (IsInActive)
		{
			ShowTips();
			return;
		}
		switch (showTipsType)
		{
		case EPhantomArenaBattleShowTipsType.DetailsTips:
			HideTips();
			break;
		case EPhantomArenaBattleShowTipsType.FieldDetailsTips:
			AddTimeHandler();
			break;
		}
	}

	public void SetPivotAndResetOffset(float pivotX, float pivotY)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? originalItem = GetOriginalItem();
		if (originalItem != null)
		{
			originalItem.SetPivot(new FVector2D(pivotX, pivotY));
		}
		UUIItem? originalItem2 = GetOriginalItem();
		if (originalItem2 != null)
		{
			originalItem2.SetAnchorOffset(new FVector2D(0f, 0f));
		}
	}

	private void ShowMaskButton()
	{
		MaskButton.SetActive(visibility: true);
	}

	private void HideMaskButton()
	{
		MaskButton.SetActive(visibility: false);
	}

	public void SetMaskAttach(UUIItem uiItem)
	{
		MaskAttach = uiItem;
	}

	public void ShowEntry()
	{
		if (!IsEntryShow)
		{
			IsEntryShow = true;
			RefreshEntryShowState();
		}
	}

	public void HideEntry()
	{
		if (IsEntryShow)
		{
			IsEntryShow = false;
			RefreshEntryShowState();
		}
	}

	public void RefreshEntryShowState()
	{
		GetItem(1).SetUIActive(IsEntryShow);
	}

	private void OnCardDescBtnClick()
	{
		ShowEntry();
		ShowMaskButton();
	}

	private void OnMaskBtnClick()
	{
		HideEntry();
		HideMaskButton();
	}

	public void SetBtnMaskCallback(Action cb)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		BtnBottomCb = cb;
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
		}
	}

	private void OnClickBottomMask()
	{
		BtnBottomCb?.Invoke();
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		switch (configParams[0])
		{
		case "CardEffect":
		case "CardAttr":
		case "Task":
			return DetailItem?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "CardFullInfo":
		{
			UUIItem item = GetItem(0);
			if (item == null)
			{
				return null;
			}
			return new UUIItem[2] { item, item };
		}
		default:
			return null;
		}
	}
}
