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

public class NounHandBookView : UiViewBase
{
	private class ENounHandBookViewDefine
	{
		public const int TitleItem = 0;

		public const int CollectCountText = 1;

		public const int Layout = 2;

		public const int NounItem = 3;

		public const int NameText = 4;

		public const int TypeText = 5;

		public const int DateText = 6;

		public const int Texture = 7;

		public const int ProgressText = 8;

		public const int DescriptionText = 9;

		public const int VoiceProgressText = 10;

		public const int VoiceText = 11;

		public const int StopButton = 12;

		public const int PlayButton = 13;

		public const int TextureButton = 14;

		public const int LockText = 15;

		public const int SoundItem = 16;

		public const int PhotoItem = 17;

		public const int WordItem = 18;

		public const int NounTitleItem = 19;

		public const int BigWordItem = 20;

		public const int BigWordText = 21;

		public const int UnlockItem = 22;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NounHandBookView _003C_003E4__this;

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
			NounHandBookView nounHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					nounHandBookView.HandBootNounDynamicItem = new HandBootNounDynamicItem();
					nounHandBookView.ContentGenericLayout = new DynamicScrollView<NounHandBookItem, HandBootNounDynamicItem, HandBookNounDynamicData>(nounHandBookView.GetUIDynScrollViewComponent(2), nounHandBookView.GetItem(3), nounHandBookView.HandBootNounDynamicItem, nounHandBookView.InitNounItem);
					UniTask val = nounHandBookView.ContentGenericLayout.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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

	private DynamicScrollView<NounHandBookItem, HandBootNounDynamicItem, HandBookNounDynamicData>? ContentGenericLayout;

	private HandBootNounDynamicItem? HandBootNounDynamicItem;

	private int CurrentSelectNoun = -1;

	private int ScrollToIndex = -1;

	protected List<HandBookCommonItemData> HandBookCommonItemDataList;

	private Nullable CurSelectConfig;

	private List<NounHandBookItem> NounHandBookItemList;

	private PopupCaptionItem? CaptionItem;

	private UUIExtendToggle? CurrentToggle;

	private readonly Action OnClickCloseButton = () =>
	{
		UiManager.Instance.CloseView(EUiViewName.NounHandBookView);
	};

	public NounHandBookView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		NounHandBookItemList = new List<NounHandBookItem>();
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
	}

