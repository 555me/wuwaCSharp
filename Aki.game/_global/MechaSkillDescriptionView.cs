using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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
	private struct _003COnBeforeStartAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSkillDescriptionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSkillDescriptionView mechaSkillDescriptionView = _003C_003E4__this;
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
						goto IL_0129;
					}
					UUIItem item = mechaSkillDescriptionView.GetItem(24);
					mechaSkillDescriptionView.CaptionItem = new PopupCaptionItem();
					val2 = mechaSkillDescriptionView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__27>(ref val, ref this);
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
				mechaSkillDescriptionView.CaptionItem.SetCloseCallBack(mechaSkillDescriptionView.OnClickBackBtn);
				mechaSkillDescriptionView.CaptionItem.SetCurrencyItemVisible(bVisible: false);
				mechaSkillDescriptionView.MediaPlayer = new MediaPlayer(mechaSkillDescriptionView.GetTexture(10));
				val2 = mechaSkillDescriptionView.MediaPlayer.ApplyRectClipVideoMaterialAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__27>(ref val, ref this);
					return;
				}
				goto IL_0129;
				IL_0129:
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

	private const string CONSUME_DEFAULT_COLOR = "NormalB";

	private const string CONSUME_HIGHLIGHT_COLOR = "RedD";

	private const string LEVEL_TXT_ID = "RoleResonanceLevel";

	private const string SKILL_LOCKED_TXT_ID = "Mecha_SkillUI_001";

	private const string LEVEL_TEXT_TXT_ID = "Text_LevelText_Text";

	private const string SWITCH_SEQUENCE_EVENT = "Sequence_Switch";

	private int ModelId;

	private int SkillId;

	private bool UpgradeEntranceEnabled;

	private EMechaSystemMode SystemMode;

	private bool ShowNextLevelColumn;

	private bool ShowBriefDescription;

	private bool IsUpgradePending;

	private bool IsCloseRequested;

	private EMechaSkillDescMode CurrentDescMode;

	private EMechaSkillDescMode PendingDescMode;

	private bool HasPendingDescMode;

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
		int num = 29;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIText));
		num2++;
		span[num2] = (22, typeof(UUISprite));
		num2++;
		span[num2] = (23, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (26, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (27, typeof(UUIText));
		num2++;
		span[num2] = (28, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 8;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (13, new Action(OnClickUpgrade));
		num++;
		span2[num] = (25, new Action(OnClickBackBtn));
		num++;
		span2[num] = (23, new Action(OnClickMaskCloseBtn));
		num++;
		span2[num] = (4, new Action<EToggleState>(OnClickDescriptionToggle));
		num++;
		span2[num] = (5, new Action<EToggleState>(OnClickTabDetail));
		num++;
		span2[num] = (12, new Action<EToggleState>(OnClickNumExpandToggle));
		num++;
		span2[num] = (26, new Action<EToggleState>(OnClickBriefDescriptionToggle));
		num++;
		span2[num] = (28, new Action(OnClickTips));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.MechaSkillLevelUp, OnSkillChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.MechaSkillLevelUp, OnSkillChanged);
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
		if (!(OpenParam is MechaSkillDescriptionViewData mechaSkillDescriptionViewData))
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)113, "机甲技能详情打开参数为空或类型不符", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ModelId = mechaSkillDescriptionViewData.ModelId;
		SkillId = mechaSkillDescriptionViewData.SkillId;
		UpgradeEntranceEnabled = mechaSkillDescriptionViewData.UpgradeEntranceEnabled;
		SystemMode = mechaSkillDescriptionViewData.SystemMode;
		IsCloseRequested = false;
		OnCloseRequested = mechaSkillDescriptionViewData.OnCloseRequested;
		TermExplanationController.Instance.RegisterTextHyperlink(GetText(11), ETermExplanationViewType.Side, ETermExplanationReportType.RoleSkill, ETermExplanationViewAttachDirection.Left);
		DetailAttrScroll = new GenericScrollView<MechaSkillAttributeItem>(GetScrollViewWithScrollbar(9), RefreshAttrItem);
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		UiViewSequence.AddSequenceFinishEvent("Switch", OnSwitchSequenceFinish);
	}

	protected override void OnBeforeShow()
	{
		UpdateViewData();
		RefreshArchiveState();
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
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		UiViewSequence?.RemoveSequenceFinishEvent("Switch", OnSwitchSequenceFinish);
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
		mechaSkillAttributeItem.SetNextLevelExpanded(ShowNextLevelColumn);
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
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (ViewData == null || !ViewData.SkillConfig.HasValue)
		{
			CaptionItem?.SetCurrencyItemVisible(bVisible: false);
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
			EMechaSkillUpgradeState upgradeState = viewData.GetUpgradeState();
			RefreshSkillConfig(value);
			RefreshLevelData(viewData, upgradeState);
			RefreshUpgradeData(upgradeState, viewData.NextLevelConfig, viewData.RequiredMechaLevel, viewData.ConsumeItemIds);
			RefreshPageState(viewData);
		}
	}

	private void RefreshSkillConfig(Skill skillConfig)
	{
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(2), skillConfig.SkillName);
		UUIText text = GetText(1);
		string skillTypeNameLocalText = RoleSkillConfig.Instance.GetSkillTypeNameLocalText(skillConfig.SkillType);
		if (!string.IsNullOrEmpty(skillTypeNameLocalText))
		{
			text.SetText(skillTypeNameLocalText, true);
			((UUIItem)text).SetUIActive(true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUISprite sprite = GetSprite(0);
		bool flag = !string.IsNullOrEmpty(skillConfig.Icon);
		((UUIItem)sprite).SetUIActive(flag);
		if (flag)
		{
			SetSpriteByPath(skillConfig.Icon, sprite, setSize: false);
		}
		int? eLoginSex = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.Sex);
		UUITexture texture = GetTexture(10);
		if (eLoginSex == 0 && !string.IsNullOrEmpty(skillConfig.SkillVideoFemale))
		{
			MediaPlayer.PlayVideo("/演示", skillConfig.SkillVideoFemale, isLooping: true);
			((UUIItem)texture).SetUIActive(true);
		}
		else if (!string.IsNullOrEmpty(skillConfig.SkillVideo))
		{
			MediaPlayer.PlayVideo("/演示", skillConfig.SkillVideo, isLooping: true);
			((UUIItem)texture).SetUIActive(true);
		}
		else
		{
			MediaPlayer.StopVideo("/演示");
			((UUIItem)texture).SetUIActive(false);
		}
		RefreshSkillDescription(skillConfig);
	}

	private void RefreshSkillDescription(Skill skillConfig)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (ShowBriefDescription && string.IsNullOrEmpty(skillConfig.SkillResume))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("skillId", SkillId);
			buffer[1] = ("skillName", skillConfig.SkillName);
			instance.Error((ELogModule)357, (ELogAuthor)113, "机甲技能简述描述为空", (ReadOnlySpan<(string, object)>)buffer);
		}
		UUIText text = GetText(11);
		string textStringId = (ShowBriefDescription ? skillConfig.SkillResume : skillConfig.SkillDescribe);
		object[] array = BuildDescriptionParams(skillConfig, ShowBriefDescription);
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

	private void RefreshLevelData(MechaSkillViewData viewData, EMechaSkillUpgradeState upgradeState)
	{
		((UUIItem)GetText(3)).SetUIActive(viewData.ifShowLevel);
		LguiUtil.Instance.SetLocalText(GetText(3), "RoleResonanceLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(viewData.CurLevel));
		RefreshNextLevelText(viewData, upgradeState);
		RefreshAttributeRows();
		SetNextLevelExpanded(ShowNextLevelColumn);
	}

	private void RefreshNextLevelText(MechaSkillViewData viewData, EMechaSkillUpgradeState upgradeState)
	{
		if (upgradeState == EMechaSkillUpgradeState.CanUpgradeEnough || upgradeState == EMechaSkillUpgradeState.CanUpgradeNotEnough)
		{
			int num = viewData.CurLevel + 1;
			LguiUtil.Instance.SetLocalTextNew(GetText(21), "Text_LevelText_Text", num);
			((UUIItem)GetSprite(22)).SetUIActive(num >= viewData.MaxLevel);
		}
	}

	private void RefreshAttributeRows()
	{
		DetailAttrScroll.RefreshByData(ViewData.GetAttributeRowList());
	}

	private void SetNextLevelExpanded(bool expanded)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		MechaSkillViewData viewData = ViewData;
		bool flag = viewData != null;
		if (flag)
		{
			EMechaSkillUpgradeState upgradeState = viewData.GetUpgradeState();
			bool flag2 = (uint)upgradeState <= 1u;
			flag = flag2;
		}
		bool flag3 = flag;
		bool showNextLevelColumn = ShowNextLevelColumn;
		ShowNextLevelColumn = expanded & flag3;
		GetItem(20).SetUIActive(ShowNextLevelColumn);
		GetExtendToggle(12).SetToggleState((EToggleState)(ShowNextLevelColumn ? 1 : 0), false, false, false);
		GenericScrollView<MechaSkillAttributeItem> detailAttrScroll = DetailAttrScroll;
		if (detailAttrScroll != null)
		{
			foreach (MechaSkillAttributeItem scrollItem in detailAttrScroll.GetScrollItemList())
			{
				scrollItem.SetNextLevelExpanded(ShowNextLevelColumn);
			}
		}
		if (ShowNextLevelColumn != showNextLevelColumn)
		{
			((MechaSkillDescriptionViewData)OpenParam).OnNextLevelExpandedChanged?.Invoke(ShowNextLevelColumn);
		}
	}

	private void RefreshUpgradeData(EMechaSkillUpgradeState state, Nullable nextLevelConfig, int requiredMechaLevel, IReadOnlyList<int> consumeItemIds)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (uint)state <= 1u;
		bool flag2 = flag && UpgradeEntranceEnabled;
		((ULGUIBehaviour)GetExtendToggle(12)).RootUIComp.Get().SetUIActive(flag2);
		GetItem(16).SetUIActive(flag2);
		((UUISelectableComponent)GetButton(13)).SetSelfInteractive(state == EMechaSkillUpgradeState.CanUpgradeEnough);
		GetItem(17).SetUIActive(state == EMechaSkillUpgradeState.Locked);
		LguiUtil.Instance.SetLocalTextNew(GetText(27), "Mecha_SkillUI_001", new _003C_003Ez__ReadOnlySingleElementList<object>(requiredMechaLevel));
		GetItem(18).SetUIActive(state == EMechaSkillUpgradeState.MaxLevel);
		GetItem(19).SetUIActive(state == EMechaSkillUpgradeState.Activated);
		RefreshConsume(state, flag2 ? nextLevelConfig : ((Nullable)null));
		RefreshCaptionCurrency(consumeItemIds);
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

	private void RefreshCaptionCurrency(IReadOnlyList<int> consumeItemIds)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		bool flag = SystemMode == EMechaSystemMode.Normal && consumeItemIds.Count > 0;
		CaptionItem.SetCurrencyItemVisible(flag);
		if (flag)
		{
			UniTaskExtensions.Forget(CaptionItem.SetCurrencyItemList(consumeItemIds.ToArray()));
		}
	}

	private void RefreshPageState(MechaSkillViewData viewData)
	{
		GetItem(6).SetUIActive(viewData.ifShowToggle);
		if (!viewData.ifShowToggle && CurrentDescMode == EMechaSkillDescMode.Detail)
		{
			CurrentDescMode = EMechaSkillDescMode.Introduction;
			SetNextLevelExpanded(expanded: false);
		}
		RefreshDescMode();
	}

	private void RefreshArchiveState()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		ShowBriefDescription = MechaSystemModel.Instance.GetSkillBriefDescriptionSwitch();
		RefreshBriefDescriptionState();
		Nullable val = ViewData?.SkillConfig;
		if (val.HasValue)
		{
			Skill valueOrDefault = val.GetValueOrDefault();
			RefreshSkillDescription(valueOrDefault);
		}
	}

	private void RefreshBriefDescriptionState()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(26).SetToggleState((EToggleState)(ShowBriefDescription ? 1 : 0), false, false, false);
	}

	private void SetDescMode(EMechaSkillDescMode mode)
	{
		HasPendingDescMode = false;
		int currentDescMode;
		if (mode == EMechaSkillDescMode.Detail)
		{
			MechaSkillViewData? viewData = ViewData;
			if (viewData == null || !viewData.ifShowToggle)
			{
				currentDescMode = 0;
				goto IL_0027;
			}
		}
		currentDescMode = (int)mode;
		goto IL_0027;
		IL_0027:
		CurrentDescMode = (EMechaSkillDescMode)currentDescMode;
		if (CurrentDescMode == EMechaSkillDescMode.Introduction)
		{
			SetNextLevelExpanded(expanded: false);
		}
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
			PlayDescModeSwitch(EMechaSkillDescMode.Introduction);
		}
	}

	private void OnClickTabDetail(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			PlayDescModeSwitch(EMechaSkillDescMode.Detail);
		}
	}

	private void PlayDescModeSwitch(EMechaSkillDescMode mode)
	{
		PendingDescMode = mode;
		HasPendingDescMode = true;
		UiViewSequence.PlayOrReplaySequenceByName("Switch");
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Switch")
		{
			ApplyPendingDescMode();
		}
	}

	private void OnSwitchSequenceFinish(string sequenceName)
	{
		ApplyPendingDescMode();
	}

	private void ApplyPendingDescMode()
	{
		if (HasPendingDescMode)
		{
			HasPendingDescMode = false;
			SetDescMode(PendingDescMode);
		}
	}

	private void OnClickNumExpandToggle(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (ViewData != null)
		{
			SetDescMode(EMechaSkillDescMode.Detail);
			SetNextLevelExpanded((int)state == 1);
			PlayNextLevelTipSequence(ShowNextLevelColumn);
		}
	}

	private void PlayNextLevelTipSequence(bool show)
	{
		UiViewSequence.StopSequenceByKey("Tip_Start");
		UiViewSequence.StopSequenceByKey("Tip_Close");
		UiViewSequence.PlayOrReplaySequenceByName(show ? "Tip_Start" : "Tip_Close");
	}

	private void OnClickBriefDescriptionToggle(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		ShowBriefDescription = (int)state == 1;
		MechaSystemModel.Instance.SetSkillBriefDescriptionSwitch(ShowBriefDescription);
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
		SetNextLevelExpanded(expanded: false);
		PlayNextLevelTipSequence(show: false);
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
