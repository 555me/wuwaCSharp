using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Birthday.View;

public class BirthdayLetterView(UiViewInfo info) : UiTickViewBase(info), IUiViewResource
{
	private class EComponents
	{
		public const int ButtonBack = 0;

		public const int ItemButtonPanel = 1;

		public const int ItemLetterPanel = 2;

		public const int ButtonPhoto = 3;

		public const int ButtonGift = 4;

		public const int TextTitle = 5;

		public const int TextBless = 6;

		public const int ScrollViewGift = 7;

		public const int ItemGift = 8;

		public const int TextTime = 9;

		public const int BtnReSelect = 10;

		public const int SpriteLine = 11;

		public const int SVInfo = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BirthdayLetterView _003C_003E4__this;

		private Awaiter<TsUiSceneRoleActor> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BirthdayLetterView birthdayLetterView = _003C_003E4__this;
			try
			{
				Awaiter<TsUiSceneRoleActor> val;
				if (num != 0)
				{
					EventSystem.Instance.Add<int>(EEventName.OnBirthRoleChange, birthdayLetterView.OnBirthRoleChange);
					BirthdayInfo birthdayInfo = (birthdayLetterView.BirthdayInfo = birthdayLetterView.OpenParam as BirthdayInfo);
					birthdayLetterView.RoleId = birthdayInfo.RoleId.Value;
					birthdayLetterView.Year = birthdayInfo.Year;
					int? num2 = RoleModel.Instance.GetRoleDataById(birthdayLetterView.RoleId)?.GetRoleSkinId();
					if (!num2.HasValue)
					{
						RoleInfo value = ConfigRoleInfoById.GetConfig(birthdayLetterView.RoleId, true).Value;
						num2 = value.SkinId;
					}
					val = RoleController.Instance.LoadUiSceneRoleActorByConfigIdAsync(EUiModelUseWay.RoleInRoleView, birthdayLetterView.RoleId, num2.Value).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TsUiSceneRoleActor>, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TsUiSceneRoleActor result = val.GetResult();
				birthdayLetterView.UiSceneRoleActor = result;
				birthdayLetterView.GiftScrollView = new GenericScrollViewNew<BirthdayRewardItem, TItem>(birthdayLetterView.GetScrollViewWithScrollbar(7), birthdayLetterView.CreatePropItem);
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

	private const int HEIGHT_PER_LINE = 60;

	private GenericScrollViewNew<BirthdayRewardItem, TItem>? GiftScrollView;

	private TsUiSceneRoleActor? UiSceneRoleActor;

	private int RoleId;

	private int Year;

	private bool IsLetterShow = true;

	private string SceneCameraId = "";

	private string CardCameraId = "";

	private bool IsFirstOpen;

	private int RewardId;

	private int EventHandle;

	private UUIEffectTextAnimation? TextAnimDataComp;

	private ULGUIPlayTweenComponent? TextPlayTweenComp;

	private FLGUIPlayTweenCompleteDynamicDelegate? TextPlayTweenEndCb;

	private FLGUIDelegateHandleWrapper? TextPlayTweenEndCbWrapper;

	private float VoiceDuration;

	private int LastClickTimeStamp;

	private int BirthdayLetterInterval;

	private BirthdayInfo BirthdayInfo;

	public string GetExtraResourceId(object? param = null)
	{
		if (!(param is BirthdayInfo birthdayInfo))
		{
			return "";
		}
		return BirthdayModel.Instance.GetLetterViewResource(birthdayInfo.Year);
	}

	protected override string OnGetBgm()
	{
		if (!(OpenParam is BirthdayInfo birthdayInfo))
		{
			return base.OnGetBgm();
		}
		string letterViewBgm = BirthdayModel.Instance.GetLetterViewBgm(birthdayInfo.Year);
		if (StringUtils.IsBlank(letterViewBgm))
		{
			return base.OnGetBgm();
		}
		return letterViewBgm;
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUISizeControlByOther));
		num2++;
		span[num2] = (12, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBackBtn));
		num++;
		span2[num] = (4, new Action(OnClickGiftBtn));
		num++;
		span2[num] = (3, new Action(OnClickPhotoBtn));
		num++;
		span2[num] = (10, new Action(OnClickResetBtn));
		BtnBindInfo = list2;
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

