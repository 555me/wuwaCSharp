using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.MechaSystem.View;
using AkiClient.Game.Aki.Data.UiNavigation.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaSkillMainView : MechaTabViewBase
{
	private enum EComponents
	{
		LeftSkill1Toggle,
		LeftSkill2Toggle,
		LeftSkill3Toggle,
		RightSkill1Toggle,
		RightSkill2Toggle,
		RightSkill3Toggle,
		Ability2Toggle,
		Ability3Toggle,
		RecommendToggle,
		HelpBtn,
		TipsPnl,
		SkillContentPnl,
		SkillInputBtn,
		Ability1Toggle,
		Ability4Toggle,
		RecommendPnl,
		MaskBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBindSkillItems_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSkillMainView _003C_003E4__this;

		public int modelId;

		private int _003CrefreshVersion_003E5__2;

		private IReadOnlyList<Skill> _003CskillList_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_037a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Expected Obj, but got Unknown
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Expected Obj, but got Unknown
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSkillMainView mechaSkillMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03c6;
				}
				if (!mechaSkillMainView.WaitToDestroy && !mechaSkillMainView.IsDestroyOrDestroying && !mechaSkillMainView.IsPendingDestroy)
				{
					_003CrefreshVersion_003E5__2 = ++mechaSkillMainView.SkillItemsRefreshVersion;
					_003CskillList_003E5__3 = MechaSystemConfig.Instance.GetMechaSkillList(MechaSystemModel.Instance.GetMechaData(modelId).GetModelId()) ?? Array.Empty<Skill>();
					mechaSkillMainView.SkillItemCount = Math.Min(mechaSkillMainView.SkillSlots.Length, _003CskillList_003E5__3.Count);
					List<UniTask> list = new List<UniTask>();
					int num2 = 0;
					Skill val2;
					for (int i = 0; i < mechaSkillMainView.SkillSlots.Length; i++)
					{
						(EComponents Slot, bool IsLeft) tuple = mechaSkillMainView.SkillSlots[i];
						EComponents item = tuple.Slot;
						bool item2 = tuple.IsLeft;
						bool flag = num2 < _003CskillList_003E5__3.Count;
						((ULGUIBehaviour)mechaSkillMainView.GetExtendToggle((int)item)).GetRootComponent().SetUIActive(flag);
						if (!flag)
						{
							mechaSkillMainView.SkillItems[i]?.SetRedDotVisible(visible: false);
							if (mechaSkillMainView.SkillItems[i] != null)
							{
								list.Add(mechaSkillMainView.SkillItemCreateTasks[i]);
							}
							continue;
						}
						MechaSkillItem mechaSkillItem = mechaSkillMainView.SkillItems[i];
						bool flag2 = mechaSkillItem == null;
						if (mechaSkillItem == null)
						{
							mechaSkillItem = new MechaSkillItem();
						}
						mechaSkillMainView.SkillItems[i] = mechaSkillItem;
						mechaSkillItem.SetLeft(item2);
						MechaSkillItem mechaSkillItem2 = mechaSkillItem;
						int num3 = modelId;
						val2 = _003CskillList_003E5__3[num2];
						mechaSkillItem2.SetSkillTarget(new MechaSkillViewData(num3, val2.Id));
						mechaSkillItem.SetRedDotVisible(visible: false);
						mechaSkillItem.SetOnClickedAction(mechaSkillMainView.OnSkillItemClicked);
						if (flag2)
						{
							UniTaskCompletionSource val3 = new UniTaskCompletionSource();
							mechaSkillMainView.SkillItemCreateTasks[i] = val3.Task;
							UniTaskExtensions.Forget(CreateSkillItemAsync(mechaSkillItem, ((UActorComponent)mechaSkillMainView.GetExtendToggle((int)item)).GetOwner(), val3));
						}
						else if (mechaSkillItem.IsShowOrShowing || mechaSkillItem.IsHideOrHiding || mechaSkillItem.IsStart)
						{
							mechaSkillItem.Refresh();
						}
						list.Add(mechaSkillMainView.SkillItemCreateTasks[i]);
						num2++;
					}
					for (int j = 0; j < mechaSkillMainView.AbilitySlots.Length; j++)
					{
						bool flag3 = num2 < _003CskillList_003E5__3.Count;
						((ULGUIBehaviour)mechaSkillMainView.GetExtendToggle((int)mechaSkillMainView.AbilitySlots[j])).GetRootComponent().SetUIActive(flag3);
						if (!flag3)
						{
							if (mechaSkillMainView.AbilityItems[j] != null)
							{
								list.Add(mechaSkillMainView.AbilityItemCreateTasks[j]);
							}
							continue;
						}
						MechaSkillSimpleItem mechaSkillSimpleItem = mechaSkillMainView.AbilityItems[j];
						bool flag4 = mechaSkillSimpleItem == null;
						if (mechaSkillSimpleItem == null)
						{
							mechaSkillSimpleItem = new MechaSkillSimpleItem();
						}
						mechaSkillMainView.AbilityItems[j] = mechaSkillSimpleItem;
						MechaSkillSimpleItem mechaSkillSimpleItem2 = mechaSkillSimpleItem;
						int num4 = modelId;
						val2 = _003CskillList_003E5__3[num2];
						mechaSkillSimpleItem2.SetSkillTarget(new MechaSkillViewData(num4, val2.Id));
						mechaSkillSimpleItem.SetOnClickedAction(mechaSkillMainView.OnSkillItemClicked);
						if (flag4)
						{
							UniTaskCompletionSource val4 = new UniTaskCompletionSource();
							mechaSkillMainView.AbilityItemCreateTasks[j] = val4.Task;
							UniTaskExtensions.Forget(CreateSkillItemAsync(mechaSkillSimpleItem, ((UActorComponent)mechaSkillMainView.GetExtendToggle((int)mechaSkillMainView.AbilitySlots[j])).GetOwner(), val4));
						}
						else if (mechaSkillSimpleItem.IsShowOrShowing || mechaSkillSimpleItem.IsHideOrHiding || mechaSkillSimpleItem.IsStart)
						{
							mechaSkillSimpleItem.Refresh();
						}
						list.Add(mechaSkillMainView.AbilityItemCreateTasks[j]);
						num2++;
					}
					UniTask val5 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val5.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBindSkillItems_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_03c6;
				}
				goto end_IL_000e;
				IL_03c6:
				val.GetResult();
				if (_003CrefreshVersion_003E5__2 == mechaSkillMainView.SkillItemsRefreshVersion && !mechaSkillMainView.WaitToDestroy && !mechaSkillMainView.IsDestroyOrDestroying && !mechaSkillMainView.IsPendingDestroy)
				{
					for (int k = 0; k < mechaSkillMainView.SkillSlots.Length; k++)
					{
						((ULGUIBehaviour)mechaSkillMainView.GetExtendToggle((int)mechaSkillMainView.SkillSlots[k].Slot)).GetRootComponent().SetUIActive(k < mechaSkillMainView.SkillItemCount);
					}
					for (int l = 0; l < mechaSkillMainView.AbilitySlots.Length; l++)
					{
						((ULGUIBehaviour)mechaSkillMainView.GetExtendToggle((int)mechaSkillMainView.AbilitySlots[l])).GetRootComponent().SetUIActive(l < _003CskillList_003E5__3.Count - mechaSkillMainView.SkillItemCount);
					}
					bool valueOrDefault = mechaSkillMainView.ViewModel?.GetMechaSystemUiParams()?.SkillRecommend == true;
					mechaSkillMainView.GetItem(15).SetUIActive(valueOrDefault);
					bool flag5 = MechaSystemModel.Instance.GetSkillRecommendSwitch() & valueOrDefault;
					mechaSkillMainView.GetExtendToggle(8).SetToggleState((EToggleState)(flag5 ? 1 : 0), true, false, false);
					mechaSkillMainView.RefreshAllRecommend(flag5);
					mechaSkillMainView.RefreshAllRedDot(visible: true);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CskillList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CskillList_003E5__3 = null;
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
	private struct _003CCreateSkillItemAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase item;

		public AActor actor;

		public UniTaskCompletionSource completionSource;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = item.CreateThenShowByActorAsync(actor);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSkillItemAsync_003Ed__27>(ref val2, ref this);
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
					completionSource.TrySetResult();
				}
				catch (Exception ex)
				{
					completionSource.TrySetException(ex);
				}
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
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSkillMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSkillMainView mechaSkillMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010b;
					}
					if (mechaSkillMainView.ExtraParams is MechaRootViewModel viewModel)
					{
						mechaSkillMainView.ViewModel = viewModel;
					}
					mechaSkillMainView.CurModelId = mechaSkillMainView.ViewModel?.GetCurSelectMechaId() ?? 90700009;
					val2 = MechaSystemController.Instance.RequestGrowthInfoAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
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
				val2 = mechaSkillMainView.BindSkillItems(mechaSkillMainView.CurModelId);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
					return;
				}
				goto IL_010b;
				IL_010b:
				val.GetResult();
				if (!mechaSkillMainView.WaitToDestroy && !mechaSkillMainView.IsDestroyOrDestroying && !mechaSkillMainView.IsPendingDestroy)
				{
					mechaSkillMainView.SequencePlayer = new UiSequencePlayer(mechaSkillMainView.GetRootItem());
					mechaSkillMainView.RestoreSequencePlayer = new LevelSequencePlayer(mechaSkillMainView.GetRootItem());
				}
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

	private MechaRootViewModel? ViewModel;

	private int CurModelId;

	private int SkillItemsRefreshVersion;

	private int SkillItemCount;

	private readonly Dictionary<TsUiNavigationBehaviorListener, (EUISelectableNavigationMode Top, EUISelectableNavigationMode Down, EUISelectableNavigationMode Left, EUISelectableNavigationMode Right, bool ShowCursor)> NavigationBeforeComparison = new Dictionary<TsUiNavigationBehaviorListener, (EUISelectableNavigationMode, EUISelectableNavigationMode, EUISelectableNavigationMode, EUISelectableNavigationMode, bool)>();

	private readonly (EComponents Slot, bool IsLeft)[] SkillSlots = new (EComponents, bool)[6]
	{
		(EComponents.LeftSkill1Toggle, true),
		(EComponents.RightSkill1Toggle, false),
		(EComponents.LeftSkill2Toggle, true),
		(EComponents.RightSkill2Toggle, false),
		(EComponents.LeftSkill3Toggle, true),
		(EComponents.RightSkill3Toggle, false)
	};

	private readonly EComponents[] AbilitySlots = new EComponents[4]
	{
		EComponents.Ability1Toggle,
		EComponents.Ability2Toggle,
		EComponents.Ability3Toggle,
		EComponents.Ability4Toggle
	};

	private readonly MechaSkillItem?[] SkillItems = new MechaSkillItem[6];

	private readonly MechaSkillSimpleItem?[] AbilityItems = new MechaSkillSimpleItem[4];

	private readonly UniTask[] SkillItemCreateTasks = new UniTask[6];

	private readonly UniTask[] AbilityItemCreateTasks = new UniTask[4];

	private UiSequencePlayer? SequencePlayer;

	private LevelSequencePlayer? RestoreSequencePlayer;

	public override bool ShouldPlayVoiceOnEnter => false;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (8, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (14, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action<EToggleState>(OnToggleRecommend));
		num++;
		span2[num] = (9, new Action(OnClickHelpBtn));
		num++;
		span2[num] = (12, new Action(OnClickSkillInput));
		num++;
		span2[num] = (16, new Action(OnClickMaskBtn));
		BtnBindInfo = list2;
	}

	private void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.MechaSkillLevelUp, OnSkillChanged);
		EventSystem.Instance.Add<int, int, int>(EEventName.MechaLevelUp, OnMechaLevelUp);
		EventSystem.Instance.Add(EEventName.MechaGrowthInfoChanged, (Action)RefreshSkillItems);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnDescriptionViewClose);
		EventSystem.Instance.Add(EEventName.MechaDiyEquippedChange, (Action)RefreshRedDotBindings);
		EventSystem.Instance.Add(EEventName.MechaDiyRedDotChanged, (Action)RefreshRedDotBindings);
	}

	private void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.MechaSkillLevelUp, OnSkillChanged);
		EventSystem.Instance.Remove<int, int, int>(EEventName.MechaLevelUp, OnMechaLevelUp);
		EventSystem.Instance.Remove(EEventName.MechaGrowthInfoChanged, (Action)RefreshSkillItems);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnDescriptionViewClose);
		EventSystem.Instance.Remove(EEventName.MechaDiyEquippedChange, (Action)RefreshRedDotBindings);
		EventSystem.Instance.Remove(EEventName.MechaDiyRedDotChanged, (Action)RefreshRedDotBindings);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		OnAddEventListener();
	}

	protected override void OnBeforeShow()
	{
		SetSkillContentVisible(visible: true);
		GetItem(10).SetUIActive(false);
		RefreshRedDotBindings();
	}

	protected override void OnPlayShowSequence()
	{
		UiPanelBase uiPanelBase = UiManager.Instance.GetViewByName(EUiViewName.MechaSkillDescriptionView)?.Parent;
		if (uiPanelBase is MechaRootView && uiPanelBase.OpenParam is MechaRootViewModel mechaRootViewModel && mechaRootViewModel == ViewModel)
		{
			UiViewSequence?.StopSequenceByKey("Start", needEvent: false, toLastFrame: true);
			RestoreSequencePlayer?.PlayLevelSequenceByName("Switch01", blockClick: false, null, bJumpToLastFrame: true);
		}
	}

	protected override void OnHideUiTabViewBase(bool fromToggle)
	{
		if (fromToggle)
		{
			RefreshSkillToggleState(0);
			UiManager.Instance.CloseView(EUiViewName.MechaSkillDescriptionView);
		}
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		SetSkillNavigationLocked(locked: false);
		SetSkillItemToggleOnSelect(on: false);
		SkillItemsRefreshVersion++;
		for (int i = 0; i < SkillItems.Length; i++)
		{
			MechaSkillItem mechaSkillItem = SkillItems[i];
			if (mechaSkillItem != null)
			{
				mechaSkillItem.Destroy();
				SkillItems[i] = null;
				SkillItemCreateTasks[i] = default;
			}
		}
		for (int j = 0; j < AbilityItems.Length; j++)
		{
			MechaSkillSimpleItem mechaSkillSimpleItem = AbilityItems[j];
			if (mechaSkillSimpleItem != null)
			{
				mechaSkillSimpleItem.Destroy();
				AbilityItems[j] = null;
				AbilityItemCreateTasks[j] = default;
			}
		}
		SequencePlayer?.Clear();
		SequencePlayer = null;
		RestoreSequencePlayer?.Clear();
		RestoreSequencePlayer = null;
		OnRemoveEventListener();
	}

	public override void OnMechaChangedWhenShowing()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		CurModelId = ViewModel?.GetCurSelectMechaId() ?? 90700009;
		UniTaskExtensions.Forget(BindSkillItems(CurModelId));
	}

	[AsyncStateMachine(typeof(_003CBindSkillItems_003Ed__26))]
	private UniTask BindSkillItems(int modelId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CBindSkillItems_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.modelId = modelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBindSkillItems_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateSkillItemAsync_003Ed__27))]
	private static UniTask CreateSkillItemAsync(UiPanelBase item, AActor actor, UniTaskCompletionSource completionSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSkillItemAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.item = item;
		obj.actor = actor;
		obj.completionSource = completionSource;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSkillItemAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSkillChanged(int skillId)
	{
		MechaSkillItem[] skillItems = SkillItems;
		foreach (MechaSkillItem mechaSkillItem in skillItems)
		{
			if (mechaSkillItem != null && mechaSkillItem.GetSkillId() == skillId)
			{
				if (mechaSkillItem.IsShowOrShowing || mechaSkillItem.IsHideOrHiding || mechaSkillItem.IsStart)
				{
					mechaSkillItem.Refresh();
				}
				return;
			}
		}
		MechaSkillSimpleItem[] abilityItems = AbilityItems;
		foreach (MechaSkillSimpleItem mechaSkillSimpleItem in abilityItems)
		{
			if (mechaSkillSimpleItem != null && mechaSkillSimpleItem.GetSkillId() == skillId)
			{
				if (mechaSkillSimpleItem.IsShowOrShowing || mechaSkillSimpleItem.IsHideOrHiding || mechaSkillSimpleItem.IsStart)
				{
					mechaSkillSimpleItem.Refresh();
				}
				break;
			}
		}
	}

	private void OnMechaLevelUp(int modelId, int fromLevel, int toLevel)
	{
		if (modelId == CurModelId)
		{
			RefreshSkillItems();
		}
	}

	private void RefreshSkillItems()
	{
		MechaSkillItem[] skillItems = SkillItems;
		foreach (MechaSkillItem mechaSkillItem in skillItems)
		{
			if (mechaSkillItem != null && (mechaSkillItem.IsShowOrShowing || mechaSkillItem.IsHideOrHiding || mechaSkillItem.IsStart))
			{
				mechaSkillItem.Refresh();
			}
		}
		MechaSkillSimpleItem[] abilityItems = AbilityItems;
		foreach (MechaSkillSimpleItem mechaSkillSimpleItem in abilityItems)
		{
			if (mechaSkillSimpleItem != null && (mechaSkillSimpleItem.IsShowOrShowing || mechaSkillSimpleItem.IsHideOrHiding || mechaSkillSimpleItem.IsStart))
			{
				mechaSkillSimpleItem.Refresh();
			}
		}
	}

	private void OnDescriptionViewClose(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.MechaSkillDescriptionView)
		{
			UiViewBase viewByName = UiManager.Instance.GetViewByName(viewName);
			if (viewByName == null || viewByName.GetViewId() <= viewId)
			{
				SetSkillNavigationLocked(locked: false);
				SetSkillItemToggleOnSelect(on: false);
				SetSkillContentVisible(visible: true);
			}
		}
	}

	private void SetSkillContentVisible(bool visible)
	{
		GetItem(11).SetUIActive(visible);
	}

	private void OnToggleRecommend(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)state == 1;
		MechaSystemModel.Instance.SetSkillRecommendSwitch(flag);
		RefreshAllRecommend(flag);
	}

	private void RefreshAllRecommend(bool visible)
	{
		MechaSkillItem[] skillItems = SkillItems;
		foreach (MechaSkillItem mechaSkillItem in skillItems)
		{
			if (mechaSkillItem != null && (mechaSkillItem.IsShowOrShowing || mechaSkillItem.IsHideOrHiding || mechaSkillItem.IsStart))
			{
				mechaSkillItem.SetRecommendVisible(visible);
			}
		}
	}

	private void RefreshAllRedDot(bool visible)
	{
		visible = visible && ViewModel != null && MechaSystemModel.Instance.CanShowDevelopRedDot(ViewModel.GetMechaSystemMode(), CurModelId);
		for (int i = 0; i < SkillItems.Length; i++)
		{
			SkillItems[i]?.SetRedDotVisible(visible && i < SkillItemCount);
		}
	}

	private void RefreshRedDotBindings()
	{
		RefreshAllRedDot(visible: true);
	}

	private void OnClickHelpBtn()
	{
		UUIItem? item = GetItem(10);
		item.SetUIActive(!item.IsUIActiveSelf());
	}

	private void OnClickMaskBtn()
	{
		GetItem(10).SetUIActive(false);
	}

	private void OnClickSkillInput()
	{
		int bindRoleId = MechaSystemConfig.Instance.GetBindRoleId(MechaSystemModel.Instance.GetMechaData(CurModelId).GetModelId());
		if (bindRoleId == 0)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)113, "机甲绑定角色为空", new ReadOnlySpan<(string, object)>(("modelId", (object)CurModelId)));
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.MechaSkillInputView, new MechaSkillInputViewData(bindRoleId, ViewModel?.GetMechaSystemUiParams()?.SkillInputTeachJump != true));
		}
	}

	private void RefreshSkillToggleState(int selectedSkillId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		MechaSkillItem[] skillItems = SkillItems;
		foreach (MechaSkillItem mechaSkillItem in skillItems)
		{
			if (mechaSkillItem != null)
			{
				EToggleState state = (EToggleState)((mechaSkillItem.GetSkillId() == selectedSkillId) ? 1 : 0);
				mechaSkillItem.SetToggleState(state);
			}
		}
		MechaSkillSimpleItem[] abilityItems = AbilityItems;
		foreach (MechaSkillSimpleItem mechaSkillSimpleItem in abilityItems)
		{
			if (mechaSkillSimpleItem != null)
			{
				EToggleState state2 = (EToggleState)((mechaSkillSimpleItem.GetSkillId() == selectedSkillId) ? 1 : 0);
				mechaSkillSimpleItem.SetToggleState(state2);
			}
		}
	}

	private void OnSkillItemClicked(int skillId)
	{
		if (skillId != 0)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.MechaSkillDescriptionView) && UiManager.Instance.GetViewByName(EUiViewName.MechaSkillDescriptionView) is MechaSkillDescriptionView mechaSkillDescriptionView)
			{
				RefreshSkillToggleState(skillId);
				mechaSkillDescriptionView.UpdateSkill(CurModelId, skillId);
			}
			else
			{
				OpenSkillDescription(skillId);
			}
		}
	}

	private void OpenSkillDescription(int skillId)
	{
		bool upgradeEntranceEnabled = (ViewModel?.GetMechaSystemUiParams())?.SkillUpgradeEntrance ?? false;
		EMechaSystemMode systemMode = ViewModel?.GetMechaSystemMode() ?? EMechaSystemMode.Normal;
		MechaSkillDescriptionViewData mechaSkillDescriptionViewData = new MechaSkillDescriptionViewData(CurModelId, skillId, upgradeEntranceEnabled, systemMode, OnDescriptionCloseRequested);
		SetSkillNavigationLocked(locked: false);
		mechaSkillDescriptionViewData.OnNextLevelExpandedChanged = SetSkillNavigationLocked;
		RefreshSkillToggleState(mechaSkillDescriptionViewData.SkillId);
		UiManager.Instance.OpenView(EUiViewName.MechaSkillDescriptionView, mechaSkillDescriptionViewData, OnSkillDescriptionOpened);
		SequencePlayer?.PlaySequence("Switch01");
	}

	private void OnSkillDescriptionOpened(bool success, int viewId)
	{
		if (success && UiManager.Instance.IsViewOpen(EUiViewName.MechaSkillDescriptionView))
		{
			SetSkillItemToggleOnSelect(on: true);
			if (UiManager.Instance.GetViewByName(EUiViewName.MechaRootView) is MechaRootView mechaRootView)
			{
				mechaRootView.AddChildViewById(viewId);
			}
			else
			{
				UiManager.Instance.CloseViewById(viewId);
			}
		}
	}

	private void SetSkillItemToggleOnSelect(bool on)
	{
		MechaSkillItem[] skillItems = SkillItems;
		for (int i = 0; i < skillItems.Length; i++)
		{
			skillItems[i]?.SetToggleOnSelect(on);
		}
		MechaSkillSimpleItem[] abilityItems = AbilityItems;
		for (int i = 0; i < abilityItems.Length; i++)
		{
			abilityItems[i]?.SetToggleOnSelect(on);
		}
	}

	private void SetSkillNavigationLocked(bool locked)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (locked && NavigationBeforeComparison.Count == 0)
		{
			(EComponents, bool)[] skillSlots = SkillSlots;
			for (int i = 0; i < skillSlots.Length; i++)
			{
				EComponents item = skillSlots[i].Item1;
				SaveSkillNavigation(item);
			}
			EComponents[] abilitySlots = AbilitySlots;
			foreach (EComponents slot in abilitySlots)
			{
				SaveSkillNavigation(slot);
			}
		}
		if (NavigationBeforeComparison.Count == 0)
		{
			return;
		}
		foreach (var (tsUiNavigationBehaviorListener2, tuple2) in NavigationBeforeComparison)
		{
			SNavigationMode navigationMode = tsUiNavigationBehaviorListener2.NavigationMode;
			navigationMode.TopMode = (EUISelectableNavigationMode)((!locked) ? ((int)tuple2.Item1) : 0);
			navigationMode.DownMode = (EUISelectableNavigationMode)((!locked) ? ((int)tuple2.Item2) : 0);
			navigationMode.LeftMode = (EUISelectableNavigationMode)((!locked) ? ((int)tuple2.Item3) : 0);
			navigationMode.RightMode = (EUISelectableNavigationMode)((!locked) ? ((int)tuple2.Item4) : 0);
			tsUiNavigationBehaviorListener2.NavigationMode = navigationMode;
			tsUiNavigationBehaviorListener2.Cursor.Switch = !locked && tuple2.Item5;
		}
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener3 = UiNavigationViewManager.Instance.GetCurrentViewHandle()?.GetFocusListener();
		if (tsUiNavigationBehaviorListener3 != null && NavigationBeforeComparison.ContainsKey(tsUiNavigationBehaviorListener3))
		{
			UiNavigationModel.Instance.RefreshCursorActive();
		}
		if (!locked)
		{
			NavigationBeforeComparison.Clear();
		}
	}

	private void SaveSkillNavigation(EComponents slot)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (((UActorComponent)GetExtendToggle((int)slot)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener)
		{
			SNavigationMode navigationMode = tsUiNavigationBehaviorListener.NavigationMode;
			NavigationBeforeComparison.Add(tsUiNavigationBehaviorListener, (navigationMode.TopMode, navigationMode.DownMode, navigationMode.LeftMode, navigationMode.RightMode, tsUiNavigationBehaviorListener.Cursor.Switch));
		}
	}

	private void OnDescriptionCloseRequested()
	{
		RefreshSkillToggleState(0);
		SetSkillContentVisible(visible: true);
		SequencePlayer?.PlaySequence("Switch02");
	}
}