	protected override void OnStart()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(11)).SetUIActive(false);
		((UUIItem)GetText(10)).SetUIActive(false);
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
		InitCommonTabTitle();
		Refresh();
		RefreshLockText();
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
		if (type == EHandBookTabType.Noun)
		{
			int count = NounHandBookItemList.Count;
			for (int i = 0; i < count; i++)
			{
				NounHandBookItemList[i].RefreshNewState();
			}
		}
	}

	protected void RefreshLockState(bool isLock)
	{
		((UUIItem)GetText(4)).SetUIActive(!isLock);
		((UUIItem)GetText(5)).SetUIActive(!isLock);
		((UUIItem)GetText(6)).SetUIActive(!isLock);
		((UUIItem)GetTexture(7)).SetUIActive(!isLock);
		((UUIItem)GetText(8)).SetUIActive(!isLock);
		((UUIItem)GetText(9)).SetUIActive(!isLock);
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

	public void InitScrollView()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		List<NounType> list = ConfigCommon.ToList<NounType>(HandBookConfig.Instance.GetNounTypeConfigList());
		list.Sort(SortIndex);
		int count = list.Count;
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		for (int i = 0; i < count; i++)
		{
			NounType val = list[i];
			HandBookCommonItemData handBookCommonItemData = new HandBookCommonItemData();
			HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Noun, val.Id);
			bool isLock = handBookInfo == null;
			bool isNew = handBookInfo != null && !handBookInfo.IsRead;
			handBookCommonItemData.Icon = val.Icon;
			handBookCommonItemData.Title = ConfigMultiTextLang.GetLocalTextNew(val.TypeDescription, (string)null) ?? "";
			handBookCommonItemData.Config = val;
			handBookCommonItemData.IsLock = isLock;
			handBookCommonItemData.IsNew = isNew;
			HandBookCommonItemDataList.Add(handBookCommonItemData);
		}
		HandBookNounDynamicData[] data = BuildContentData();
		ContentGenericLayout?.RefreshByData(data);
	}

	private NounHandBookItem InitNounItem(object data, UUIItem uiItem, int index)
	{
		NounHandBookItem nounHandBookItem = new NounHandBookItem();
		nounHandBookItem.BindToggleCallback(NounToggleFunction);
		nounHandBookItem.BindChildToggleCallback(ChildNounToggleFunction);
		NounHandBookItemList.Add(nounHandBookItem);
		return nounHandBookItem;
	}

	private void NounToggleFunction(int selectId)
	{
		CurrentSelectNoun = selectId;
		HandBookNounDynamicData[] data = BuildContentData();
		ContentGenericLayout?.RefreshByData(data, keepContentPosition: true);
		ContentGenericLayout?.BindLateUpdate((float _) =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			ContentGenericLayout?.ScrollToItemIndex(ScrollToIndex);
			ContentGenericLayout?.UnBindLateUpdate();
		});
	}

	private void ChildNounToggleFunction(NounHandBook nounHandBook, UUIExtendToggle toggle)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		CurSelectConfig = nounHandBook;
		if (CurrentToggle != toggle)
		{
			UUIExtendToggle? currentToggle = CurrentToggle;
			if (currentToggle != null)
			{
				currentToggle.SetToggleStateForce((EToggleState)0, false, false, false);
			}
			CurrentToggle = toggle;
		}
		HandBookModel instance = HandBookModel.Instance;
		NounHandBook value = CurSelectConfig.Value;
		HandBookEntry handBookInfo = instance.GetHandBookInfo(EHandBookTabType.Noun, value.Id);
		bool flag = handBookInfo == null;
		RefreshLockState(flag);
		if (!flag)
		{
			InfoDisplayModuleConfig instance2 = InfoDisplayModuleConfig.Instance;
			value = CurSelectConfig.Value;
			string infoDisplayTitle = instance2.GetInfoDisplayTitle(value.Id);
			GetText(4).SetText(infoDisplayTitle, true);
			Nullable nounTypeConfig = HandBookConfig.Instance.GetNounTypeConfig(nounHandBook.Type);
			UUIText? text = GetText(5);
			NounType value2 = nounTypeConfig.Value;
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
				instance6.SendIllustratedReadRequest(EHandBookTabType.Noun, value.Id);
			}
			LguiUtil.Instance.SetLocalText(GetText(6), "DateOfAcquisition", new _003C_003Ez__ReadOnlySingleElementList<object>(flag ? "" : handBookInfo.CreateTime));
		}
	}

	protected void RefreshLockText()
	{
		string textById = TextConfig.Instance.GetTextById("ChipHandBookLock");
		GetText(15).SetText(textById, true);
	}

	private int SortIndex(NounType a, NounType b)
	{
		return a.Id - b.Id;
	}

	protected void InitCommonTabTitle()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Nullable handBookEntranceConfig = HandBookConfig.Instance.GetHandBookEntranceConfig(EHandBookTabType.Noun);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickCloseButton);
		PopupCaptionItem? captionItem = CaptionItem;
		HandBookEntrance value = handBookEntranceConfig.Value;
		captionItem.SetTitleLocalText(value.Name);
		PopupCaptionItem? captionItem2 = CaptionItem;
		value = handBookEntranceConfig.Value;
		captionItem2.SetTitleIcon(value.TitleIcon);
	}

	protected void RefreshCollectText()
	{
		int[] collectProgress = HandBookController.Instance.GetCollectProgress(EHandBookTabType.Noun);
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
		NounHandBookItemList = new List<NounHandBookItem>();
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		CurSelectConfig = null;
	}

	private HandBookNounDynamicData[] BuildContentData()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectNoun == -1)
		{
			NounType val = (NounType)HandBookCommonItemDataList[0].Config;
			CurrentSelectNoun = val.Id;
		}
		List<HandBookNounDynamicData> list = new List<HandBookNounDynamicData>();
		foreach (HandBookCommonItemData handBookCommonItemData in HandBookCommonItemDataList)
		{
			NounType val2 = (NounType)handBookCommonItemData.Config;
			bool flag = CurrentSelectNoun == val2.Id;
			HandBookNounDynamicData handBookNounDynamicData = new HandBookNounDynamicData();
			handBookNounDynamicData.HandBookCommonItemData = handBookCommonItemData;
			handBookNounDynamicData.IsShowContent = flag;
			list.Add(handBookNounDynamicData);
			if (!flag)
			{
				continue;
			}
			ScrollToIndex = HandBookCommonItemDataList.IndexOf(handBookCommonItemData);
			IReadOnlyList<NounHandBook> nounHandBookConfigList = HandBookConfig.Instance.GetNounHandBookConfigList(val2.Id);
			bool isShowContent = true;
			foreach (NounHandBook item in nounHandBookConfigList)
			{
				NounHandBook current2 = item;
				HandBookNounDynamicData handBookNounDynamicData2 = new HandBookNounDynamicData();
				handBookNounDynamicData2.HandBookNounConfigId = current2.Id;
				handBookNounDynamicData2.IsShowContent = isShowContent;
				list.Add(handBookNounDynamicData2);
				isShowContent = false;
			}
		}
		return list.ToArray();
	}
}
