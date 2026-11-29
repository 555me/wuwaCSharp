using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.UiNavigation.UIComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhoneMsgSettingView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		ItemCaption,
		PanelHLayout,
		TogDialogTab,
		TogBgTab,
		LeftScroll,
		Content,
		TogBgItem,
		TogDialogItem,
		BtnConfirm,
		TxtTitle,
		TexBg,
		TxtDesc,
		TxtGetWay,
		PlayerChatItem,
		TexChatBgDefault,
		PanelGetLink,
		BtnGetLink,
		NpcChatItem,
		TogDialogTabRedDot,
		TogBgTabRedDot,
		TogThemeTab,
		TogCharmTab,
		TogThemeTabRedDot,
		TogCharmTabRedDot,
		PnlWindow,
		PnlPhoneSystemTopic,
		TexSkinBg,
		TexSkinBgTopic
	}

	private enum ETarget
	{
		Dialog,
		Bg,
		Theme,
		Charm
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgSettingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0400: Unknown result type (might be due to invalid IL or missing references)
			//IL_0405: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgSettingView CS_0024_003C_003E8__locals76 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals76.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals76.LeftChatItem = new SettingPanelChatItem();
					CS_0024_003C_003E8__locals76.RightChatItem = new SettingPanelChatRightItem();
					CS_0024_003C_003E8__locals76.LeftScrollView = new MultiTemplateScrollView(CS_0024_003C_003E8__locals76.GetMultiTemplateScrollViewComponent(4));
					CS_0024_003C_003E8__locals76.TopicPanel = new PhoneSystemTopic();
					CS_0024_003C_003E8__locals76.ConfirmBtn = new ButtonItem();
					CS_0024_003C_003E8__locals76.GetLinkBtn = new GetLinkBtn();
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						CS_0024_003C_003E8__locals76.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals76.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals76.LeftChatItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals76.GetItem(17)).GetOwner()),
						CS_0024_003C_003E8__locals76.RightChatItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals76.GetItem(13)).GetOwner()),
						CS_0024_003C_003E8__locals76.ConfirmBtn.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals76.GetItem(8)).GetOwner()),
						CS_0024_003C_003E8__locals76.GetLinkBtn.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals76.GetItem(16)).GetOwner()),
						CS_0024_003C_003E8__locals76.TopicPanel.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals76.GetItem(25)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val2, ref this);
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
				HotKeyComponentUtil.SetupComponents(CS_0024_003C_003E8__locals76.RootItem, EHotKeyCacheKey.PhonePetInteractCallback, (PhonePetInteractComponent component) =>
				{
					component.SetDataCallback(() =>
					{
						CS_0024_003C_003E8__locals76.TopicPanel.TriggerCharmInteract();
						return 0;
					});
				});
				CS_0024_003C_003E8__locals76.ConfirmBtn.SetFunction(CS_0024_003C_003E8__locals76.OnBtnConfirmClick);
				CS_0024_003C_003E8__locals76.LeftChatItem.RefreshSpeakerNameTextColor(CS_0024_003C_003E8__locals76.CurPreviewBgId);
				CS_0024_003C_003E8__locals76.TopicPanel.LeftChatItem.RefreshSpeakerNameTextColor(CS_0024_003C_003E8__locals76.CurPreviewBgId);
				CS_0024_003C_003E8__locals76.RightChatItem.InitView();
				CS_0024_003C_003E8__locals76.TopicPanel.RightChatItem.InitView();
				CS_0024_003C_003E8__locals76.CaptionItem.SetHelpBtnActive(state: false);
				CS_0024_003C_003E8__locals76.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals76.OnClickCloseBtn);
				CS_0024_003C_003E8__locals76.GetExtendToggle(2).CanExecuteChange.Bind((Func<bool>)(() => CS_0024_003C_003E8__locals76.CurTarget != ETarget.Dialog));
				CS_0024_003C_003E8__locals76.GetExtendToggle(3).CanExecuteChange.Bind((Func<bool>)(() => CS_0024_003C_003E8__locals76.CurTarget != ETarget.Bg));
				CS_0024_003C_003E8__locals76.GetExtendToggle(20).CanExecuteChange.Bind((Func<bool>)(() => CS_0024_003C_003E8__locals76.CurTarget != ETarget.Theme));
				CS_0024_003C_003E8__locals76.GetExtendToggle(21).CanExecuteChange.Bind((Func<bool>)(() => CS_0024_003C_003E8__locals76.CurTarget != ETarget.Charm));
				PhoneMsgModel instance = PhoneMsgModel.Instance;
				CS_0024_003C_003E8__locals76.CurPreviewDialogId = instance.CurrentUsingChatDialogId;
				CS_0024_003C_003E8__locals76.CurPreviewBgId = instance.CurrentUsingChatBgId;
				CS_0024_003C_003E8__locals76.CurPreviewThemeId = instance.CurrentUsingChatThemeId;
				CS_0024_003C_003E8__locals76.CurPreviewCharmId = instance.CurrentUsingChatCharmId;
				CS_0024_003C_003E8__locals76.BuildDialogItemDataList();
				CS_0024_003C_003E8__locals76.BuildBgItemDataList();
				CS_0024_003C_003E8__locals76.BuildThemeItemDataList();
				CS_0024_003C_003E8__locals76.BuildCharmItemDataList();
				if (CS_0024_003C_003E8__locals76.BgItemDataList.Count > 0)
				{
					((SettingViewLeftBgItemData)CS_0024_003C_003E8__locals76.BgItemDataList[0]).Data.IsSelected = true;
				}
				if (CS_0024_003C_003E8__locals76.DialogItemDataList.Count > 0)
				{
					((SettingViewLeftDialogItemData)CS_0024_003C_003E8__locals76.DialogItemDataList[0]).Data.IsSelected = true;
				}
				if (CS_0024_003C_003E8__locals76.ThemeItemDataList.Count > 0)
				{
					((SettingViewLeftThemeItemData)CS_0024_003C_003E8__locals76.ThemeItemDataList[0]).Data.IsSelected = true;
				}
				if (CS_0024_003C_003E8__locals76.CharmItemDataList.Count > 0)
				{
					((SettingViewLeftCharmItemData)CS_0024_003C_003E8__locals76.CharmItemDataList[0]).Data.IsSelected = true;
				}
				CS_0024_003C_003E8__locals76.CurSelectedDialogIndex = 0;
				CS_0024_003C_003E8__locals76.CurSelectedBgIndex = 0;
				CS_0024_003C_003E8__locals76.CurSelectedThemeIndex = 0;
				CS_0024_003C_003E8__locals76.CurSelectedCharmIndex = 0;
				Nullable chatBgConfig = PhoneMsgConfig.Instance.GetChatBgConfig(CS_0024_003C_003E8__locals76.CurPreviewBgId);
				if (chatBgConfig.HasValue)
				{
					UUITexture texture = CS_0024_003C_003E8__locals76.GetTexture(10);
					ChatBg value = chatBgConfig.Value;
					CS_0024_003C_003E8__locals76.SetTextureByPath(value.ChatBgPathBig, texture);
					PhoneSystemTopic? topicPanel = CS_0024_003C_003E8__locals76.TopicPanel;
					value = chatBgConfig.Value;
					topicPanel.SetChatBg(value.ChatBgPathBig);
				}
				CS_0024_003C_003E8__locals76.TopicPanel.RefreshThemeId(instance.CurrentUsingChatThemeId);
				if (CS_0024_003C_003E8__locals76.DialogItemDataList.Count > 0)
				{
					CS_0024_003C_003E8__locals76.LeftScrollView.RefreshByData(new MultiTemplateScrollViewRefreshContext(CS_0024_003C_003E8__locals76.DialogItemDataList));
				}
				if (!CS_0024_003C_003E8__locals76.HandleOpenParamJump())
				{
					((SettingViewLeftThemeItemData)CS_0024_003C_003E8__locals76.ThemeItemDataList[0]).Data.IsSelected = true;
					CS_0024_003C_003E8__locals76.CurSelectedThemeIndex = 0;
					CS_0024_003C_003E8__locals76.OnClickThemeTab((EToggleState)1);
				}
				CS_0024_003C_003E8__locals76.GetItem(7).SetUIActive(false);
				CS_0024_003C_003E8__locals76.GetItem(6).SetUIActive(false);
				CS_0024_003C_003E8__locals76.RefreshConfirmBtnOrGetLinkBtnShow();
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

	private ETarget? CurTarget;

	private MultiTemplateScrollView? LeftScrollView;

	private ButtonItem? ConfirmBtn;

	private GetLinkBtn? GetLinkBtn;

	private SettingPanelChatItem? LeftChatItem;

	private SettingPanelChatRightItem? RightChatItem;

	private PhoneSystemTopic? TopicPanel;

	private readonly List<IMultiTemplateGridData> DialogItemDataList = new List<IMultiTemplateGridData>();

	private readonly List<IMultiTemplateGridData> BgItemDataList = new List<IMultiTemplateGridData>();

	private readonly List<IMultiTemplateGridData> ThemeItemDataList = new List<IMultiTemplateGridData>();

	private readonly List<IMultiTemplateGridData> CharmItemDataList = new List<IMultiTemplateGridData>();

	private int CurPreviewDialogId;

	private int CurSelectedDialogIndex = -1;

	private int CurPreviewBgId;

	private int CurSelectedBgIndex = -1;

	private int CurPreviewThemeId;

	private int CurSelectedThemeIndex = -1;

	private int CurPreviewCharmId;

	private int CurSelectedCharmIndex = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIMultiTemplateScrollViewComponent)),
			(5, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUITexture)),
			(11, typeof(UUIText)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem)),
			(14, typeof(UUITexture)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIExtendToggle)),
			(21, typeof(UUIExtendToggle)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUITexture)),
			(27, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action<EToggleState>(OnClickDialogTab)),
			(3, new Action<EToggleState>(OnClickBgTab)),
			(20, new Action<EToggleState>(OnClickThemeTab)),
			(21, new Action<EToggleState>(OnClickCharmTab))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.PhoneMsgDialogBgThemeCharmUpdate, (Action)AfterDialogAndBgUpdate);
		RefreshRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.PhoneMsgDialogBgThemeCharmUpdate, (Action)AfterDialogAndBgUpdate);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhoneMsgChatShowChange, (Action)AfterChatShowChange);
		EventSystem.Instance.Add(EEventName.OnNameChange, (Action)OnNameChange);
		EventSystem.Instance.Add(EEventName.PhoneMsgDialogBgThemeCharmRedDotUpdate, (Action)RefreshRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgChatShowChange, (Action)AfterChatShowChange);
		EventSystem.Instance.Remove(EEventName.OnNameChange, (Action)OnNameChange);
		EventSystem.Instance.Remove(EEventName.PhoneMsgDialogBgThemeCharmRedDotUpdate, (Action)RefreshRedDot);
	}

	protected override void OnBeforeShow()
	{
		BuildDialogItemDataList();
		BuildBgItemDataList();
		BuildThemeItemDataList();
		BuildCharmItemDataList();
		RefreshDataAndScrollView(isNeedRefreshSelect: false);
		RefreshConfirmBtnOrGetLinkBtnShow();
		RefreshRedDot();
	}

	private void OnNameChange()
	{
		RightChatItem.OnNameChange();
		TopicPanel.RightChatItem.OnNameChange();
	}

	private void AfterChatShowChange()
	{
		BuildDialogItemDataList();
		BuildBgItemDataList();
		BuildCharmItemDataList();
		BuildThemeItemDataList();
		RefreshDataAndScrollView();
		RefreshConfirmBtnOrGetLinkBtnShow();
	}

	private void AfterDialogAndBgUpdate()
	{
		BuildDialogItemDataList();
		BuildBgItemDataList();
		BuildThemeItemDataList();
		BuildCharmItemDataList();
		RefreshDataAndScrollView(isNeedRefreshSelect: false);
		RefreshConfirmBtnOrGetLinkBtnShow();
	}

	private void RefreshRedDot()
	{
		List<IMultiTemplateGridData> dialogItemDataList = DialogItemDataList;
		bool uIActive = false;
		foreach (IMultiTemplateGridData item in dialogItemDataList)
		{
			if (item is SettingViewLeftDialogItemData settingViewLeftDialogItemData && settingViewLeftDialogItemData.Data.IsHasRedDot())
			{
				uIActive = true;
				break;
			}
		}
		GetItem(18).SetUIActive(uIActive);
		List<IMultiTemplateGridData> bgItemDataList = BgItemDataList;
		bool uIActive2 = false;
		foreach (IMultiTemplateGridData item2 in bgItemDataList)
		{
			if (item2 is SettingViewLeftBgItemData settingViewLeftBgItemData && settingViewLeftBgItemData.Data.IsHasRedDot())
			{
				uIActive2 = true;
				break;
			}
		}
		GetItem(19).SetUIActive(uIActive2);
		List<IMultiTemplateGridData> themeItemDataList = ThemeItemDataList;
		bool uIActive3 = false;
		foreach (IMultiTemplateGridData item3 in themeItemDataList)
		{
			if (item3 is SettingViewLeftThemeItemData settingViewLeftThemeItemData && settingViewLeftThemeItemData.Data.IsHasRedDot())
			{
				uIActive3 = true;
				break;
			}
		}
		GetItem(22).SetUIActive(uIActive3);
		List<IMultiTemplateGridData> charmItemDataList = CharmItemDataList;
		bool uIActive4 = false;
		foreach (IMultiTemplateGridData item4 in charmItemDataList)
		{
			if (item4 is SettingViewLeftCharmItemData settingViewLeftCharmItemData && settingViewLeftCharmItemData.Data.IsHasRedDot())
			{
				uIActive4 = true;
				break;
			}
		}
		GetItem(23).SetUIActive(uIActive4);
	}

	private void OnClickDialogTab(EToggleState toggleState)
	{
		if (CurTarget != ETarget.Dialog)
		{
			SwitchTarget(ETarget.Dialog);
		}
	}

	private void OnClickBgTab(EToggleState toggleState)
	{
		if (CurTarget != ETarget.Bg)
		{
			SwitchTarget(ETarget.Bg);
		}
	}

	private void OnClickThemeTab(EToggleState toggleState)
	{
		if (CurTarget != ETarget.Theme)
		{
			SwitchTarget(ETarget.Theme);
		}
	}

	private void OnClickCharmTab(EToggleState toggleState)
	{
		if (CurTarget != ETarget.Charm)
		{
			SwitchTarget(ETarget.Charm);
		}
	}

	private void RefreshDataAndScrollView(bool isNeedRefreshSelect = true)
	{
		if (!CurTarget.HasValue)
		{
			return;
		}
		switch (CurTarget.Value)
		{
		case ETarget.Dialog:
		{
			if (DialogItemDataList.Count > 0)
			{
				for (int k = 0; k < DialogItemDataList.Count; k++)
				{
					((SettingViewLeftDialogItemData)DialogItemDataList[k]).Data.IsSelected = false;
				}
				if (isNeedRefreshSelect)
				{
					((SettingViewLeftDialogItemData)DialogItemDataList[0]).Data.IsSelected = true;
					CurSelectedDialogIndex = 0;
				}
				else
				{
					for (int l = 0; l < DialogItemDataList.Count; l++)
					{
						SettingViewLeftDialogItemData settingViewLeftDialogItemData = (SettingViewLeftDialogItemData)DialogItemDataList[l];
						if (settingViewLeftDialogItemData.GetDialogId() == CurPreviewDialogId)
						{
							settingViewLeftDialogItemData.Data.IsSelected = true;
							CurSelectedDialogIndex = l;
							break;
						}
					}
				}
			}
			MultiTemplateScrollViewRefreshContext context2 = new MultiTemplateScrollViewRefreshContext(DialogItemDataList);
			LeftScrollView.RefreshByData(context2);
			break;
		}
		case ETarget.Bg:
		{
			if (BgItemDataList.Count > 0)
			{
				for (int m = 0; m < BgItemDataList.Count; m++)
				{
					((SettingViewLeftBgItemData)BgItemDataList[m]).Data.IsSelected = false;
				}
				if (isNeedRefreshSelect)
				{
					((SettingViewLeftBgItemData)BgItemDataList[0]).Data.IsSelected = true;
					CurSelectedBgIndex = 0;
				}
				else
				{
					for (int n = 0; n < BgItemDataList.Count; n++)
					{
						SettingViewLeftBgItemData settingViewLeftBgItemData = (SettingViewLeftBgItemData)BgItemDataList[n];
						if (settingViewLeftBgItemData.GetBgId() == CurPreviewBgId)
						{
							settingViewLeftBgItemData.Data.IsSelected = true;
							CurSelectedBgIndex = n;
							break;
						}
					}
				}
			}
			MultiTemplateScrollViewRefreshContext context3 = new MultiTemplateScrollViewRefreshContext(BgItemDataList);
			LeftScrollView.RefreshByData(context3);
			break;
		}
		case ETarget.Theme:
		{
			if (ThemeItemDataList.Count > 0)
			{
				for (int num = 0; num < ThemeItemDataList.Count; num++)
				{
					((SettingViewLeftThemeItemData)ThemeItemDataList[num]).Data.IsSelected = false;
				}
				if (isNeedRefreshSelect)
				{
					((SettingViewLeftThemeItemData)ThemeItemDataList[0]).Data.IsSelected = true;
					CurSelectedThemeIndex = 0;
				}
				else
				{
					for (int num2 = 0; num2 < ThemeItemDataList.Count; num2++)
					{
						SettingViewLeftThemeItemData settingViewLeftThemeItemData = (SettingViewLeftThemeItemData)ThemeItemDataList[num2];
						if (settingViewLeftThemeItemData.GetThemeId() == CurPreviewThemeId)
						{
							settingViewLeftThemeItemData.Data.IsSelected = true;
							CurSelectedThemeIndex = num2;
							break;
						}
					}
				}
			}
			MultiTemplateScrollViewRefreshContext context4 = new MultiTemplateScrollViewRefreshContext(ThemeItemDataList);
			LeftScrollView.RefreshByData(context4);
			break;
		}
		case ETarget.Charm:
		{
			if (CharmItemDataList.Count > 0)
			{
				for (int i = 0; i < CharmItemDataList.Count; i++)
				{
					((SettingViewLeftCharmItemData)CharmItemDataList[i]).Data.IsSelected = false;
				}
				if (isNeedRefreshSelect)
				{
					((SettingViewLeftCharmItemData)CharmItemDataList[0]).Data.IsSelected = true;
					CurSelectedCharmIndex = 0;
				}
				else
				{
					for (int j = 0; j < CharmItemDataList.Count; j++)
					{
						SettingViewLeftCharmItemData settingViewLeftCharmItemData = (SettingViewLeftCharmItemData)CharmItemDataList[j];
						if (settingViewLeftCharmItemData.GetCharmId() == CurPreviewCharmId)
						{
							settingViewLeftCharmItemData.Data.IsSelected = true;
							CurSelectedCharmIndex = j;
							break;
						}
					}
				}
			}
			MultiTemplateScrollViewRefreshContext context = new MultiTemplateScrollViewRefreshContext(CharmItemDataList);
			LeftScrollView.RefreshByData(context);
			break;
		}
		}
		LeftChatItem.RefreshSpeakerNameTextColor(CurPreviewBgId);
		RightChatItem.RefreshSpeakerNameTextColor(CurPreviewBgId);
		TopicPanel.LeftChatItem.RefreshSpeakerNameTextColor(CurPreviewBgId);
		TopicPanel.RightChatItem.RefreshSpeakerNameTextColor(CurPreviewBgId);
	}

	private void SwitchTarget(ETarget target)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(2);
		UUIExtendToggle extendToggle2 = GetExtendToggle(3);
		UUIExtendToggle extendToggle3 = GetExtendToggle(20);
		UUIExtendToggle extendToggle4 = GetExtendToggle(21);
		switch (target)
		{
		case ETarget.Dialog:
		{
			GetItem(24).SetUIActive(true);
			GetItem(25).SetUIActive(false);
			MultiTemplateScrollViewRefreshContext context4 = new MultiTemplateScrollViewRefreshContext(DialogItemDataList);
			LeftScrollView.RefreshByData(context4);
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
			CurTarget = ETarget.Dialog;
			extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			extendToggle3.SetToggleState((EToggleState)0, false, false, false);
			extendToggle4.SetToggleState((EToggleState)0, false, false, false);
			RefreshDialog();
			break;
		}
		case ETarget.Bg:
		{
			GetItem(24).SetUIActive(true);
			GetItem(25).SetUIActive(false);
			MultiTemplateScrollViewRefreshContext context3 = new MultiTemplateScrollViewRefreshContext(BgItemDataList);
			LeftScrollView.RefreshByData(context3);
			extendToggle2.SetToggleState((EToggleState)1, false, false, false);
			CurTarget = ETarget.Bg;
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
			extendToggle3.SetToggleState((EToggleState)0, false, false, false);
			extendToggle4.SetToggleState((EToggleState)0, false, false, false);
			RefreshBg();
			break;
		}
		case ETarget.Theme:
		{
			GetItem(24).SetUIActive(false);
			GetItem(25).SetUIActive(true);
			MultiTemplateScrollViewRefreshContext context2 = new MultiTemplateScrollViewRefreshContext(ThemeItemDataList);
			LeftScrollView.RefreshByData(context2);
			extendToggle3.SetToggleState((EToggleState)1, false, false, false);
			CurTarget = ETarget.Theme;
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
			extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			extendToggle4.SetToggleState((EToggleState)0, false, false, false);
			RefreshTheme();
			break;
		}
		case ETarget.Charm:
		{
			GetItem(24).SetUIActive(false);
			GetItem(25).SetUIActive(true);
			MultiTemplateScrollViewRefreshContext context = new MultiTemplateScrollViewRefreshContext(CharmItemDataList);
			LeftScrollView.RefreshByData(context);
			extendToggle4.SetToggleState((EToggleState)1, false, false, false);
			CurTarget = ETarget.Charm;
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
			extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			extendToggle3.SetToggleState((EToggleState)0, false, false, false);
			RefreshCharm();
			break;
		}
		}
		RefreshConfirmBtnOrGetLinkBtnShow();
	}

	private void BuildDialogItemDataList()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		DialogItemDataList.Clear();
		IReadOnlyList<ChatDialog> allChatDialogConfigList = PhoneMsgConfig.Instance.GetAllChatDialogConfigList();
		if (allChatDialogConfigList == null)
		{
			return;
		}
		List<SettingViewLeftDialogItemData> list = new List<SettingViewLeftDialogItemData>();
		List<SettingViewLeftDialogItemData> list2 = new List<SettingViewLeftDialogItemData>();
		int count = allChatDialogConfigList.Count;
		for (int i = 0; i < count; i++)
		{
			ChatDialog val = allChatDialogConfigList[i];
			PhoneMsgDialogItemData phoneMsgDialogItemData = new PhoneMsgDialogItemData();
			phoneMsgDialogItemData.DialogId = val.Id;
			phoneMsgDialogItemData.IsUnlocked = PhoneMsgModel.Instance.IsChatDialogUnlocked(val.Id);
			phoneMsgDialogItemData.IsUsing = PhoneMsgModel.Instance.CurrentUsingChatDialogId == val.Id;
			phoneMsgDialogItemData.IsSelected = val.Id == CurPreviewDialogId;
			SettingViewLeftDialogItemData settingViewLeftDialogItemData = new SettingViewLeftDialogItemData(phoneMsgDialogItemData);
			settingViewLeftDialogItemData.OnToggleCallBack = DialogItemToggleClick;
			if (phoneMsgDialogItemData.IsUsing)
			{
				DialogItemDataList.Add(settingViewLeftDialogItemData);
			}
			else if (phoneMsgDialogItemData.IsUnlocked)
			{
				list.Add(settingViewLeftDialogItemData);
			}
			else
			{
				list2.Add(settingViewLeftDialogItemData);
			}
		}
		SortItemDataListBySortId(list);
		SortItemDataListBySortId(list2);
		DialogItemDataList.AddRange(list);
		DialogItemDataList.AddRange(list2);
		CurSelectedDialogIndex = FindDialogIndexById(CurPreviewDialogId);
	}

	private void BuildBgItemDataList()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		BgItemDataList.Clear();
		IReadOnlyList<ChatBg> allChatBgConfigList = PhoneMsgConfig.Instance.GetAllChatBgConfigList();
		if (allChatBgConfigList == null)
		{
			return;
		}
		List<SettingViewLeftBgItemData> list = new List<SettingViewLeftBgItemData>();
		List<SettingViewLeftBgItemData> list2 = new List<SettingViewLeftBgItemData>();
		int count = allChatBgConfigList.Count;
		for (int i = 0; i < count; i++)
		{
			ChatBg val = allChatBgConfigList[i];
			PhoneMsgBgItemData phoneMsgBgItemData = new PhoneMsgBgItemData();
			phoneMsgBgItemData.BgId = val.Id;
			phoneMsgBgItemData.IsUnlocked = PhoneMsgModel.Instance.IsChatBgUnlocked(val.Id);
			phoneMsgBgItemData.IsUsing = PhoneMsgModel.Instance.CurrentUsingChatBgId == val.Id;
			phoneMsgBgItemData.IsSelected = val.Id == CurPreviewBgId;
			SettingViewLeftBgItemData settingViewLeftBgItemData = new SettingViewLeftBgItemData(phoneMsgBgItemData);
			settingViewLeftBgItemData.OnToggleCallBack = BgItemToggleClick;
			if (phoneMsgBgItemData.IsUsing)
			{
				BgItemDataList.Add(settingViewLeftBgItemData);
			}
			else if (phoneMsgBgItemData.IsUnlocked)
			{
				list.Add(settingViewLeftBgItemData);
			}
			else
			{
				list2.Add(settingViewLeftBgItemData);
			}
		}
		SortItemDataListBySortId(list);
		SortItemDataListBySortId(list2);
		BgItemDataList.AddRange(list);
		BgItemDataList.AddRange(list2);
		CurSelectedBgIndex = FindBgIndexById(CurPreviewBgId);
	}

	private void BuildThemeItemDataList()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		ThemeItemDataList.Clear();
		IReadOnlyList<ChatTheme> allChatThemeConfigList = PhoneMsgConfig.Instance.GetAllChatThemeConfigList();
		if (allChatThemeConfigList == null)
		{
			return;
		}
		List<SettingViewLeftThemeItemData> list = new List<SettingViewLeftThemeItemData>();
		List<SettingViewLeftThemeItemData> list2 = new List<SettingViewLeftThemeItemData>();
		int count = allChatThemeConfigList.Count;
		for (int i = 0; i < count; i++)
		{
			ChatTheme val = allChatThemeConfigList[i];
			PhoneMsgThemeItemData phoneMsgThemeItemData = new PhoneMsgThemeItemData();
			phoneMsgThemeItemData.ThemeId = val.Id;
			phoneMsgThemeItemData.IsUnlocked = PhoneMsgModel.Instance.IsChatThemeUnlocked(val.Id);
			phoneMsgThemeItemData.IsUsing = PhoneMsgModel.Instance.CurrentUsingChatThemeId == val.Id;
			phoneMsgThemeItemData.IsSelected = val.Id == CurPreviewThemeId;
			SettingViewLeftThemeItemData settingViewLeftThemeItemData = new SettingViewLeftThemeItemData(phoneMsgThemeItemData);
			settingViewLeftThemeItemData.OnToggleCallBack = ThemeItemToggleClick;
			if (phoneMsgThemeItemData.IsUsing)
			{
				ThemeItemDataList.Add(settingViewLeftThemeItemData);
			}
			else if (phoneMsgThemeItemData.IsUnlocked)
			{
				list.Add(settingViewLeftThemeItemData);
			}
			else
			{
				list2.Add(settingViewLeftThemeItemData);
			}
		}
		SortItemDataListBySortId(list);
		SortItemDataListBySortId(list2);
		ThemeItemDataList.AddRange(list);
		ThemeItemDataList.AddRange(list2);
		CurSelectedThemeIndex = FindThemeIndexById(CurPreviewThemeId);
	}

	private void BuildCharmItemDataList()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		CharmItemDataList.Clear();
		IReadOnlyList<ChatCharm> allChatCharmConfigList = PhoneMsgConfig.Instance.GetAllChatCharmConfigList();
		if (allChatCharmConfigList == null)
		{
			return;
		}
		List<SettingViewLeftCharmItemData> list = new List<SettingViewLeftCharmItemData>();
		List<SettingViewLeftCharmItemData> list2 = new List<SettingViewLeftCharmItemData>();
		int count = allChatCharmConfigList.Count;
		for (int i = 0; i < count; i++)
		{
			ChatCharm val = allChatCharmConfigList[i];
			PhoneMsgCharmItemData phoneMsgCharmItemData = new PhoneMsgCharmItemData();
			phoneMsgCharmItemData.CharmId = val.Id;
			phoneMsgCharmItemData.IsUnlocked = PhoneMsgModel.Instance.IsChatCharmUnlocked(val.Id);
			phoneMsgCharmItemData.IsUsing = PhoneMsgModel.Instance.CurrentUsingChatCharmId == val.Id;
			phoneMsgCharmItemData.IsSelected = val.Id == CurPreviewCharmId;
			SettingViewLeftCharmItemData settingViewLeftCharmItemData = new SettingViewLeftCharmItemData(phoneMsgCharmItemData);
			settingViewLeftCharmItemData.OnToggleCallBack = CharmItemToggleClick;
			if (phoneMsgCharmItemData.IsUsing)
			{
				CharmItemDataList.Add(settingViewLeftCharmItemData);
			}
			else if (phoneMsgCharmItemData.IsUnlocked)
			{
				list.Add(settingViewLeftCharmItemData);
			}
			else
			{
				list2.Add(settingViewLeftCharmItemData);
			}
		}
		SortItemDataListBySortId(list);
		SortItemDataListBySortId(list2);
		CharmItemDataList.AddRange(list);
		CharmItemDataList.AddRange(list2);
		CurSelectedCharmIndex = FindCharmIndexById(CurPreviewCharmId);
	}

	private void SortItemDataListBySortId<T>(List<T> list) where T : IMultiTemplateGridData
	{
		list.Sort((T a, T b) =>
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			int num = 0;
			int num2 = 0;
			ChatDialog valueOrDefault;
			ChatBg valueOrDefault2;
			ChatTheme valueOrDefault3;
			ChatCharm valueOrDefault4;
			if (a.Data is PhoneMsgDialogItemData phoneMsgDialogItemData)
			{
				Nullable chatDialogConfig = PhoneMsgConfig.Instance.GetChatDialogConfig(phoneMsgDialogItemData.DialogId);
				int num3;
				if (!chatDialogConfig.HasValue)
				{
					num3 = 0;
				}
				else
				{
					valueOrDefault = chatDialogConfig.GetValueOrDefault();
					num3 = valueOrDefault.SortId;
				}
				num = num3;
			}
			else if (a.Data is PhoneMsgBgItemData phoneMsgBgItemData)
			{
				Nullable chatBgConfig = PhoneMsgConfig.Instance.GetChatBgConfig(phoneMsgBgItemData.BgId);
				int num4;
				if (!chatBgConfig.HasValue)
				{
					num4 = 0;
				}
				else
				{
					valueOrDefault2 = chatBgConfig.GetValueOrDefault();
					num4 = valueOrDefault2.SortId;
				}
				num = num4;
			}
			else if (a.Data is PhoneMsgThemeItemData phoneMsgThemeItemData)
			{
				Nullable chatThemeConfig = PhoneMsgConfig.Instance.GetChatThemeConfig(phoneMsgThemeItemData.ThemeId);
				int num5;
				if (!chatThemeConfig.HasValue)
				{
					num5 = 0;
				}
				else
				{
					valueOrDefault3 = chatThemeConfig.GetValueOrDefault();
					num5 = valueOrDefault3.SortId;
				}
				num = num5;
			}
			else if (a.Data is PhoneMsgCharmItemData phoneMsgCharmItemData)
			{
				Nullable chatCharmConfig = PhoneMsgConfig.Instance.GetChatCharmConfig(phoneMsgCharmItemData.CharmId);
				int num6;
				if (!chatCharmConfig.HasValue)
				{
					num6 = 0;
				}
				else
				{
					valueOrDefault4 = chatCharmConfig.GetValueOrDefault();
					num6 = valueOrDefault4.SortId;
				}
				num = num6;
			}
			if (b.Data is PhoneMsgDialogItemData phoneMsgDialogItemData2)
			{
				Nullable chatDialogConfig2 = PhoneMsgConfig.Instance.GetChatDialogConfig(phoneMsgDialogItemData2.DialogId);
				int num7;
				if (!chatDialogConfig2.HasValue)
				{
					num7 = 0;
				}
				else
				{
					valueOrDefault = chatDialogConfig2.GetValueOrDefault();
					num7 = valueOrDefault.SortId;
				}
				num2 = num7;
			}
			else if (b.Data is PhoneMsgBgItemData phoneMsgBgItemData2)
			{
				Nullable chatBgConfig2 = PhoneMsgConfig.Instance.GetChatBgConfig(phoneMsgBgItemData2.BgId);
				int num8;
				if (!chatBgConfig2.HasValue)
				{
					num8 = 0;
				}
				else
				{
					valueOrDefault2 = chatBgConfig2.GetValueOrDefault();
					num8 = valueOrDefault2.SortId;
				}
				num2 = num8;
			}
			else if (b.Data is PhoneMsgThemeItemData phoneMsgThemeItemData2)
			{
				Nullable chatThemeConfig2 = PhoneMsgConfig.Instance.GetChatThemeConfig(phoneMsgThemeItemData2.ThemeId);
				int num9;
				if (!chatThemeConfig2.HasValue)
				{
					num9 = 0;
				}
				else
				{
					valueOrDefault3 = chatThemeConfig2.GetValueOrDefault();
					num9 = valueOrDefault3.SortId;
				}
				num2 = num9;
			}
			else if (b.Data is PhoneMsgCharmItemData phoneMsgCharmItemData2)
			{
				Nullable chatCharmConfig2 = PhoneMsgConfig.Instance.GetChatCharmConfig(phoneMsgCharmItemData2.CharmId);
				int num10;
				if (!chatCharmConfig2.HasValue)
				{
					num10 = 0;
				}
				else
				{
					valueOrDefault4 = chatCharmConfig2.GetValueOrDefault();
					num10 = valueOrDefault4.SortId;
				}
				num2 = num10;
			}
			return num2 - num;
		});
	}

	private void RefreshDialog()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatDialogConfig = PhoneMsgConfig.Instance.GetChatDialogConfig(CurPreviewDialogId);
		if (chatDialogConfig.HasValue)
		{
			RightChatItem.RefreshDialog(CurPreviewDialogId);
			TopicPanel.RightChatItem.RefreshDialog(CurPreviewDialogId);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(9);
			ChatDialog value = chatDialogConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(11);
			value = chatDialogConfig.Value;
			instance2.SetLocalTextNew(text2, value.Desc);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(12);
			value = chatDialogConfig.Value;
			instance3.SetLocalTextNew(text3, value.GetWay);
		}
	}

	private void RefreshBg()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatBgConfig = PhoneMsgConfig.Instance.GetChatBgConfig(CurPreviewBgId);
		if (chatBgConfig.HasValue)
		{
			UUITexture texture = GetTexture(10);
			ChatBg value = chatBgConfig.Value;
			SetTextureByPath(value.ChatBgPathBig, texture);
			PhoneSystemTopic? topicPanel = TopicPanel;
			value = chatBgConfig.Value;
			topicPanel.SetChatBg(value.ChatBgPathBig);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(9);
			value = chatBgConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(11);
			value = chatBgConfig.Value;
			instance2.SetLocalTextNew(text2, value.Desc);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(12);
			value = chatBgConfig.Value;
			instance3.SetLocalTextNew(text3, value.GetWay);
			LeftChatItem.RefreshSpeakerNameTextColor(CurPreviewBgId);
			RightChatItem.RefreshSpeakerNameTextColor(CurPreviewBgId);
			TopicPanel.LeftChatItem.RefreshSpeakerNameTextColor(CurPreviewBgId);
			TopicPanel.RightChatItem.RefreshSpeakerNameTextColor(CurPreviewBgId);
		}
	}

	private void RefreshTheme()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatThemeConfig = PhoneMsgConfig.Instance.GetChatThemeConfig(CurPreviewThemeId);
		if (chatThemeConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(9);
			ChatTheme value = chatThemeConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(11);
			value = chatThemeConfig.Value;
			instance2.SetLocalTextNew(text2, value.Desc);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(12);
			value = chatThemeConfig.Value;
			instance3.SetLocalTextNew(text3, value.GetWay);
			TopicPanel.RefreshThemeId(CurPreviewThemeId);
			bool flag = PhoneMsgModel.Instance.IsDefaultTheme(CurPreviewThemeId);
			UUITexture? texture = GetTexture(26);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(flag);
			}
			UUITexture? texture2 = GetTexture(27);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(!flag);
			}
		}
	}

	private void RefreshCharm()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatCharmConfig = PhoneMsgConfig.Instance.GetChatCharmConfig(CurPreviewCharmId);
		if (chatCharmConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(9);
			ChatCharm value = chatCharmConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(11);
			value = chatCharmConfig.Value;
			instance2.SetLocalTextNew(text2, value.Desc);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(12);
			value = chatCharmConfig.Value;
			instance3.SetLocalTextNew(text3, value.GetWay);
			TopicPanel.SetSpineByCharmId(CurPreviewCharmId);
		}
	}

	private void RefreshConfirmBtnOrGetLinkBtnShow()
	{
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		bool enableClick = false;
		bool flag2 = false;
		object obj = null;
		PhoneMsgModel instance = PhoneMsgModel.Instance;
		if (!CurTarget.HasValue)
		{
			return;
		}
		switch (CurTarget.Value)
		{
		case ETarget.Dialog:
			flag = instance.IsChatDialogUnlocked(CurPreviewDialogId);
			obj = PhoneMsgConfig.Instance.GetChatDialogConfig(CurPreviewDialogId);
			enableClick = flag && instance.CurrentUsingChatDialogId != CurPreviewDialogId;
			flag2 = instance.CurrentUsingChatDialogId == CurPreviewDialogId;
			break;
		case ETarget.Bg:
			flag = instance.IsChatBgUnlocked(CurPreviewBgId);
			obj = PhoneMsgConfig.Instance.GetChatBgConfig(CurPreviewBgId);
			enableClick = flag && instance.CurrentUsingChatBgId != CurPreviewBgId;
			flag2 = instance.CurrentUsingChatBgId == CurPreviewBgId;
			break;
		case ETarget.Theme:
			flag = instance.IsChatThemeUnlocked(CurPreviewThemeId);
			obj = PhoneMsgConfig.Instance.GetChatThemeConfig(CurPreviewThemeId);
			enableClick = flag && instance.CurrentUsingChatThemeId != CurPreviewThemeId;
			flag2 = instance.CurrentUsingChatThemeId == CurPreviewThemeId;
			break;
		case ETarget.Charm:
			flag = instance.IsChatCharmUnlocked(CurPreviewCharmId);
			obj = PhoneMsgConfig.Instance.GetChatCharmConfig(CurPreviewCharmId);
			enableClick = flag && instance.CurrentUsingChatCharmId != CurPreviewCharmId;
			flag2 = instance.CurrentUsingChatCharmId == CurPreviewCharmId;
			break;
		}
		if (obj == null)
		{
			return;
		}
		bool flag3 = false;
		if (obj is ChatDialog val)
		{
			flag3 = val.ItemAccessLength > 0;
		}
		else if (obj is ChatBg val2)
		{
			flag3 = val2.ItemAccessLength > 0;
		}
		else if (obj is ChatTheme val3)
		{
			flag3 = val3.ItemAccessLength > 0;
		}
		else if (obj is ChatCharm val4)
		{
			flag3 = val4.ItemAccessLength > 0;
		}
		GetItem(8).SetUIActive(false);
		GetItem(15).SetUIActive(false);
		if (flag || !flag3)
		{
			GetItem(8).SetUIActive(true);
			ConfirmBtn.SetEnableClick(enableClick);
			string textId = (flag2 ? "Text_InUse_Text" : "ChatBubble_SettingUse");
			ConfirmBtn.SetLocalTextNew(textId);
			return;
		}
		GetItem(15).SetUIActive(true);
		if (obj is ChatDialog val5)
		{
			GetLinkBtn.RefreshByGetWayId(val5.ItemAccess(0));
		}
		else if (obj is ChatBg val6)
		{
			GetLinkBtn.RefreshByGetWayId(val6.ItemAccess(0));
		}
		else if (obj is ChatTheme val7)
		{
			GetLinkBtn.RefreshByGetWayId(val7.ItemAccess(0));
		}
		else if (obj is ChatCharm val8)
		{
			GetLinkBtn.RefreshByGetWayId(val8.ItemAccess(0));
		}
	}

	private void DialogItemToggleClick(int gridIndex, PhoneMsgDialogItemData newDialogData)
	{
		if (CurSelectedDialogIndex >= 0)
		{
			int curSelectedDialogIndex = CurSelectedDialogIndex;
			((PhoneMsgDialogItemData)DialogItemDataList[curSelectedDialogIndex].Data).IsSelected = false;
			(LeftScrollView.GetProxyByGridIndex(curSelectedDialogIndex) as PhoneMsgDialogItem)?.SetToggleState(state: false);
		}
		CurSelectedDialogIndex = gridIndex;
		CurPreviewDialogId = newDialogData.DialogId;
		newDialogData.IsSelected = true;
		(LeftScrollView.GetProxyByGridIndex(gridIndex) as PhoneMsgDialogItem)?.SetToggleState(state: true);
		RefreshConfirmBtnOrGetLinkBtnShow();
		RefreshDialog();
	}

	private void BgItemToggleClick(int gridIndex, PhoneMsgBgItemData newBgData)
	{
		if (CurSelectedBgIndex >= 0)
		{
			int curSelectedBgIndex = CurSelectedBgIndex;
			((PhoneMsgBgItemData)BgItemDataList[curSelectedBgIndex].Data).IsSelected = false;
			(LeftScrollView.GetProxyByGridIndex(curSelectedBgIndex) as PhoneMsgBgItem)?.SetToggleState(state: false);
		}
		CurSelectedBgIndex = gridIndex;
		CurPreviewBgId = newBgData.BgId;
		newBgData.IsSelected = true;
		(LeftScrollView.GetProxyByGridIndex(gridIndex) as PhoneMsgBgItem)?.SetToggleState(state: true);
		RefreshConfirmBtnOrGetLinkBtnShow();
		RefreshBg();
	}

	private void ThemeItemToggleClick(int gridIndex, PhoneMsgThemeItemData newThemeData)
	{
		if (CurSelectedThemeIndex >= 0)
		{
			int curSelectedThemeIndex = CurSelectedThemeIndex;
			((PhoneMsgThemeItemData)ThemeItemDataList[curSelectedThemeIndex].Data).IsSelected = false;
			(LeftScrollView.GetProxyByGridIndex(curSelectedThemeIndex) as PhoneMsgThemeItem)?.SetToggleState(state: false);
		}
		CurSelectedThemeIndex = gridIndex;
		CurPreviewThemeId = newThemeData.ThemeId;
		newThemeData.IsSelected = true;
		(LeftScrollView.GetProxyByGridIndex(gridIndex) as PhoneMsgThemeItem)?.SetToggleState(state: true);
		RefreshConfirmBtnOrGetLinkBtnShow();
		RefreshTheme();
	}

	private void CharmItemToggleClick(int gridIndex, PhoneMsgCharmItemData newCharmData)
	{
		if (CurSelectedCharmIndex >= 0)
		{
			int curSelectedCharmIndex = CurSelectedCharmIndex;
			((PhoneMsgCharmItemData)CharmItemDataList[curSelectedCharmIndex].Data).IsSelected = false;
			(LeftScrollView.GetProxyByGridIndex(curSelectedCharmIndex) as PhoneMsgCharmItem)?.SetToggleState(state: false);
		}
		CurSelectedCharmIndex = gridIndex;
		CurPreviewCharmId = newCharmData.CharmId;
		newCharmData.IsSelected = true;
		(LeftScrollView.GetProxyByGridIndex(gridIndex) as PhoneMsgCharmItem)?.SetToggleState(state: true);
		RefreshConfirmBtnOrGetLinkBtnShow();
		RefreshCharm();
	}

	private void OnBtnConfirmClick(int _)
	{
		PhoneMsgModel instance = PhoneMsgModel.Instance;
		int chatDialogId = instance.CurrentUsingChatDialogId;
		int chatBgId = instance.CurrentUsingChatBgId;
		int chatThemeId = instance.CurrentUsingChatThemeId;
		int chatCharmId = instance.CurrentUsingChatCharmId;
		switch (CurTarget)
		{
		case ETarget.Dialog:
			chatDialogId = CurPreviewDialogId;
			instance.RemoveChatShowRedDotById(CurPreviewDialogId);
			(LeftScrollView.GetProxyByGridIndex(CurSelectedDialogIndex) as PhoneMsgDialogItem)?.HideRedDot();
			break;
		case ETarget.Bg:
			chatBgId = CurPreviewBgId;
			instance.RemoveChatShowRedDotById(CurPreviewBgId);
			(LeftScrollView.GetProxyByGridIndex(CurSelectedBgIndex) as PhoneMsgBgItem)?.HideRedDot();
			break;
		case ETarget.Theme:
			chatThemeId = CurPreviewThemeId;
			instance.RemoveChatShowRedDotById(CurPreviewThemeId);
			(LeftScrollView.GetProxyByGridIndex(CurSelectedThemeIndex) as PhoneMsgThemeItem)?.HideRedDot();
			break;
		case ETarget.Charm:
			chatCharmId = CurPreviewCharmId;
			instance.RemoveChatShowRedDotById(CurPreviewCharmId);
			(LeftScrollView.GetProxyByGridIndex(CurSelectedCharmIndex) as PhoneMsgCharmItem)?.HideRedDot();
			break;
		}
		ETarget? curTarget = CurTarget;
		if (curTarget.HasValue)
		{
			switch (curTarget.GetValueOrDefault())
			{
			case ETarget.Dialog:
			case ETarget.Bg:
				PhoneMsgController.Instance.SendChangeChatDialogAndBgRequest(chatDialogId, chatBgId);
				break;
			case ETarget.Theme:
				PhoneMsgController.Instance.SendChangeChatThemeRequest(chatThemeId);
				break;
			case ETarget.Charm:
				PhoneMsgController.Instance.SendChangeChatCharmRequest(chatCharmId);
				break;
			}
		}
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private bool HandleOpenParamJump()
	{
		if (OpenParam == null)
		{
			return false;
		}
		return JumpToTargetById(Convert.ToInt32(OpenParam));
	}

	public bool JumpToTargetById(int targetId)
	{
		if (targetId <= 0)
		{
			return false;
		}
		if (PhoneMsgConfig.Instance.GetChatDialogConfig(targetId).HasValue)
		{
			int num = FindDialogIndexById(targetId);
			if (num >= 0)
			{
				SwitchToDialogTabAndSelect(num);
				return true;
			}
		}
		if (PhoneMsgConfig.Instance.GetChatBgConfig(targetId).HasValue)
		{
			int num2 = FindBgIndexById(targetId);
			if (num2 >= 0)
			{
				SwitchToBgTabAndSelect(num2);
				return true;
			}
		}
		if (PhoneMsgConfig.Instance.GetChatThemeConfig(targetId).HasValue)
		{
			int num3 = FindThemeIndexById(targetId);
			if (num3 >= 0)
			{
				SwitchToThemeTabAndSelect(num3);
				return true;
			}
		}
		if (PhoneMsgConfig.Instance.GetChatCharmConfig(targetId).HasValue)
		{
			int num4 = FindCharmIndexById(targetId);
			if (num4 >= 0)
			{
				SwitchToCharmTabAndSelect(num4);
				return true;
			}
		}
		return false;
	}

	private int FindDialogIndexById(int dialogId)
	{
		for (int i = 0; i < DialogItemDataList.Count; i++)
		{
			if (((SettingViewLeftDialogItemData)DialogItemDataList[i]).GetDialogId() == dialogId)
			{
				return i;
			}
		}
		return -1;
	}

	private int FindBgIndexById(int bgId)
	{
		for (int i = 0; i < BgItemDataList.Count; i++)
		{
			if (((SettingViewLeftBgItemData)BgItemDataList[i]).GetBgId() == bgId)
			{
				return i;
			}
		}
		return -1;
	}

	private int FindThemeIndexById(int themeId)
	{
		for (int i = 0; i < ThemeItemDataList.Count; i++)
		{
			if (((SettingViewLeftThemeItemData)ThemeItemDataList[i]).GetThemeId() == themeId)
			{
				return i;
			}
		}
		return -1;
	}

	private int FindCharmIndexById(int charmId)
	{
		for (int i = 0; i < CharmItemDataList.Count; i++)
		{
			if (((SettingViewLeftCharmItemData)CharmItemDataList[i]).GetCharmId() == charmId)
			{
				return i;
			}
		}
		return -1;
	}

	private void SwitchToDialogTabAndSelect(int index)
	{
		if (CurTarget == ETarget.Dialog)
		{
			SelectDialogItemByIndex(index);
			return;
		}
		OnClickDialogTab((EToggleState)1);
		SelectDialogItemByIndex(index);
	}

	private void SwitchToBgTabAndSelect(int index)
	{
		if (CurTarget != ETarget.Bg)
		{
			OnClickBgTab((EToggleState)1);
		}
		SelectBgItemByIndex(index);
	}

	private void SwitchToThemeTabAndSelect(int index)
	{
		if (CurTarget != ETarget.Theme)
		{
			OnClickThemeTab((EToggleState)1);
		}
		SelectThemeItemByIndex(index);
	}

	private void SwitchToCharmTabAndSelect(int index)
	{
		if (CurTarget != ETarget.Charm)
		{
			OnClickCharmTab((EToggleState)1);
		}
		SelectCharmItemByIndex(index);
	}

	private void SelectDialogItemByIndex(int index)
	{
		if (index >= 0 && index < DialogItemDataList.Count)
		{
			if (CurSelectedDialogIndex >= 0 && CurSelectedDialogIndex < DialogItemDataList.Count)
			{
				((SettingViewLeftDialogItemData)DialogItemDataList[CurSelectedDialogIndex]).Data.IsSelected = false;
				(LeftScrollView.GetProxyByGridIndex(CurSelectedDialogIndex) as PhoneMsgDialogItem)?.SetToggleState(state: false);
			}
			CurSelectedDialogIndex = index;
			CurPreviewDialogId = ((SettingViewLeftDialogItemData)DialogItemDataList[index]).GetDialogId();
			((SettingViewLeftDialogItemData)DialogItemDataList[index]).Data.IsSelected = true;
			(LeftScrollView.GetProxyByGridIndex(index) as PhoneMsgDialogItem)?.SetToggleState(state: true);
			RefreshConfirmBtnOrGetLinkBtnShow();
			RefreshDialog();
		}
	}

	private void SelectBgItemByIndex(int index)
	{
		if (index >= 0 && index < BgItemDataList.Count)
		{
			if (CurSelectedBgIndex >= 0 && CurSelectedBgIndex < BgItemDataList.Count)
			{
				((SettingViewLeftBgItemData)BgItemDataList[CurSelectedBgIndex]).Data.IsSelected = false;
				(LeftScrollView.GetProxyByGridIndex(CurSelectedBgIndex) as PhoneMsgBgItem)?.SetToggleState(state: false);
			}
			CurSelectedBgIndex = index;
			CurPreviewBgId = ((SettingViewLeftBgItemData)BgItemDataList[index]).GetBgId();
			((SettingViewLeftBgItemData)BgItemDataList[index]).Data.IsSelected = true;
			(LeftScrollView.GetProxyByGridIndex(index) as PhoneMsgBgItem)?.SetToggleState(state: true);
			RefreshConfirmBtnOrGetLinkBtnShow();
			RefreshBg();
		}
	}

	private void SelectThemeItemByIndex(int index)
	{
		if (index >= 0 && index < ThemeItemDataList.Count)
		{
			if (CurSelectedThemeIndex >= 0 && CurSelectedThemeIndex < ThemeItemDataList.Count)
			{
				((SettingViewLeftThemeItemData)ThemeItemDataList[CurSelectedThemeIndex]).Data.IsSelected = false;
				(LeftScrollView.GetProxyByGridIndex(CurSelectedThemeIndex) as PhoneMsgThemeItem)?.SetToggleState(state: false);
			}
			CurSelectedThemeIndex = index;
			CurPreviewThemeId = ((SettingViewLeftThemeItemData)ThemeItemDataList[index]).GetThemeId();
			((SettingViewLeftThemeItemData)ThemeItemDataList[index]).Data.IsSelected = true;
			(LeftScrollView.GetProxyByGridIndex(index) as PhoneMsgThemeItem)?.SetToggleState(state: true);
			RefreshConfirmBtnOrGetLinkBtnShow();
			RefreshTheme();
		}
	}

	private void SelectCharmItemByIndex(int index)
	{
		if (index >= 0 && index < CharmItemDataList.Count)
		{
			if (CurSelectedCharmIndex >= 0 && CurSelectedCharmIndex < CharmItemDataList.Count)
			{
				((SettingViewLeftCharmItemData)CharmItemDataList[CurSelectedCharmIndex]).Data.IsSelected = false;
				(LeftScrollView.GetProxyByGridIndex(CurSelectedCharmIndex) as PhoneMsgCharmItem)?.SetToggleState(state: false);
			}
			CurSelectedCharmIndex = index;
			CurPreviewCharmId = ((SettingViewLeftCharmItemData)CharmItemDataList[index]).GetCharmId();
			((SettingViewLeftCharmItemData)CharmItemDataList[index]).Data.IsSelected = true;
			(LeftScrollView.GetProxyByGridIndex(index) as PhoneMsgCharmItem)?.SetToggleState(state: true);
			RefreshConfirmBtnOrGetLinkBtnShow();
			RefreshCharm();
		}
	}
}
