using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		CaptionItem,
		Background,
		BackgroundMask,
		MapIcon,
		MapName,
		BtnMapChange,
		LockPanel,
		LockTitle,
		LockScrollView,
		LockContent,
		LockItem,
		BtnChapter,
		ModulePanel,
		ModuleContent,
		ModuleItem,
		BtnArrowLeft,
		BtnArrowRight,
		BackgroundVx
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleMainView chronicleMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					chronicleMainView.ZoneDataList = ChronicleModel.Instance.GetZoneDataList();
					chronicleMainView.CaptionItem = new PopupCaptionItem();
					list.Add(chronicleMainView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)chronicleMainView.GetItem(0)).GetOwner()));
					chronicleMainView.CaptionItem.SetCloseCallBack(chronicleMainView.OnClickClose);
					chronicleMainView.CaptionItem.SetHelpCallBack(chronicleMainView.OnClickHelp);
					ChronicleMainMapChangeButton chronicleMainMapChangeButton = new ChronicleMainMapChangeButton();
					chronicleMainView.AddChild(chronicleMainMapChangeButton);
					list.Add(chronicleMainMapChangeButton.OnlyCreateByActorAsync(((UActorComponent)chronicleMainView.GetButton(5)).GetOwner()));
					chronicleMainView.ChapterItem = new ChronicleMainChapterItem();
					list.Add(chronicleMainView.ChapterItem.CreateThenShowByActorAsync(((UActorComponent)chronicleMainView.GetButton(11)).GetOwner()));
					UUIGridLayout? gridLayout = chronicleMainView.GetGridLayout(13);
					Func<ChronicleMainContentItem> gridProxyCreateFunction = () => new ChronicleMainContentItem();
					AActor owner = ((UActorComponent)chronicleMainView.GetItem(14)).GetOwner();
					chronicleMainView.ContentLayout = new GenericLayout<ChronicleMainContentItem, ChronicleContentData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					list.Add(chronicleMainView.ContentLayout.LoadGrid(ChronicleModel.Instance.MainContentCount, bShow: false));
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = chronicleMainView.GetScrollViewWithScrollbar(8);
					Func<ChronicleMainLockItem> gridProxyCreateFunction2 = () => new ChronicleMainLockItem();
					AActor owner2 = ((UActorComponent)chronicleMainView.GetItem(10)).GetOwner();
					chronicleMainView.LockScroll = new GenericScrollViewNew<ChronicleMainLockItem, ChronicleUnlockConditionData>(scrollViewWithScrollbar, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null), isRefreshAsync: false, (UUILayoutBase?)(object)chronicleMainView.GetVerticalLayout(9));
					LguiUtil.Instance.SetLocalTextNew(chronicleMainView.GetText(7), "QuestTree_UnlockCondition");
					chronicleMainView.SetButtonUiActive(15, chronicleMainView.ZoneDataList.Count > 0);
					chronicleMainView.SetButtonUiActive(16, chronicleMainView.ZoneDataList.Count > 0);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private const int HELP_ID = 752;

	private PopupCaptionItem? CaptionItem;

	private ChronicleMainChapterItem? ChapterItem;

	private GenericLayout<ChronicleMainContentItem, ChronicleContentData>? ContentLayout;

	private GenericScrollViewNew<ChronicleMainLockItem, ChronicleUnlockConditionData>? LockScroll;

	private IReadOnlyList<ChronicleZoneData> ZoneDataList = Array.Empty<ChronicleZoneData>();

	private int SelectedZoneIndex;

	private bool PendingInitialZoneSelection;

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIGridLayout));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (15, new Action(OnClickArrowLeft));
		num++;
		span2[num] = (16, new Action(OnClickArrowRight));
		num++;
		span2[num] = (5, new Action(OnClickBtnMapChange));
		num++;
		span2[num] = (11, new Action(OnClickChapter));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		}
		SelectedZoneIndex = GetInitialZoneIndex();
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
	}

	protected override void OnBeforeShow()
	{
		ChronicleModel.Instance.MarkMainViewOpened();
		TrySelectPendingInitialZone();
		RefreshZone();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.QuestTreeNodeDataUpdate, (Delegate)new Action<QuestTreeNodeData>(OnQuestNodeDataUpdate));
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnUnlockConditionChanged);
		EventSystem.Instance.Add(EEventName.ChronicleDataUpdated, (Action)OnServerDataUpdated);
		EventSystem.Instance.Add(EEventName.ChangeMode, (Action)OnGameModeChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.QuestTreeNodeDataUpdate, (Delegate)new Action<QuestTreeNodeData>(OnQuestNodeDataUpdate));
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnUnlockConditionChanged));
		EventSystem.Instance.Remove(EEventName.ChronicleDataUpdated, (Action)OnServerDataUpdated);
		EventSystem.Instance.Remove(EEventName.ChangeMode, (Action)OnGameModeChanged);
	}

	private int GetInitialZoneIndex()
	{
		ChronicleModel instance = ChronicleModel.Instance;
		int? num = ((OpenParam is int value) ? new int?(value) : instance.GetDefaultZoneId());
		PendingInitialZoneSelection = !num.HasValue && !instance.HasServerData;
		for (int i = 0; i < ZoneDataList.Count; i++)
		{
			if (ZoneDataList[i].ZoneId == num)
			{
				return i;
			}
		}
		return 0;
	}

	private bool TrySelectPendingInitialZone()
	{
		if (!PendingInitialZoneSelection || !ChronicleModel.Instance.HasServerData)
		{
			return false;
		}
		SelectedZoneIndex = GetInitialZoneIndex();
		return true;
	}

	private void RefreshZone(bool playSwitch = false)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		SetButtonUiActive(15, SelectedZoneIndex > 0);
		SetButtonUiActive(16, SelectedZoneIndex < ZoneDataList.Count - 1);
		ChronicleZoneData chronicleZoneData = ZoneDataList[SelectedZoneIndex];
		ChronicleModel.Instance.MarkZoneRead(chronicleZoneData.ZoneId);
		WanderingTrailsZone zoneConfig = chronicleZoneData.ZoneConfig;
		SetTextureByPath(zoneConfig.BgImage, GetTexture(17));
		if (playSwitch)
		{
			PlayOrReplaySequence("Switch");
		}
		else
		{
			RefreshBackground();
		}
		SetTextureByPath(zoneConfig.BgImageMask, GetTexture(2));
		string text = ConfigMultiTextLang.GetLocalTextNew(zoneConfig.Name, (string)null) ?? string.Empty;
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		SetTextureByPath(zoneConfig.ZoneIcon, GetTexture(3));
		((UUIScrollViewComponent)GetScrollViewWithScrollbar(8)).SetScrollProgress(0f);
		RefreshZoneContent();
	}

	private void RefreshBackground()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		WanderingTrailsZone zoneConfig = ZoneDataList[SelectedZoneIndex].ZoneConfig;
		SetTextureByPath(zoneConfig.BgImage, GetTexture(1));
	}

	private void RefreshZoneContent()
	{
		if (!ChronicleModel.Instance.HasServerData)
		{
			SetButtonUiActive(11, value: false);
			GetItem(12).SetUIActive(false);
			GetItem(6).SetUIActive(false);
			return;
		}
		ChronicleZoneData chronicleZoneData = ZoneDataList[SelectedZoneIndex];
		bool flag = ChronicleModel.Instance.IsZoneUnlocked(chronicleZoneData.ZoneId);
		SetButtonUiActive(11, flag);
		GetItem(12).SetUIActive(flag);
		GetItem(6).SetUIActive(!flag);
		if (!flag)
		{
			LockScroll.RefreshByData(chronicleZoneData.UnlockConditions);
			return;
		}
		ChapterItem.Refresh(chronicleZoneData.ZoneId);
		UUIInturnAnimController? uiAnimController = ContentLayout.GetUiAnimController();
		if (uiAnimController != null)
		{
			uiAnimController.Stop();
		}
		ContentLayout.NotifyAnimationEnd();
		ContentLayout.RefreshByData(chronicleZoneData.Contents, null, playGridAnim: true);
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (sequenceName == "Switch" && eventName == "On")
		{
			RefreshBackground();
		}
	}

	private void OnQuestNodeDataUpdate(QuestTreeNodeData _)
	{
		RefreshZoneContent();
	}

	private void OnUnlockConditionChanged(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		RefreshZoneContent();
	}

	private void OnServerDataUpdated()
	{
		if (TrySelectPendingInitialZone())
		{
			RefreshZone();
		}
		else
		{
			RefreshZoneContent();
		}
	}

	private void OnGameModeChanged()
	{
		RefreshZoneContent();
	}

	private void OnClickChapter()
	{
		if (ZoneDataList.Count > 0)
		{
			int zoneId = ZoneDataList[SelectedZoneIndex].ZoneId;
			ChronicleController.Instance.ReportContentClick(zoneId, 0);
			ChronicleController.Instance.OpenChapterView(zoneId);
		}
	}

	private void OnClickArrowLeft()
	{
		SwitchZone(-1);
	}

	private void OnClickArrowRight()
	{
		SwitchZone(1);
	}

	private void SwitchZone(int offset)
	{
		int num = SelectedZoneIndex + offset;
		if (num >= 0 && num < ZoneDataList.Count)
		{
			PendingInitialZoneSelection = false;
			RefreshBackground();
			SelectedZoneIndex = num;
			RefreshZone(playSwitch: true);
		}
	}

	private void OnClickBtnMapChange()
	{
		if (ZoneDataList.Count != 0)
		{
			ChronicleChangeZoneViewParams param = new ChronicleChangeZoneViewParams
			{
				ZoneIdList = NoLinq.SelectToList<ChronicleZoneData, int>((IEnumerable<ChronicleZoneData>)ZoneDataList, (Func<ChronicleZoneData, int>)((ChronicleZoneData zone) => zone.ZoneId)),
				ShowLockedZones = true,
				CurrentZoneId = ZoneDataList[SelectedZoneIndex].ZoneId,
				OnChangeZoneClick = OnSelectZone
			};
			UiManager.Instance.OpenView(EUiViewName.ChronicleChangeZoneView, param);
		}
	}

	private void OnSelectZone(ChronicleZoneData zoneData)
	{
		for (int i = 0; i < ZoneDataList.Count; i++)
		{
			if (ZoneDataList[i].ZoneId == zoneData.ZoneId)
			{
				PendingInitialZoneSelection = false;
				if (SelectedZoneIndex != i)
				{
					RefreshBackground();
					SelectedZoneIndex = i;
					RefreshZone(playSwitch: true);
				}
				break;
			}
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickHelp()
	{
		HelpController.Instance.OpenHelpById(752);
	}
}
