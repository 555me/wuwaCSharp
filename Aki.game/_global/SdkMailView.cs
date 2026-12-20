using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SdkMailView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponent
	{
		BackButton,
		AccountInput,
		CodeInput,
		ProtocolButton1,
		ProtocolButton2,
		ProtocolButton3,
		ExtendToggleParent,
		AgreeToggle,
		SendCodeButton,
		ConfirmButton,
		ProtocolText1,
		ProtocolText2,
		ProtocolText3,
		ConfirmBoxText
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TSDKLoginCallback _003C_003E9__17_1;

		internal void _003COnClickConfirmButton_003Eb__17_1(string msg, bool needReLogin, bool needSelectLoginFunction, ILoginResponseData? data)
		{
			if (data != null)
			{
				UiManager.Instance.CloseView(EUiViewName.SdkMailView);
				UiManager.Instance.CloseView(EUiViewName.SdkLoginView);
				LoginController.Instance.OnSdkLoginResult(data.code, data.cuid, data.username);
			}
			else if (data == null && msg != "" && msg != PlatformSdkServerMsgExtensions.ToEnumString((PlatformSdkServerMsg)0))
			{
				ScrollingTipsController.Instance.ShowTipsByText(msg);
			}
			else if (data == null)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SdkServerNetworkError);
				ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
			}
			UiManager.Instance.CloseView(EUiViewName.SdkLoadPopUpView);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendCodeToSdkServer_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string mailAddress;

		public SdkMailView _003C_003E4__this;

		private Awaiter<UniTask> _003C_003Eu__1;

		private Awaiter<RequestEmailCodeResponse> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SdkMailView sdkMailView = _003C_003E4__this;
			try
			{
				Awaiter<RequestEmailCodeResponse> val;
				Awaiter<UniTask> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0126;
					}
					SdkLoadPopUpViewData param = SdkLoadPopUpViewData.Create(5, "Sdk_Send_MailCode_Loading");
					CustomPromise<UniTask> openPromise = new CustomPromise<UniTask>();
					UiManager.Instance.OpenView(EUiViewName.SdkLoadPopUpView, param, (bool isSuccess, int _) =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						openPromise.SetResult(UniTask.CompletedTask);
					});
					val2 = openPromise.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTask>, _003CSendCodeToSdkServer_003Ed__14>(ref val2, ref this);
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
				val = PlatformSdkManagerNew.Instance.GetPlatformSdk().RequestEmailCode(mailAddress).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RequestEmailCodeResponse>, _003CSendCodeToSdkServer_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0126;
				IL_0126:
				RequestEmailCodeResponse result = val.GetResult();
				if (result.IfSuccess && result.Code == 0)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Sdk_Send_MailCode_Success");
					sdkMailView.SendCodeTime = TimeUtil.Instance.GetServerTime();
				}
				else if (!result.IfSuccess)
				{
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SdkServerNetworkError);
					ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
				}
				else if (result.Msg != "" && result.Msg != PlatformSdkServerMsgExtensions.ToEnumString((PlatformSdkServerMsg)0))
				{
					ScrollingTipsController.Instance.ShowTipsByText(result.Msg);
				}
				else
				{
					ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.SdkServerNetworkError);
					ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew2);
				}
				UiManager.Instance.CloseView(EUiViewName.SdkLoadPopUpView);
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

	private double SendCodeTime;

	private List<UUIButtonComponent> ProtocolButtonArray = new List<UUIButtonComponent>();

	private List<UUIText> ProtocolTextArray = new List<UUIText>();

	private SdkMailViewData? ViewData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITextInputComponent)),
			(2, typeof(UUITextInputComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIExtendToggle)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUIText)),
			(13, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickCancelButton)),
			(9, new Action(OnClickConfirmButton)),
			(3, new Action(OnClickProtocolButton1)),
			(4, new Action(OnClickProtocolButton2)),
			(5, new Action(OnClickProtocolButton3)),
			(8, new Action(OnClickSendCodeButton)),
			(7, new Action<EToggleState>(OnToggleClick))
		};
	}

	protected override void OnStart()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		ViewData = OpenParam as SdkMailViewData;
		ProtocolButtonArray = new List<UUIButtonComponent>
		{
			GetButton(3),
			GetButton(4),
			GetButton(5)
		};
		ProtocolTextArray = new List<UUIText>
		{
			GetText(10),
			GetText(11),
			GetText(12)
		};
		RefreshSendCodeButton();
		RefreshProtocolItems();
		PlatformReportLoginWindow val = new PlatformReportLoginWindow();
		PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty((PlatformSdkReportBaseData)(object)val);
		RefreshConfirmButtonState();
		UUITextInputComponent accountInput = GetInputText(1);
		if (accountInput != null)
		{
			accountInput.OnTextChange.Bind((Action<string>)((string text) =>
			{
				OnInputTextChange(accountInput, text);
			}));
		}
		UUITextInputComponent codeInput = GetInputText(2);
		if (codeInput != null)
		{
			codeInput.OnTextChange.Bind((Action<string>)((string text) =>
			{
				OnInputTextChange(codeInput, text);
			}));
		}
		UUIExtendToggle extendToggle = GetExtendToggle(7);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		}
	}

	private void OnToggleStateChange(EToggleState state)
	{
		RefreshConfirmButtonState();
	}

	private void OnInputTextChange(UUITextInputComponent input, string text)
	{
		if (text.Length > 0 && char.IsWhiteSpace(text[text.Length - 1]))
		{
			TrimInputTextEnd(input);
		}
		RefreshConfirmButtonState();
	}

	private void TrimInputTextEnd(UUITextInputComponent? input)
	{
		if (input != null)
		{
			string text = input.GetText();
			string text2 = text.TrimEnd();
			if (text != text2)
			{
				input.SetText(text2, false);
			}
		}
	}

	private void OnToggleClick(EToggleState _)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		UUIExtendToggle extendToggle = GetExtendToggle(7);
		if (extendToggle != null && (int)extendToggle.GetToggleState() == 1)
		{
			PlatformReportClickProtocol val = new PlatformReportClickProtocol();
			PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty((PlatformSdkReportBaseData)(object)val);
		}
	}

	private void OnClickSendCodeButton()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (TimeUtil.Instance.GetServerTime() - SendCodeTime < 60.0)
		{
			return;
		}
		UUITextInputComponent inputText = GetInputText(1);
		if (inputText != null)
		{
			TrimInputTextEnd(inputText);
			string text = inputText.GetText();
			if (!new Regex("^[^\\s@]+@[^\\s@]+\\.[^\\s@]+$").IsMatch(text))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("PSN_Tip_MailNotValid");
			}
			else
			{
				SendCodeToSdkServer(text);
			}
		}
	}

	private void RefreshConfirmButtonState()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		UUITextInputComponent inputText = GetInputText(1);
		UUITextInputComponent inputText2 = GetInputText(2);
		UUIExtendToggle extendToggle = GetExtendToggle(7);
		if (inputText == null || inputText2 == null || extendToggle == null)
		{
			return;
		}
		string text = inputText.GetText();
		string text2 = inputText2.GetText();
		EToggleState toggleState = extendToggle.GetToggleState();
		if (text.Length > 0 && text2.Length > 0 && (int)toggleState == 1)
		{
			UUIButtonComponent? button = GetButton(9);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(true);
			}
		}
		else
		{
			UUIButtonComponent? button2 = GetButton(9);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CSendCodeToSdkServer_003Ed__14))]
	private UniTask SendCodeToSdkServer(string mailAddress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSendCodeToSdkServer_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mailAddress = mailAddress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendCodeToSdkServer_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshProtocolItems()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < ProtocolButtonArray.Count; i++)
		{
			UUIItem val = ((ULGUIBehaviour)ProtocolButtonArray[i]).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
			((UUIItem)ProtocolTextArray[i]).SetUIActive(false);
		}
		if (ViewData == null)
		{
			return;
		}
		for (int j = 0; j < ProtocolButtonArray.Count; j++)
		{
			if (j < ViewData.ProtocolData.Count)
			{
				UUIItem val2 = ((ULGUIBehaviour)ProtocolButtonArray[j]).RootUIComp.Get();
				if (val2 != null)
				{
					val2.SetUIActive(true);
				}
				((UUIItem)ProtocolTextArray[j]).SetUIActive(true);
				ProtocolTextArray[j].SetText(ViewData.ProtocolData[j].Title, true);
			}
			else
			{
				UUIItem val3 = ((ULGUIBehaviour)ProtocolButtonArray[j]).RootUIComp.Get();
				if (val3 != null)
				{
					val3.SetUIActive(false);
				}
				((UUIItem)ProtocolTextArray[j]).SetUIActive(false);
			}
		}
	}

	private void OnClickCancelButton()
	{
		CloseMe();
	}

	private void OnClickConfirmButton()
	{
		TrimInputTextEnd(GetInputText(1));
		TrimInputTextEnd(GetInputText(2));
		RefreshConfirmButtonState();
		UUITextInputComponent inputText = GetInputText(1);
		if (inputText == null)
		{
			return;
		}
		string mailAddress = inputText.GetText();
		if (!new Regex("^[^\\s@]+@[^\\s@]+\\.[^\\s@]+$").IsMatch(mailAddress))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PSN_Tip_MailNotValid");
			return;
		}
		UUITextInputComponent inputText2 = GetInputText(2);
		if (inputText2 == null)
		{
			return;
		}
		string code = inputText2.GetText();
		if (code.Length != 6)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PSN_Tip_MailCodeError");
			return;
		}
		SdkLoadPopUpViewData param = SdkLoadPopUpViewData.Create(5, "Sdk_Bind_Mail_Loading");
		UiManager.Instance.OpenView(EUiViewName.SdkLoadPopUpView, param, (bool isSuccess, int _) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			PlatformReportClickLogin val = new PlatformReportClickLogin();
			PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty((PlatformSdkReportBaseData)(object)val);
			PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			TSDKLoginCallback val2 = _003C_003Ec._003C_003E9__17_1;
			if (val2 == null)
			{
				TSDKLoginCallback val3 = (string msg, bool needReLogin, bool needSelectLoginFunction, ILoginResponseData? data) =>
				{
					if (data != null)
					{
						UiManager.Instance.CloseView(EUiViewName.SdkMailView);
						UiManager.Instance.CloseView(EUiViewName.SdkLoginView);
						LoginController.Instance.OnSdkLoginResult(data.code, data.cuid, data.username);
					}
					else if (data == null && msg != "" && msg != PlatformSdkServerMsgExtensions.ToEnumString((PlatformSdkServerMsg)0))
					{
						ScrollingTipsController.Instance.ShowTipsByText(msg);
					}
					else if (data == null)
					{
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SdkServerNetworkError);
						ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
					}
					UiManager.Instance.CloseView(EUiViewName.SdkLoadPopUpView);
				};
				_003C_003Ec._003C_003E9__17_1 = val3;
				val2 = val3;
			}
			platformSdk.BindAccountThenLogin(val2, mailAddress, code);
		});
	}

	private void OnClickProtocolButton1()
	{
		if (ViewData != null && ViewData.ProtocolData.Count > 0)
		{
			KuroSdkController.Instance.SdkOpenUrlWnd("", ViewData.ProtocolData[0].Url);
		}
	}

	private void OnClickProtocolButton2()
	{
		if (ViewData != null && ViewData.ProtocolData.Count > 1)
		{
			KuroSdkController.Instance.SdkOpenUrlWnd("", ViewData.ProtocolData[1].Url);
		}
	}

	private void OnClickProtocolButton3()
	{
		if (ViewData != null && ViewData.ProtocolData.Count > 2)
		{
			KuroSdkController.Instance.SdkOpenUrlWnd("", ViewData.ProtocolData[2].Url);
		}
	}

	private void RefreshSendCodeButton()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		UUITextInputComponent inputText = GetInputText(1);
		if (inputText == null)
		{
			return;
		}
		string text = inputText.GetText();
		if (serverTime - SendCodeTime < 60.0 || text.Length == 0)
		{
			UUIButtonComponent? button = GetButton(8);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
		}
		else
		{
			UUIButtonComponent? button2 = GetButton(8);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(true);
			}
		}
	}

	private void RefreshCountDownText()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		int num = (int)(60.0 - (serverTime - SendCodeTime));
		UUIText text = GetText(13);
		if (text != null)
		{
			if (num <= 0)
			{
				text.ShowTextNew("Send_MailCode");
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, "Send_MailCode_Cd", new _003C_003Ez__ReadOnlySingleElementList<object>(num.ToString()));
			}
		}
	}

	protected override void OnTick(float delta)
	{
		RefreshSendCodeButton();
		RefreshCountDownText();
	}
}
