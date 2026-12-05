using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsTalentTreeSkillInfoPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTalentTreeSkillInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTalentTreeSkillInfoPanel survivorsTalentTreeSkillInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsTalentTreeSkillInfoPanel.CostItem = new CommonCostItem();
					survivorsTalentTreeSkillInfoPanel.ConfirmBtnItem = new ButtonItem();
					survivorsTalentTreeSkillInfoPanel.LockTipsItem = new FunctionalPanelConditionLock();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						survivorsTalentTreeSkillInfoPanel.CostItem.CreateThenShowByActorAsync(((UActorComponent)survivorsTalentTreeSkillInfoPanel.GetItem(11)).GetOwner()),
						survivorsTalentTreeSkillInfoPanel.ConfirmBtnItem.CreateThenShowByActorAsync(((UActorComponent)survivorsTalentTreeSkillInfoPanel.GetItem(14)).GetOwner()),
						survivorsTalentTreeSkillInfoPanel.LockTipsItem.CreateThenShowByActorAsync(((UActorComponent)survivorsTalentTreeSkillInfoPanel.GetItem(12)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				survivorsTalentTreeSkillInfoPanel.ConfirmBtnItem.SetFunction(survivorsTalentTreeSkillInfoPanel.OnClickConfirmBtn);
				survivorsTalentTreeSkillInfoPanel.ItemLayout = new GenericLayout<SurvivorsTalentTreeMediumItemGrid, int>((UUILayoutBase)(object)survivorsTalentTreeSkillInfoPanel.GetHorizontalLayout(9), survivorsTalentTreeSkillInfoPanel.InitGridItem);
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
	private struct _003CRefreshAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTalentTreeSkillInfoPanel _003C_003E4__this;

		public SurvivorsTalentNode talentNode;

		private Nullable _003CnodeConfig_003E5__2;

		private Nullable _003CeffectConfig_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0335: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0369: Unknown result type (might be due to invalid IL or missing references)
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTalentTreeSkillInfoPanel survivorsTalentTreeSkillInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0146;
				}
				survivorsTalentTreeSkillInfoPanel.TalentNode = talentNode;
				_003CnodeConfig_003E5__2 = SurvivorsRogueConfig.Instance.GetTalentTreeNode(talentNode.NodeId);
				SurvivorsTalentTree value;
				SurvivorsTalentEffect value2;
				if (_003CnodeConfig_003E5__2.HasValue)
				{
					_003CeffectConfig_003E5__3 = SurvivorsRogueConfig.Instance.GetTalentTreeEffect(talentNode.EffectId);
					if (_003CeffectConfig_003E5__3.HasValue)
					{
						UniTask[] array = new UniTask[2];
						value = _003CnodeConfig_003E5__2.Value;
						array[0] = survivorsTalentTreeSkillInfoPanel.SetSpriteAsync(value.Icon, survivorsTalentTreeSkillInfoPanel.GetSprite(4), setSize: false);
						GenericLayout<SurvivorsTalentTreeMediumItemGrid, int>? itemLayout = survivorsTalentTreeSkillInfoPanel.ItemLayout;
						value2 = _003CeffectConfig_003E5__3.Value;
						array[1] = itemLayout.RefreshByDataAsync(value2.GetUnlockItemBytes().ToArray() ?? Array.Empty<int>());
						UniTask val2 = UniTask.WhenAll(array);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_0146;
					}
				}
				goto end_IL_000e;
				IL_0146:
				val.GetResult();
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = survivorsTalentTreeSkillInfoPanel.GetText(5);
				value2 = _003CeffectConfig_003E5__3.Value;
				instance.SetLocalTextNew(text, value2.Title);
				List<string> list = new List<string>();
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					value2 = _003CeffectConfig_003E5__3.Value;
					if (num3 >= value2.DescParamsLength)
					{
						break;
					}
					value2 = _003CeffectConfig_003E5__3.Value;
					list.Add(value2.DescParams(num2));
					num2++;
				}
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = survivorsTalentTreeSkillInfoPanel.GetText(7);
				value2 = _003CeffectConfig_003E5__3.Value;
				instance2.SetLocalTextNew(text2, value2.Desc, list);
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					value2 = _003CeffectConfig_003E5__3.Value;
					if (num5 >= value2.ConsumeLength)
					{
						break;
					}
					value2 = _003CeffectConfig_003E5__3.Value;
					DicIntInt value3 = value2.Consume(num4).Value;
					int key = value3.Key;
					int value4 = value3.Value;
					survivorsTalentTreeSkillInfoPanel.CostItem.UpdateItem(key, value4);
					survivorsTalentTreeSkillInfoPanel.CostItem.RefreshCountEnableState();
					num4++;
				}
				ESurvivorsTalentNodeStatus status = survivorsTalentTreeSkillInfoPanel.TalentNode.Status;
				bool flag = status == ESurvivorsTalentNodeStatus.Lock;
				bool flag2 = status == ESurvivorsTalentNodeStatus.Upgraded;
				bool flag3 = status == ESurvivorsTalentNodeStatus.CanUpgrade;
				SurvivorsActivityData? activityData = SurvivorsRogueModel.Instance.ActivityData;
				bool enableClick = activityData.IsEnoughUpgradeNode(survivorsTalentTreeSkillInfoPanel.TalentNode);
				bool flag4 = activityData.IsPreNodeUpgraded(survivorsTalentTreeSkillInfoPanel.TalentNode);
				survivorsTalentTreeSkillInfoPanel.GetItem(12).SetUIActive(!flag4 | flag);
				survivorsTalentTreeSkillInfoPanel.GetItem(13).SetUIActive(flag2);
				survivorsTalentTreeSkillInfoPanel.GetItem(14).SetUIActive(flag4 & flag3);
				((UUIItem)survivorsTalentTreeSkillInfoPanel.GetSprite(2)).SetUIActive(flag2);
				((UUIItem)survivorsTalentTreeSkillInfoPanel.GetSprite(3)).SetUIActive(!flag2);
				survivorsTalentTreeSkillInfoPanel.LockTipsItem.SetTextByTextId("SurvivorsTalentTreePreLock");
				if (flag)
				{
					FunctionalPanelConditionLock? lockTipsItem = survivorsTalentTreeSkillInfoPanel.LockTipsItem;
					value = _003CnodeConfig_003E5__2.Value;
					lockTipsItem.SetTextByTextId(value.UnlockConditionDesc);
				}
				UUISprite? sprite = survivorsTalentTreeSkillInfoPanel.GetSprite(15);
				Dictionary<ESurvivorsTalentEffectShowType, string> effectShowTypeColorRecord = SurvivorsActivityDefine.effectShowTypeColorRecord;
				value2 = _003CeffectConfig_003E5__3.Value;
				((UUIItem)sprite).SetColor(FColor.FromHex(effectShowTypeColorRecord[(ESurvivorsTalentEffectShowType)value2.ShowType]));
				LguiUtil instance3 = LguiUtil.Instance;
				UUIText? text3 = survivorsTalentTreeSkillInfoPanel.GetText(1);
				value2 = _003CeffectConfig_003E5__3.Value;
				instance3.SetLocalTextNew(text3, value2.Tag);
				survivorsTalentTreeSkillInfoPanel.ConfirmBtnItem.SetEnableClick(enableClick);
				value = _003CnodeConfig_003E5__2.Value;
				if (value.Type == 3)
				{
					survivorsTalentTreeSkillInfoPanel.GetItem(6).SetUIActive(false);
					survivorsTalentTreeSkillInfoPanel.GetItem(8).SetUIActive(true);
				}
				else
				{
					survivorsTalentTreeSkillInfoPanel.GetItem(6).SetUIActive(true);
					survivorsTalentTreeSkillInfoPanel.GetItem(8).SetUIActive(false);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnodeConfig_003E5__2 = null;
				_003CeffectConfig_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnodeConfig_003E5__2 = null;
			_003CeffectConfig_003E5__3 = null;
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

	private SurvivorsTalentNode TalentNode;

	private ButtonItem? ConfirmBtnItem;

	private CommonCostItem CostItem;

	private GenericLayout<SurvivorsTalentTreeMediumItemGrid, int>? ItemLayout;

	private FunctionalPanelConditionLock? LockTipsItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(15, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIHorizontalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private SurvivorsTalentTreeMediumItemGrid InitGridItem()
	{
		return new SurvivorsTalentTreeMediumItemGrid();
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__8))]
	public UniTask RefreshAsync(SurvivorsTalentNode talentNode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.talentNode = talentNode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickConfirmBtn(int _)
	{
		if (!CostItem.IsEnough)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsTalentTreeNotEnough");
			return;
		}
		Nullable effectConfig = SurvivorsRogueConfig.Instance.GetTalentTreeEffect(TalentNode.EffectId);
		if (!effectConfig.HasValue)
		{
			return;
		}
		SurvivorsActivityController.Instance.SurvivorsTalentLevelUpRequest(TalentNode.NodeId, () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			SurvivorsTalentEffect value = effectConfig.Value;
			if (value.ShowType == 1)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsTalentTreeUnlocked");
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.SurvivorsTalentUnlockView, effectConfig);
			}
		});
	}
}
