using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Module.RoleLangCustomModel.View.Item;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Update;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using FilterDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleLangCustomModel.View;

public class RoleLangCustomView(UiViewInfo info) : UiTickViewBase(info)
{
	private enum EDefine
	{
		Caption,
		BtnRoleVoiceActing,
		PanelEmpty,
		RoleItemScroll,
		RoleVoiceActingCardItem,
		PanelRight,
		TxtTitle,
		VoiceActingItemScroll,
		VoiceActingItem,
		RoleVoiceSort,
		BtnConfirmB,
		BtnFunctionDel,
		TopMenuItemScroll
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleLangCustomView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleLangCustomView roleLangCustomView = _003C_003E4__this;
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
						goto IL_0104;
					}
					roleLangCustomView.RoleCustomItem = new RoleLangCustomLangFilter();
					roleLangCustomView.RoleCustomItem.OnToggleChange = roleLangCustomView.OnChangeLanguageFilter;
					val2 = roleLangCustomView.RoleCustomItem.CreateThenShowByActorAsync(((UActorComponent)roleLangCustomView.GetItem(9)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__30>(ref val, ref this);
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
				val2 = RoleLangCustomModel.Instance.RequestServerVoiceData();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__30>(ref val, ref this);
					return;
				}
				goto IL_0104;
				IL_0104:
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

	private const int HELP_ID = 615;

	private const int FILTER_RULE_ID = 1;

	private static readonly EFilterSortGroupId filterGroupId = EFilterSortGroupId.Role;

	private static readonly FilterDefine.EFilterType filterTypeId = FilterDefine.EFilterType.Element;

	private static readonly FilterDefine.EFilterType filterTypeLanguageId = FilterDefine.EFilterType.RoleLangCustomType;

	private const int FILTER_ALL_ID = 0;

	protected int CurElement = -1;

	protected int CurRoleId;

	protected int CurVoiceIndex;

	protected IRoleLangCustomLangSelectInfo CurStateData;

	protected PopupCaptionItem CaptionItem;

	protected RoleLangCustomLangFilter RoleCustomItem;

	protected GenericScrollViewNew<RoleLangCustomElementTabItem, int> TopElementScroll;

	protected GenericScrollViewNew<RoleLangCustomRoleItem, RoleInstance> RoleItemScroll;

	protected GenericScrollViewNew<RoleLangCustomLangSelectItem, IRoleLangCustomLangSelectInfo> VoiceScroll;

	protected List<RoleInstance> RoleList = new List<RoleInstance>();

	protected Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> FilterRuleMap = new Dictionary<FilterDefine.EFilterType, Dictionary<int, string>>();

	protected IRoleLangCustomLangSelectInfo? CurrentIsPlayingInfo;

	protected int? PlayAudioHandle;

	protected string? OldAudioCode;

	protected int? OldCodeRoleId;

	private int AudioPlayId;

	private int? CurrentAudioPlayId;

	protected ButtonItem? ConfirmBtn;

	protected bool FromRoleView;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickedBtnRoleVoiceActing));
		num++;
		span2[num] = (11, new Action(OnClickedBtnFunctionDel));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RoleLangCustomRefresh, OnRoleLangCustomRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RoleLangCustomRefresh, OnRoleLangCustomRefresh);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__30))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		FromRoleView = MenuModel.Instance.GetMenuDataByFunctionId(53) == null;
		if (!FromRoleView)
		{
			ResourceManagerController.Instance.ChangeHttpTickFrequency();
		}
		CurRoleId = RoleLangCustomModel.Instance.RoleViewRoleId;
		RoleLangCustomModel.Instance.RoleViewRoleId = 0;
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickedBtnClose);
		CaptionItem.SetHelpCallBack(OnClickedBtnInfo);
		FilterRuleMap[filterTypeId] = new Dictionary<int, string>();
		FilterRuleMap[filterTypeLanguageId] = new Dictionary<int, string>();
		RoleList = RoleLangCustomModel.Instance.GetRoleList();
		TopElementScroll = new GenericScrollViewNew<RoleLangCustomElementTabItem, int>(GetScrollViewWithScrollbar(12), CreateTopElementItem);
		RoleItemScroll = new GenericScrollViewNew<RoleLangCustomRoleItem, RoleInstance>(GetScrollViewWithScrollbar(3), CreateRoleItem);
		VoiceScroll = new GenericScrollViewNew<RoleLangCustomLangSelectItem, IRoleLangCustomLangSelectInfo>(GetScrollViewWithScrollbar(7), CreateVoiceActingItem);
		ConfirmBtn = new ButtonItem(GetItem(10));
		ConfirmBtn.SetFunction(OnClickedBtnConfirmB);
		bool uIActive = RoleLangCustomModel.Instance.NeedDeleteButton();
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
		UUIButtonComponent? button2 = GetButton(11);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(uIActive);
		}
		InitTab();
	}

	protected override void OnAfterShow()
	{
		RoleLangCustomModel.Instance.CheckServerVoiceDataSame(fromSettingAll: true);
	}

	protected override void OnBeforeDestroy()
	{
		if (FromRoleView)
		{
			if (MenuModel.Instance.GetMenuDataByFunctionId(53) != null)
			{
				MenuModel.Instance.ClearMenuDataMap();
			}
		}
		else
		{
			ResourceManagerController.Instance.RestoreHttpTickFrequency();
		}
		StopCurrentAudioEvent("OnBeforeDestroy");
	}

	protected override void OnTick(float delta)
	{
		List<RoleLangCustomLangSelectItem> scrollItemList = VoiceScroll.GetScrollItemList();
		bool flag = false;
		foreach (RoleLangCustomLangSelectItem item in scrollItemList)
		{
			flag = item.OnTick(delta) | flag;
		}
		if (flag)
		{
			OnVoiceItemToggleStateChanged(CurStateData);
		}
	}

	protected void InitTab()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		CurElement = -1;
		Nullable filterRuleConfig = FilterConfig.Instance.GetFilterRuleConfig(1);
		List<int> list = new List<int> { 0 };
		FilterRule value = filterRuleConfig.Value;
		foreach (int item in value.IdListIter())
		{
			list.Add(item);
		}
		TopElementScroll.RefreshByData(list, () =>
		{
			TopElementScroll.GetScrollItemList()[0].SetSelected(isSelected: true, fireEvent: true);
			if (CurRoleId != 0)
			{
				OnRoleItemToggleStateChanged(CurRoleId);
			}
		});
	}

	protected void RefreshVoiceItemButtonState()
	{
		foreach (RoleLangCustomLangSelectItem scrollItem in VoiceScroll.GetScrollItemList())
		{
			scrollItem.RefreshButtonState();
		}
	}

	protected void StopCurrentAudioEvent(string debugReason)
	{
		int? currentAudioPlayId = CurrentAudioPlayId;
		CurrentAudioPlayId = null;
		CurrentIsPlayingInfo = null;
		if (!string.IsNullOrEmpty(OldAudioCode))
		{
			string roleLangStateGroup = RoleConfig.Instance.GetRoleLangStateGroup(OldCodeRoleId.Value);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			buffer[0] = ("reason", debugReason);
			buffer[1] = ("currentPlayId", currentAudioPlayId);
			buffer[2] = ("roleId", OldCodeRoleId);
			buffer[3] = ("stateGroup", roleLangStateGroup);
			buffer[4] = ("state", OldAudioCode);
			buffer[5] = ("check", false);
			buffer[6] = ("currentHandle", PlayAudioHandle);
			instance.Info((ELogModule)65, (ELogAuthor)78, "[RoleLangCustomDebug] RestoreLanguage", (ReadOnlySpan<(string, object)>)buffer);
			AudioSystem.Instance.SetState(roleLangStateGroup, OldAudioCode, false);
		}
		if (PlayAudioHandle.HasValue && PlayAudioHandle.Value != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlayAudioHandle.Value, (EAudioActionType)0, (Nullable)null);
		}
		PlayAudioHandle = null;
		OldAudioCode = null;
		OldCodeRoleId = null;
	}

	protected void RefreshConfirmBtn()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected I4, but got Unknown
		IRoleLangCustomLangSelectInfo curStateData = CurStateData;
		RoleLangCustomLangPackageInfo info = new RoleLangCustomLangPackageInfo
		{
			RoleId = curStateData.RoleId,
			LangIndex = curStateData.LangIndex
		};
		ELanguageDownloadStatus downloadStatus = RoleLangCustomModel.Instance.GetDownloadStatus(info);
		switch ((int)downloadStatus)
		{
		case 2:
		{
			bool flag = RoleLangCustomModel.Instance.GetRoleLangType(curStateData.RoleId) == curStateData.LangIndex;
			ConfirmBtn?.SetEnableClick(!flag);
			string showText = (flag ? "Btn_Applying_VoiceDIY" : "Btn_Apply_VoiceDIY");
			ConfirmBtn?.SetShowText(showText);
			break;
		}
		case 1:
			if (RoleLangCustomModel.Instance.GetUpdateManager().IsDownloading(info))
			{
				ConfirmBtn?.SetEnableClick(state: false);
				ConfirmBtn?.SetShowText("Btn_Downloading_VoiceDIY");
			}
			else
			{
				ConfirmBtn?.SetEnableClick(state: true);
				ConfirmBtn?.SetShowText("Btn_Download_VoiceDIY");
			}
			break;
		case 0:
			ConfirmBtn?.SetEnableClick(state: true);
			ConfirmBtn?.SetShowText("Btn_Download_VoiceDIY");
			break;
		}
	}

	private void OnClickedBtnClose()
	{
		CloseMe();
	}

	private void OnClickedBtnRoleVoiceActing()
	{
		if (FromRoleView && MenuModel.Instance.GetMenuDataByFunctionId(53) == null)
		{
			MenuModel.Instance.CreateConfigByBaseConfig();
		}
		UiManager.Instance.OpenView(EUiViewName.VoiceLanguageDownloadView, new object[2]
		{
			MenuModel.Instance.GetMenuDataByFunctionId(53),
			null
		});
	}

	private void OnClickedBtnConfirmB(int id)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected I4, but got Unknown
		ELanguageDownloadStatus downloadStatus = RoleLangCustomModel.Instance.GetDownloadStatus(new RoleLangCustomLangPackageInfo
		{
			RoleId = CurRoleId,
			LangIndex = CurVoiceIndex
		});
		switch ((int)downloadStatus)
		{
		case 2:
		{
			StopCurrentAudioEvent("ApplyVoice");
			RoleLangSetVoiceParam playerVoice = new RoleLangSetVoiceParam
			{
				RoleId = CurRoleId,
				Lang = CurVoiceIndex,
				NeedRequest = true,
				IsCustom = true,
				IsCover = false
			};
			RoleLangCustomModel.Instance.SetPlayerVoice(playerVoice);
			ScrollingTipsController.Instance.ShowTipsByTextId("Notice_VoiceDIY_Setting_Success");
			PlayAudioHandle = RoleLangCustomModel.Instance.PlayVoiceOnSetVoice(CurRoleId);
			RefreshVoiceItemButtonState();
			break;
		}
		case 1:
		{
			RoleLangCustomLangPackageInfo info2 = new RoleLangCustomLangPackageInfo
			{
				RoleId = CurRoleId,
				LangIndex = CurVoiceIndex
			};
			if (!RoleLangCustomModel.Instance.GetUpdateManager().IsDownloading(info2))
			{
				SetCurStateItemNeedTick();
				RoleLangCustomModel.Instance.StartDownloading(info2);
			}
			break;
		}
		case 0:
		{
			if (RoleLangCustomModel.Instance.CheckPackageAudioDownloading(CurVoiceIndex))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("VoiceDIY_Tips_DownloadingEntireVoice");
				break;
			}
			RoleLangCustomLangPackageInfo info = new RoleLangCustomLangPackageInfo
			{
				RoleId = CurRoleId,
				LangIndex = CurVoiceIndex
			};
			RoleLangCustomModel.Instance.StartDownloading(info);
			SetCurStateItemNeedTick();
			break;
		}
		}
	}

	private void SetCurStateItemNeedTick()
	{
		foreach (RoleLangCustomLangSelectItem scrollItem in VoiceScroll.GetScrollItemList())
		{
			if (scrollItem.ItemData.RoleId == CurStateData.RoleId && scrollItem.ItemData.LangIndex == CurStateData.LangIndex)
			{
				scrollItem.SetNeedTick(needTick: true);
				break;
			}
		}
	}

	private void OnClickedBtnFunctionDel()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		RoleLangCustomDeleteInfo param = new RoleLangCustomDeleteInfo
		{
			RoleId = CurRoleId,
			RefreshCallback = () =>
			{
				OnRoleLangCustomRefresh(CurRoleId);
			},
			CloseCallback = OnCloseDelete
		};
		UiManager.Instance.OpenView(EUiViewName.RoleLangRemoveView, param);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(7)).RootUIComp.Get().SetAlpha(0f);
	}

	private void OnCloseDelete()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetScrollViewWithScrollbar(7)).RootUIComp.Get().SetAlpha(1f);
	}

	private RoleLangCustomElementTabItem CreateTopElementItem()
	{
		return new RoleLangCustomElementTabItem
		{
			OnToggleStateChangedCallback = OnTopElementItemToggleStateChanged,
			OnToggleSelectedCheck = CheckTopElementItemSelectedCallback
		};
	}

	private void OnTopElementItemToggleStateChanged(int elementId)
	{
		CurElement = elementId;
		if (elementId == 0)
		{
			FilterRuleMap[filterTypeId].Clear();
		}
		else
		{
			FilterRuleMap[filterTypeId].Clear();
			FilterRuleMap[filterTypeId][elementId] = "";
		}
		List<RoleInstance> result = FilterModel.Instance.GetFilterList(RoleList, (int)filterGroupId, FilterRuleMap);
		bool flag = result.Count == 0;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		RoleItemScroll.SetActive(!flag);
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		foreach (RoleLangCustomElementTabItem scrollItem in TopElementScroll.GetScrollItemList())
		{
			scrollItem.RefreshSelected();
		}
		RoleItemScroll.RefreshByData(result, () =>
		{
			bool flag2 = false;
			int index = 0;
			for (int i = 0; i < result.Count; i++)
			{
				if (result[i].GetRoleId() == CurRoleId)
				{
					flag2 = true;
					index = i;
					break;
				}
			}
			if (!flag2 && result.Count > 0)
			{
				CurRoleId = result[0].GetRoleId();
				RoleItemScroll.GetScrollItemByIndex(0)?.SetSelected(isSelected: true, fireEvent: true);
			}
			UUIItem itemByIndex = RoleItemScroll.GetItemByIndex(index);
			GetScrollViewWithScrollbar(3).ScrollToTopLater(itemByIndex, false);
		}, playGridAnim: true);
	}

	private bool CheckTopElementItemSelectedCallback(int elementId)
	{
		return elementId == CurElement;
	}

	private RoleLangCustomRoleItem CreateRoleItem()
	{
		return new RoleLangCustomRoleItem
		{
			OnToggleStateChangedCallback = OnRoleItemToggleStateChanged,
			OnToggleSelectedCheck = CheckRoleSelectedCallback
		};
	}

	private void OnRoleItemToggleStateChanged(int roleId)
	{
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		CurRoleId = roleId;
		CurVoiceIndex = RoleLangCustomModel.Instance.GetRoleLangType(roleId);
		List<int> allLanguageTypeForAudio = LanguageUpdateManager.Instance.GetAllLanguageTypeForAudio();
		allLanguageTypeForAudio.Sort((int a, int b) => a - b);
		List<IRoleLangCustomLangSelectInfo> list = new List<IRoleLangCustomLangSelectInfo>();
		foreach (int item in allLanguageTypeForAudio)
		{
			RoleLangCustomLangSelectInfo roleLangCustomLangSelectInfo = new RoleLangCustomLangSelectInfo
			{
				RoleId = roleId,
				LangIndex = item
			};
			if (item == CurVoiceIndex)
			{
				CurStateData = roleLangCustomLangSelectInfo;
			}
			list.Add(roleLangCustomLangSelectInfo);
		}
		StopCurrentAudioEvent("ChangeRole");
		CurrentIsPlayingInfo = null;
		VoiceScroll.RefreshByData(list);
		ConfirmBtn?.SetEnableClick(state: false);
		ConfirmBtn?.SetShowText("Btn_Applying_VoiceDIY");
		foreach (RoleLangCustomRoleItem scrollItem in RoleItemScroll.GetScrollItemList())
		{
			scrollItem.RefreshByData();
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (RoleModel.Instance.IsMainRole(roleId))
		{
			UUIText? text = GetText(6);
			if (text != null)
			{
				text.SetText(FunctionModel.Instance.GetPlayerName() ?? "", true);
			}
			return;
		}
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			RoleInfo value = roleConfig.Value;
			text2.ShowTextNew(value.Name);
		}
	}

	private bool CheckRoleSelectedCallback(int roleId)
	{
		return roleId == CurRoleId;
	}

	private RoleLangCustomLangSelectItem CreateVoiceActingItem()
	{
		return new RoleLangCustomLangSelectItem
		{
			OnToggleStateChangedCallback = OnVoiceItemToggleStateChanged,
			OnToggleSelectedCheck = CheckVoiceSelectedCallback,
			CheckCurrentIsPlayingCallback = CheckVoiceCurrentIsPlayingCallback,
			OnPlayAudioCallback = OnPlayAudio
		};
	}

	private void OnVoiceItemToggleStateChanged(IRoleLangCustomLangSelectInfo data)
	{
		CurVoiceIndex = data.LangIndex;
		CurStateData = data;
		RefreshConfirmBtn();
		foreach (RoleLangCustomLangSelectItem scrollItem in VoiceScroll.GetScrollItemList())
		{
			scrollItem.SetSelected(CheckVoiceSelectedCallback(scrollItem.ItemData));
		}
	}

	private bool CheckVoiceCurrentIsPlayingCallback(IRoleLangCustomLangSelectInfo data)
	{
		if (!PlayAudioHandle.HasValue)
		{
			return false;
		}
		return data == CurrentIsPlayingInfo;
	}

	private void OnPlayAudio(IRoleLangCustomLangSelectInfo data)
	{
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = data == CurrentIsPlayingInfo;
		StopCurrentAudioEvent(flag ? "OnPlayAudio.Pause" : "OnPlayAudio.Play");
		RefreshVoiceItemButtonState();
		if (flag)
		{
			return;
		}
		CurrentIsPlayingInfo = data;
		int roleLangType = RoleLangCustomModel.Instance.GetRoleLangType(data.RoleId);
		OldAudioCode = LanguageSystem.Instance.GetLanguageDefineByType(roleLangType).AudioCode;
		OldCodeRoleId = data.RoleId;
		int langIndex = data.LangIndex;
		LanguageDefine languageDefineByType = LanguageSystem.Instance.GetLanguageDefineByType(langIndex);
		string roleLangStateGroup = RoleConfig.Instance.GetRoleLangStateGroup(data.RoleId);
		int playId = ++AudioPlayId;
		CurrentAudioPlayId = playId;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("playId", playId);
		buffer[1] = ("roleId", data.RoleId);
		buffer[2] = ("langIndex", data.LangIndex);
		buffer[3] = ("stateGroup", roleLangStateGroup);
		buffer[4] = ("state", languageDefineByType.AudioCode);
		buffer[5] = ("oldState", OldAudioCode);
		buffer[6] = ("check", false);
		instance.Info((ELogModule)65, (ELogAuthor)78, "[RoleLangCustomDebug] SetTemporaryLanguage", (ReadOnlySpan<(string, object)>)buffer);
		AudioSystem.Instance.SetState(roleLangStateGroup, languageDefineByType.AudioCode, false);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(data.RoleId);
		Nullable roleConfig = AudioConfig.Instance.GetRoleConfig(roleDataById.GetRoleSkinId());
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer2 = default;
		buffer2[0] = ("playId", playId);
		buffer2[1] = ("roleId", data.RoleId);
		buffer2[2] = ("langIndex", data.LangIndex);
		ref(string, object) reference = ref buffer2[3];
		RoleSkinAudio value = roleConfig.Value;
		reference = ("event", value.JoinTeamEvent);
		buffer2[4] = ("stateGroup", roleLangStateGroup);
		buffer2[5] = ("requestedState", languageDefineByType.AudioCode);
		buffer2[6] = ("callbackMask", (object)(ECallbackMask)1);
		instance2.Info((ELogModule)65, (ELogAuthor)78, "[RoleLangCustomDebug] PostEvent.Request", (ReadOnlySpan<(string, object)>)buffer2);
		AudioSystem instance3 = AudioSystem.Instance;
		value = roleConfig.Value;
		PlayAudioHandle = instance3.PostEvent(value.JoinTeamEvent, (AActor)null, (Nullable)new PostEventArgs
		{
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
				Log instance5 = Log.Instance;
				_003C_003Ey__InlineArray8<(string, object)> buffer4 = default;
				buffer4[0] = ("callbackPlayId", playId);
				buffer4[1] = ("currentPlayId", CurrentAudioPlayId);
				buffer4[2] = ("callbackType", callbackType);
				ref(string, object) reference2 = ref buffer4[3];
				UAkCallbackInfo? obj = ((callbackInfo is UAkEventCallbackInfo) ? callbackInfo : null);
				reference2 = ("playingId", (obj != null) ? new int?(((UAkEventCallbackInfo)obj).PlayingID) : ((int?)null));
				buffer4[4] = ("roleId", data.RoleId);
				buffer4[5] = ("langIndex", data.LangIndex);
				buffer4[6] = ("currentHandle", PlayAudioHandle);
				buffer4[7] = ("ignored", playId != CurrentAudioPlayId);
				instance5.Info((ELogModule)65, (ELogAuthor)78, "[RoleLangCustomDebug] PostEvent.Callback", (ReadOnlySpan<(string, object)>)buffer4);
				if (playId == CurrentAudioPlayId && (int)callbackType == 0)
				{
					PlayAudioHandle = null;
					StopCurrentAudioEvent("EndOfEvent");
					RefreshVoiceItemButtonState();
				}
			}
		});
		Log instance4 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("playId", playId);
		buffer3[1] = ("handle", PlayAudioHandle);
		instance4.Info((ELogModule)65, (ELogAuthor)78, "[RoleLangCustomDebug] PostEvent.Return", (ReadOnlySpan<(string, object)>)buffer3);
	}

	private bool CheckVoiceSelectedCallback(IRoleLangCustomLangSelectInfo data)
	{
		return CurVoiceIndex == data.LangIndex;
	}

	private void OnRoleLangCustomRefresh(int roleId)
	{
		if (roleId == CurRoleId || roleId == -1)
		{
			OnRoleItemToggleStateChanged(CurRoleId);
		}
	}

	private void OnClickedBtnInfo()
	{
		HelpController.Instance.OpenHelpById(615);
	}

	private void OnChangeLanguageFilter(int langType)
	{
		if (langType < 0)
		{
			FilterRuleMap[filterTypeLanguageId].Clear();
		}
		else
		{
			FilterRuleMap[filterTypeLanguageId].Clear();
			FilterRuleMap[filterTypeLanguageId][langType] = "";
		}
		List<RoleInstance> result = FilterModel.Instance.GetFilterList(RoleList, (int)filterGroupId, FilterRuleMap);
		bool flag = result.Count == 0;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		RoleItemScroll.SetActive(!flag);
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		foreach (RoleLangCustomElementTabItem scrollItem in TopElementScroll.GetScrollItemList())
		{
			scrollItem.RefreshSelected();
		}
		RoleItemScroll.RefreshByData(result, () =>
		{
			bool flag2 = false;
			foreach (RoleInstance item3 in result)
			{
				if (item3.GetRoleId() == CurRoleId)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2 && result.Count > 0)
			{
				CurRoleId = result[0].GetRoleId();
				RoleItemScroll.GetScrollItemByIndex(0)?.SetSelected(isSelected: true, fireEvent: true);
			}
		}, playGridAnim: true);
	}
}
