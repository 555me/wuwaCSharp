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

public class ChipHandBookView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChipHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChipHandBookView chipHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					chipHandBookView.HandBootChipDynamicItem = new HandBootChipDynamicItem();
					chipHandBookView.ContentGenericLayout = new DynamicScrollView<ChipHandBookItem, HandBootChipDynamicItem, HandBookChipDynamicData>(chipHandBookView.GetUIDynScrollViewComponent(2), chipHandBookView.GetItem(3), chipHandBookView.HandBootChipDynamicItem, chipHandBookView.InitChipItem);
					UniTask val = chipHandBookView.ContentGenericLayout.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__29>(ref val2, ref this);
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

	private DynamicScrollView<ChipHandBookItem, HandBootChipDynamicItem, HandBookChipDynamicData>? ContentGenericLayout;

	private HandBootChipDynamicItem? HandBootChipDynamicItem;

	private int CurrentSelectChip = -1;

	private int ScrollToIndex = -1;

	protected List<HandBookCommonItemData> HandBookCommonItemDataList;

	private Nullable CurSelectConfig;

	private readonly PlayResult AudioResult = new PlayResult();

	private readonly int PlayFlag = 8;

	private FOnAkPostEventCallback? AudioDelegate;

	private readonly int ChangeNum = 1000;

	private TimerHandle? TimerId;

	private float CurTime;

	private float TotalTime;

	private readonly float Interval = 1000f;

	private UUIText? VoiceProgressText;

	private List<ChipHandBookItem> ChipHandBookItemList;

	private PopupCaptionItem? CaptionItem;

	private readonly int TimeHex = 60;

	private readonly int TimeMin = 10;

	private UUIExtendToggle? CurrentToggle;

	public ChipHandBookView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		ChipHandBookItemList = new List<ChipHandBookItem>();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIDynScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUITexture)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIText)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIText)),
			(22, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(12, new Action(OnClickStopButton)),
			(13, new Action(OnClickPlayButton)),
			(14, new Action(OnClickTextureButton))
		};
	}

	protected override void OnStart()
	{
		InitCommonTabTitle();
		Refresh();
		RefreshLockText();
		VoiceProgressText = GetText(10);
	}

	private void OnHandBookDataUpdate(EHandBookTabType eHandBookTabType, int i)
	{
		Refresh();
	}

	protected void Refresh()
	{
		InitScrollView();
		RefreshCollectText();
	}

	protected void OnHandBookRead(EHandBookTabType type, int id)
	{
		if (type == EHandBookTabType.Chip)
		{
			int count = ChipHandBookItemList.Count;
			for (int i = 0; i < count; i++)
			{
				ChipHandBookItemList[i].RefreshNewState();
			}
		}
	}

	protected void RefreshLockState(bool isLock)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(4)).SetUIActive(!isLock);
		((UUIItem)GetText(5)).SetUIActive(!isLock);
		((UUIItem)GetText(6)).SetUIActive(!isLock);
		((UUIItem)GetTexture(7)).SetUIActive(!isLock);
		((UUIItem)GetText(8)).SetUIActive(!isLock);
		((UUIItem)GetText(9)).SetUIActive(!isLock);
		((UUIItem)GetText(10)).SetUIActive(!isLock);
		((UUIItem)GetText(11)).SetUIActive(!isLock);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(!isLock);
		((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(!isLock);
		((UUIItem)GetText(15)).SetUIActive(isLock);
		GetItem(22).SetUIActive(isLock);
		GetItem(19).SetUIActive(!isLock);
		GetItem(20).SetUIActive(!isLock);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnHandBookDataInit, (Action)Refresh);
		EventSystem.Instance.Add<EHandBookTabType, int>(EEventName.OnHandBookDataUpdate, OnHandBookDataUpdate);
		EventSystem.Instance.Add(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnHandBookDataInit, (Action)Refresh);
		EventSystem.Instance.Remove(EEventName.OnHandBookDataUpdate, (Delegate)new Action<EHandBookTabType, int>(OnHandBookDataUpdate));
		EventSystem.Instance.Remove(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__29))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void InitScrollView()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		List<ChipType> list = ConfigCommon.ToList<ChipType>(HandBookConfig.Instance.GetChipTypeConfigList());
		list.Sort(SortIndex);
		int count = list.Count;
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		for (int i = 0; i < count; i++)
		{
			ChipType val = list[i];
			HandBookCommonItemData handBookCommonItemData = new HandBookCommonItemData();
			HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Chip, val.Id);
			bool isLock = handBookInfo == null;
			bool isNew = handBookInfo != null && !handBookInfo.IsRead;
			handBookCommonItemData.Icon = val.Icon;
			handBookCommonItemData.Title = ConfigMultiTextLang.GetLocalTextNew(val.TypeDescription, (string)null);
			handBookCommonItemData.Config = val;
			handBookCommonItemData.IsLock = isLock;
			handBookCommonItemData.IsNew = isNew;
			HandBookCommonItemDataList.Add(handBookCommonItemData);
		}
		HandBookChipDynamicData[] data = BuildContentData();
		ContentGenericLayout?.RefreshByData(data);
	}

	private ChipHandBookItem InitChipItem(object data, UUIItem uiItem, int index)
	{
		ChipHandBookItem chipHandBookItem = new ChipHandBookItem();
		chipHandBookItem.BindToggleCallback(ChipToggleFunction);
		chipHandBookItem.BindChildToggleCallback(ChildChipToggleFunction);
		ChipHandBookItemList.Add(chipHandBookItem);
		return chipHandBookItem;
	}

	private void ChipToggleFunction(int selectId)
	{
		CurrentSelectChip = selectId;
		HandBookChipDynamicData[] data = BuildContentData();
		ContentGenericLayout?.RefreshByData(data, keepContentPosition: true);
		ContentGenericLayout?.BindLateUpdate((float _) =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			DynamicScrollView<ChipHandBookItem, HandBootChipDynamicItem, HandBookChipDynamicData>? contentGenericLayout = ContentGenericLayout;
			if (contentGenericLayout != null)
			{
				UniTaskExtensions.Forget(contentGenericLayout.ScrollToItemIndex(ScrollToIndex));
			}
			ContentGenericLayout?.UnBindLateUpdate();
		});
	}

	private void ChildChipToggleFunction(ChipHandBook chipHandBook, UUIExtendToggle toggle)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		CurSelectConfig = chipHandBook;
		UUIExtendToggle? currentToggle = CurrentToggle;
		if (currentToggle != null)
		{
			currentToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		CurrentToggle = toggle;
		HandBookModel instance = HandBookModel.Instance;
		ChipHandBook value = CurSelectConfig.Value;
		HandBookEntry handBookInfo = instance.GetHandBookInfo(EHandBookTabType.Chip, value.Id);
		bool flag = handBookInfo == null;
		if (flag)
		{
			RefreshLockState(flag);
			return;
		}
		InfoDisplayModuleConfig instance2 = InfoDisplayModuleConfig.Instance;
		value = CurSelectConfig.Value;
		string infoDisplayTitle = instance2.GetInfoDisplayTitle(value.Id);
		GetText(4).SetText(infoDisplayTitle, true);
		Nullable chipTypeConfig = HandBookConfig.Instance.GetChipTypeConfig(chipHandBook.Type);
		UUIText? text = GetText(5);
		ChipType value2 = chipTypeConfig.Value;
		text.ShowTextNew(value2.TypeDescription);
		InfoDisplayModuleConfig instance3 = InfoDisplayModuleConfig.Instance;
		value = CurSelectConfig.Value;
		string[] infoDisplayPictures = instance3.GetInfoDisplayPictures(value.Id);
		bool flag2 = infoDisplayPictures.Length != 0;
		UUIItem item = GetItem(17);
		if (flag2)
		{
			item.SetUIActive(true);
			SetTextureByPath(infoDisplayPictures[0], GetTexture(7));
		}
		else
		{
			item.SetUIActive(false);
		}
		int num = 1;
		int num2 = infoDisplayPictures.Length;
		LguiUtil.Instance.SetLocalText(GetText(8), "RoleExp", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
		InfoDisplayModuleConfig instance4 = InfoDisplayModuleConfig.Instance;
		value = CurSelectConfig.Value;
		bool uIActive = instance4.GetInfoDisplayAudio(value.Id).Length > 0;
		GetItem(16).SetUIActive(uIActive);
		GetText(11).ShowTextNew(chipHandBook.VoiceDescrtption);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(true);
		InfoDisplayModuleConfig instance5 = InfoDisplayModuleConfig.Instance;
		value = CurSelectConfig.Value;
		string infoDisplayDesc = instance5.GetInfoDisplayDesc(value.Id);
		bool uIActive2 = infoDisplayDesc != null && infoDisplayDesc.Length > 0;
		GetItem(20).SetUIActive(uIActive2);
		GetText(21).SetText(infoDisplayDesc, true);
		GetItem(18).SetUIActive(false);
		if (handBookInfo != null && !handBookInfo.IsRead)
		{
			HandBookController instance6 = HandBookController.Instance;
			value = CurSelectConfig.Value;
			instance6.SendIllustratedReadRequest(EHandBookTabType.Chip, value.Id);
		}
		LguiUtil.Instance.SetLocalText(GetText(6), "DateOfAcquisition", new _003C_003Ez__ReadOnlySingleElementList<object>(flag ? "" : handBookInfo.CreateTime));
	}

	protected void RefreshLockText()
	{
		string textById = TextConfig.Instance.GetTextById("ChipHandBookLock");
		GetText(15).SetText(textById, true);
	}

	private int SortIndex(ChipType a, ChipType b)
	{
		return a.Id - b.Id;
	}

	protected void InitCommonTabTitle()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Nullable handBookEntranceConfig = HandBookConfig.Instance.GetHandBookEntranceConfig(EHandBookTabType.Chip);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickCloseButton);
		PopupCaptionItem? captionItem = CaptionItem;
		HandBookEntrance value = handBookEntranceConfig.Value;
		captionItem.SetTitleLocalText(value.Name);
		PopupCaptionItem? captionItem2 = CaptionItem;
		value = handBookEntranceConfig.Value;
		captionItem2.SetTitleIcon(value.TitleIcon);
	}

	private void OnClickCloseButton()
	{
		UiManager.Instance.CloseView(EUiViewName.ChipHandBookView);
	}

	private void OnClickPlayButton()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(true);
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(false);
		if (AudioDelegate == null)
		{
			AudioDelegate = DelegateUtils.ToManualReleaseDelegate<FOnAkPostEventCallback>((Delegate)new Action<EAkCallbackType, UAkCallbackInfo>(CallBackDuration));
		}
		InfoDisplayModuleConfig instance = InfoDisplayModuleConfig.Instance;
		ChipHandBook value = CurSelectConfig.Value;
		string infoDisplayAudio = instance.GetInfoDisplayAudio(value.Id);
		AudioController.Instance.PostEventByUi(infoDisplayAudio, AudioResult, (int?)PlayFlag, AudioDelegate);
	}

	private void OnClickStopButton()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(true);
		if (CurSelectConfig.HasValue)
		{
			ClearTimerId();
			CurTime = 0f;
			AudioController.Instance.StopEvent(AudioResult, true, (int?)null);
			VoiceProgressText.SetText("", true);
		}
	}

	private void ClearTimerId()
	{
		if (TimerId != null && TimerId.Valid())
		{
			TimerId.Remove();
		}
		TimerId = null;
	}

	private void OnClickTextureButton()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		InfoDisplayModuleConfig instance = InfoDisplayModuleConfig.Instance;
		ChipHandBook value = CurSelectConfig.Value;
		string[] infoDisplayPictures = instance.GetInfoDisplayPictures(value.Id);
		value = CurSelectConfig.Value;
		int type = value.Type;
		Nullable chipTypeConfig = HandBookConfig.Instance.GetChipTypeConfig(type);
		HandBookPhotoData handBookPhotoData = new HandBookPhotoData();
		InfoDisplayModuleConfig instance2 = InfoDisplayModuleConfig.Instance;
		value = CurSelectConfig.Value;
		string infoDisplayDesc = instance2.GetInfoDisplayDesc(value.Id);
		List<string> list = new List<string>();
		list.Add(infoDisplayDesc);
		List<string> list2 = new List<string>();
		ChipType value2 = chipTypeConfig.Value;
		list2.Add(ConfigMultiTextLang.GetLocalTextNew(value2.TypeDescription, (string)null));
		List<string> list3 = new List<string>();
		InfoDisplayModuleConfig instance3 = InfoDisplayModuleConfig.Instance;
		value = CurSelectConfig.Value;
		string infoDisplayTitle = instance3.GetInfoDisplayTitle(value.Id);
		list3.Add(infoDisplayTitle);
		handBookPhotoData.DescrtptionText = list;
		handBookPhotoData.TypeText = list2;
		handBookPhotoData.NameText = list3;
		handBookPhotoData.HandBookType = EHandBookTabType.Chip;
		handBookPhotoData.Index = 0;
		handBookPhotoData.TextureList = new List<string>(infoDisplayPictures);
		UiManager.Instance.OpenView(EUiViewName.HandBookPhotoView, handBookPhotoData);
	}

	private void CallBackDuration(EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		if ((int)callbackType != 3)
		{
			return;
		}
		UAkDurationCallbackInfo val = (UAkDurationCallbackInfo)(object)((callbackInfo is UAkDurationCallbackInfo) ? callbackInfo : null);
		TotalTime = (float)Math.Ceiling(val.Duration / (float)ChangeNum);
		TimerId = TimerSystem.Instance.Loop((TTimerAction)((float _) =>
		{
			CurTime++;
			if (CurTime > TotalTime)
			{
				OnClickStopButton();
			}
			else
			{
				int curSecond = (int)(CurTime % (float)TimeHex);
				int curMinute = (int)Math.Floor(CurTime / (float)TimeHex);
				int totalSecond = (int)(TotalTime % (float)TimeHex);
				int totalMinute = (int)Math.Floor(TotalTime / (float)TimeHex);
				SetVoiceProgress(curSecond, curMinute, totalSecond, totalMinute);
			}
		}), Interval, (int)(TotalTime + 1f), 1f, (Stat)null, (string)null, true);
	}

	protected void SetVoiceProgress(int curSecond, int curMinute, int totalSecond, int totalMinute)
	{
		LguiUtil.Instance.SetLocalText(VoiceProgressText, "VoiceProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[4]
		{
			TimeFormat(curMinute),
			TimeFormat(curSecond),
			TimeFormat(totalMinute),
			TimeFormat(totalSecond)
		}));
	}

	protected string TimeFormat(float time)
	{
		if (!(time < (float)TimeMin))
		{
			return time.ToString();
		}
		return "0" + time;
	}

	protected void RefreshCollectText()
	{
		int[] collectProgress = HandBookController.Instance.GetCollectProgress(EHandBookTabType.Chip);
		LguiUtil.Instance.SetLocalText(GetText(1), "RoleExp", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			collectProgress[0],
			collectProgress[1]
		}));
	}

	protected override void OnBeforeDestroy()
	{
		if (ContentGenericLayout != null)
		{
			ContentGenericLayout.ClearChildren();
			ContentGenericLayout = null;
		}
		if (AudioDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EAkCallbackType, UAkCallbackInfo>(CallBackDuration));
			AudioDelegate = null;
		}
		AudioController.Instance.StopEvent(AudioResult, true, (int?)null);
		CurTime = 0f;
		TotalTime = 0f;
		VoiceProgressText = null;
		ChipHandBookItemList = new List<ChipHandBookItem>();
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		CurSelectConfig = null;
	}

	private HandBookChipDynamicData[] BuildContentData()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		ChipHandBook val;
		if (CurrentSelectChip == -1)
		{
			val = (ChipHandBook)HandBookCommonItemDataList[0].Config;
			CurrentSelectChip = val.Id;
		}
		List<HandBookChipDynamicData> list = new List<HandBookChipDynamicData>();
		foreach (HandBookCommonItemData handBookCommonItemData in HandBookCommonItemDataList)
		{
			int currentSelectChip = CurrentSelectChip;
			val = (ChipHandBook)handBookCommonItemData.Config;
			bool flag = currentSelectChip == val.Id;
			HandBookChipDynamicData handBookChipDynamicData = new HandBookChipDynamicData();
			handBookChipDynamicData.HandBookCommonItemData = handBookCommonItemData;
			handBookChipDynamicData.IsShowContent = flag;
			list.Add(handBookChipDynamicData);
			if (!flag)
			{
				continue;
			}
			ScrollToIndex = HandBookCommonItemDataList.IndexOf(handBookCommonItemData);
			HandBookConfig instance = HandBookConfig.Instance;
			val = (ChipHandBook)handBookCommonItemData.Config;
			IReadOnlyList<ChipHandBook> chipHandBookConfigList = instance.GetChipHandBookConfigList(val.Id);
			bool isShowContent = true;
			foreach (ChipHandBook item in chipHandBookConfigList)
			{
				ChipHandBook current2 = item;
				HandBookChipDynamicData handBookChipDynamicData2 = new HandBookChipDynamicData();
				handBookChipDynamicData2.HandBookChipConfigId = current2.Id;
				handBookChipDynamicData2.IsShowContent = isShowContent;
				list.Add(handBookChipDynamicData2);
				isShowContent = false;
			}
		}
		return list.ToArray();
	}
}
