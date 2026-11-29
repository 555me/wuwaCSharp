using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Scene.NewGacha.BP;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.InputView.Controller;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PersonalRootView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		CopyIdButton,
		IdText,
		DetailButton,
		CardTexture,
		IconTexture,
		NameText,
		SignatureText,
		BirthText,
		WorldLevelText,
		PlayerLevelText,
		HorizontalLayout,
		SignButton,
		WorldLevelTipsButton,
		CloseButton,
		RenameButton,
		EmptySequenceItem,
		ShowViewToggle,
		PersonalCardButton,
		ExchangePreviewRoleButton,
		PersonalRedDot,
		ShowViewRoot,
		ThirdPartyItem,
		ThirdPartyText,
		ExchangePreviewRoleRedDot,
		CopyIdButtonSprite,
		CopyIdButtonHoldSprite,
		PlayerTitleItem,
		ThirdPartyTexture,
		PcItem,
		ThirdPartyButton,
		ThirdPartyRootItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PersonalRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PersonalRootView personalRootView = _003C_003E4__this;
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
						goto IL_0157;
					}
					personalRootView.PersonalInfoData = personalRootView.OpenParam as PersonalInfoData;
					List<RoleShowEntry> roleShowList = personalRootView.PersonalInfoData.RoleShowList;
					List<int> list = new List<int>();
					List<RoleShowEntry>.Enumerator enumerator = roleShowList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RoleShowEntry current = enumerator.Current;
							list.Add(current.Proto_RoleId);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = personalRootView.GachaSequence.PreloadLevelSequenceList(list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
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
				personalRootView.TitleItem = new PlayerTitleItem();
				val2 = personalRootView.TitleItem.CreateThenShowByActorAsync(((UActorComponent)personalRootView.GetItem(26)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
					return;
				}
				goto IL_0157;
				IL_0157:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnWaitLoadingConfirmCallBack_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<int> roleIdList;

		public PersonalRootView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private int _003CpreSelectRoleId_003E5__2;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PersonalRootView personalRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0152;
					}
					val2 = PersonalController.Instance.SendRoleShowListUpdateRequestAsync(roleIdList).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnWaitLoadingConfirmCallBack_003Ed__58>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val2.GetResult())
				{
					List<int>.Enumerator enumerator = personalRootView.ShowRoleList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (!roleIdList.Contains(current) && current != personalRootView.CurSelectRoleId)
							{
								personalRootView.GachaSequence.ReleaseLevelSequenceActor(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003CpreSelectRoleId_003E5__2 = personalRootView.CurSelectRoleId;
					UniTask val3 = personalRootView.GachaSequence.PreloadLevelSequenceList(roleIdList);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnWaitLoadingConfirmCallBack_003Ed__58>(ref val, ref this);
						return;
					}
					goto IL_0152;
				}
				goto end_IL_000e;
				IL_0152:
				val.GetResult();
				int releaseRoleIdAfterPlay = ((!roleIdList.Contains(_003CpreSelectRoleId_003E5__2)) ? _003CpreSelectRoleId_003E5__2 : 0);
				personalRootView.RefreshRoleShowList(roleIdList, isLastFrame: false, releaseRoleIdAfterPlay);
				personalRootView.RefreshRedDot();
				end_IL_000e:;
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

	private GenericLayout<PersonalRoleDisplayMediumItem, PersonalRoleDisplayContentData>? RoleItemLayout;

	private readonly List<int> ShowRoleList = new List<int>();

	private int CurSelectRoleId;

	private PersonalInfoData? PersonalInfoData;

	private AActor? SceneSequenceCamera;

	private AActor? SceneEmptyCamera;

	private AActor? OriginalCamera;

	private BP_UpdateInteract_C? UpdateInteractBp;

	private double LastClickTime;

	private PlayerTitleItem? TitleItem;

	private UiBehaviorGachaSequence? GachaSequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIHorizontalLayout)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIExtendToggle)),
			(17, typeof(UUIButtonComponent)),
			(18, typeof(UUIButtonComponent)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIText)),
			(23, typeof(UUIItem)),
			(24, typeof(UUISprite)),
			(25, typeof(UUISprite)),
			(26, typeof(UUIItem)),
			(27, typeof(UUITexture)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIButtonComponent)),
			(30, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnCopyUidClick)),
			(2, new Action(OnClickDetailButton)),
			(11, new Action(OnClickSignButton)),
			(12, new Action(OnClickWorldLevelTipsButton)),
			(13, new Action(OnClickCloseButton)),
			(14, new Action(OnClickRenameButton)),
			(16, new Action<EToggleState>(OnClickShowViewToggle)),
			(17, new Action(OnClickPersonalCardButton)),
			(18, new Action(OnClickExchangePreviewRoleButton)),
			(29, new Action(OnClickThirdPartyButton))
		};
	}

	private void OnClickThirdPartyButton()
	{
		string text = ((!PersonalInfoData.IsOtherData) ? PlayerInfoModel.Instance.GetThirdPartyUserId() : PersonalInfoData?.ThirdUserId);
		if (!string.IsNullOrEmpty(text))
		{
			KuroSdkController.Instance.OpenProfileCard(text);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnSignChange, (Action)OnSignChange);
		EventSystem.Instance.Add(EEventName.OnNameChange, (Action)OnNameChange);
		EventSystem.Instance.Add(EEventName.OnRoleShowListChange, (Action)OnRoleShowListChange);
		EventSystem.Instance.Add<int>(EEventName.OnHeadIconChange, OnHeadIconChange);
		EventSystem.Instance.Add(EEventName.OnCardChange, (Action)OnCardChange);
		EventSystem.Instance.Add(EEventName.OnBirthChange, (Action)OnBirthChange);
		EventSystem.Instance.Add(EEventName.CurWorldLevelChange, (Action)OnWorldLevelChange);
		EventSystem.Instance.Add(EEventName.OnPlayerTitleChange, (Action)OnPlayerTitleChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSignChange, (Action)OnSignChange);
		EventSystem.Instance.Remove(EEventName.OnNameChange, (Action)OnNameChange);
		EventSystem.Instance.Remove(EEventName.OnRoleShowListChange, (Action)OnRoleShowListChange);
		EventSystem.Instance.Remove(EEventName.OnHeadIconChange, (Delegate)new Action<int>(OnHeadIconChange));
		EventSystem.Instance.Remove(EEventName.OnCardChange, (Action)OnCardChange);
		EventSystem.Instance.Remove(EEventName.OnBirthChange, (Action)OnBirthChange);
		EventSystem.Instance.Remove(EEventName.CurWorldLevelChange, (Action)OnWorldLevelChange);
		EventSystem.Instance.Remove(EEventName.OnPlayerTitleChange, (Action)OnPlayerTitleChange);
	}

	protected override void OnBeforeCreate()
	{
		GachaSequence = new UiBehaviorGachaSequence();
		AddUiBehavior(GachaSequence);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RoleItemLayout = new GenericLayout<PersonalRoleDisplayMediumItem, PersonalRoleDisplayContentData>((UUILayoutBase)(object)GetHorizontalLayout(10), InitRoleItem);
		if (Info.Instance.IsHomeConsolePlatform())
		{
			UUIButtonComponent? button = GetButton(0);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			UUISprite? sprite = GetSprite(24);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			UUISprite? sprite2 = GetSprite(25);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(false);
			}
		}
		SetUid();
		SetWorldLevelText();
		SetPlayerLevelText();
		SetBirthText();
		SetPlayerName();
		SetPlayerSignature();
		SetPlayerIcon();
		RefreshCard();
		RefreshPlayerTitle();
		RefreshThirdPartyItem();
		RefreshButtonState();
		RefreshRedDot();
		GetExtendToggle(16).CanExecuteChange.Bind((Func<bool>)OnCanShowToggleExecuteChange);
	}

	protected override void OnHandleLoadScene()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		OriginalCamera = CameraController.Instance.MainModel.CurrentCameraActor;
		SceneSequenceCamera = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("SceneCamera1").Value, (ECollectActorType)0);
		GachaSequence.BindSceneSequenceCamera(SceneSequenceCamera);
		SceneEmptyCamera = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("personal").Value, (ECollectActorType)0);
		GachaSequence.BindEmptySequenceCamera(SceneEmptyCamera);
		UpdateInteractBp = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("UpdateInteractBP").Value, (ECollectActorType)0) as BP_UpdateInteract_C;
		((AActor)UpdateInteractBp).SetTickableWhenPaused(true);
		GachaSequence.BindUpdateInteractBp(UpdateInteractBp);
	}

	protected override void OnBeforeShow()
	{
		List<RoleShowEntry> roleShowList = PersonalInfoData.RoleShowList;
		List<int> list = new List<int>();
		foreach (RoleShowEntry item in roleShowList)
		{
			list.Add(item.Proto_RoleId);
		}
		RefreshRoleShowList(list, isLastFrame: true);
		BindRedDot();
	}

	protected void RefreshRoleShowList(List<int> roleIdList, bool isLastFrame, int releaseRoleIdAfterPlay = 0)
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("role_show_list_max_count");
		ShowRoleList.Clear();
		for (int i = 0; i < intConfig; i++)
		{
			if (i < roleIdList.Count)
			{
				int item = roleIdList[i];
				ShowRoleList.Add(item);
			}
			else
			{
				ShowRoleList.Add(-1);
			}
		}
		List<PersonalRoleDisplayContentData> list = new List<PersonalRoleDisplayContentData>();
		foreach (int showRole in ShowRoleList)
		{
			PersonalRoleDisplayContentData personalRoleDisplayContentData = new PersonalRoleDisplayContentData();
			personalRoleDisplayContentData.RoleId = showRole;
			personalRoleDisplayContentData.IfOtherData = PersonalInfoData.IsOtherData;
			list.Add(personalRoleDisplayContentData);
		}
		RoleItemLayout.RefreshByData(list, () =>
		{
			if (ShowRoleList.Count > 0 && ShowRoleList[0] > 0)
			{
				CurSelectRoleId = ShowRoleList[0];
				RoleItemLayout.SelectGridProxy(0);
				GachaSequence.PlayRoleSequence(CurSelectRoleId, releaseRoleIdAfterPlay);
				GetItem(15).SetUIActive(false);
			}
			else
			{
				GachaSequence.PlayEmptySequence();
				if (releaseRoleIdAfterPlay > 0)
				{
					GachaSequence.ReleaseLevelSequenceActor(releaseRoleIdAfterPlay);
				}
				GetItem(15).SetUIActive(true);
			}
		});
	}

	protected override void OnBeforeHide()
	{
		UnBindRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		TitleItem?.Destroy();
	}

	protected override void OnAfterDestroy()
	{
		CameraController.Instance.SetViewTarget(OriginalCamera, "PersonalRootView.OnBeforeDestroy", 0f, (EViewTargetBlendFunction)0);
	}

	private PersonalRoleDisplayMediumItem InitRoleItem()
	{
		PersonalRoleDisplayMediumItem personalRoleDisplayMediumItem = new PersonalRoleDisplayMediumItem();
		personalRoleDisplayMediumItem.BindClickItemCallBack(OnRoleItemClick);
		return personalRoleDisplayMediumItem;
	}

	private void SetWorldLevelText()
	{
		int num = (PersonalInfoData.IsOtherData ? PersonalInfoData.WorldLevel : WorldLevelModel.Instance.CurWorldLevel);
		if (num > 0)
		{
			LguiUtil.Instance.SetLocalText(GetText(8), "WorldLevelNum", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		}
	}

	private void SetPlayerLevelText()
	{
		int? num = (PersonalInfoData.IsOtherData ? new int?(PersonalInfoData.Level) : FunctionModel.Instance.GetPlayerLevel());
		if (num.HasValue)
		{
			LguiUtil.Instance.SetLocalText(GetText(9), "PlayerLevelNum", new _003C_003Ez__ReadOnlySingleElementList<object>(num.Value));
		}
	}

	private void SetBirthText()
	{
		UUIText text = GetText(7);
		if (PersonalInfoData.IsOtherData && !PersonalInfoData.IsBirthdayDisplay)
		{
			LguiUtil.Instance.SetLocalText(text, "BirthDay", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { "--", "--" }));
			return;
		}
		int birthday = PersonalInfoData.Birthday;
		double num = Math.Floor((double)birthday / 100.0);
		int date = birthday % 100;
		if (birthday == 0)
		{
			LguiUtil.Instance.SetLocalText(text, "BirthDay", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { "--", "--" }));
		}
		else
		{
			string birthLocalText = PersonalConfig.Instance.GetBirthLocalText((int)num, EBirthDateType.MONTH);
			string birthLocalText2 = PersonalConfig.Instance.GetBirthLocalText(date, EBirthDateType.DAY);
			LguiUtil.Instance.SetLocalText(text, "BirthDay", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { birthLocalText, birthLocalText2 }));
		}
	}

	private void SetPlayerName()
	{
		string text = (PersonalInfoData.IsOtherData ? PersonalInfoData.Name : FunctionModel.Instance.GetPlayerName());
		if (!string.IsNullOrEmpty(text))
		{
			GetText(5).SetText(text, true);
		}
	}

	private void SetPlayerSignature()
	{
		string signature = PersonalInfoData.Signature;
		bool isOtherData = PersonalInfoData.IsOtherData;
		UUIText text = GetText(6);
		if (string.IsNullOrEmpty(signature) && !isOtherData)
		{
			LguiUtil.Instance.SetLocalText(text, "ClickToSetSign");
		}
		else
		{
			text.SetText(signature, true);
		}
	}

	private void SetPlayerIcon()
	{
		UUITexture texture = GetTexture(4);
		int value = PersonalInfoData.HeadPhotoId.Value;
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(value, needLog: false);
		if (playerHeadData != null)
		{
			SetTextureByPath(playerHeadData.GetRoleHeadIconCircle(), texture);
			((UUIItem)texture).SetUIActive(true);
		}
		else if (value > 0)
		{
			string roleHeadIcon = RoleConfig.Instance.GetRoleHeadIcon(value);
			SetRoleIcon(roleHeadIcon, texture, value);
		}
	}

	private void SetUid()
	{
		LguiUtil.Instance.SetLocalText(GetText(1), "UserId", new _003C_003Ez__ReadOnlySingleElementList<object>(PersonalInfoData.IsOtherData ? PersonalInfoData.PlayerId : FunctionModel.Instance.PlayerId));
	}

	protected void RefreshCard()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int? curCardId = PersonalInfoData.CurCardId;
		if (curCardId.HasValue)
		{
			Nullable config = ConfigBackgroundCardById.GetConfig(curCardId.Value, true);
			if (config.HasValue)
			{
				BackgroundCard value = config.Value;
				SetTextureByPath(value.FunctionViewCardPath, GetTexture(3));
			}
		}
	}

	private void RefreshThirdPartyItem()
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		bool? flag = KuroSdkController.Instance?.NeedShowThirdPartyId();
		if (flag.HasValue && flag.Value)
		{
			bool flag2 = !string.IsNullOrEmpty((!PersonalInfoData.IsOtherData) ? PlayerInfoModel.Instance.GetThirdPartyUserId() : PersonalInfoData?.ThirdUserId);
			UUIItem? item = GetItem(21);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUITexture? texture = GetTexture(27);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(flag2);
			}
			UUIItem? item2 = GetItem(28);
			if (item2 != null)
			{
				item2.SetUIActive(!flag2);
			}
			UUIItem? item3 = GetItem(30);
			if (item3 != null)
			{
				item3.SetUIActive(flag2);
			}
			if (flag2)
			{
				string text = ((!PersonalInfoData.IsOtherData) ? PlayerInfoModel.Instance.GetThirdPartyOnlineId() : (PersonalInfoData?.ThirdOnlineId ?? string.Empty));
				UUIText? text2 = GetText(22);
				if (text2 != null)
				{
					text2.SetText(text, true);
				}
				string thirdPartyLogoTexturePath = UiResourceConfig.Instance.GetThirdPartyLogoTexturePath(ELogoSize.Small);
				SetTextureByPath(thirdPartyLogoTexturePath, GetTexture(27));
				string thirdPartyTextColor = UiResourceConfig.Instance.GetThirdPartyTextColor(EConsoleColorSet.Set1);
				UUIText? text3 = GetText(22);
				if (text3 != null)
				{
					((UUIItem)text3).SetColor(FColor.FromHex(thirdPartyTextColor));
				}
				bool uIActive = Info.Instance.IsXboxPlatform();
				UUIButtonComponent? button = GetButton(29);
				if (button != null)
				{
					UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
					if (val != null)
					{
						val.SetUIActive(uIActive);
					}
				}
			}
			else
			{
				UUIText? text4 = GetText(22);
				if (text4 != null)
				{
					text4.SetText(string.Empty, true);
				}
			}
		}
		else
		{
			UUIItem? item4 = GetItem(30);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			UUIItem? item5 = GetItem(21);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			UUITexture? texture2 = GetTexture(27);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
			UUIItem? item6 = GetItem(28);
			if (item6 != null)
			{
				item6.SetUIActive(false);
			}
		}
	}

	protected void RefreshButtonState()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !PersonalInfoData.IsOtherData;
		((UUISelectableComponent)GetButton(11)).SetSelfInteractive(flag);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(flag);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(flag);
		((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(flag);
		((ULGUIBehaviour)GetButton(18)).RootUIComp.Get().SetUIActive(flag);
	}

	private void RefreshRedDot()
	{
		bool uIActive = PersonalModel.Instance.CheckCanShowPersonalTip() && !PersonalInfoData.IsOtherData;
		GetItem(23).SetUIActive(uIActive);
	}

	private void BindRedDot()
	{
		if (!PersonalInfoData.IsOtherData)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.PersonalCard, GetItem(19));
		}
	}

	private void UnBindRedDot()
	{
		if (!PersonalInfoData.IsOtherData)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.PersonalCard, GetItem(19));
		}
	}

	private void OnCopyUidClick()
	{
		if (PlayerInfoModel.Instance.GetId() == PersonalInfoData.PlayerId)
		{
			GenericPromptController.Instance.ShowPromptByCode("CopiedMyUid");
		}
		else
		{
			GenericPromptController.Instance.ShowPromptByCode("CopyOtherUID");
		}
		ULGUIBPLibrary.ClipBoardCopy(PersonalInfoData.PlayerId.ToString());
	}

	protected void OnWorldLevelChange()
	{
		SetWorldLevelText();
	}

	protected void OnSignChange()
	{
		SetPlayerSignature();
	}

	protected void OnNameChange()
	{
		SetPlayerName();
	}

	protected void OnBirthChange()
	{
		SetBirthText();
	}

	protected void OnRoleShowListChange()
	{
	}

	protected void OnHeadIconChange(int roleId)
	{
		SetPlayerIcon();
	}

	protected void OnCardChange()
	{
		RefreshCard();
	}

	protected void OnPlayerTitleChange()
	{
		RefreshPlayerTitle();
	}

	protected void OnClickDetailButton()
	{
		if (!PersonalInfoData.IsOtherData)
		{
			UiManager.Instance.OpenView(EUiViewName.PersonalOptionView);
		}
	}

	protected void OnClickSignButton()
	{
		if (!PersonalInfoData.IsOtherData)
		{
			CommonInputViewController.Instance.OpenPersonalSignInputView();
		}
	}

	protected void OnClickWorldLevelTipsButton()
	{
		WorldLevelController.Instance.OpenWorldLevelInfoView();
	}

	protected void OnClickCloseButton()
	{
		CloseMe();
	}

	protected void OnClickRenameButton()
	{
		CommonInputViewController.Instance.OpenSetRoleNameInputView();
	}

	protected void OnClickShowViewToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			UiViewSequence.StopPrevSequence(needEvent: true);
			PlaySequence("CloseView", () =>
			{
				UUIItem? item = GetItem(20);
				if (item != null)
				{
					item.SetUIActive(false);
				}
			});
		}
		else
		{
			UiViewSequence.StopPrevSequence(needEvent: true);
			PlaySequence("StartView");
			GetItem(20).SetUIActive(true);
		}
	}

	protected bool OnCanShowToggleExecuteChange()
	{
		return !UiViewSequence.IsInSequence();
	}

	protected void OnClickPersonalCardButton()
	{
		UiManager.Instance.OpenView(EUiViewName.PersonalCardView, PersonalInfoData);
	}

	protected void OnClickExchangePreviewRoleButton()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.QuickRoleSelectView))
		{
			PersonalModel.Instance.SetPersonalTipState(state: false);
			RefreshRedDot();
			RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
			QuickRoleSelectViewData quickRoleSelectViewData = new QuickRoleSelectViewData(EFilterSortGroupId.EditFormation, ShowRoleList.ToArray(), new List<RoleDataBase>(roleList));
			quickRoleSelectViewData.OnWaitLoadingConfirm = OnWaitLoadingConfirmCallBack;
			quickRoleSelectViewData.OnRoleSelectFull = OnRoleSelectFull;
			quickRoleSelectViewData.OnBack = OnSelectBack;
			quickRoleSelectViewData.ShowDetailButton = false;
			UiManager.Instance.OpenView(EUiViewName.PersonalQuickRoleSelectView, quickRoleSelectViewData);
		}
	}

	[AsyncStateMachine(typeof(_003COnWaitLoadingConfirmCallBack_003Ed__58))]
	protected UniTask OnWaitLoadingConfirmCallBack(List<int> roleIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnWaitLoadingConfirmCallBack_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleIdList = roleIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnWaitLoadingConfirmCallBack_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSelectBack()
	{
		RefreshRedDot();
	}

	protected void OnRoleItemClick(int roleId)
	{
		if (CurSelectRoleId == roleId || !CheckClickInterval())
		{
			return;
		}
		CurSelectRoleId = roleId;
		int num = -1;
		for (int i = 0; i < ShowRoleList.Count; i++)
		{
			if (ShowRoleList[i] == roleId)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			RoleItemLayout.SelectGridProxy(num);
		}
		GachaSequence.PlayRoleSequence(roleId);
		LastClickTime = Time.Instance.Now;
	}

	protected bool CheckClickInterval()
	{
		int value = ConfigCommonParamById.GetIntConfig("IndividualizationRoleSwitchIntervalTime").Value;
		if (Time.Instance.Now - LastClickTime >= (double)value)
		{
			return true;
		}
		return false;
	}

	protected void OnRoleSelectFull()
	{
		ScrollingTipsController.Instance.ShowTipsById("DisplayFull_text");
	}

	protected void RefreshPlayerTitle()
	{
		int? curPlayerTitleId = PersonalInfoData.CurPlayerTitleId;
		int? curPlayerTitleLevel = PersonalInfoData.CurPlayerTitleLevel;
		int sex = PersonalInfoData.Sex;
		TitleItem?.Refresh(curPlayerTitleId, curPlayerTitleLevel, sex);
	}
}
