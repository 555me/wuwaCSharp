using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.MechaSystem.View;
using CSharpScript.Game.Common.Event;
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
	private struct _003CBindSkillItems_003Ed__23 : IAsyncStateMachine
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
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0362: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Expected Obj, but got Unknown
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Expected Obj, but got Unknown
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_03b7;
				}
				if (!mechaSkillMainView.WaitToDestroy && !mechaSkillMainView.IsDestroyOrDestroying && !mechaSkillMainView.IsPendingDestroy)
				{
					_003CrefreshVersion_003E5__2 = ++mechaSkillMainView.SkillItemsRefreshVersion;
					_003CskillList_003E5__3 = MechaSystemConfig.Instance.GetMechaSkillList(modelId) ?? Array.Empty<Skill>();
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBindSkillItems_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_03b7;
				}
				goto end_IL_000e;
				IL_03b7:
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
					MechaRootViewModel? viewModel = mechaSkillMainView.ViewModel;
					bool flag5 = viewModel != null && viewModel.GetMechaSystemMode() == EMechaSystemMode.Trial;
					mechaSkillMainView.GetItem(15).SetUIActive(!flag5);
					bool flag6 = MechaSystemModel.Instance.GetSkillRecommendSwitch() && !flag5;
					mechaSkillMainView.GetExtendToggle(8).SetToggleState((EToggleState)(flag6 ? 1 : 0), true, false, false);
					mechaSkillMainView.RefreshAllRecommend(flag6);
					mechaSkillMainView.RefreshAllRedDot(!flag5);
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
	private struct _003CCreateSkillItemAsync_003Ed__24 : IAsyncStateMachine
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSkillItemAsync_003Ed__24>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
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
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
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
						goto IL_0108;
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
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
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_0108;
				IL_0108:
				val.GetResult();
				if (!mechaSkillMainView.WaitToDestroy && !mechaSkillMainView.IsDestroyOrDestroying && !mechaSkillMainView.IsPendingDestroy)
				{
					mechaSkillMainView.SequencePlayer = new UiSequencePlayer(mechaSkillMainView.GetRootItem());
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

	public override bool ShouldPlayVoiceOnEnter => false;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIExtendToggle)),
			(8, typeof(UUIExtendToggle)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIExtendToggle)),
			(14, typeof(UUIExtendToggle)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(8, new Action<EToggleState>(OnToggleRecommend)),
			(9, new Action(OnClickHelpBtn)),
			(12, new Action(OnClickSkillInput)),
			(16, new Action(OnClickMaskBtn))
		};
	}

	private void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.MechaSkillLevelUp, OnSkillChanged);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnDescriptionViewClose);
		EventSystem.Instance.Add(EEventName.MechaDiyEquippedChange, (Action)RefreshRedDotBindings);
		EventSystem.Instance.Add(EEventName.MechaDiyRedDotChanged, (Action)RefreshRedDotBindings);
	}

	private void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.MechaSkillLevelUp, OnSkillChanged);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnDescriptionViewClose);
		EventSystem.Instance.Remove(EEventName.MechaDiyEquippedChange, (Action)RefreshRedDotBindings);
		EventSystem.Instance.Remove(EEventName.MechaDiyRedDotChanged, (Action)RefreshRedDotBindings);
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
		OnAddEventListener();
	}

	protected override void OnBeforeShow()
	{
		SetSkillContentVisible(visible: true);
		GetItem(10).SetUIActive(false);
		RefreshRedDotBindings();
	}

	protected override void OnHideUiTabViewBase(bool fromToggle)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.MechaSkillDescriptionView))
		{
			UiManager.Instance.CloseView(EUiViewName.MechaSkillDescriptionView);
		}
	}

	protected override void OnBeforeDestroy()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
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
		OnRemoveEventListener();
	}

	public override void OnMechaChangedWhenShowing()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		CurModelId = ViewModel?.GetCurSelectMechaId() ?? 90700009;
		UniTaskExtensions.Forget(BindSkillItems(CurModelId));
	}

	[AsyncStateMachine(typeof(_003CBindSkillItems_003Ed__23))]
	private UniTask BindSkillItems(int modelId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CBindSkillItems_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.modelId = modelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBindSkillItems_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateSkillItemAsync_003Ed__24))]
	private static UniTask CreateSkillItemAsync(UiPanelBase item, AActor actor, UniTaskCompletionSource completionSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSkillItemAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.item = item;
		obj.actor = actor;
		obj.completionSource = completionSource;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSkillItemAsync_003Ed__24>(ref obj);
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

	private void OnDescriptionViewClose(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.MechaSkillDescriptionView)
		{
			SetSkillContentVisible(visible: true);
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
			return;
		}
		UiManager instance = UiManager.Instance;
		EUiViewName mechaSkillInputView = EUiViewName.MechaSkillInputView;
		MechaRootViewModel? viewModel = ViewModel;
		instance.OpenView(mechaSkillInputView, new MechaSkillInputViewData(bindRoleId, viewModel != null && viewModel.GetMechaSystemMode() == EMechaSystemMode.Trial));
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
			RefreshSkillToggleState(skillId);
			if (UiManager.Instance.IsViewOpen(EUiViewName.MechaSkillDescriptionView) && UiManager.Instance.GetViewByName(EUiViewName.MechaSkillDescriptionView) is MechaSkillDescriptionView mechaSkillDescriptionView)
			{
				mechaSkillDescriptionView.UpdateSkill(CurModelId, skillId);
				return;
			}
			UiManager instance = UiManager.Instance;
			EUiViewName mechaSkillDescriptionView2 = EUiViewName.MechaSkillDescriptionView;
			int curModelId = CurModelId;
			MechaRootViewModel? viewModel = ViewModel;
			instance.OpenView(mechaSkillDescriptionView2, new MechaSkillDescriptionViewData(curModelId, skillId, viewModel != null && viewModel.GetMechaSystemMode() == EMechaSystemMode.Trial, OnDescriptionCloseRequested));
			SequencePlayer?.PlaySequence("Switch01");
		}
	}

	private void OnDescriptionCloseRequested()
	{
		RefreshSkillToggleState(0);
		SetSkillContentVisible(visible: true);
		SequencePlayer?.PlaySequence("Switch02");
	}
}
