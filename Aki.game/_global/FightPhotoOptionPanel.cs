using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Quest;
using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FightPhotoOptionPanel : UiPanelBase
{
	private enum EComponents
	{
		LayoutTab,
		ItemTab,
		ItemContent,
		ItemTip,
		TextTip,
		ItemFrame,
		ItemFrameTip,
		ToggleHideMonster,
		ItemPhotoFrame,
		TextTitle,
		ItemDeco,
		ItemPhotoFrameParent,
		ItemHidePanel,
		ItemPointLeft,
		ItemPointTop,
		SpriteMissionLine
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoOptionPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoOptionPanel fightPhotoOptionPanel = _003C_003E4__this;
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
						goto IL_01b4;
					}
					fightPhotoOptionPanel.MissionPanel = new FightPhotoMissionPanel();
					fightPhotoOptionPanel.FilterPanel = new FightPhotoFilterPanel();
					fightPhotoOptionPanel.SettingPanel = new FightPhotoSettingPanel();
					fightPhotoOptionPanel.FramePanel = new FightPhotoFramePanel();
					fightPhotoOptionPanel.FramePanel.OnFrameSwitched = fightPhotoOptionPanel.OnFrameSwitched;
					UUIItem item = fightPhotoOptionPanel.GetItem(2);
					val2 = UniTask.WhenAll(new UniTask[4]
					{
						fightPhotoOptionPanel.MissionPanel.CreateThenShowByResourceIdAsync("PnlBattlePhotoMission", item),
						fightPhotoOptionPanel.FilterPanel.CreateThenShowByResourceIdAsync("PnlBattlePhotoFilter", item),
						fightPhotoOptionPanel.SettingPanel.CreateThenShowByResourceIdAsync("PnlBattlePhotoSetting", item),
						fightPhotoOptionPanel.FramePanel.CreateThenShowByResourceIdAsync("PnlBattlePhotoFrame", item)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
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
				UUIVerticalLayout? verticalLayout = fightPhotoOptionPanel.GetVerticalLayout(0);
				Func<FightPhotoTabItem> gridProxyCreateFunction = fightPhotoOptionPanel.CreateTabItem;
				AActor owner = ((UActorComponent)fightPhotoOptionPanel.GetItem(1)).GetOwner();
				fightPhotoOptionPanel.TabLayout = new GenericLayout<FightPhotoTabItem, EFightPhotoTab>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: true);
				val2 = fightPhotoOptionPanel.RefreshTabLayout();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_01b4;
				IL_01b4:
				val.GetResult();
				UUIItem? item2 = fightPhotoOptionPanel.GetItem(3);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				fightPhotoOptionPanel.RefreshMissionState();
				fightPhotoOptionPanel.OnFrameOptionChanged();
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
	private struct _003CRefreshTabLayout_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoOptionPanel _003C_003E4__this;

		private FightPhotoModel _003CfightPhotoModel_003E5__2;

		private List<EFightPhotoTab> _003CtabIds_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoOptionPanel fightPhotoOptionPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ab;
				}
				if (fightPhotoOptionPanel.TabLayout != null)
				{
					_003CfightPhotoModel_003E5__2 = FightPhotoModel.Instance;
					_003CtabIds_003E5__3 = _003CfightPhotoModel_003E5__2.GetTabList();
					UniTask val2 = fightPhotoOptionPanel.TabLayout.RefreshByDataAsync(_003CtabIds_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabLayout_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00ab;
				}
				goto end_IL_000e;
				IL_00ab:
				val.GetResult();
				EFightPhotoTab? selectedTab = _003CfightPhotoModel_003E5__2.SelectedTab;
				int num2 = (selectedTab.HasValue ? Math.Max(0, _003CtabIds_003E5__3.IndexOf(selectedTab.Value)) : 0);
				fightPhotoOptionPanel.TabLayout.SelectGridProxy(num2);
				fightPhotoOptionPanel.RefreshTabContent(_003CtabIds_003E5__3[num2]);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfightPhotoModel_003E5__2 = null;
				_003CtabIds_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfightPhotoModel_003E5__2 = null;
			_003CtabIds_003E5__3 = null;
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

	private readonly List<EntityHandle> MonsterEntityHandleList = new List<EntityHandle>();

	private readonly Dictionary<EntityHandle, int> HandleToDisableIdMap = new Dictionary<EntityHandle, int>();

	private GenericLayout<FightPhotoTabItem, EFightPhotoTab>? TabLayout;

	private FightPhotoMissionPanel? MissionPanel;

	private FightPhotoFilterPanel? FilterPanel;

	private FightPhotoSettingPanel? SettingPanel;

	private FightPhotoFramePanel? FramePanel;

	private FightPhotoTabPanelBase? CurrentTabPanel;

	private LevelSequencePlayer? SequencePlayer;

	private int LastFinishedCount = -1;

	private int LastTotalCount = -1;

	private bool IsShowingNoMission;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIExtendToggle)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action<EToggleState>(OnHideMonsterToggleClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshTabLayout_003Ed__15))]
	public UniTask RefreshTabLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabLayout_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabLayout_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTabContent(EFightPhotoTab tab)
	{
		FightPhotoModel.Instance.SelectedTab = tab;
		MissionPanel?.SetUiActive(tab == EFightPhotoTab.Mission);
		FilterPanel?.SetUiActive(tab == EFightPhotoTab.Filter);
		SettingPanel?.SetUiActive(tab == EFightPhotoTab.Setting);
		FramePanel?.SetUiActive(tab == EFightPhotoTab.Frame);
		CurrentTabPanel = GetTabPanel(tab);
		CurrentTabPanel?.PlaySwitchAnim();
	}

	private FightPhotoTabPanelBase? GetTabPanel(EFightPhotoTab tab)
	{
		return tab switch
		{
			EFightPhotoTab.Mission => (FightPhotoTabPanelBase?)MissionPanel, 
			EFightPhotoTab.Filter => FilterPanel, 
			EFightPhotoTab.Setting => SettingPanel, 
			EFightPhotoTab.Frame => FramePanel, 
			_ => null, 
		};
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnChangeFightPhotoOption, (Action)OnFrameOptionChanged);
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnViewPortSizeChanged);
	}

	public void RefreshMissionState()
	{
		TakePicturesWithTimeScaleChildQuestNode currentBtNode = PhotographController.Instance.CurrentBtNode;
		if (currentBtNode == null)
		{
			UUISprite? sprite = GetSprite(15);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			if (!IsShowingNoMission)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(9), "FightPhoto_NoMission");
				IsShowingNoMission = true;
				LastFinishedCount = -1;
				LastTotalCount = -1;
			}
			return;
		}
		IsShowingNoMission = false;
		FightPhotoModel instance = FightPhotoModel.Instance;
		IPhotographCondition photographCondition = currentBtNode.PhotographCondition;
		bool flag = instance.CheckRoleInCamera(photographCondition);
		bool flag2 = instance.CheckPhotographCondition(photographCondition);
		if (currentBtNode.InProgress)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(!flag);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(flag2 && IsDefaultFrame());
			}
		}
		int num = 0;
		int num2 = 0;
		if (photographCondition != null)
		{
			num++;
			if (flag & flag2)
			{
				num2++;
			}
		}
		ICameraCondition cameraCondition = currentBtNode.CameraCondition;
		if (cameraCondition != null)
		{
			num++;
			if (instance.CheckCameraCondition(cameraCondition))
			{
				num2++;
			}
		}
		if (num2 != LastFinishedCount || num != LastTotalCount)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "FightPhoto_Mission_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, num }));
			if (LastFinishedCount != -1 && num2 > LastFinishedCount)
			{
				PlaySequence("Sweep");
			}
			LastFinishedCount = num2;
			LastTotalCount = num;
		}
	}

	private void PlaySequence(string sequenceName)
	{
		if (SequencePlayer == null)
		{
			SequencePlayer = new LevelSequencePlayer(GetRootItem());
		}
		SequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
		SequencePlayer.PlayLevelSequenceByName(sequenceName);
	}

	protected override void OnBeforeHide()
	{
		SetAllMonsterVisible(isVisible: true);
		LastFinishedCount = -1;
		LastTotalCount = -1;
		IsShowingNoMission = false;
		EventSystem.Instance.Remove(EEventName.OnChangeFightPhotoOption, (Action)OnFrameOptionChanged);
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnViewPortSizeChanged);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void SetAllMonsterVisible(bool isVisible)
	{
		if (MonsterEntityHandleList.Count == 0)
		{
			int value = ConfigCommonParamById.GetIntConfig("FightPhotoHideMonsterDistance").Value;
			CreatureModel.Instance.GetEntitiesInRange(value, (EEntityTypeQuery)192, MonsterEntityHandleList);
		}
		foreach (EntityHandle monsterEntityHandle in MonsterEntityHandleList)
		{
			if (monsterEntityHandle == null || !monsterEntityHandle.Valid || monsterEntityHandle.Entity == null || !((ObjectBase)monsterEntityHandle.Entity).Valid || ((Entity)monsterEntityHandle.Entity).Active == isVisible)
			{
				continue;
			}
			if (isVisible)
			{
				if (HandleToDisableIdMap.TryGetValue(monsterEntityHandle, out var value2))
				{
					((Entity)monsterEntityHandle.Entity).Enable(value2, "FightPhotoOptionPanel.OnHideMonsterToggleClick");
					HandleToDisableIdMap.Remove(monsterEntityHandle);
				}
			}
			else
			{
				int value3 = ((Entity)monsterEntityHandle.Entity).Disable("[FightPhotoOptionPanel.OnHideMonsterToggleClick] state为false");
				HandleToDisableIdMap.Add(monsterEntityHandle, value3);
			}
		}
	}

	public void RefreshCondition()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		TakePicturesWithTimeScaleChildQuestNode currentBtNode = PhotographController.Instance.CurrentBtNode;
		if (currentBtNode == null || !currentBtNode.InProgress)
		{
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(6);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		FightPhotoMissionPanel? missionPanel = MissionPanel;
		if (missionPanel != null)
		{
			UniTaskExtensions.Forget(missionPanel.RefreshCondition());
		}
		RefreshMissionState();
	}

	public void RefreshTip()
	{
		bool uIActive = PhotographController.Instance.IsFinishCurrentBtNode();
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		string textStringId = (PhotographController.Instance.IsFightPhotoCanSettle() ? "PrefabTextItem_4294734977_Text" : "FightPhotoFinishTips");
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId);
	}

	public void SetTipVisible(bool isVisible)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(isVisible);
		}
	}

	private FightPhotoTabItem CreateTabItem()
	{
		return new FightPhotoTabItem
		{
			OnToggleClick = OnTabClick
		};
	}

	private void OnTabClick(EFightPhotoTab tab)
	{
		TabLayout.SelectGridProxyByKey(tab);
		RefreshTabContent(tab);
	}

	private void OnHideMonsterToggleClick(EToggleState toggleState)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		SetAllMonsterVisible((int)toggleState == 0);
	}

	private void OnFrameSwitched()
	{
		PlaySequence("FrameIn");
	}

	public void SetHideAreaActive(bool bVisible)
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	public void ApplyFrameStyle(FightPhotoFrameStyle config)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(config.ShowDecoration);
		}
		bool flag = config.Mode == 2;
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIItem? item3 = GetItem(8);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		if (!flag)
		{
			return;
		}
		(float, float, float, float) tuple = FightPhotoModel.Instance.CalcFrameRect(config.AspectRatio, config.ScreenRatio);
		UUIItem item4 = GetItem(11);
		if (item4 != null)
		{
			item4.SetWidth(tuple.Item1);
			item4.SetHeight(tuple.Item2);
			FRotator val = new FRotator(0f, config.RotationAngle * 360f, 0f);
			item4.SetUIRelativeRotation(ref val);
		}
		BP_CameraShot_C cameraShotActor = FightPhotoController.Instance.GetCameraShotActor();
		UUIItem item5 = GetItem(13);
		UUIItem item6 = GetItem(14);
		if (cameraShotActor != null && (item5 != null || item6 != null))
		{
			FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
			float viewportScale = UWidgetLayoutLibrary.GetViewportScale((UObject)(object)GlobalData.World);
			float num = viewportSize.X / viewportScale;
			float num2 = viewportSize.Y / viewportScale;
			if (item5 != null)
			{
				cameraShotActor.Line1X = Math.Abs(((USceneComponent)item5).RelativeLocation.X) / num;
				cameraShotActor.Line1Y = Math.Abs(((USceneComponent)item5).RelativeLocation.Y) / num2;
			}
			if (item6 != null)
			{
				cameraShotActor.Line2X = (0f - Math.Abs(((USceneComponent)item6).RelativeLocation.X)) / num;
				cameraShotActor.Line2Y = Math.Abs(((USceneComponent)item6).RelativeLocation.Y) / num2;
			}
			cameraShotActor.SetParameter();
		}
	}

	private void OnFrameOptionChanged()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		int? fightPhotoExtraOption = FightPhotoModel.Instance.GetFightPhotoExtraOption(EFightPhotoExtraOptionType.Frame);
		if (!fightPhotoExtraOption.HasValue || fightPhotoExtraOption == 0)
		{
			return;
		}
		Nullable fightPhotoFrameStyleConfigById = PhotographConfig.Instance.GetFightPhotoFrameStyleConfigById(fightPhotoExtraOption.Value);
		if (!fightPhotoFrameStyleConfigById.HasValue)
		{
			return;
		}
		ApplyFrameStyle(fightPhotoFrameStyleConfigById.Value);
		if (!IsDefaultFrame())
		{
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void OnViewPortSizeChanged()
	{
		PhotographController.Instance.ReapplyCurrentFrame();
		OnFrameOptionChanged();
	}

	private bool IsDefaultFrame()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		int? fightPhotoExtraOption = FightPhotoModel.Instance.GetFightPhotoExtraOption(EFightPhotoExtraOptionType.Frame);
		if (!fightPhotoExtraOption.HasValue || fightPhotoExtraOption == 0)
		{
			return true;
		}
		Nullable fightPhotoFrameStyleConfigById = PhotographConfig.Instance.GetFightPhotoFrameStyleConfigById(fightPhotoExtraOption.Value);
		if (fightPhotoFrameStyleConfigById.HasValue)
		{
			FightPhotoFrameStyle value = fightPhotoFrameStyleConfigById.Value;
			return value.Mode == 0;
		}
		return true;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "HideEnemy")
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(7);
			UUIItem val = ((extendToggle != null) ? ((ULGUIBehaviour)extendToggle).GetRootComponent() : null);
			UUIItem guideUiItem = GetGuideUiItem("2");
			if (val != null && guideUiItem != null)
			{
				return new UUIItem[2] { val, guideUiItem };
			}
		}
		if (configParams[0] == "FightPhotoTab")
		{
			int num = int.Parse(configParams[1]);
			UUIItem val2 = TabLayout?.GetItemByIndex(num - 1);
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		return null;
	}
}
