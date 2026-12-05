using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryLevelInfoView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryLevelInfoView _003C_003E4__this;

		private HonamiStoryDangerLevel _003Cconfig_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_054f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0430: Unknown result type (might be due to invalid IL or missing references)
			//IL_0435: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0572: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0400: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryLevelInfoView honamiStoryLevelInfoView = _003C_003E4__this;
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
						goto IL_044c;
					}
					honamiStoryLevelInfoView.CaptionItem = new PopupCaptionItem();
					honamiStoryLevelInfoView.HonamiCityTog = new TargetTog();
					honamiStoryLevelInfoView.HonamiCityTog.CanToggleChange = honamiStoryLevelInfoView.CanToggleChange;
					honamiStoryLevelInfoView.TowerTog = new TargetTog();
					honamiStoryLevelInfoView.TowerTog.CanToggleChange = honamiStoryLevelInfoView.CanToggleChange;
					honamiStoryLevelInfoView.BtnGo = new BtnGo();
					honamiStoryLevelInfoView.PnlTeam = new PnlTeam();
					honamiStoryLevelInfoView.QuestPanel = new HonamiStoryQuestPanel();
					honamiStoryLevelInfoView.TalkPanel = new HonamiStoryBozaiTalkPanel();
					honamiStoryLevelInfoView.PnlEnterProfit = new HonamiStoryProfitPanel();
					honamiStoryLevelInfoView.SeqPlayer = new LevelSequencePlayer(honamiStoryLevelInfoView.RootItem);
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						honamiStoryLevelInfoView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryLevelInfoView.GetItem(1)).GetOwner()),
						honamiStoryLevelInfoView.HonamiCityTog.CreateThenShowByActorAsync(((UActorComponent)honamiStoryLevelInfoView.GetItem(3)).GetOwner()),
						honamiStoryLevelInfoView.TowerTog.CreateThenShowByActorAsync(((UActorComponent)honamiStoryLevelInfoView.GetItem(4)).GetOwner()),
						honamiStoryLevelInfoView.BtnGo.CreateThenShowByActorAsync(((UActorComponent)honamiStoryLevelInfoView.GetItem(20)).GetOwner()),
						honamiStoryLevelInfoView.PnlTeam.CreateThenShowByActorAsync(((UActorComponent)honamiStoryLevelInfoView.GetItem(7)).GetOwner()),
						honamiStoryLevelInfoView.QuestPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryLevelInfoView.GetItem(2)).GetOwner()),
						honamiStoryLevelInfoView.TalkPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryLevelInfoView.GetItem(22)).GetOwner()),
						honamiStoryLevelInfoView.PnlEnterProfit.CreateThenShowByActorAsync(((UActorComponent)honamiStoryLevelInfoView.GetItem(23)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__36>(ref val, ref this);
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
				honamiStoryLevelInfoView.CaptionItem.SetHelpCallBack(honamiStoryLevelInfoView.OnClickHelpBtn);
				honamiStoryLevelInfoView.CaptionItem.SetCloseCallBack(honamiStoryLevelInfoView.OnClickCloseBtn);
				honamiStoryLevelInfoView.ActData = HonamiStoryModel.Instance.GetActivityData();
				if (honamiStoryLevelInfoView.ActData != null)
				{
					HonamiStoryActivity value = HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(honamiStoryLevelInfoView.ActData.Id).Value;
					honamiStoryLevelInfoView.MinHonamiLv = value.OriAreaDangerLevel;
					honamiStoryLevelInfoView.MaxHonamiLv = value.MaxAreaDangerLevel;
					honamiStoryLevelInfoView.MinTowerLv = value.OriTopTowerDangerLevel;
					honamiStoryLevelInfoView.MaxTowerLv = value.MaxTopTowerDangerLevel;
					honamiStoryLevelInfoView.BtnGo.SetPnlSelectLv(honamiStoryLevelInfoView);
					honamiStoryLevelInfoView.IsOpenFreeSelect = FunctionModel.Instance.IsOpen(10121);
					honamiStoryLevelInfoView.IsOpenBuySafe = FunctionModel.Instance.IsOpen(10115);
					honamiStoryLevelInfoView.IsOpenTower = FunctionModel.Instance.IsOpen(10120);
					if (!honamiStoryLevelInfoView.IsOpenFreeSelect)
					{
						honamiStoryLevelInfoView.CurHonamiDangerLv = honamiStoryLevelInfoView.ActData.GetCurrentProgressAreaDataId();
					}
					else
					{
						honamiStoryLevelInfoView.CurHonamiDangerLv = honamiStoryLevelInfoView.ActData.CurHonamiLv;
					}
					honamiStoryLevelInfoView.CurTowerDangerLv = honamiStoryLevelInfoView.ActData.CurTowerLv;
					if (!honamiStoryLevelInfoView.IsOpenTower)
					{
						honamiStoryLevelInfoView.SwitchTarget(ETarget.HonamiCity);
						HonamiStoryArea value2 = HonamiStoryConfig.Instance.GetHonamiStoryAreaConfig(honamiStoryLevelInfoView.CurHonamiDangerLv).Value;
						honamiStoryLevelInfoView.TargetBgPath = value2.LvSelectBgPath;
					}
					else
					{
						honamiStoryLevelInfoView.SwitchTarget((ETarget)honamiStoryLevelInfoView.ActData.CurTarget);
					}
					honamiStoryLevelInfoView.SetTextureByPath(honamiStoryLevelInfoView.TargetBgPath, honamiStoryLevelInfoView.GetTexture(0));
					_003Cconfig_003E5__2 = HonamiStoryConfig.Instance.GetDangerLevelConfig(honamiStoryLevelInfoView.CurDangerLv).Value;
					honamiStoryLevelInfoView.CurEnumDangerLv = (EDangerLv)_003Cconfig_003E5__2.DangerLv;
					val2 = honamiStoryLevelInfoView.CaptionItem.SetCurrencyItemList(new int[1] { honamiStoryLevelInfoView.ActData.OutCoinItemId });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_044c;
				}
				goto end_IL_000e;
				IL_044c:
				val.GetResult();
				honamiStoryLevelInfoView.HonamiCityTog.RefreshTog(ETarget.HonamiCity, isUnLock: true);
				honamiStoryLevelInfoView.HonamiCityTog.OnClickToggleBack = honamiStoryLevelInfoView.OnClickLeftToggle;
				honamiStoryLevelInfoView.HonamiCityTog.SetRedDotShow(isShow: false);
				honamiStoryLevelInfoView.TowerTog.RefreshTog(ETarget.Tower, honamiStoryLevelInfoView.IsOpenTower);
				honamiStoryLevelInfoView.TowerTog.OnClickToggleBack = honamiStoryLevelInfoView.OnClickRightToggle;
				honamiStoryLevelInfoView.TowerTog.SetRedDotShow(isShow: false);
				honamiStoryLevelInfoView.QuestPanel.Refresh(honamiStoryLevelInfoView.CurTarget == ETarget.HonamiCity);
				honamiStoryLevelInfoView.PnlEnterProfit.RefreshNormal();
				honamiStoryLevelInfoView.RefreshLevelInfo();
				honamiStoryLevelInfoView.RefreshCurDangerLvInfo();
				honamiStoryLevelInfoView.CheckBuySafeOrTowerLogShow();
				honamiStoryLevelInfoView.BtnGo.SetCostData(_003Cconfig_003E5__2.ConsumeItems());
				honamiStoryLevelInfoView.BtnGo.SetRedDotShow(isShow: false);
				EHonamiStoryOutDialogType dialogType = EHonamiStoryOutDialogType.Fighting;
				Nullable randomDialogData = HonamiStoryModel.Instance.GetRandomDialogData((int)dialogType);
				honamiStoryLevelInfoView.TalkPanel.SetTalkInfoTextAndPlayAudio(randomDialogData);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = default;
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

	[StaticVariableRuleIgnore]
	private static readonly FColor safeColor = FColor.FromHex("#59859C");

	[StaticVariableRuleIgnore]
	private static readonly FColor averageColor = FColor.FromHex("#6982D1");

	[StaticVariableRuleIgnore]
	private static readonly FColor hardColor = FColor.FromHex("#A04661");

	private int MinHonamiLv;

	private int MaxHonamiLv;

	private int MinTowerLv;

	private int MaxTowerLv;

	private PopupCaptionItem? CaptionItem;

	private HonamiStoryQuestPanel? QuestPanel;

	private TargetTog? HonamiCityTog;

	private TargetTog? TowerTog;

	private BtnGo? BtnGo;

	private PnlTeam? PnlTeam;

	private HonamiStoryBozaiTalkPanel TalkPanel;

	private HonamiStoryProfitPanel PnlEnterProfit;

	private LevelSequencePlayer? SeqPlayer;

	private readonly Dictionary<int, EHonamiStoryOutDialogType> BoZaiTalkMap = new Dictionary<int, EHonamiStoryOutDialogType>
	{
		[1] = EHonamiStoryOutDialogType.LevelInfoFirst,
		[2] = EHonamiStoryOutDialogType.LevelInfoFirst,
		[3] = EHonamiStoryOutDialogType.LevelInfoSecond,
		[4] = EHonamiStoryOutDialogType.LevelInfoSecond,
		[5] = EHonamiStoryOutDialogType.LevelInfoSecond
	};

	private HonamiStoryActivityData? ActData;

	private ETarget? CurTarget;

	private int CurDangerLv = 1;

	private int CurHonamiDangerLv = 1;

	private int CurTowerDangerLv = 1;

	private bool IsBuySafe;

	private EDangerLv? CurEnumDangerLv;

	private bool IsOpenFreeSelect;

	private bool IsOpenBuySafe;

	private bool IsOpenTower;

	private string TargetBgPath = string.Empty;

	public ETarget? GetCurTarget => CurTarget;

	public int GetCurDangerLv => CurDangerLv;

	public bool GetIsBuySafe => IsBuySafe;

	public HonamiStoryLevelInfoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 25;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		num2++;
		span[num2] = (16, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIText));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (13, new Action(OnClickBtnReduce));
		num++;
		span2[num] = (14, new Action(OnClickBtnAdd));
		num++;
		span2[num] = (16, new Action<EToggleState>(OnBuySafeTogClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__36))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		PnlTeam.RefreshView();
		QuestPanel.Refresh(CurTarget == ETarget.HonamiCity);
		PnlEnterProfit.RefreshNormal();
		CheckHonamiTogRedDot();
		CheckTowerFirstUnLockRedDot();
		BtnGo.RefreshView();
	}

	protected override void OnAfterShow()
	{
		TryShowAreaUnLockTips();
		TryShowHonamiTowerUnLockTips();
		EHonamiStoryOutDialogType dialogType = EHonamiStoryOutDialogType.LevelInfoFree;
		if (!IsOpenFreeSelect && BoZaiTalkMap.ContainsKey(CurDangerLv))
		{
			dialogType = BoZaiTalkMap[CurDangerLv];
		}
		Nullable randomDialogData = HonamiStoryModel.Instance.GetRandomDialogData((int)dialogType);
		TalkPanel.SetTalkInfoTextAndPlayAudio(randomDialogData);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnBeforeHide()
	{
		ActData.CurTarget = (int)CurTarget.Value;
		ActData.CurHonamiLv = CurHonamiDangerLv;
		ActData.CurTowerLv = CurTowerDangerLv;
	}

	public int GetCurSafeLeavePrice()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (!IsOpenBuySafe || CurTarget != ETarget.HonamiCity || !IsBuySafe)
		{
			return 0;
		}
		HonamiStoryDangerLevel value = HonamiStoryConfig.Instance.GetDangerLevelConfig(CurDangerLv).Value;
		return value.SafeLeavePrice;
	}

	private void TryShowAreaUnLockTips()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.HonamiStorySelectLvAreaUnLockTips);
		if (player == null)
		{
			return;
		}
		List<int> list = new List<int>(player.Keys);
		list.Sort((int a, int b) => a.CompareTo(b));
		foreach (int item in list)
		{
			if (!(player.TryGetValue(item, out var value) & value))
			{
				continue;
			}
			Nullable honamiStoryAreaConfig = HonamiStoryConfig.Instance.GetHonamiStoryAreaConfig(item);
			if (honamiStoryAreaConfig.HasValue)
			{
				HonamiStoryArea value2 = honamiStoryAreaConfig.Value;
				if (!string.IsNullOrEmpty(value2.UnLockTips))
				{
					DifficultUnlockTipsData difficultUnlockTipsData = new DifficultUnlockTipsData();
					value2 = honamiStoryAreaConfig.Value;
					difficultUnlockTipsData.Text = value2.UnLockTips;
					UiManager.Instance.OpenView(EUiViewName.DifficultUnlockTipView, difficultUnlockTipsData);
					player[item] = false;
					LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvAreaUnLockTips, player);
					break;
				}
			}
		}
	}

	private void TryShowHonamiTowerUnLockTips()
	{
		bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvTowerUnLockTips, defaultValue: true);
		if (IsOpenTower & player)
		{
			DifficultUnlockTipsData difficultUnlockTipsData = new DifficultUnlockTipsData();
			difficultUnlockTipsData.Text = "HonamiStory_LevelUnlocked_6";
			UiManager.Instance.OpenView(EUiViewName.DifficultUnlockTipView, difficultUnlockTipsData);
			TowerTog.SetRedDotShow(isShow: true);
			BtnGo.SetRedDotShow(isShow: true);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvTowerUnLockTogRedDot, value: true);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvTowerUnLockBtnGoRedDot, value: true);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvTowerUnLockTips, value: false);
		}
	}

	private void CheckHonamiTogRedDot()
	{
		if (IsOpenFreeSelect)
		{
			return;
		}
		List<HonamiStoryAreaData> honamiStoryAreaDataList = ActData.GetHonamiStoryAreaDataList();
		if (CurDangerLv <= honamiStoryAreaDataList.Count)
		{
			HonamiStoryAreaData honamiStoryAreaData = ActData.GetHonamiStoryAreaData(CurDangerLv);
			if (honamiStoryAreaData != null && honamiStoryAreaData.IsAreaCanEnter)
			{
				HonamiCityTog.SetRedDotShow(isShow: true);
				BtnGo.SetRedDotShow(isShow: true);
			}
		}
	}

	private void CheckTowerFirstUnLockRedDot()
	{
		if (LocalStorage.GetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvTowerUnLockTogRedDot, defaultValue: false))
		{
			TowerTog.SetRedDotShow(isShow: true);
		}
		if (LocalStorage.GetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvTowerUnLockBtnGoRedDot, defaultValue: false))
		{
			BtnGo.SetRedDotShow(isShow: true);
		}
	}

	private void OnClickHelpBtn()
	{
		HelpController.Instance.OpenHelpById(437);
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnClickLeftToggle()
	{
		if (CurTarget != ETarget.HonamiCity)
		{
			SwitchTarget(ETarget.HonamiCity);
		}
	}

	private void OnClickRightToggle()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsOpenTower)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_TowerUnlockedPrompt");
			TowerTog.GetTog.SetToggleState((EToggleState)0, false, false, false);
		}
		else if (CurTarget != ETarget.Tower)
		{
			if (LocalStorage.GetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvTowerUnLockTogRedDot, defaultValue: false))
			{
				TowerTog.SetRedDotShow(isShow: false);
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvTowerUnLockTogRedDot, value: false);
			}
			SwitchTarget(ETarget.Tower);
		}
	}

	private bool CanToggleChange(ETarget target)
	{
		return target != CurTarget.Value;
	}

	private void SwitchTarget(ETarget target)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		switch (target)
		{
		case ETarget.HonamiCity:
			CurTarget = ETarget.HonamiCity;
			CurDangerLv = CurHonamiDangerLv;
			HonamiCityTog.GetTog.SetToggleState((EToggleState)1, false, false, false);
			TowerTog.GetTog.SetToggleState((EToggleState)0, false, false, false);
			TargetBgPath = UiResourceConfig.Instance.GetResourcePath("HonamiSelectLvBg1");
			break;
		case ETarget.Tower:
			CurTarget = ETarget.Tower;
			CurDangerLv = CurTowerDangerLv;
			HonamiCityTog.GetTog.SetToggleState((EToggleState)0, false, false, false);
			TowerTog.GetTog.SetToggleState((EToggleState)1, false, false, false);
			TargetBgPath = UiResourceConfig.Instance.GetResourcePath("HonamiSelectLvBg2");
			break;
		}
		SeqPlayer?.StopSequenceByKey("Switch");
		SeqPlayer?.PlayLevelSequenceByName("Switch");
		HonamiStoryDangerLevel value = HonamiStoryConfig.Instance.GetDangerLevelConfig(CurDangerLv).Value;
		CurEnumDangerLv = (EDangerLv)value.DangerLv;
		RefreshLevelInfo();
		RefreshCurDangerLvInfo();
		bool flag = CurTarget == ETarget.HonamiCity;
		QuestPanel.Refresh(flag);
		((UUIItem)GetText(24)).SetUIActive(flag);
		((UUIItem)GetText(6)).SetUIActive(flag);
		CheckBuySafeOrTowerLogShow();
		BtnGo.SetCostData(value.ConsumeItems());
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "Enter04" && !string.IsNullOrEmpty(TargetBgPath))
		{
			SetTextureByPath(TargetBgPath, GetTexture(0));
		}
	}

	private void OnClickBtnReduce()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		switch (CurTarget.Value)
		{
		case ETarget.HonamiCity:
			if (CurDangerLv > MinHonamiLv)
			{
				CurDangerLv--;
				CurHonamiDangerLv = CurDangerLv;
				break;
			}
			return;
		case ETarget.Tower:
			if (CurDangerLv > MinTowerLv)
			{
				CurDangerLv--;
				CurTowerDangerLv = CurDangerLv;
				break;
			}
			return;
		}
		HonamiStoryDangerLevel value = HonamiStoryConfig.Instance.GetDangerLevelConfig(CurDangerLv).Value;
		CurEnumDangerLv = (EDangerLv)value.DangerLv;
		RefreshLevelInfo();
		RefreshCurDangerLvInfo();
		CheckBuySafeOrTowerLogShow();
		BtnGo.SetCostData(value.ConsumeItems());
	}

	private void OnClickBtnAdd()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		switch (CurTarget.Value)
		{
		case ETarget.HonamiCity:
			if (CurDangerLv < MaxHonamiLv)
			{
				CurDangerLv++;
				CurHonamiDangerLv = CurDangerLv;
				break;
			}
			return;
		case ETarget.Tower:
			if (CurDangerLv < MaxTowerLv)
			{
				CurDangerLv++;
				CurTowerDangerLv = CurDangerLv;
				break;
			}
			return;
		}
		HonamiStoryDangerLevel value = HonamiStoryConfig.Instance.GetDangerLevelConfig(CurDangerLv).Value;
		CurEnumDangerLv = (EDangerLv)value.DangerLv;
		RefreshLevelInfo();
		RefreshCurDangerLvInfo();
		CheckBuySafeOrTowerLogShow();
		BtnGo.SetCostData(value.ConsumeItems());
	}

	private void OnBuySafeTogClick(EToggleState toggleState)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		IsBuySafe = (int)GetExtendToggle(16).GetToggleState() == 1;
		BtnGo.RefreshView();
	}

	private void RefreshLevelInfo()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangerLevelConfig = HonamiStoryConfig.Instance.GetDangerLevelConfig(CurDangerLv);
		if (CurTarget == ETarget.HonamiCity)
		{
			if (FunctionModel.Instance.IsOpen(10121))
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(21), "HonamiStory_FreeRegionName");
			}
			else
			{
				HonamiStoryArea value = ActData.GetHonamiStoryAreaData(CurDangerLv).Config.Value;
				string lvSelectName = value.LvSelectName;
				LguiUtil.Instance.SetLocalTextNew(GetText(21), lvSelectName);
			}
		}
		else
		{
			string towerName = ActData.TowerName;
			LguiUtil.Instance.SetLocalTextNew(GetText(21), towerName);
		}
		UUIText? text = GetText(5);
		HonamiStoryDangerLevel value2 = dangerLevelConfig.Value;
		text.SetText(value2.LvShow, true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text2 = GetText(6);
		value2 = dangerLevelConfig.Value;
		instance.SetLocalTextNew(text2, value2.FallQuaId);
	}

	private void CheckBuySafeOrTowerLogShow()
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(16);
		UUIText text = GetText(17);
		UUITexture texture = GetTexture(18);
		UUIText text2 = GetText(19);
		if (CurTarget == ETarget.HonamiCity)
		{
			if (IsOpenBuySafe)
			{
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
				((UUIItem)text).SetUIActive(true);
				((UUIItem)texture).SetUIActive(true);
				((UUIItem)text2).SetUIActive(true);
				LguiUtil.Instance.SetLocalTextNew(GetText(17), "HonamiStory_ExtractionChargeBuy");
				ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(ActData.OutCoinItemId);
				if (itemConfigData != null)
				{
					SetTextureByPath(itemConfigData.Icon, GetTexture(18));
				}
				Nullable dangerLevelConfig = HonamiStoryConfig.Instance.GetDangerLevelConfig(CurDangerLv);
				UUIText? text3 = GetText(19);
				HonamiStoryDangerLevel value = dangerLevelConfig.Value;
				text3.SetText(value.SafeLeavePrice.ToString(), true);
			}
			else
			{
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
				((UUIItem)text).SetUIActive(true);
				((UUIItem)texture).SetUIActive(false);
				((UUIItem)text2).SetUIActive(false);
				LguiUtil.Instance.SetLocalTextNew(GetText(17), "HonamiStory_DepartAnytime");
			}
		}
		else
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
			((UUIItem)text).SetUIActive(true);
			((UUIItem)texture).SetUIActive(false);
			((UUIItem)text2).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(17), "HonamiStory_PassFloors");
			int maxFloorByDangerLv = ActData.GetMaxFloorByDangerLv(CurDangerLv);
			LguiUtil.Instance.SetLocalTextNew(GetText(19), "HonamiStory_PassFloorsNumbers", new _003C_003Ez__ReadOnlySingleElementList<object>(maxFloorByDangerLv));
		}
	}

	private void RefreshCurDangerLvInfo()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent button = GetButton(13);
		UUIButtonComponent button2 = GetButton(14);
		UUISprite sprite = GetSprite(12);
		UUISprite sprite2 = GetSprite(15);
		UUIText text = GetText(9);
		UUITexture texture = GetTexture(10);
		UUITexture texture2 = GetTexture(8);
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(IsOpenFreeSelect);
		((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(IsOpenFreeSelect);
		((UUIItem)sprite).SetUIActive(IsOpenFreeSelect);
		((UUIItem)sprite2).SetUIActive(!IsOpenFreeSelect);
		string resourceId = $"RomanNum{CurDangerLv}";
		if (!IsOpenFreeSelect)
		{
			SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(resourceId), sprite2, setSize: false);
		}
		else
		{
			int num = 0;
			int num2 = 0;
			switch (CurTarget.Value)
			{
			case ETarget.HonamiCity:
				num = MinHonamiLv;
				num2 = MaxHonamiLv;
				break;
			case ETarget.Tower:
				num = MinTowerLv;
				num2 = MaxTowerLv;
				break;
			}
			((UUISelectableComponent)button).SetSelfInteractive(CurDangerLv != num);
			((UUISelectableComponent)button2).SetSelfInteractive(CurDangerLv != num2);
			SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(resourceId), sprite, setSize: false);
		}
		string path;
		switch (CurEnumDangerLv.Value)
		{
		case EDangerLv.Safe:
			LguiUtil.Instance.SetLocalTextNew(text, "HonamiStory_easy");
			((UUIItem)text).SetColor(safeColor);
			((UUIItem)texture).SetColor(safeColor);
			path = UiResourceConfig.Instance.GetResourcePath("DangerLvBg1");
			break;
		case EDangerLv.Average:
			LguiUtil.Instance.SetLocalTextNew(text, "HonamiStory_medium");
			((UUIItem)text).SetColor(averageColor);
			((UUIItem)texture).SetColor(averageColor);
			path = UiResourceConfig.Instance.GetResourcePath("DangerLvBg2");
			break;
		case EDangerLv.Hard:
			LguiUtil.Instance.SetLocalTextNew(text, "HonamiStory_hard");
			((UUIItem)text).SetColor(hardColor);
			((UUIItem)texture).SetColor(hardColor);
			path = UiResourceConfig.Instance.GetResourcePath("DangerLvBg3");
			break;
		default:
			path = string.Empty;
			break;
		}
		SetTextureByPath(path, texture2);
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.Clear();
		SeqPlayer = null;
	}

	static HonamiStoryLevelInfoView()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
	}
}
