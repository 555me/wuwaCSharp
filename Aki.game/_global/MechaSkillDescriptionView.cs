using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaSkillDescriptionView : UiViewBase
{
	private enum EComponents
	{
		IconSprite,
		TitleTxt,
		SkillNameTxt,
		LevelTxt,
		DescriptionToggle,
		DetailToggle,
		TopPnl,
		DescriptionScrollViewWithScrollbar,
		AttributeItem,
		DetailScrollViewWithScrollbar,
		VideoTexture,
		DescriptionContentTxt,
		NumExpandToggle,
		UpgradeBtn,
		ConsumeNumTxt,
		ConsumeIconTexture,
		UpgradeAvailablePnl,
		UpgradeLockedPnl,
		UpgradeMaxLevelPnl,
		UpgradeActivatedPnl,
		NextLevelPnl,
		NextLevelTxt,
		NextLevelMaxSprite,
		NextLevelMaskCloseBtn,
		CaptionItem,
		BackBtn,
		BriefDescriptionToggle,
		UpgradeLockedTxt,
		TipsBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSkillDescriptionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSkillDescriptionView mechaSkillDescriptionView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = mechaSkillDescriptionView.GetItem(24);
					mechaSkillDescriptionView.CaptionItem = new PopupCaptionItem();
					UniTask val = mechaSkillDescriptionView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val2, ref this);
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
				mechaSkillDescriptionView.CaptionItem.SetCloseCallBack(mechaSkillDescriptionView.OnClickBackBtn);
				mechaSkillDescriptionView.CaptionItem.SetCurrencyItemVisible(bVisible: false);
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

	private const string CONSUME_DEFAUT_COLOR = "NormalB";

	private const string CONSUME_HIGHLIGHT_COLOR = "RedD";

	private const string LEVEL_TXT_ID = "RoleResonanceLevel";

	private const string SKILL_LOCKED_TXT_ID = "Mecha_SkillUI_001";

	private int ModelId;

	private int SkillId;

	private bool IsTrial;

	private bool ShowNextLevelColumn;

	private bool IsUpgradePending;

	private bool IsCloseRequested;

	private EMechaSkillDescMode CurrentDescMode;

	private Action? OnCloseRequested;

	private MechaSkillViewData? ViewData;

	private PopupCaptionItem? CaptionItem;

	private MediaPlayer? MediaPlayer;

	private GenericScrollView<MechaSkillAttributeItem>? DetailAttrScroll;

	public MechaSkillDescriptionView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIScrollViewWithScrollbarComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIScrollViewWithScrollbarComponent)),
			(10, typeof(UUITexture)),
			(11, typeof(UUIText)),
			(12, typeof(UUIExtendToggle)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIText)),
			(15, typeof(UUITexture)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIText)),
			(22, typeof(UUISprite)),
			(23, typeof(UUIButtonComponent)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIButtonComponent)),
			(26, typeof(UUIExtendToggle)),
			(27, typeof(UUIText)),
			(28, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(13, new Action(OnClickUpgrade)),
			(25, new Action(OnClickBackBtn)),
			(23, new Action(OnClickMaskCloseBtn)),
			(4, new Action<EToggleState>(OnClickDescriptionToggle)),
			(5, new Action<EToggleState>(OnClickTabDetail)),
			(12, new Action<EToggleState>(OnClickNumExpandToggle)),
			(26, new Action<EToggleState>(OnClickBriefDescriptionToggle)),
			(28, new Action(OnClickTips))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.MechaSkillLevelUp, OnSkillChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.MechaSkillLevelUp, OnSkillChanged);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TermExplanationController.Instance.RegisterTextHyperlink(GetText(11), ETermExplanationViewType.Side, ETermExplanationReportType.RoleSkill, ETermExplanationViewAttachDirection.Left);
		DetailAttrScroll = new GenericScrollView<MechaSkillAttributeItem>(GetScrollViewWithScrollbar(9), RefreshAttrItem);
		MediaPlayer = new MediaPlayer(GetTexture(10));
	}

	protected override void OnBeforeShow()
	{
		if (!(OpenParam is MechaSkillDescriptionViewData mechaSkillDescriptionViewData))
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)113, "机甲技能详情打开参数为空或类型不符", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ModelId = mechaSkillDescriptionViewData.ModelId;
		SkillId = mechaSkillDescriptionViewData.SkillId;
		IsTrial = mechaSkillDescriptionViewData.IsTrial;
		IsCloseRequested = false;
		OnCloseRequested = mechaSkillDescriptionViewData.OnCloseRequested;
		UpdateViewData();
		SetRootCaptionActive(active: false);
	}

	protected override void OnBeforeHide()
	{
		SetRootCaptionActive(active: true);
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(11));
		MediaPlayer?.Clear();
		MediaPlayer = null;
		OnCloseRequested = null;
	}

	public void UpdateSkill(int modelId, int skillId)
	{
		ModelId = modelId;
		SkillId = skillId;
		UpdateViewData();
	}

	public void Refresh()
	{
		if (ViewData != null)
		{
			ViewData.Refresh();
			RefreshView();
		}
	}

	private void OnSkillChanged(int skillId)
	{
		if (skillId == SkillId)
		{
			Refresh();
		}
	}

	private ILayoutItem<MechaSkillAttributeItem>? RefreshAttrItem(object data, UUIItem uiItem, int index)
	{
		MechaSkillAttributeItem mechaSkillAttributeItem = new MechaSkillAttributeItem(uiItem);
		MechaSkillAttributeRowData mechaSkillAttributeRowData = (MechaSkillAttributeRowData)data;
		mechaSkillAttributeItem.SetData(mechaSkillAttributeRowData.AttributeNameTextId, mechaSkillAttributeRowData.CurrentValue, mechaSkillAttributeRowData.NextValue);
		return new LayoutItem<MechaSkillAttributeItem>
		{
			Key = index,
			Value = mechaSkillAttributeItem
		};
	}

	private void SetRootCaptionActive(bool active)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.MechaRootView) && UiManager.Instance.GetViewByName(EUiViewName.MechaRootView) is MechaRootView mechaRootView)
		{
			mechaRootView.SetCaptionActive(active);
		}
	}

	private void UpdateViewData()
	{
		if (ViewData == null)
		{
			ViewData = new MechaSkillViewData(ModelId, SkillId);
		}
		else
		{
			ViewData.SetTarget(ModelId, SkillId);
		}
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (ViewData == null || !ViewData.SkillConfig.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("modelId", ModelId);
			buffer[1] = ("skillId", SkillId);
			instance.Error((ELogModule)357, (ELogAuthor)113, "机甲技能详情配置为空", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Skill value = ViewData.SkillConfig.Value;
			MechaSkillViewData viewData = ViewData;
			RefreshSkillConfig(value);
			RefreshLevelData(viewData);
			RefreshUpgradeData(viewData.GetUpgradeState(), viewData.NextLevelConfig, viewData.RequiredMechaLevel);
			RefreshPageState(viewData);
		}
	}

	private void RefreshSkillConfig(Skill skillConfig)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(2), skillConfig.SkillName);
		GetText(1).SetText(RoleSkillConfig.Instance.GetSkillTypeNameLocalText(skillConfig.SkillType), true);
		UUISprite sprite = GetSprite(0);
		bool flag = !string.IsNullOrEmpty(skillConfig.Icon);
		((UUIItem)sprite).SetUIActive(flag);
		if (flag)
		{
			SetSpriteByPath(skillConfig.Icon, sprite, setSize: false);
		}
		UUITexture? texture = GetTexture(10);
		bool flag2 = !string.IsNullOrEmpty(skillConfig.SkillVideo);
		((UUIItem)texture).SetUIActive(flag2);
		if (flag2)
		{
			MediaPlayer.PlayVideo("/演示", skillConfig.SkillVideo, isLooping: true);
		}
		else
		{
			MediaPlayer.StopVideo("/演示");
		}
		RefreshSkillDescription(skillConfig);
	}

	private void RefreshSkillDescription(Skill skillConfig)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(11);
		bool flag = (int)GetExtendToggle(26).GetToggleState() == 1 && !string.IsNullOrEmpty(skillConfig.SkillResume);
		string textStringId = (flag ? skillConfig.SkillResume : skillConfig.SkillDescribe);
		object[] array = BuildDescriptionParams(skillConfig, flag);
		if (array.Length != 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text, textStringId, array);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, textStringId);
		}
		text.bBestFit = false;
	}

	private object[] BuildDescriptionParams(Skill skillConfig, bool useBriefDescription)
	{
		int num = (useBriefDescription ? skillConfig.SkillResumeNumLength : skillConfig.SkillDetailNumLength);
		object[] array = new object[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = (useBriefDescription ? skillConfig.SkillResumeNum(i) : skillConfig.SkillDetailNum(i));
		}
		return array;
	}

	private void RefreshLevelData(MechaSkillViewData viewData)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(3)).SetUIActive(viewData.ifShowLevel);
		LguiUtil.Instance.SetLocalText(GetText(3), "RoleResonanceLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(viewData.CurLevel));
		ShowNextLevelColumn = ShowNextLevelColumn && !viewData.IsMaxLevel();
		GetItem(20).SetUIActive(ShowNextLevelColumn);
		GetExtendToggle(12).SetToggleState((EToggleState)(ShowNextLevelColumn ? 1 : 0), false, false, false);
		DetailAttrScroll.RefreshByData(viewData.GetAttributeRowList(ShowNextLevelColumn));
		((UUIItem)GetSprite(22)).SetUIActive(viewData.IsMaxLevel());
	}

	private void RefreshUpgradeData(EMechaSkillUpgradeState state, Nullable nextLevelConfig, int requiredMechaLevel)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (uint)state <= 1u;
		bool flag2 = flag && !IsTrial;
		((ULGUIBehaviour)GetExtendToggle(12)).RootUIComp.Get().SetUIActive(flag2);
		GetItem(16).SetUIActive(flag2);
		((UUISelectableComponent)GetButton(13)).SetSelfInteractive(state == EMechaSkillUpgradeState.CanUpgradeEnough);
		GetItem(17).SetUIActive(state == EMechaSkillUpgradeState.Locked);
		LguiUtil.Instance.SetLocalTextNew(GetText(27), "Mecha_SkillUI_001", new _003C_003Ez__ReadOnlySingleElementList<object>(requiredMechaLevel));
		GetItem(18).SetUIActive(state == EMechaSkillUpgradeState.MaxLevel);
		GetItem(19).SetUIActive(state == EMechaSkillUpgradeState.Activated);
		RefreshConsume(state, flag2 ? nextLevelConfig : ((Nullable)null));
		RefreshCaptionCurrency(flag2 ? nextLevelConfig : ((Nullable)null));
	}

	private void RefreshConsume(EMechaSkillUpgradeState state, Nullable levelConfig)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(14);
		UUITexture texture = GetTexture(15);
		if (levelConfig.HasValue)
		{
			SkillLevel valueOrDefault = levelConfig.GetValueOrDefault();
			if (valueOrDefault.ConsumeLength > 0)
			{
				Nullable val = valueOrDefault.Consume(0);
				if (val.HasValue)
				{
					DicIntInt valueOrDefault2 = val.GetValueOrDefault();
					string value = ((state == EMechaSkillUpgradeState.CanUpgradeEnough) ? "NormalB" : "RedD");
					text.SetText($"<color={value}>{valueOrDefault2.Value}</color>", true);
					((UUIItem)text).SetUIActive(true);
					((UUIItem)texture).SetUIActive(true);
					SetItemIcon(texture, valueOrDefault2.Key);
					return;
				}
			}
		}
		text.SetText(string.Empty, true);
		((UUIItem)text).SetUIActive(false);
		((UUIItem)texture).SetUIActive(false);
	}

	private void RefreshCaptionCurrency(Nullable nextLevelConfig)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (nextLevelConfig.HasValue)
		{
			SkillLevel valueOrDefault = nextLevelConfig.GetValueOrDefault();
			List<int> list = new List<int>(valueOrDefault.ConsumeLength);
			foreach (DicIntInt item in valueOrDefault.ConsumeIter())
			{
				DicIntInt current = item;
				if (current.Key != 0 && !list.Contains(current.Key))
				{
					list.Add(current.Key);
				}
			}
			bool flag = list.Count > 0;
			CaptionItem.SetCurrencyItemVisible(flag);
			if (flag)
			{
				UniTaskExtensions.Forget(CaptionItem.SetCurrencyItemList(list.ToArray()));
			}
		}
		else
		{
			CaptionItem.SetCurrencyItemVisible(bVisible: false);
		}
	}

	private void RefreshPageState(MechaSkillViewData viewData)
	{
		GetItem(6).SetUIActive(viewData.ifShowToggle);
		if (!viewData.ifShowToggle && CurrentDescMode == EMechaSkillDescMode.Detail)
		{
			CurrentDescMode = EMechaSkillDescMode.Introduction;
		}
		RefreshDescMode();
	}

	private void SetDescMode(EMechaSkillDescMode mode)
	{
		int currentDescMode;
		if (mode == EMechaSkillDescMode.Detail)
		{
			MechaSkillViewData? viewData = ViewData;
			if (viewData == null || !viewData.ifShowToggle)
			{
				currentDescMode = 0;
				goto IL_0020;
			}
		}
		currentDescMode = (int)mode;
		goto IL_0020;
		IL_0020:
		CurrentDescMode = (EMechaSkillDescMode)currentDescMode;
		RefreshDescMode();
	}

	private void RefreshDescMode()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CurrentDescMode == EMechaSkillDescMode.Introduction;
		((ULGUIBehaviour)GetScrollViewWithScrollbar(7)).GetRootComponent().SetUIActive(flag);
		DetailAttrScroll.SetActive(!flag);
		GetExtendToggle(4).SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
		GetExtendToggle(5).SetToggleState((EToggleState)(!flag), false, false, false);
	}

	private void OnClickDescriptionToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SetDescMode(EMechaSkillDescMode.Introduction);
		}
	}

	private void OnClickTabDetail(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SetDescMode(EMechaSkillDescMode.Detail);
		}
	}

	private void OnClickNumExpandToggle(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (ViewData != null)
		{
			SetDescMode(EMechaSkillDescMode.Detail);
			ShowNextLevelColumn = (int)state == 1 && !ViewData.IsMaxLevel();
			GetItem(20).SetUIActive(ShowNextLevelColumn);
			DetailAttrScroll.RefreshByData(ViewData.GetAttributeRowList(ShowNextLevelColumn));
		}
	}

	private void OnClickBriefDescriptionToggle(EToggleState state)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ViewData?.SkillConfig;
		if (val.HasValue)
		{
			Skill valueOrDefault = val.GetValueOrDefault();
			RefreshSkillDescription(valueOrDefault);
		}
	}

	private void OnClickUpgrade()
	{
		if (IsUpgradePending || ViewData == null)
		{
			return;
		}
		ViewData.Refresh();
		if (!ViewData.CanUpgrade())
		{
			RefreshView();
			return;
		}
		int requestedSkillId = SkillId;
		int previousLevel = ViewData.CurLevel;
		IsUpgradePending = true;
		((UUISelectableComponent)GetButton(13)).SetSelfInteractive(false);
		MechaSystemController.Instance.RequestSkillUp(ModelId, requestedSkillId, (bool success) =>
		{
			OnUpgradeFinish(success, requestedSkillId, previousLevel);
		});
	}

	private void OnUpgradeFinish(bool success, int requestedSkillId, int previousLevel)
	{
		IsUpgradePending = false;
		if (ClosePromise == null && !WaitToDestroy && !IsDestroyOrDestroying)
		{
			if (!success)
			{
				Refresh();
			}
			else if (requestedSkillId == SkillId)
			{
				int mechaSkillLevel = MechaSystemModel.Instance.GetMechaSkillLevel(ModelId, requestedSkillId);
				OpenLevelUpSuccessView(previousLevel, mechaSkillLevel);
			}
		}
	}

	private void OpenLevelUpSuccessView(int previousLevel, int currentLevel)
	{
		List<CommonAttributeData> levelAttributeList = ViewData.GetLevelAttributeList(previousLevel);
		List<CommonAttributeData> levelAttributeList2 = ViewData.GetLevelAttributeList(currentLevel);
		List<IAttributeInfo> list = new List<IAttributeInfo>();
		int num = Math.Min(levelAttributeList.Count, levelAttributeList2.Count);
		for (int i = 0; i < num; i++)
		{
			CommonAttributeData commonAttributeData = levelAttributeList[i];
			CommonAttributeData commonAttributeData2 = levelAttributeList2[i];
			if (!(commonAttributeData.AttrBaseValue == commonAttributeData2.AttrBaseValue))
			{
				list.Add(new AttributeInfo
				{
					Name = commonAttributeData2.AttrNameText,
					ShowArrow = true,
					PreText = commonAttributeData.AttrBaseValue,
					CurText = commonAttributeData2.AttrBaseValue
				});
			}
		}
		LevelUpSuccessAttributeData data = new LevelUpSuccessAttributeData
		{
			LevelInfo = new LevelInfo
			{
				PreUpgradeLv = previousLevel,
				UpgradeLv = currentLevel,
				FormatStringId = "Text_LevelShow_Text",
				IsMaxLevel = (currentLevel >= ViewData.MaxLevel)
			},
			WiderScrollView = true,
			AttributeInfo = list
		};
		RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(data);
	}

	private void OnClickTips()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MechaSillDevelopLimitConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			CloseDescription(() =>
			{
				if (UiManager.Instance.GetViewByName(EUiViewName.MechaRootView) is MechaRootView mechaRootView)
				{
					mechaRootView.SwitchToTab(EUiTabViewName.MechaAttributeTabView);
				}
			});
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickBackBtn()
	{
		CloseDescription();
	}

	private void OnClickMaskCloseBtn()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(12).SetToggleState((EToggleState)0, true, false, false);
	}

	private void CloseDescription(Action? afterClosed = null)
	{
		if (IsCloseRequested)
		{
			return;
		}
		IsCloseRequested = true;
		Action? onCloseRequested = OnCloseRequested;
		OnCloseRequested = null;
		onCloseRequested?.Invoke();
		CloseMe((bool success) =>
		{
			if (success)
			{
				afterClosed?.Invoke();
			}
		});
	}
}