	protected override void OnBeforeShow()
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		IsFirstOpen = BirthdayController.TryBirthDayRewardRequest(Year);
		int? selectedRoleId = BirthdayModel.Instance.GetSelectedRoleId(Year);
		if (BirthdayInfo.TriggerType == BirthdayDefine.ETriggerType.Natural || !selectedRoleId.HasValue || selectedRoleId == 0)
		{
			BirthdayController.TrySelectBirthDayCardRoleRequest(RoleId, Year);
		}
		LoadRoleModel();
		BirthdayLetterInterval = ConfigCommonParamById.GetIntConfig("BirthdayEnvelopeInterval").Value;
		AudioSystem.Instance.SetState("mute_nature_voice", (string)ERoleMuteAudioState.Mute, true);
		DateTime birthdayDate = BirthdayModel.Instance.GetBirthdayDate(Year);
		int month = birthdayDate.Month;
		int day = birthdayDate.Day;
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "BirthdayLetterTime", new _003C_003Ez__ReadOnlyArray<object>(new object[3] { Year, month, day }));
		Nullable config = ConfigBirthDayByYear.GetConfig(Year, true);
		BirthDay value = config.Value;
		RewardId = value.BirthDayReward;
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(RewardId);
		GiftScrollView.RefreshByData(dropPackagePreviewItemList);
		RefreshRoleInfo();
	}

	private void RefreshRoleInfo()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		if (EventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(EventHandle, (EAudioActionType)0, (Nullable)null);
			EventHandle = 0;
		}
		Nullable config = ConfigRoleBirthdayById.GetConfig(RoleId, true);
		if (!config.HasValue)
		{
			return;
		}
		RoleBirthday value = config.Value;
		SceneCameraId = value.SceneCameraId;
		value = config.Value;
		CardCameraId = value.CardCameraId;
		RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(RoleId).Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "BirthdayLetterTitle", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(6);
		value = config.Value;
		instance.SetLocalTextNew(text, value.CardTextKey);
		AudioSystem instance2 = AudioSystem.Instance;
		value = config.Value;
		EventHandle = instance2.PostEvent(value.VoiceEvent, (AActor)null, (Nullable)new PostEventArgs
		{
			CallbackMask = (ECallbackMask)9,
			CallbackHandler = ((Func<Action<EAkCallbackType, UAkCallbackInfo>>)(() =>
			{
				bool durationHandled = false;
				return (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Invalid comparison between Unknown and I4
					//IL_002a: Unknown result type (might be due to invalid IL or missing references)
					if ((int)callbackType == 3)
					{
						durationHandled = true;
						UAkDurationCallbackInfo val = (UAkDurationCallbackInfo)(object)((callbackInfo is UAkDurationCallbackInfo) ? callbackInfo : null);
						ShowLetterContent(val.Duration / 1000f);
					}
					else if ((int)callbackType == 0 && !durationHandled)
					{
						float voiceDuration = ConfigCommonParamById.GetFloatConfig("BirthdayLetterDefaultDuration") ?? 10f;
						ShowLetterContent(voiceDuration);
					}
				};
			}))()
		});
	}

	private void ShowLetterContent(float voiceDuration)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		InitText(voiceDuration);
		ShowLetterPanel();
		GetUiSizeControlByOther(11).MinHeight = (int)Math.Ceiling(((ULGUIBehaviour)GetScrollViewWithScrollbar(12)).RootUIComp.Get().Height / 60f) * 60;
	}

	private void LoadRoleModel()
	{
		(UiSceneRoleActor.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
	}

	private void ShowLetterPanel()
	{
		UiCameraModel.Instance.PushCameraHandleByHandleName(CardCameraId);
		(UiSceneRoleActor.Model?.CheckGetComponent<UiRoleStateMachineComponent>())?.SetState(EPerformanceRoleState.Resonance);
		IsLetterShow = true;
	}

	private void InitText(float voiceDuration)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)TextPlayTweenEndCbWrapper != (UnrealScriptStructProxy)null)
		{
			ULGUIPlayTweenComponent? textPlayTweenComp = TextPlayTweenComp;
			if (textPlayTweenComp != null)
			{
				ULGUIPlayTween playTween = textPlayTweenComp.GetPlayTween();
				if (playTween != null)
				{
					playTween.UnregisterOnComplete(ref TextPlayTweenEndCbWrapper);
				}
			}
			TextPlayTweenEndCbWrapper = null;
		}
		if (TextPlayTweenEndCb != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnTweenEnd));
			TextPlayTweenEndCb = null;
		}
		UActorComponent componentByClass = ((UActorComponent)GetText(6)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		TextAnimDataComp = (UUIEffectTextAnimation?)(object)((componentByClass is UUIEffectTextAnimation) ? componentByClass : null);
		UActorComponent componentByClass2 = ((UActorComponent)GetText(6)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TextPlayTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
		UUIEffectTextAnimation? textAnimDataComp = TextAnimDataComp;
		if (textAnimDataComp != null)
		{
			textAnimDataComp.SetSelectorOffset(1f);
		}
		TextPlayTweenEndCb = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)new Action(OnTweenEnd));
		TextPlayTweenEndCbWrapper = TextPlayTweenComp.GetPlayTween().RegisterOnComplete(ref TextPlayTweenEndCb);
		VoiceDuration = voiceDuration;
		((UUIItem)GetText(6)).SetUIActive(false);
		ShowText();
	}

	private void ShowText()
	{
		((UUIItem)GetText(6)).SetUIActive(true);
		if (TextPlayTweenComp != null)
		{
			TextAnimDataComp.SetSelectorOffset(1f);
			TextPlayTweenComp.GetPlayTween().duration = VoiceDuration + BirthdayModel.Instance.GetPlayTimeOffset();
			TextPlayTweenComp.Play();
		}
	}

	private BirthdayRewardItem CreatePropItem()
	{
		return new BirthdayRewardItem();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnBirthRoleChange, OnBirthRoleChange);
		if ((UnrealScriptStructProxy)(object)TextPlayTweenEndCbWrapper != (UnrealScriptStructProxy)null)
		{
			ULGUIPlayTweenComponent? textPlayTweenComp = TextPlayTweenComp;
			if (textPlayTweenComp != null)
			{
				ULGUIPlayTween playTween = textPlayTweenComp.GetPlayTween();
				if (playTween != null)
				{
					playTween.UnregisterOnComplete(ref TextPlayTweenEndCbWrapper);
				}
			}
			TextPlayTweenEndCbWrapper = null;
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnTweenEnd));
		TextPlayTweenEndCb = null;
		if (UiSceneRoleActor != null)
		{
			UiSceneManager.Instance.DestroyRoleSystemRoleActor(UiSceneRoleActor);
			UiSceneRoleActor = null;
		}
		AudioSystem.Instance.SetState("mute_nature_voice", (string)ERoleMuteAudioState.None, true);
	}

	private void OnClickBackBtn()
	{
		if (LastClickTimeStamp != 0 && TimeUtil.Instance.GetServerTimeStamp() - (double)LastClickTimeStamp < (double)BirthdayLetterInterval)
		{
			return;
		}
		LastClickTimeStamp = (int)TimeUtil.Instance.GetServerTimeStamp();
		if (IsLetterShow)
		{
			UiCameraModel.Instance.PushCameraHandleByHandleName(SceneCameraId);
			(UiSceneRoleActor.Model?.CheckGetComponent<UiRoleStateMachineComponent>())?.SetState(EPerformanceRoleState.Attribute_Perform);
			PlaySequence("WindowClose");
			IsLetterShow = false;
		}
		else
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(BirthdayModel.Instance.GetLetterExitConfirmId(BirthdayInfo.Year));
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				CloseBirthdayLetterView();
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	public void CloseBirthdayLetterView()
	{
		CloseMe();
		if (EventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(EventHandle, (EAudioActionType)0, (Nullable)null);
		}
		if (IsFirstOpen)
		{
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(RewardId);
			List<RewardItemData> list = new List<RewardItemData>();
			foreach (TItem item2 in dropPackagePreviewItemList)
			{
				RewardItemData item = new RewardItemData(item2.ItemData.ItemId, item2.Count);
				list.Add(item);
			}
			Action onCloseCallback = () =>
			{
				SplashScreenController.Instance.FinishCurTask(ESplashScreenSourceModuleType.Birthday);
			};
			ItemRewardController.Instance.OpenCommonRewardView(1009, list, onCloseCallback);
		}
		else
		{
			SplashScreenController.Instance.FinishCurTask(ESplashScreenSourceModuleType.Birthday);
		}
	}

	private void OnClickGiftBtn()
	{
		if (LastClickTimeStamp == 0 || !(TimeUtil.Instance.GetServerTimeStamp() - (double)LastClickTimeStamp < (double)BirthdayLetterInterval))
		{
			LastClickTimeStamp = (int)TimeUtil.Instance.GetServerTimeStamp();
			ShowLetterPanel();
			PlaySequence("WindowOpen");
		}
	}

	private void OnClickPhotoBtn()
	{
		PhotographController.Instance.ScreenShot(new PhotoSaveViewParam
		{
			ScreenShot = true,
			PrepareFullScreenShot = false,
			IsHiddenBattleView = true,
			HandBookPhotoData = null,
			GachaData = null,
			FragmentMemory = null,
			RoleSkinData = null,
			ShareId = 7
		});
	}

	private void OnClickResetBtn()
	{
		UiManager.Instance.OpenViewWithLayer(EUiViewName.BirthdayRoleSelectView, ELayerType.Pop, new BirthdayInfo(BirthdayDefine.ETriggerType.ReSelect, Year));
	}

	private void OnTweenEnd()
	{
		TextPlayTweenComp.Stop();
		TextAnimDataComp.SetSelectorOffset(0f);
	}

	private void OnBirthRoleChange(int roleId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		RoleId = roleId;
		int? num = RoleModel.Instance.GetRoleDataById(RoleId)?.GetRoleSkinId();
		if (!num.HasValue)
		{
			RoleInfo value = ConfigRoleInfoById.GetConfig(RoleId, true).Value;
			num = value.SkinId;
		}
		RoleController.Instance.OnSelectedRoleChangeByConfig(roleId, num.Value);
		PlaySequence("WindowOpen");
		RefreshRoleInfo();
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(12);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollValue(Vector2D.ZeroVector);
		}
	}
}
