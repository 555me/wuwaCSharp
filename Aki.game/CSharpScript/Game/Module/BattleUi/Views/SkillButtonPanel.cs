using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.ComboTimeline;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SkillButtonPanel : BattleChildViewPanel
{
	private enum EDesktopChildType
	{
		SkillItem1,
		SkillItem2,
		SkillItem3,
		SkillItem4,
		SkillItem5,
		SkillItem6,
		AimButtonItem,
		LockButtonItem,
		SkillItem7,
		SkillLayout1,
		SkillLayout2
	}

	private enum EPadChildType
	{
		SkillItem1,
		SkillItem2,
		SkillItem3,
		SkillItem4,
		SkillItem5,
		SkillItem6,
		SkillItem7,
		LockButtonItem,
		AimButtonItem,
		SkillItem8,
		SkillItem9
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SkillButtonPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkillButtonPanel skillButtonPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						skillButtonPanel.NewAllBattleSkillItems(),
						skillButtonPanel.NewAllBehaviorButton()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__20>(ref val2, ref this);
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
				skillButtonPanel.SetVisible(EBattleUiVisibleReason.Gamepad, !Info.Instance.IsInGamepad());
				skillButtonPanel.RefreshAllBattleSkillItems();
				skillButtonPanel.RefreshAllBehaviorButton();
				skillButtonPanel.RefreshSkillItemByExploreMode();
				float? floatConfig = ConfigCommonParamById.GetFloatConfig("SkillButtonLayoutAspectRatio");
				if (floatConfig.HasValue)
				{
					skillButtonPanel.AspectRatioThreshold = floatConfig.Value;
				}
				skillButtonPanel.UpdateAspectRatio();
				skillButtonPanel.RefreshSkillItemLayout();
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
	private struct _003CNewAllBattleSkillItems_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SkillButtonPanel _003C_003E4__this;

		private Awaiter<BattleSkillItem[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Invalid comparison between Unknown and I4
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Invalid comparison between Unknown and I4
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Invalid comparison between Unknown and I4
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkillButtonPanel skillButtonPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleSkillItem[]> val;
				if (num != 0)
				{
					SkillButtonPanel skillButtonPanel2 = _003C_003E4__this;
					List<AActor> list = null;
					EOperationType operationType = skillButtonPanel.GetOperationType();
					if ((int)operationType == 2)
					{
						list = new List<AActor>(7)
						{
							((UActorComponent)skillButtonPanel.GetItem(0)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(1)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(2)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(3)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(4)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(5)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(8)).GetOwner()
						};
						UUIItem item = skillButtonPanel.GetItem(9);
						UUIItem item2 = skillButtonPanel.GetItem(10);
						skillButtonPanel.SkillItemLayoutList.Add(new SkillItemLayout
						{
							Item = item,
							Index = 0
						});
						skillButtonPanel.SkillItemLayoutList.Add(new SkillItemLayout
						{
							Item = item2,
							Index = 1
						});
						UUIItem parentAsUIItem = skillButtonPanel.GetItem(8).GetParentAsUIItem();
						if (parentAsUIItem != null)
						{
							parentAsUIItem.SetUIParent(item, false);
						}
					}
					else if ((int)operationType == 1)
					{
						list = new List<AActor>(9)
						{
							((UActorComponent)skillButtonPanel.GetItem(0)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(1)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(2)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(3)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(4)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(5)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(6)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(9)).GetOwner(),
							((UActorComponent)skillButtonPanel.GetItem(10)).GetOwner()
						};
					}
					bool isMobile = (int)operationType == 1;
					val = UniTask.WhenAll<BattleSkillItem>(EnumerableAsyncExtensions.Select<AActor, BattleSkillItem>((IEnumerable<AActor>)list, (Func<AActor, int, UniTask<BattleSkillItem>>)((AActor actor, int index) =>
					{
						//IL_000e: Unknown result type (might be due to invalid IL or missing references)
						return skillButtonPanel2.NewBattleSkillItem(actor, index, isMobile);
					}))).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleSkillItem[]>, _003CNewAllBattleSkillItems_003Ed__28>(ref val, ref this);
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
	private struct _003CNewAllBehaviorButton_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SkillButtonPanel _003C_003E4__this;

		private Awaiter<(BehaviorButton, BehaviorButton)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Invalid comparison between Unknown and I4
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Invalid comparison between Unknown and I4
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkillButtonPanel skillButtonPanel = _003C_003E4__this;
			try
			{
				Awaiter<(BehaviorButton, BehaviorButton)> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0150;
				}
				EOperationType operationType = skillButtonPanel.GetOperationType();
				if ((int)operationType == 2)
				{
					UUIItem item = skillButtonPanel.GetItem(6);
					UUIItem item2 = skillButtonPanel.GetItem(7);
					val = UniTask.WhenAll<BehaviorButton, BehaviorButton>(skillButtonPanel.NewBehaviorButton(((UActorComponent)item).GetOwner(), EBehaviorType.Aim, isToggle: true), skillButtonPanel.NewBehaviorButton(((UActorComponent)item2).GetOwner(), EBehaviorType.LockTarget)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(BehaviorButton, BehaviorButton)>, _003CNewAllBehaviorButton_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_00b3;
				}
				if ((int)operationType == 1)
				{
					UUIItem item3 = skillButtonPanel.GetItem(8);
					UUIItem item4 = skillButtonPanel.GetItem(7);
					val = UniTask.WhenAll<BehaviorButton, BehaviorButton>(skillButtonPanel.NewBehaviorButton(((UActorComponent)item3).GetOwner(), EBehaviorType.Aim, isToggle: true), skillButtonPanel.NewBehaviorButton(((UActorComponent)item4).GetOwner(), EBehaviorType.LockTarget)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(BehaviorButton, BehaviorButton)>, _003CNewAllBehaviorButton_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_0150;
				}
				goto end_IL_000e;
				IL_0150:
				val.GetResult();
				goto end_IL_000e;
				IL_00b3:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewBattleSkillItem_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BattleSkillItem> _003C_003Et__builder;

		public bool isMobile;

		public int inputIndex;

		public SkillButtonPanel _003C_003E4__this;

		public AActor rootActor;

		private Awaiter<BattleSkillExploreItem?> _003C_003Eu__1;

		private Awaiter<BattleSkillItem?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkillButtonPanel skillButtonPanel = _003C_003E4__this;
			BattleSkillItem result2;
			try
			{
				Awaiter<BattleSkillExploreItem> val;
				BattleSkillItem result;
				if (num != 0)
				{
					Awaiter<BattleSkillItem> val2;
					if (num != 1)
					{
						if (isMobile && inputIndex == 3)
						{
							val = skillButtonPanel.NewStaticChildViewAsync<BattleSkillExploreItem>(rootActor, inputIndex).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleSkillExploreItem>, _003CNewBattleSkillItem_003Ed__29>(ref val, ref this);
								return;
							}
							goto IL_0095;
						}
						val2 = skillButtonPanel.NewStaticChildViewAsync<BattleSkillItem>(rootActor, inputIndex).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleSkillItem>, _003CNewBattleSkillItem_003Ed__29>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val2.GetResult();
					goto IL_0113;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0095;
				IL_0113:
				if (!isMobile)
				{
					result?.SetOnVisibleChangedCallback(skillButtonPanel.OnSkillItemVisibleChanged);
				}
				skillButtonPanel.BattleSkillItemList.Add(result);
				result.SetInputFeedbackOnly(ComboTimelineReplayController.IsReplaying);
				result2 = result;
				goto end_IL_000e;
				IL_0095:
				result = val.GetResult();
				goto IL_0113;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CNewBehaviorButton_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BehaviorButton> _003C_003Et__builder;

		public SkillButtonPanel _003C_003E4__this;

		public AActor rootActor;

		public EBehaviorType inputActionType;

		private Awaiter<BehaviorButton?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Invalid comparison between Unknown and I4
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkillButtonPanel skillButtonPanel = _003C_003E4__this;
			BehaviorButton result2;
			try
			{
				Awaiter<BehaviorButton> val;
				if (num != 0)
				{
					val = skillButtonPanel.NewStaticChildViewAsync<BehaviorButton>(rootActor, inputActionType).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BehaviorButton>, _003CNewBehaviorButton_003Ed__33>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BehaviorButton result = val.GetResult();
				skillButtonPanel.BehaviorButtonMap[inputActionType] = result;
				result.SetInputFeedbackOnly(ComboTimelineReplayController.IsReplaying);
				if ((int)skillButtonPanel.GetOperationType() == 2)
				{
					result?.SetOnVisibleChangedCallback(skillButtonPanel.OnSkillItemVisibleChanged);
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	private const float INIT_OFFSET_X = -86f;

	private const int ITEM_WIDTH = 144;

	private const int MOBILE_INDEX_EXPLORE_ITEM = 3;

	private const int SECOND_LAYOUT_START_COUNT = 6;

	[StaticVariableRuleIgnore]
	private static readonly List<string> ActionNameList;

	[StaticVariableRuleIgnore]
	private static readonly Stat RefreshAllBattleSkillItemObject;

	[StaticVariableRuleIgnore]
	private static readonly Stat RefreshSkillItemLayoutStat;

	private readonly List<BattleSkillItem> BattleSkillItemList = new List<BattleSkillItem>();

	private readonly Dictionary<EBehaviorType, BehaviorButton> BehaviorButtonMap = new Dictionary<EBehaviorType, BehaviorButton>();

	private ULGUIPlayTweenComponent? OffsetTweenComp;

	private bool IsInExploreMode;

	private bool OnlyReplayFeedback;

	private readonly List<SkillItemLayout> SkillItemLayoutList = new List<SkillItemLayout>();

	private float AspectRatio = 1.77778f;

	private float AspectRatioThreshold = 1.33333f;

	private TimerHandle? RefreshLayoutTimer;

	protected override void OnStart()
	{
		UseRenderableOnStart();
	}

	protected override void OnRegisterComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		EOperationType operationType = GetOperationType();
		if ((int)operationType != 1)
		{
			if ((int)operationType == 2)
			{
				int num = 11;
				List<(int, Type)> list = new List<(int, Type)>(num);
				CollectionsMarshal.SetCount(list, num);
				Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
				int num2 = 0;
				span[num2] = (0, typeof(UUIItem));
				num2++;
				span[num2] = (1, typeof(UUIItem));
				num2++;
				span[num2] = (2, typeof(UUIItem));
				num2++;
				span[num2] = (3, typeof(UUIItem));
				num2++;
				span[num2] = (4, typeof(UUIItem));
				num2++;
				span[num2] = (5, typeof(UUIItem));
				num2++;
				span[num2] = (6, typeof(UUIItem));
				num2++;
				span[num2] = (7, typeof(UUIItem));
				num2++;
				span[num2] = (8, typeof(UUIItem));
				num2++;
				span[num2] = (9, typeof(UUIItem));
				num2++;
				span[num2] = (10, typeof(UUIItem));
				ComponentRegisterInfos = list;
			}
		}
		else
		{
			int num2 = 11;
			List<(int, Type)> list2 = new List<(int, Type)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = (0, typeof(UUIItem));
			num++;
			span[num] = (1, typeof(UUIItem));
			num++;
			span[num] = (2, typeof(UUIItem));
			num++;
			span[num] = (3, typeof(UUIItem));
			num++;
			span[num] = (4, typeof(UUIItem));
			num++;
			span[num] = (5, typeof(UUIItem));
			num++;
			span[num] = (6, typeof(UUIItem));
			num++;
			span[num] = (7, typeof(UUIItem));
			num++;
			span[num] = (8, typeof(UUIItem));
			num++;
			span[num] = (9, typeof(UUIItem));
			num++;
			span[num] = (10, typeof(UUIItem));
			ComponentRegisterInfos = list2;
		}
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__20))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Reset()
	{
		OnlyReplayFeedback = false;
		BattleSkillItemList.Clear();
		BehaviorButtonMap.Clear();
		base.Reset();
		OffsetTweenComp = null;
		ClearRefreshLayoutTimer();
	}

	protected override void OnAfterShow()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshEnable(bForce: true);
		}
		foreach (BehaviorButton value in BehaviorButtonMap.Values)
		{
			value.UpdateAlpha();
		}
	}

	protected override void OnHideBattleChildViewPanel()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.ResetInputFeedback();
			if (battleSkillItem.IsShowOrShowing)
			{
				battleSkillItem.TryReleaseButton();
			}
		}
		EventSystem.Instance.Emit(EEventName.OnSkillButtonPanelVisibleChange);
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshSkillCoolDownOnShow();
		}
		EventSystem.Instance.Emit(EEventName.OnSkillButtonPanelVisibleChange);
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		if (!Visible)
		{
			return;
		}
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.Tick(delta);
		}
	}

	private void RefreshAllBattleSkillItems()
	{
		if (Info.Instance.IsInGamepad())
		{
			return;
		}
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		IReadOnlyList<int> buttonTypeList = instance.GetButtonTypeList();
		int num = default;
		for (int i = 0; i < BattleSkillItemList.Count; i++)
		{
			BattleSkillItem battleSkillItem = BattleSkillItemList[i];
			if (!ListExtensions.TryGetValue<int>(buttonTypeList, i, ref num) || num <= 0)
			{
				battleSkillItem.Deactivate();
				continue;
			}
			SkillButtonData skillButtonDataByButton = instance.GetSkillButtonDataByButton((ESkillButtonType)num);
			if (skillButtonDataByButton == null)
			{
				battleSkillItem.Deactivate();
			}
			else if (skillButtonDataByButton.GetSkillId() == 0)
			{
				battleSkillItem.Deactivate();
			}
			else
			{
				battleSkillItem.Refresh(skillButtonDataByButton);
			}
		}
	}

	private void DeactivateAllBattleSkillItems()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.Deactivate();
		}
	}

	[AsyncStateMachine(typeof(_003CNewAllBattleSkillItems_003Ed__28))]
	public UniTask NewAllBattleSkillItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllBattleSkillItems_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllBattleSkillItems_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBattleSkillItem_003Ed__29))]
	private UniTask<BattleSkillItem> NewBattleSkillItem(AActor rootActor, int inputIndex, bool isMobile)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBattleSkillItem_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BattleSkillItem>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputIndex = inputIndex;
		obj.isMobile = isMobile;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBattleSkillItem_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private BattleSkillItem? GetBattleSkillItem(int inputIndex)
	{
		if (inputIndex < 0 || inputIndex >= BattleSkillItemList.Count)
		{
			return null;
		}
		return BattleSkillItemList[inputIndex];
	}

	public BattleSkillItem? GetBattleSkillItemByButtonType(ESkillButtonType buttonType)
	{
		int skillButtonIndexByButton = SkillButtonUiModel.Instance.GetSkillButtonIndexByButton((int)buttonType);
		if (skillButtonIndexByButton < 0)
		{
			return null;
		}
		return GetBattleSkillItem(skillButtonIndexByButton);
	}

	[AsyncStateMachine(typeof(_003CNewAllBehaviorButton_003Ed__32))]
	private UniTask NewAllBehaviorButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllBehaviorButton_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllBehaviorButton_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBehaviorButton_003Ed__33))]
	private UniTask<BehaviorButton> NewBehaviorButton(AActor rootActor, EBehaviorType inputActionType, bool isToggle = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBehaviorButton_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BehaviorButton>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputActionType = inputActionType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBehaviorButton_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllBehaviorButton()
	{
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		foreach (BehaviorButton value in BehaviorButtonMap.Values)
		{
			BehaviorButtonData behaviorButtonDataByButton = instance.GetBehaviorButtonDataByButton(value.BehaviorType);
			if (behaviorButtonDataByButton != null)
			{
				value.Refresh(behaviorButtonDataByButton);
			}
		}
	}

	private BehaviorButton? GetBehaviorButton(EBehaviorType inputActionType)
	{
		return BehaviorButtonMap.GetValueOrDefault(inputActionType);
	}

	protected override void AddEvents()
	{
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Invalid comparison between Unknown and I4
		EventSystem.Instance.Add<bool>(EEventName.OnUiScreenRootVisibleChange, OnSetUiVisible);
		EventSystem.Instance.Add<ESkillButtonRefreshReason>(EEventName.OnSkillButtonDataRefresh, OnSkillButtonDataRefresh);
		EventSystem.Instance.Add(EEventName.OnSkillButtonDataClear, (Action)OnSkillButtonDataClear);
		EventSystem.Instance.Add(EEventName.OnSkillButtonIndexRefresh, (Action)OnSkillButtonIndexRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int>(EEventName.OnSkillButtonEnableRefresh, OnSkillButtonEnableRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonVisibleRefresh, OnSkillButtonVisibleRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonDynamicEffectRefresh, OnSkillButtonDynamicEffectRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int, int>(EEventName.OnSkillButtonCustomRefresh, OnSkillButtonCustomRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonSkillIdRefresh, OnSkillButtonSkillIdRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonAttributeRefresh, OnSkillButtonAttributeRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonIconPathRefresh, OnSkillButtonIconPathRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonCdRefresh, OnSkillButtonCdRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonLongPressRefresh, OnSkillButtonLongPressRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonExtraEffectRefresh, OnSkillButtonExtraEffectRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonSlideControlRefresh, OnSkillButtonEnableSlideControlRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonEnableRefresh, OnBehaviorButtonEnableRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonVisibleRefresh, OnBehaviorButtonVisibleRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonSkillIdRefresh, OnBehaviorButtonSkillIdRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonIconPathRefresh, OnBehaviorButtonIconPathRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonDynamicEffectRefresh, OnBehaviorButtonDynamicEffectRefresh);
		EventSystem.Instance.Add<int>(EEventName.PauseGame, OnPauseGame);
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Add<bool>(EEventName.CharSkillCdPauseStateChanged, OnCharSkillCdPauseStateChanged);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFunctionOpenUpdate);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		EventSystem.Instance.Add<bool>(EEventName.BattleUiExploreModeChanged, OnBattleUiExploreModeChanged);
		EventSystem.Instance.Add<bool>(EEventName.BattleUiMotorcycleStateChanged, OnMotorcycleStateChanged);
		EventSystem.Instance.Add<string, bool>(EEventName.OnComboTimelineReplayInput, OnReplayInput);
		EventSystem.Instance.Add<bool>(EEventName.OnComboTimelineReplayStateChanged, OnReplayStateChanged);
		OnReplayStateChanged(ComboTimelineReplayController.IsReplaying);
		if ((int)GetOperationType() == 2)
		{
			EventSystem.Instance.Add<bool>(EEventName.BattleUiPressMotorcycleCombineButtonChanged, OnPressMotorcycleCombineButtonChanged);
			EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnViewPortSizeChange);
			InputDistributeController.Instance.BindActions(ActionNameList, OnInputAction);
		}
	}

	protected override void RemoveEvents()
	{
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Invalid comparison between Unknown and I4
		EventSystem.Instance.Remove(EEventName.OnUiScreenRootVisibleChange, (Delegate)new Action<bool>(OnSetUiVisible));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDataRefresh, (Delegate)new Action<ESkillButtonRefreshReason>(OnSkillButtonDataRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDataClear, (Action)OnSkillButtonDataClear);
		EventSystem.Instance.Remove(EEventName.OnSkillButtonIndexRefresh, (Action)OnSkillButtonIndexRefresh);
		EventSystem.Instance.Remove(EEventName.OnSkillButtonEnableRefresh, (Delegate)new Action<ESkillButtonType, int>(OnSkillButtonEnableRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonVisibleRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonVisibleRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDynamicEffectRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonDynamicEffectRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCustomRefresh, (Delegate)new _003C_003Ef__AnonymousDelegate3<ESkillButtonType, int, int>(OnSkillButtonCustomRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonSkillIdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonSkillIdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonAttributeRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonAttributeRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonIconPathRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonIconPathRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonCdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonLongPressRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonLongPressRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonExtraEffectRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonExtraEffectRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonSlideControlRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonEnableSlideControlRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonEnableRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonEnableRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonVisibleRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonVisibleRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonSkillIdRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonSkillIdRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonIconPathRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonIconPathRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonDynamicEffectRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonDynamicEffectRefresh));
		EventSystem.Instance.Remove(EEventName.PauseGame, (Delegate)new Action<int>(OnPauseGame));
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Remove(EEventName.CharSkillCdPauseStateChanged, (Delegate)new Action<bool>(OnCharSkillCdPauseStateChanged));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		EventSystem.Instance.Remove(EEventName.BattleUiExploreModeChanged, (Delegate)new Action<bool>(OnBattleUiExploreModeChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleStateChanged, (Delegate)new Action<bool>(OnMotorcycleStateChanged));
		EventSystem.Instance.Remove(EEventName.OnComboTimelineReplayInput, (Delegate)new Action<string, bool>(OnReplayInput));
		EventSystem.Instance.Remove(EEventName.OnComboTimelineReplayStateChanged, (Delegate)new Action<bool>(OnReplayStateChanged));
		if ((int)GetOperationType() == 2)
		{
			EventSystem.Instance.Remove(EEventName.BattleUiPressMotorcycleCombineButtonChanged, (Delegate)new Action<bool>(OnPressMotorcycleCombineButtonChanged));
			EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnViewPortSizeChange);
			InputDistributeController.Instance.UnBindActions(ActionNameList, OnInputAction);
		}
	}

	private void OnSetUiVisible(bool bVisible)
	{
		if (!bVisible)
		{
			return;
		}
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshEnable(bForce: true);
		}
	}

	private void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if (functionType == EFunctionType.ShowLockOnButton)
		{
			GetBehaviorButton(EBehaviorType.LockTarget)?.SetActive(isOpen);
		}
	}

	private void OnSkillButtonDataRefresh(ESkillButtonRefreshReason refreshReason)
	{
		if (refreshReason != ESkillButtonRefreshReason.GamepadRefreshAimState && refreshReason != ESkillButtonRefreshReason.GamepadRefreshKeyAction)
		{
			RefreshAllBattleSkillItems();
			RefreshAllBehaviorButton();
			RefreshSkillItemByExploreMode();
			RefreshSkillItemLayout();
		}
	}

	private void OnSkillButtonDataClear()
	{
		DeactivateAllBattleSkillItems();
	}

	private void OnSkillButtonIndexRefresh()
	{
		if (!Info.Instance.IsInTouch() || !BattleUiModel.Instance.MotorcycleData.IsDriving)
		{
			RefreshAllBattleSkillItems();
			RefreshSkillItemByExploreMode();
			RefreshSkillItemLayout();
		}
	}

	private void OnSkillButtonEnableRefresh(ESkillButtonType buttonType, int extendCoolDown)
	{
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(buttonType);
		if (battleSkillItemByButtonType != null && battleSkillItemByButtonType.GetSkillButtonData() != null)
		{
			battleSkillItemByButtonType.RefreshEnable();
		}
	}

	private void OnSkillButtonVisibleRefresh(ESkillButtonType buttonType)
	{
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(buttonType);
		if (battleSkillItemByButtonType != null && battleSkillItemByButtonType.GetSkillButtonData() != null)
		{
			battleSkillItemByButtonType.RefreshVisible();
			battleSkillItemByButtonType.RefreshKey();
			if (!Info.Instance.IsInTouch())
			{
				RefreshSkillItemByExploreMode();
				RefreshSkillItemLayout();
			}
		}
	}

	private void OnSkillButtonDynamicEffectRefresh(ESkillButtonType buttonType)
	{
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(buttonType);
		if (battleSkillItemByButtonType != null && battleSkillItemByButtonType.GetSkillButtonData() != null)
		{
			battleSkillItemByButtonType.RefreshDynamicEffect();
		}
	}

	private void OnSkillButtonCustomRefresh(ESkillButtonType buttonType, int from = -1, int param = 0)
	{
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(buttonType);
		if (battleSkillItemByButtonType?.GetSkillButtonData() != null)
		{
			battleSkillItemByButtonType.RefreshCustomHdData(from, param);
		}
	}

	private void OnSkillButtonSkillIdRefresh(ESkillButtonType actionType)
	{
		SkillButtonData skillButtonDataByButton = SkillButtonUiModel.Instance.GetSkillButtonDataByButton(actionType);
		if (skillButtonDataByButton == null)
		{
			return;
		}
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(actionType);
		if (battleSkillItemByButtonType != null)
		{
			if (skillButtonDataByButton.GetSkillId() == 0)
			{
				battleSkillItemByButtonType.Deactivate();
			}
			else
			{
				battleSkillItemByButtonType.Refresh(skillButtonDataByButton);
			}
			if (!Info.Instance.IsInTouch())
			{
				RefreshSkillItemByExploreMode();
			}
		}
	}

	private void OnSkillButtonAttributeRefresh(ESkillButtonType buttonType)
	{
		GetBattleSkillItemByButtonType(buttonType)?.RefreshAttribute();
	}

	private void OnSkillButtonIconPathRefresh(ESkillButtonType buttonType)
	{
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(buttonType);
		if (battleSkillItemByButtonType != null)
		{
			battleSkillItemByButtonType.RefreshSkillIcon();
			battleSkillItemByButtonType.RefreshSkillName();
		}
	}

	private void OnSkillButtonCdRefresh(ESkillButtonType buttonType)
	{
		GetBattleSkillItemByButtonType(buttonType)?.RefreshSkillCoolDown();
	}

	private void OnSkillButtonLongPressRefresh(ESkillButtonType buttonType)
	{
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(buttonType);
		if (battleSkillItemByButtonType != null)
		{
			battleSkillItemByButtonType.RefreshSkillButtonLongPress();
			battleSkillItemByButtonType.RefreshConfigLongPress();
		}
	}

	private void OnSkillButtonExtraEffectRefresh(ESkillButtonType buttonType)
	{
		GetBattleSkillItemByButtonType(buttonType)?.RefreshExtraEffect();
	}

	private void OnSkillButtonEnableSlideControlRefresh(ESkillButtonType buttonType)
	{
		GetBattleSkillItemByButtonType(buttonType)?.RefreshSlideControl();
	}

	private void OnBehaviorButtonEnableRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshEnable(bForce: false);
	}

	private void OnBehaviorButtonVisibleRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshVisible();
	}

	private void OnBehaviorButtonSkillIdRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshAll();
	}

	private void OnBehaviorButtonIconPathRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshSkillIcon();
	}

	private void OnBehaviorButtonDynamicEffectRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshDynamicEffect();
	}

	private void OnPauseGame(int flag)
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.PauseGame(flag);
		}
	}

	private void OnChangedTimeScale()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshTimeDilation();
		}
	}

	private void OnCharSkillCdPauseStateChanged(bool _)
	{
		OnChangedTimeScale();
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (Info.Instance.IsInGamepad())
		{
			SetVisible(EBattleUiVisibleReason.Gamepad, bVisible: false);
			return;
		}
		SetVisible(EBattleUiVisibleReason.Gamepad, bVisible: true);
		RefreshAllBattleSkillItems();
		RefreshSkillItemByExploreMode();
		RefreshSkillItemLayout();
	}

	private void OnBattleUiExploreModeChanged(bool isInExploreMode)
	{
		if (SkillButtonUiModel.Instance.CurSkillButtonIndexData.IsNormalButtonTypeList)
		{
			BattleUiRoleData? curRoleData = BattleUiModel.Instance.GetCurRoleData();
			if ((curRoleData == null || !curRoleData.IsPhantom()) && IsInExploreMode != isInExploreMode)
			{
				RefreshSkillItemByExploreModeInner(isInExploreMode, anim: true);
			}
		}
	}

	private void RefreshSkillItemByExploreMode()
	{
		bool isInExploreMode = BattleUiModel.Instance.ExploreModeData.GetIsInExploreMode();
		if (!SkillButtonUiModel.Instance.CurSkillButtonIndexData.IsNormalButtonTypeList)
		{
			BattleUiRoleData? curRoleData = BattleUiModel.Instance.GetCurRoleData();
			if (curRoleData == null || !curRoleData.IsPhantom())
			{
				if (IsInExploreMode)
				{
					RefreshSkillItemByExploreModeInner(isInExploreMode: false);
				}
				return;
			}
		}
		if (IsInExploreMode != isInExploreMode || !Info.Instance.IsInTouch())
		{
			RefreshSkillItemByExploreModeInner(isInExploreMode);
		}
	}

	private void RefreshSkillItemByExploreModeInner(bool isInExploreMode, bool anim = false)
	{
		IsInExploreMode = isInExploreMode;
		bool visible = !isInExploreMode;
		BehaviorButtonMap.GetValueOrDefault(EBehaviorType.Aim)?.SetVisibleByExploreMode(visible, anim);
		BehaviorButtonMap.GetValueOrDefault(EBehaviorType.LockTarget)?.SetVisibleByExploreMode(visible, anim);
		BattleSkillItemList[1].SetVisibleByExploreMode(visible, anim);
		BattleSkillItemList[2].SetVisibleByExploreMode(visible, anim);
		if (!Info.Instance.IsInTouch())
		{
			BattleSkillItemList[3].SetVisibleByExploreMode(visible, anim);
			RefreshRootItemOffsetByExploreMode(isInExploreMode, anim);
		}
		else
		{
			BattleSkillItemList[4].SetVisibleByExploreMode(visible, anim);
		}
	}

	private void RefreshRootItemOffsetByExploreMode(bool isInExploreMode, bool anim = false)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		float num = -86f;
		if (isInExploreMode)
		{
			int num2 = 0;
			for (int i = 1; i < 4; i++)
			{
				if (BattleSkillItemList[i].IsShowOrShowing)
				{
					num2++;
				}
			}
			num += (float)(num2 * 144);
		}
		if (!anim)
		{
			ULGUIPlayTweenComponent? offsetTweenComp = OffsetTweenComp;
			if (offsetTweenComp != null)
			{
				offsetTweenComp.Stop();
			}
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAnchorOffsetX(num);
			}
			return;
		}
		if (OffsetTweenComp == null)
		{
			UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
			OffsetTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass is ULGUIPlayTweenComponent) ? componentByClass : null);
		}
		else
		{
			OffsetTweenComp.Stop();
		}
		ULGUIPlayTween playTween = OffsetTweenComp.GetPlayTween();
		ULGUIPlayTween obj = ((playTween is ULGUIPlayTween_Float) ? playTween : null);
		((ULGUIPlayTween_Float)obj).from = RootItem.GetAnchorOffsetX();
		((ULGUIPlayTween_Float)obj).to = num;
		OffsetTweenComp.Play();
	}

	private void UpdateAspectRatio()
	{
		int num = 0;
		int num2 = 0;
		((APlayerController)Global.CharacterController).GetViewportSize(ref num, ref num2);
		if (num2 != 0)
		{
			AspectRatio = (float)num / (float)num2;
		}
	}

	private void RefreshSkillItemLayout()
	{
		if (!Info.Instance.IsInKeyBoard() || SkillItemLayoutList.Count == 0)
		{
			return;
		}
		BehaviorButton? valueOrDefault = BehaviorButtonMap.GetValueOrDefault(EBehaviorType.Aim);
		BehaviorButton valueOrDefault2 = BehaviorButtonMap.GetValueOrDefault(EBehaviorType.LockTarget);
		bool flag = valueOrDefault != null && valueOrDefault.IsVisible() && (valueOrDefault2?.IsVisible() ?? false);
		int num = 0;
		for (int num2 = BattleSkillItemList.Count - 1; num2 >= 0; num2--)
		{
			BattleSkillItem battleSkillItem = BattleSkillItemList[num2];
			if (battleSkillItem.IsVisible())
			{
				num++;
			}
			if (num < 6)
			{
				battleSkillItem.SetSkillItemLayout(SkillItemLayoutList[0]);
			}
			else if (num == 6)
			{
				if ((AspectRatio <= AspectRatioThreshold) | flag)
				{
					battleSkillItem.SetSkillItemLayout(SkillItemLayoutList[1]);
				}
				else
				{
					battleSkillItem.SetSkillItemLayout(SkillItemLayoutList[0]);
				}
			}
			else
			{
				battleSkillItem.SetSkillItemLayout(SkillItemLayoutList[1]);
			}
		}
		ClearRefreshLayoutTimer();
	}

	private void OnViewPortSizeChange()
	{
		UpdateAspectRatio();
		RefreshSkillItemLayout();
	}

	private void OnSkillItemVisibleChanged()
	{
		SetRefreshLayoutTimer();
	}

	private void SetRefreshLayoutTimer()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		if (RefreshLayoutTimer == null)
		{
			RefreshLayoutTimer = TimerSystem.Instance.Next((TTimerAction)RefreshSkillItemLayoutNextTick, (Stat)null, (string)null);
		}
	}

	private void RefreshSkillItemLayoutNextTick(float _)
	{
		RefreshLayoutTimer = null;
		RefreshSkillItemLayout();
	}

	private void ClearRefreshLayoutTimer()
	{
		if (RefreshLayoutTimer != null)
		{
			if (TimerSystem.Instance.Has(RefreshLayoutTimer))
			{
				TimerSystem.Instance.Remove(RefreshLayoutTimer);
			}
			RefreshLayoutTimer = null;
		}
	}

	private void OnReplayStateChanged(bool isReplaying)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(isReplaying ? 0.75f : 1f);
		}
		OnlyReplayFeedback = isReplaying;
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.SetInputFeedbackOnly(isReplaying);
		}
		foreach (BehaviorButton value in BehaviorButtonMap.Values)
		{
			value.SetInputFeedbackOnly(isReplaying);
		}
	}

	private void OnReplayInput(string actionName, bool isPressed)
	{
		if ((isPressed && (!IsEnable || !Visible)) || (isPressed && TryPlayBehaviorButtonFeedback(actionName)))
		{
			return;
		}
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			if (!isPressed || battleSkillItem.IsShowOrShowing)
			{
				battleSkillItem.SetInputFeedback(actionName, isPressed);
			}
		}
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (OnlyReplayFeedback || actionType != InputDistributeDefine.EActionType.Press || TryPlayBehaviorButtonFeedback(actionName))
		{
			return;
		}
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			SkillButtonData skillButtonData = battleSkillItem.GetSkillButtonData();
			if (skillButtonData != null && !(skillButtonData.GetActionName() != actionName))
			{
				battleSkillItem.OnInputAction();
				break;
			}
		}
	}

	private bool TryPlayBehaviorButtonFeedback(string actionName)
	{
		switch (actionName)
		{
		case "瞄准":
		case "载具视角切换":
		{
			BehaviorButton valueOrDefault2 = BehaviorButtonMap.GetValueOrDefault(EBehaviorType.Aim);
			if (valueOrDefault2?.GetActionName() == actionName)
			{
				valueOrDefault2.OnInputAction();
			}
			return true;
		}
		case "锁定目标":
		case "载具锁定目标":
		{
			BehaviorButton valueOrDefault = BehaviorButtonMap.GetValueOrDefault(EBehaviorType.LockTarget);
			if (valueOrDefault?.GetActionName() == actionName)
			{
				valueOrDefault.OnInputAction();
			}
			return true;
		}
		default:
			return false;
		}
	}

	private void OnPressMotorcycleCombineButtonChanged(bool b)
	{
		RefreshKeyItemEnableInMotorcycle();
	}

	public void RefreshKeyItemEnableInMotorcycle()
	{
		if (!Info.Instance.IsInGamepad())
		{
			return;
		}
		BattleUiMotorcycleData? motorcycleData = BattleUiModel.Instance.MotorcycleData;
		if (motorcycleData == null || !motorcycleData.IsDriving)
		{
			return;
		}
		SkillButtonUiGamepadDataBase? gamepadDataByType = SkillButtonUiModel.Instance.GetGamepadDataByType(ESkillButtonGamepadDataType.Motorcycle);
		if (gamepadDataByType != null && gamepadDataByType.GetIsPressCombineButton())
		{
			foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
			{
				if (battleSkillItem.IsVisible())
				{
					battleSkillItem.GetKeyItem()?.SetDisableBySingleKeyList(new _003C_003Ez__ReadOnlyArray<string>(new string[3]
					{
						EKey.LeftMouseButton,
						EKey.RightMouseButton,
						EKey.MiddleMouseButton
					}));
				}
			}
			{
				foreach (BehaviorButton value in BehaviorButtonMap.Values)
				{
					if (value.IsVisible())
					{
						value.GetKeyItem()?.SetDisableBySingleKeyList(new _003C_003Ez__ReadOnlyArray<string>(new string[3]
						{
							EKey.LeftMouseButton,
							EKey.RightMouseButton,
							EKey.MiddleMouseButton
						}));
					}
				}
				return;
			}
		}
		foreach (BattleSkillItem battleSkillItem2 in BattleSkillItemList)
		{
			battleSkillItem2.GetKeyItem()?.SetEnable(bEnable: true);
		}
		foreach (BehaviorButton value2 in BehaviorButtonMap.Values)
		{
			value2.GetKeyItem()?.SetEnable(bEnable: true);
		}
	}

	private void OnMotorcycleStateChanged(bool b)
	{
		if (Info.Instance.IsInTouch())
		{
			return;
		}
		BattleUiMotorcycleData? motorcycleData = BattleUiModel.Instance.MotorcycleData;
		if (motorcycleData != null && motorcycleData.IsDriving)
		{
			return;
		}
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.GetKeyItem()?.SetEnable(bEnable: true);
		}
		foreach (BehaviorButton value in BehaviorButtonMap.Values)
		{
			value.GetKeyItem()?.SetEnable(bEnable: true);
		}
	}

	static SkillButtonPanel()
	{
		int num = 28;
		List<string> list = new List<string>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<string> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = "跳跃";
		num2++;
		span[num2] = "走跑切换";
		num2++;
		span[num2] = "攻击";
		num2++;
		span[num2] = "大招";
		num2++;
		span[num2] = "幻象1";
		num2++;
		span[num2] = "幻象2";
		num2++;
		span[num2] = "技能1";
		num2++;
		span[num2] = "闪避";
		num2++;
		span[num2] = "瞄准";
		num2++;
		span[num2] = "锁定目标";
		num2++;
		span[num2] = "载具漂移";
		num2++;
		span[num2] = "载具子弹跳";
		num2++;
		span[num2] = "载具退场技和下车";
		num2++;
		span[num2] = "载具探索工具";
		num2++;
		span[num2] = "载具氮气";
		num2++;
		span[num2] = "载具空中抬升";
		num2++;
		span[num2] = "载具子弹跳1";
		num2++;
		span[num2] = "载具视角切换";
		num2++;
		span[num2] = "载具锁定目标";
		num2++;
		span[num2] = "机甲普攻";
		num2++;
		span[num2] = "机甲闪避";
		num2++;
		span[num2] = "机甲跳跃";
		num2++;
		span[num2] = "机甲技能";
		num2++;
		span[num2] = "机甲大招";
		num2++;
		span[num2] = "机甲下降";
		num2++;
		span[num2] = "机甲飞行";
		num2++;
		span[num2] = "机甲探索工具";
		num2++;
		span[num2] = "机甲特技";
		ActionNameList = list;
		RefreshAllBattleSkillItemObject = Stat.Create("[SkillButton]RefreshAllBattleSkillItem", "", "");
		RefreshSkillItemLayoutStat = Stat.Create("[SkillButton]RefreshSkillItemLayoutStat", "", "");
	}
}
