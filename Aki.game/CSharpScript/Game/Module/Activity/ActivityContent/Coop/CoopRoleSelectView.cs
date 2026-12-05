using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopRoleSelectView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CoopRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CoopRoleSelectView coopRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (coopRoleSelectView.RoleItemLayout == null || coopRoleSelectView.ActivityData.CoopRoleDataList == null)
					{
						goto IL_00a6;
					}
					UniTask val = coopRoleSelectView.RoleItemLayout.RefreshByDataAsync(coopRoleSelectView.ActivityData.CoopRoleDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__30>(ref val2, ref this);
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
				goto IL_00a6;
				IL_00a6:
				List<CoopRoleData> coopRoleDataList = coopRoleSelectView.ActivityData.CoopRoleDataList;
				CoopRoleData coopRoleData = ((coopRoleSelectView.CurSelectRoleIndex.HasValue && coopRoleSelectView.CurSelectRoleIndex.Value < coopRoleDataList.Count) ? coopRoleDataList[coopRoleSelectView.CurSelectRoleIndex.Value] : null);
				CoopLevelData coopLevelData = null;
				if (coopRoleSelectView.CurSelectLevelId.HasValue && coopRoleSelectView.CurSelectLevelId.Value != 0)
				{
					coopLevelData = coopRoleSelectView.ActivityData.GetCoopLevelData(coopRoleSelectView.CurSelectLevelId.Value);
				}
				if (coopRoleData != null)
				{
					coopRoleSelectView.OnSelectRoleItemByIndex(coopRoleSelectView.CurSelectRoleIndex.Value, coopRoleData);
				}
				if (coopLevelData != null)
				{
					coopRoleSelectView.OnSelectCoopLevelTog(coopLevelData);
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
	private struct _003COnBeforeStartAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CoopRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CoopRoleSelectView coopRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					coopRoleSelectView.CaptionItem = new PopupCaptionItem();
					coopRoleSelectView.CoopRoleLockRedTipsItem = new FunctionalPanelConditionLock();
					coopRoleSelectView.CoopUnFinishRedTipsItem = new FunctionalPanelConditionLock();
					coopRoleSelectView.JumpOrRewardGetBtnItem = new ButtonItem();
					coopRoleSelectView.RightRoleLevelItem1 = new CoopLevelToggleItem();
					coopRoleSelectView.RightRoleLevelItem2 = new CoopLevelToggleItem();
					coopRoleSelectView.RightRoleLevelItem3 = new CoopLevelToggleItem();
					coopRoleSelectView.RightRoleLevelItem4 = new CoopLevelToggleItem();
					coopRoleSelectView.RightRoleLevelItem5 = new CoopLevelToggleItem();
					list.Add(coopRoleSelectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)coopRoleSelectView.GetItem(0)).GetOwner()));
					list.Add(coopRoleSelectView.CoopRoleLockRedTipsItem.CreateThenShowByActorAsync(((UActorComponent)coopRoleSelectView.GetItem(35)).GetOwner()));
					list.Add(coopRoleSelectView.CoopUnFinishRedTipsItem.CreateThenShowByActorAsync(((UActorComponent)coopRoleSelectView.GetItem(33)).GetOwner()));
					list.Add(coopRoleSelectView.JumpOrRewardGetBtnItem.CreateThenShowByActorAsync(((UActorComponent)coopRoleSelectView.GetItem(27)).GetOwner()));
					list.Add(coopRoleSelectView.RightRoleLevelItem1.CreateThenShowByActorAsync(((UActorComponent)coopRoleSelectView.GetItem(12)).GetOwner()));
					list.Add(coopRoleSelectView.RightRoleLevelItem2.CreateThenShowByActorAsync(((UActorComponent)coopRoleSelectView.GetItem(13)).GetOwner()));
					list.Add(coopRoleSelectView.RightRoleLevelItem3.CreateThenShowByActorAsync(((UActorComponent)coopRoleSelectView.GetItem(14)).GetOwner()));
					list.Add(coopRoleSelectView.RightRoleLevelItem4.CreateThenShowByActorAsync(((UActorComponent)coopRoleSelectView.GetItem(15)).GetOwner()));
					list.Add(coopRoleSelectView.RightRoleLevelItem5.CreateThenShowByActorAsync(((UActorComponent)coopRoleSelectView.GetItem(16)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__27>(ref val2, ref this);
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
				coopRoleSelectView.CaptionItem.SetHelpCallBack(coopRoleSelectView.OpenHelpView);
				coopRoleSelectView.CaptionItem.SetCloseCallBack(coopRoleSelectView.OnCloseClick);
				coopRoleSelectView.CoopRoleLockRedTipsItem.ButtonCallBack = coopRoleSelectView.OnClickRedTipsJumpBtn;
				coopRoleSelectView.CoopUnFinishRedTipsItem.SetButtonVisible(bVisible: false);
				coopRoleSelectView.CoopLevelItemList = new List<CoopLevelToggleItem> { coopRoleSelectView.RightRoleLevelItem1, coopRoleSelectView.RightRoleLevelItem2, coopRoleSelectView.RightRoleLevelItem3, coopRoleSelectView.RightRoleLevelItem4, coopRoleSelectView.RightRoleLevelItem5 };
				coopRoleSelectView.RoleItemLayout = new GenericLayout<CoopRoleItem, CoopRoleData>((UUILayoutBase)(object)coopRoleSelectView.GetVerticalLayout(1), coopRoleSelectView.CreateRoleItem);
				coopRoleSelectView.SubConditionLayout = new GenericLayout<CoopSubConditionItem, CoopSubConditionDataBase>((UUILayoutBase)(object)coopRoleSelectView.GetVerticalLayout(31), coopRoleSelectView.CreateSubConditionItem);
				coopRoleSelectView.RewardItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)coopRoleSelectView.GetHorizontalLayout(25), coopRoleSelectView.CreateRewardItem);
				List<CoopLevelToggleItem>.Enumerator enumerator = coopRoleSelectView.CoopLevelItemList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						CoopLevelToggleItem current = enumerator.Current;
						current.SetClickCallBack(coopRoleSelectView.OnSelectCoopLevelTog);
						current.SetCanExecuteChangeFunc(coopRoleSelectView.CanLevelToggleChange);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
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

	private PopupCaptionItem? CaptionItem;

	private FunctionalPanelConditionLock? CoopRoleLockRedTipsItem;

	private FunctionalPanelConditionLock? CoopUnFinishRedTipsItem;

	private CoopActivityData? ActivityData;

	private GenericLayout<CoopSubConditionItem, CoopSubConditionDataBase>? SubConditionLayout;

	private GenericLayout<CoopRoleItem, CoopRoleData>? RoleItemLayout;

	private ButtonItem? JumpOrRewardGetBtnItem;

	private CoopLevelToggleItem? RightRoleLevelItem1;

	private CoopLevelToggleItem? RightRoleLevelItem2;

	private CoopLevelToggleItem? RightRoleLevelItem3;

	private CoopLevelToggleItem? RightRoleLevelItem4;

	private CoopLevelToggleItem? RightRoleLevelItem5;

	private List<CoopLevelToggleItem> CoopLevelItemList = new List<CoopLevelToggleItem>();

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardItemLayout;

	private int? CurSelectRoleIndex;

	private int? CurSelectRoleId;

	private int? CurSelectLevel;

	private int? CurSelectLevelId;

	private LevelSequencePlayer? SeqPlayer;

	private bool IsOpenByUpGradeView;

	public new CoopRoleSelectViewParams? OpenParam => base.OpenParam as CoopRoleSelectViewParams;

	public CoopRoleSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUITexture)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIArtText)),
			(20, typeof(UUIText)),
			(21, typeof(UUIButtonComponent)),
			(22, typeof(UUIText)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIText)),
			(25, typeof(UUIHorizontalLayout)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIButtonComponent)),
			(29, typeof(UUIItem)),
			(30, typeof(UUIItem)),
			(31, typeof(UUIVerticalLayout)),
			(32, typeof(UUIItem)),
			(33, typeof(UUIItem)),
			(34, typeof(UUIItem)),
			(35, typeof(UUIItem)),
			(36, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(OnClickPictureBtn)),
			(21, new Action(OnClickBackBtn)),
			(28, new Action(OnClickNextLevelBtn))
		};
	}

	protected override void OnBeforeCreate()
	{
		ActivityData = OpenParam.ActivityData;
		CurSelectRoleIndex = OpenParam.Index;
		CurSelectLevel = OpenParam.Level;
		CurSelectLevelId = OpenParam.LevelId;
		IsOpenByUpGradeView = OpenParam.IsOpenByUpGradeView;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnCoopLevelUpdate, (Action)OnCoopLevelUpdate);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCoopLevelUpdate, (Action)OnCoopLevelUpdate);
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__27))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.Clear();
		SeqPlayer = null;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__30))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CoopRoleItem CreateRoleItem()
	{
		return new CoopRoleItem(ActivityData)
		{
			OnTogClickCallBack = OnSelectRoleItemByIndex,
			CanExecuteChangeFunc = CanRoleToggleChange
		};
	}

	private void OnSelectRoleItemByIndex(int gridIndex, CoopRoleData roleData)
	{
		RoleItemLayout.SelectGridProxy(gridIndex);
		CurSelectRoleIndex = gridIndex;
		CurSelectRoleId = roleData.RoleId;
		if (roleData.IsUnLock)
		{
			ShowCoopRoleLevelSelectPanelByRoleTog();
		}
		else
		{
			ShowCoopRoleLockPanel();
		}
		CurSelectLevelId = null;
		CurSelectLevel = null;
		foreach (CoopLevelToggleItem coopLevelItem in CoopLevelItemList)
		{
			coopLevelItem.UnSelected();
		}
	}

	private bool CanRoleToggleChange(int index)
	{
		return RoleItemLayout.GetSelectedGridIndex() != index;
	}

	private CoopSubConditionItem CreateSubConditionItem()
	{
		return new CoopSubConditionItem();
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = OnCheckItemTaken
		};
	}

	private bool OnCheckItemTaken(TItem _)
	{
		CoopRoleData roleData = ActivityData.GetRoleData(CurSelectRoleId.Value);
		if (roleData != null)
		{
			return roleData.CurRewardLevel >= CurSelectLevel.Value;
		}
		return false;
	}

	private void UpdateRoleItemList()
	{
		if (RoleItemLayout != null && ActivityData.CoopRoleDataList != null)
		{
			RoleItemLayout.RefreshByData(ActivityData.CoopRoleDataList, () =>
			{
				RoleItemLayout.SelectGridProxy(CurSelectRoleIndex.Value);
			});
		}
	}

	private void ShowCoopRoleLockPanel()
	{
		SetRolePanelShow(isShow: false);
		SeqPlayer?.StopSequenceByKey("Switch");
		SeqPlayer?.PlayLevelSequenceByName("Switch");
		RefreshRedTipsPanel();
	}

	private void ShowCoopRoleLevelSelectPanelByRoleTog()
	{
		SetRolePanelShow(isShow: true);
		SetCoopLevelShowListOrInfo(isShowList: true);
		SeqPlayer?.StopSequenceByKey("Switch");
		SeqPlayer?.PlayLevelSequenceByName("Switch");
		RefreshRoleInfoPanel();
		RefreshCoopLevelTitleList();
	}

	private void ShowCoopRoleLevelSelectPanel()
	{
		SetRolePanelShow(isShow: true);
		SetCoopLevelShowListOrInfo(isShowList: true);
		SeqPlayer?.StopSequenceByKey("SwitchA");
		SeqPlayer?.PlayLevelSequenceByName("SwitchA");
		RefreshRoleInfoPanel();
		RefreshCoopLevelTitleList();
	}

	private void ShowCoopRoleLevelInfoPanel()
	{
		SetRolePanelShow(isShow: true);
		SetCoopLevelShowListOrInfo(isShowList: false);
		SeqPlayer?.StopSequenceByKey("SwitchC");
		SeqPlayer?.PlayLevelSequenceByName("SwitchC");
		RefreshCoopLevelInfoPanel();
	}

	private void SetRolePanelShow(bool isShow)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		GetItem(3).SetUIActive(isShow);
		GetItem(11).SetUIActive(isShow);
		GetItem(6).SetUIActive(!isShow);
		GetItem(34).SetUIActive(!isShow);
		((UUIItem)GetText(8)).SetUIActive(isShow);
		if (isShow)
		{
			bool uIActive = ActivityData.GetRoleData(CurSelectRoleId.Value)?.IsMaxLevel ?? false;
			((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(uIActive);
			int roleCurCoopLevelIdFinalZero = ActivityData.GetRoleCurCoopLevelIdFinalZero(CurSelectRoleId.Value);
			((UUIItem)GetText(9)).SetUIActive(roleCurCoopLevelIdFinalZero > 0);
		}
		else
		{
			((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(false);
			((UUIItem)GetText(9)).SetUIActive(false);
		}
	}

	private void SetCoopLevelShowListOrInfo(bool isShowList)
	{
		foreach (CoopLevelToggleItem coopLevelItem in CoopLevelItemList)
		{
			coopLevelItem.SetRightPanelShow(isShowList);
		}
		GetItem(17).SetUIActive(!isShowList);
	}

	private void RefreshRedTipsPanel()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		int roleCurCoopLevelId = ActivityData.GetRoleCurCoopLevelId(CurSelectRoleId.Value);
		Nullable coopConfigById = CoopConfig.Instance.GetCoopConfigById(roleCurCoopLevelId);
		if (coopConfigById.HasValue)
		{
			CoopRoleLevel value = coopConfigById.Value;
			if (value.PreUnLockCondition != 0)
			{
				value = coopConfigById.Value;
				Nullable conditionGroupConfig = ConfigConditionGroupById.GetConfig(value.PreUnLockCondition, true);
				if (conditionGroupConfig.HasValue)
				{
					ConditionGroup value2 = conditionGroupConfig.Value;
					if (!string.IsNullOrEmpty(value2.HintText))
					{
						FunctionalPanelConditionLock? coopRoleLockRedTipsItem = CoopRoleLockRedTipsItem;
						value2 = conditionGroupConfig.Value;
						coopRoleLockRedTipsItem.SetTextByTextId(value2.HintText);
						CoopRoleLockRedTipsItem.ButtonCallBack = () =>
						{
							//IL_0006: Unknown result type (might be due to invalid IL or missing references)
							//IL_000b: Unknown result type (might be due to invalid IL or missing references)
							//IL_0026: Unknown result type (might be due to invalid IL or missing references)
							//IL_002b: Unknown result type (might be due to invalid IL or missing references)
							//IL_0038: Unknown result type (might be due to invalid IL or missing references)
							//IL_003d: Unknown result type (might be due to invalid IL or missing references)
							ConditionGroup value3 = conditionGroupConfig.Value;
							Nullable config = ConfigConditionById.GetConfig(value3.GroupId(0), true);
							if (config.HasValue)
							{
								Condition value4 = config.Value;
								if (value4.AccessId != 0)
								{
									value4 = config.Value;
									SkipTaskManager.RunByConfigId(value4.AccessId);
								}
							}
						};
						return;
					}
				}
				Log instance = Log.Instance;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
				defaultInterpolatedStringHandler.AppendLiteral("[Coop] 获取Coop角色未解锁数据失败，条件表查询出错: ");
				value = coopConfigById.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.PreUnLockCondition);
				instance.Error((ELogModule)199, (ELogAuthor)44, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
				return;
			}
		}
		Log.Instance.Error((ELogModule)199, (ELogAuthor)44, $"[Coop] 获取Coop角色未解锁数据失败，当前选中角色错误 this.CurSelectRoleId: {CurSelectRoleId}", default(ReadOnlySpan<(string, object)>));
	}

	private void RefreshRoleInfoPanel()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopRoleConfigByRoleId = CoopConfig.Instance.GetCoopRoleConfigByRoleId(CurSelectRoleId.Value);
		CoopRoleData roleData = ActivityData.GetRoleData(CurSelectRoleId.Value);
		if (!coopRoleConfigByRoleId.HasValue || roleData == null)
		{
			return;
		}
		CoopRole value = coopRoleConfigByRoleId.Value;
		SetTextureByPath(value.RolePortrait, GetTexture(5));
		value = coopRoleConfigByRoleId.Value;
		SetTextureByPath(value.RoleBG, GetTexture(4));
		if (roleData.IsMaxLevel)
		{
			((UUIItem)GetTexture(10)).SetUIActive(true);
			((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(true);
			bool uIActive = ActivityData.IsRoleHasPhotoRedDot(CurSelectRoleId.Value);
			GetItem(36).SetUIActive(uIActive);
			string text;
			if (PlayerInfoModel.Instance.GetPlayerGender() != EPlayerGender.Female)
			{
				value = coopRoleConfigByRoleId.Value;
				text = value.SmallPhotoPathM;
			}
			else
			{
				value = coopRoleConfigByRoleId.Value;
				text = value.SmallPhotoPathF;
			}
			string text2 = text;
			if (!string.IsNullOrEmpty(text2))
			{
				SetTextureByPath(text2, GetTexture(10));
			}
		}
		else
		{
			((UUIItem)GetTexture(10)).SetUIActive(false);
			((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(false);
		}
		value = coopRoleConfigByRoleId.Value;
		if (!string.IsNullOrEmpty(value.RoleName))
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text3 = GetText(8);
			value = coopRoleConfigByRoleId.Value;
			instance.SetLocalTextNew(text3, value.RoleName);
		}
		int roleCurCoopLevelIdFinalZero = ActivityData.GetRoleCurCoopLevelIdFinalZero(roleData.RoleId);
		UUIText? text4 = GetText(9);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(roleCurCoopLevelIdFinalZero > 0);
		}
		if (roleCurCoopLevelIdFinalZero > 0)
		{
			Nullable coopConfigById = CoopConfig.Instance.GetCoopConfigById(roleCurCoopLevelIdFinalZero);
			object value2;
			CoopRoleLevel val;
			if (!coopConfigById.HasValue)
			{
				value2 = null;
			}
			else
			{
				val = coopConfigById.GetValueOrDefault();
				value2 = val.LevelUpText;
			}
			if (!string.IsNullOrEmpty((string?)value2))
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text5 = GetText(9);
				val = coopConfigById.Value;
				instance2.SetLocalTextNew(text5, val.LevelUpText);
			}
		}
	}

	private void RefreshCoopLevelTitleList()
	{
		CoopRoleData? roleData = ActivityData.GetRoleData(CurSelectRoleId.Value);
		List<CoopLevelData> coopLevelDataListByRoleId = ActivityData.GetCoopLevelDataListByRoleId(CurSelectRoleId.Value);
		ECoopLvUpShowType? eCoopLvUpShowType = roleData?.LevelUpViewShowType;
		if (!eCoopLvUpShowType.HasValue)
		{
			return;
		}
		switch (eCoopLvUpShowType.GetValueOrDefault())
		{
		case ECoopLvUpShowType.OneLevel:
			GetItem(12).SetUIActive(true);
			GetItem(13).SetUIActive(false);
			GetItem(14).SetUIActive(false);
			GetItem(15).SetUIActive(false);
			GetItem(16).SetUIActive(false);
			if (CoopLevelItemList != null && coopLevelDataListByRoleId != null)
			{
				CoopLevelItemList[0].Refresh(coopLevelDataListByRoleId[0]);
			}
			break;
		case ECoopLvUpShowType.FiveLevel:
			GetItem(12).SetUIActive(true);
			GetItem(13).SetUIActive(true);
			GetItem(14).SetUIActive(true);
			GetItem(15).SetUIActive(true);
			GetItem(16).SetUIActive(true);
			if (CoopLevelItemList != null && coopLevelDataListByRoleId != null)
			{
				for (int i = 0; i < CoopLevelItemList.Count; i++)
				{
					CoopLevelItemList[i].Refresh(coopLevelDataListByRoleId[i]);
				}
			}
			break;
		}
	}

	private void RefreshCoopLevelInfoPanel()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopConfigById = CoopConfig.Instance.GetCoopConfigById(CurSelectLevelId.Value);
		if (!coopConfigById.HasValue)
		{
			return;
		}
		GetArtText(19).SetText(CurSelectLevel.Value.ToString());
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(20);
		CoopRoleLevel value = coopConfigById.Value;
		instance.SetLocalTextNew(text, value.EventTitle);
		CoopLevelData coopLevelData = ActivityData.GetCoopLevelData(CurSelectLevelId.Value);
		if (coopLevelData != null)
		{
			bool flag = coopLevelData.IsAllSubConditionDone();
			GetItem(18).SetUIActive(flag);
			GetItem(30).SetUIActive(!flag);
			if (flag)
			{
				RefreshInfoPanelA(coopLevelData);
			}
			if (!flag)
			{
				RefreshInfoPanelB(coopLevelData);
			}
		}
	}

	private void RefreshInfoPanelA(CoopLevelData levelData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopConfigById = CoopConfig.Instance.GetCoopConfigById(CurSelectLevelId.Value);
		if (!coopConfigById.HasValue)
		{
			return;
		}
		CoopRoleLevel value = coopConfigById.Value;
		string textStringId = value.GuideText1;
		if (levelData.State == ECoopLevelStatus.Reward || levelData.State == ECoopLevelStatus.Done)
		{
			textStringId = GetFinishGuideText(coopConfigById.Value);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(22), textStringId);
		value = coopConfigById.Value;
		if (!string.IsNullOrEmpty(value.InterRewardText))
		{
			GetItem(23).SetUIActive(true);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(24);
			value = coopConfigById.Value;
			instance.SetLocalTextNew(text, value.InterRewardText);
		}
		else
		{
			GetItem(23).SetUIActive(false);
		}
		RefreshCoopLevelRewardItemLayout(coopConfigById.Value);
		GetItem(27).SetUIActive(false);
		((ULGUIBehaviour)GetButton(28)).RootUIComp.Get().SetUIActive(false);
		GetItem(29).SetUIActive(false);
		GetItem(33).SetUIActive(false);
		CoopRoleData? roleData = ActivityData.GetRoleData(CurSelectRoleId.Value);
		if (roleData != null && roleData.IsAllCoopLevelFinish())
		{
			GetItem(29).SetUIActive(true);
			return;
		}
		switch (levelData.State)
		{
		case ECoopLevelStatus.Lock:
		{
			GetItem(33).SetUIActive(true);
			value = coopConfigById.Value;
			Nullable config = ConfigConditionGroupById.GetConfig(value.PreUnLockCondition, true);
			if (config.HasValue)
			{
				ConditionGroup value2 = config.Value;
				if (!string.IsNullOrEmpty(value2.HintText))
				{
					FunctionalPanelConditionLock? coopUnFinishRedTipsItem = CoopUnFinishRedTipsItem;
					if (coopUnFinishRedTipsItem != null)
					{
						value2 = config.Value;
						coopUnFinishRedTipsItem.SetTextByTextId(value2.HintText);
					}
					break;
				}
			}
			Log instance2 = Log.Instance;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
			defaultInterpolatedStringHandler.AppendLiteral("[Coop] 获取Coop角色未解锁数据失败，条件表查询出错: ");
			value = coopConfigById.Value;
			defaultInterpolatedStringHandler.AppendFormatted(value.PreUnLockCondition);
			instance2.Error((ELogModule)199, (ELogAuthor)44, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
			break;
		}
		case ECoopLevelStatus.Doing:
			GetItem(27).SetUIActive(true);
			JumpOrRewardGetBtnItem.SetRedDotVisible(bVisible: false);
			JumpOrRewardGetBtnItem.SetFunction(OnClickGoBtn);
			JumpOrRewardGetBtnItem.SetLocalTextNew("Coop_Role_Tracking_Task");
			break;
		case ECoopLevelStatus.Reward:
			GetItem(27).SetUIActive(true);
			JumpOrRewardGetBtnItem.SetRedDotVisible(bVisible: true);
			JumpOrRewardGetBtnItem.SetFunction(OnClickRewardBtn);
			JumpOrRewardGetBtnItem.SetLocalTextNew("Coop_Role_Tracking_Reward");
			break;
		case ECoopLevelStatus.Done:
			((ULGUIBehaviour)GetButton(28)).RootUIComp.Get().SetUIActive(true);
			break;
		}
	}

	private void RefreshCoopLevelRewardItemLayout(CoopRoleLevel config)
	{
		if (config.Reward != 0)
		{
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(config.Reward);
			if (dropPackagePreviewItemList != null && dropPackagePreviewItemList.Count > 0)
			{
				RewardItemLayout?.RefreshByData(dropPackagePreviewItemList);
			}
		}
	}

	private void RefreshInfoPanelB(CoopLevelData levelData)
	{
		List<CoopSubConditionDataBase> subConditionList = levelData.GetSubConditionList();
		SubConditionLayout?.RefreshByData(subConditionList);
		GetItem(33).SetUIActive(true);
		CoopUnFinishRedTipsItem?.SetTextByTextId("Coop_Role_Condition_Lock");
	}

	private string GetFinishGuideText(CoopRoleLevel config)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(config.FinishGuideTextCondition1) && !string.IsNullOrEmpty(config.FinishGuideText1))
		{
			OneOf<bool, string, double> worldState = WorldModel.Instance.GetWorldState(config.FinishGuideTextCondition1);
			if (worldState.IsT3 && worldState.AsT3 == (double)config.FinishGuideTextConditionValue1)
			{
				return config.FinishGuideText1;
			}
		}
		if (!string.IsNullOrEmpty(config.FinishGuideTextCondition2) && !string.IsNullOrEmpty(config.FinishGuideText2))
		{
			OneOf<bool, string, double> worldState2 = WorldModel.Instance.GetWorldState(config.FinishGuideTextCondition2);
			if (worldState2.IsT3 && worldState2.AsT3 == (double)config.FinishGuideTextConditionValue2)
			{
				return config.FinishGuideText2;
			}
		}
		if (!string.IsNullOrEmpty(config.FinishGuideTextCondition3) && !string.IsNullOrEmpty(config.FinishGuideText3))
		{
			OneOf<bool, string, double> worldState3 = WorldModel.Instance.GetWorldState(config.FinishGuideTextCondition3);
			if (worldState3.IsT3 && worldState3.AsT3 == (double)config.FinishGuideTextConditionValue3)
			{
				return config.FinishGuideText3;
			}
		}
		return config.FinishGuideText1;
	}

	private void OnSelectCoopLevelTog(CoopLevelData data)
	{
		CurSelectLevelId = null;
		CurSelectLevel = null;
		EventSystem.Instance.Emit(EEventName.OnCoopLevelToggleClick, data.LevelId);
		CurSelectLevelId = data.LevelId;
		CurSelectLevel = data.Level;
		ShowCoopRoleLevelInfoPanel();
	}

	private bool CanLevelToggleChange(int level)
	{
		return CurSelectLevel != level;
	}

	private void OnCoopLevelUpdate()
	{
		UpdateRoleItemList();
		RefreshCoopLevelTitleList();
		List<CoopRoleData> coopRoleDataList = ActivityData.CoopRoleDataList;
		CoopRoleData coopRoleData = ((CurSelectRoleIndex.HasValue && CurSelectRoleIndex.Value < coopRoleDataList.Count) ? coopRoleDataList[CurSelectRoleIndex.Value] : null);
		CoopLevelData coopLevelData = null;
		if (CurSelectLevelId.HasValue && CurSelectLevelId.Value != 0)
		{
			coopLevelData = ActivityData.GetCoopLevelData(CurSelectLevelId.Value);
		}
		if (coopRoleData != null)
		{
			OnSelectRoleItemByIndex(CurSelectRoleIndex.Value, coopRoleData);
		}
		if (coopLevelData != null)
		{
			OnSelectCoopLevelTog(coopLevelData);
		}
	}

	private void OnClickPictureBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.CoopPhotoPreviewView, new CoopPhotoPreviewViewParams
		{
			ActivityData = ActivityData,
			RoleId = CurSelectRoleId.Value
		});
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)32) as ServerStorageSet;
		if (!serverStorageSet.Has(CurSelectRoleId.Value))
		{
			serverStorageSet.Add(CurSelectRoleId.Value);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData.Id);
		}
		UpdateRoleItemList();
		RefreshRoleInfoPanel();
	}

	private void OnClickBackBtn()
	{
		CurSelectLevelId = null;
		CurSelectLevel = null;
		foreach (CoopLevelToggleItem coopLevelItem in CoopLevelItemList)
		{
			coopLevelItem.UnSelected();
		}
		ShowCoopRoleLevelSelectPanel();
	}

	private void OnClickGoBtn(int _)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		Nullable coopConfigById = CoopConfig.Instance.GetCoopConfigById(CurSelectLevelId.Value);
		if (!coopConfigById.HasValue)
		{
			return;
		}
		CoopRoleLevel value = coopConfigById.Value;
		if (value.JumpId().Length != 0)
		{
			value = coopConfigById.Value;
			int[] array = value.JumpId();
			foreach (int num in array)
			{
				if ((int)QuestNewModel.Instance.GetQuestState(num) != 3)
				{
					UiManager.Instance.OpenView(EUiViewName.QuestView, num);
					break;
				}
			}
		}
		else
		{
			value = coopConfigById.Value;
			if (value.JumpMessageId != 0)
			{
				PhoneMsgController instance = PhoneMsgController.Instance;
				value = coopConfigById.Value;
				instance.QuickOpenPhoneMsgPanelViewBig(value.JumpMessageId, EPhoneMsgOpenWay.QuestTrack);
			}
		}
	}

	private void OnClickRewardBtn(int _)
	{
		if (CurSelectLevelId.HasValue)
		{
			CoopActivityController.Instance.RequestCoopRoleReward(ActivityData, CurSelectLevelId.Value);
		}
	}

	private void OnClickNextLevelBtn()
	{
		if (CurSelectLevel.HasValue && CurSelectLevel.Value < CoopLevelItemList.Count)
		{
			CoopLevelData coopLevelData = ActivityData.GetCoopLevelDataListByRoleId(CurSelectRoleId.Value)?[CurSelectLevel.Value];
			if (coopLevelData != null)
			{
				OnSelectCoopLevelTog(coopLevelData);
			}
		}
	}

	private void OpenHelpView()
	{
		HelpController.Instance.OpenHelpById(420);
	}

	private void OnCloseClick()
	{
		if (IsOpenByUpGradeView)
		{
			UiManager.Instance.OpenView(EUiViewName.CoopEntranceView, ActivityData);
		}
		CloseMe();
	}

	private void OnClickRedTipsJumpBtn()
	{
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (id == ActivityData.Id)
		{
			UpdateRoleItemList();
		}
	}

	public void GmSetRoleInfoText(string text)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(22), text);
	}
}
