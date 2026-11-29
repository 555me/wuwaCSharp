using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.InputView.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CreateCharacterView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class ECreateCharacterCom
	{
		public const int TextInputModule = 0;

		public const int MaleButton = 1;

		public const int FemaleButton = 2;

		public const int GenderPanel = 3;

		public const int TitleItem = 4;
	}

	private class GenderButton
	{
		private int? RoleSelectMaterialId;

		private int? HuluSelectMaterialId;

		private int? RoleChooseMaterialId;

		private int? HuluChooseMaterialId;

		private readonly UUIButtonComponent Button;

		private readonly int RoleId;

		public GenderButton(UUIButtonComponent uiButton, int roleId)
		{
			Button = uiButton;
			RoleId = roleId;
		}

		public void BindFunction()
		{
			if (!Info.Instance.IsInTouch())
			{
				Button.OnPointEnterCallBack.Bind((Action)SetRoleSelectRenderingMaterial);
				Button.OnPointExitCallBack.Bind((Action)RemoveRoleRenderingMaterial);
			}
		}

		private void SetRoleSelectRenderingMaterial()
		{
			RemoveRoleRenderingMaterial();
			RoleSelectMaterialId = UiLoginSceneManager.Instance.SetRoleRenderingMaterial(RoleId, "CreateCharacterMaterialController");
			HuluSelectMaterialId = UiLoginSceneManager.Instance.SetHuluRenderingMaterial(RoleId, "CreateCharacterMaterialController");
		}

		public void RemoveRoleRenderingMaterial()
		{
			if (RoleSelectMaterialId.HasValue)
			{
				UiLoginSceneManager.Instance.RemoveRoleRenderingMaterialWithEnding(RoleId, RoleSelectMaterialId.Value);
				RoleSelectMaterialId = null;
			}
			if (HuluSelectMaterialId.HasValue)
			{
				UiLoginSceneManager.Instance.RemoveHuluRenderingMaterialWithEnding(RoleId, HuluSelectMaterialId.Value);
				HuluSelectMaterialId = null;
			}
		}

		public void SetRoleChooseRenderingMaterial()
		{
			RemoveRoleChooseRenderingMaterial();
			RoleChooseMaterialId = UiLoginSceneManager.Instance.SetRoleRenderingMaterial(RoleId, "ChooseCharacterMaterialController");
			HuluChooseMaterialId = UiLoginSceneManager.Instance.SetHuluRenderingMaterial(RoleId, "ChooseCharacterMaterialController");
		}

		public void RemoveRoleChooseRenderingMaterial()
		{
			if (RoleChooseMaterialId.HasValue)
			{
				UiLoginSceneManager.Instance.RemoveRoleRenderingMaterialWithEnding(RoleId, RoleChooseMaterialId.Value);
				RoleChooseMaterialId = null;
			}
			if (HuluChooseMaterialId.HasValue)
			{
				UiLoginSceneManager.Instance.RemoveHuluRenderingMaterialWithEnding(RoleId, HuluChooseMaterialId.Value);
				HuluChooseMaterialId = null;
			}
		}

		public void UnbindFunction()
		{
			((FScriptDelegate)Button.OnPointEnterCallBack).Unbind();
			((FScriptDelegate)Button.OnPointExitCallBack).Unbind();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CConfirmFunc_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public CreateCharacterView _003C_003E4__this;

		public string inputText;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CreateCharacterView createCharacterView = _003C_003E4__this;
			ErrorCode result;
			try
			{
				Awaiter<ErrorCode> val;
				if (num != 0)
				{
					createCharacterView.GetItem(3).SetUIActive(false);
					LoginModel.Instance.SetPlayerSex(createCharacterView.SelectedSex.Value);
					LoginModel.Instance.SetPlayerName(inputText);
					val = LoginController.Instance.CreateCharacterRequest().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003CConfirmFunc_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private LoginDefine.ELoginSex? SelectedSex;

	private bool InSelectedState;

	private IReadOnlyList<int> InitialRoles = Array.Empty<int>();

	private readonly List<GenderButton> GenderButtonList = new List<GenderButton>();

	private TextInputComponent? TextInputModule;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(SelectedMale)),
			(2, new Action(SelectedFemale))
		};
	}

	private void SelectedMale()
	{
		HandleGenderSwitch(LoginDefine.ELoginSex.Boy);
	}

	private void SelectedFemale()
	{
		HandleGenderSwitch(LoginDefine.ELoginSex.Girl);
	}

	private void HandleGenderSwitch(LoginDefine.ELoginSex loginSex)
	{
		if (SelectedSex != loginSex)
		{
			LoginDefine.ELoginSex? selectedSex = SelectedSex;
			SelectedSex = loginSex;
			GetItem(3).SetUIActive(false);
			GetItem(4).SetUIActive(false);
			if (InSelectedState)
			{
				HideNameView();
				UiLoginSceneManager.Instance.LoadSequenceAsync(GetSwitchSequence(), HandleSequenceCallback);
				GenderButtonList[(int)selectedSex.Value].RemoveRoleChooseRenderingMaterial();
				GenderButtonList[(int)loginSex].SetRoleChooseRenderingMaterial();
			}
			else
			{
				UiLoginSceneManager.Instance.LoadSequenceAsync(GetSelectSequence(), HandleSequenceCallback);
				GenderButtonList[(int)loginSex].SetRoleChooseRenderingMaterial();
			}
		}
	}

	private string GetSwitchSequence()
	{
		if (SelectedSex == LoginDefine.ELoginSex.Boy)
		{
			return "LevelSequence_SwitchMale";
		}
		return "LevelSequence_SwitchFemale";
	}

	private string GetSelectSequence()
	{
		if (SelectedSex == LoginDefine.ELoginSex.Boy)
		{
			return "LevelSequence_SelectMale";
		}
		return "LevelSequence_SelectFemale";
	}

	private void HandleSequenceCallback()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		InSelectedState = true;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(SelectedSex != LoginDefine.ELoginSex.Boy);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(SelectedSex != LoginDefine.ELoginSex.Girl);
	}

	protected override void OnStart()
	{
		UiViewSequence.AddSequenceFinishEvent("hide", (string _) =>
		{
			HideTextInput();
		});
		InitialRoles = CreateCharacterConfig.Instance.GetInitialRoles();
		InitTextInputModule();
		InitGenderButton();
		HideNameView(isPlaySequence: false);
		GetItem(3).SetUIActive(true);
		GetItem(4).SetUIActive(true);
	}

	protected override void OnAfterDestroy()
	{
		LoginModel.Instance.FinishLoginPromise();
	}

	private void HideTextInput()
	{
		TextInputModule.SetActive(visibility: false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.CreateRoleShowInputName, (Action)ShowInputName);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.CreateRoleShowInputName, (Action)ShowInputName);
	}

	private void ShowInputName()
	{
		ShowNameView();
	}

	private void InitTextInputModule()
	{
		TextInputData inputData = new TextInputData
		{
			ConfirmFunc = ConfirmFunc,
			ResultFunc = CreateCharacterResult,
			InputText = "",
			IsCheckNone = true
		};
		TextInputModule = new TextInputComponent(GetItem(0), inputData);
	}

	private void InitGenderButton()
	{
		GenderButton genderButton = new GenderButton(GetButton(2), InitialRoles[0]);
		genderButton.BindFunction();
		GenderButtonList.Add(genderButton);
		GenderButton genderButton2 = new GenderButton(GetButton(1), InitialRoles[1]);
		genderButton2.BindFunction();
		GenderButtonList.Add(genderButton2);
	}

	protected override void OnBeforeDestroy()
	{
		for (int i = 0; i < GenderButtonList.Count; i++)
		{
			GenderButton genderButton = GenderButtonList[i];
			genderButton.RemoveRoleChooseRenderingMaterial();
			genderButton.UnbindFunction();
		}
		TextInputModule.Destroy();
	}

	private void ShowNameView()
	{
		PlaySequence("show");
		TextInputModule.SetActive(visibility: true);
	}

	private void HideNameView(bool isPlaySequence = true)
	{
		if (isPlaySequence)
		{
			PlaySequence("hide", null, blockClick: true);
		}
		else
		{
			TextInputModule.SetActive(visibility: false);
		}
	}

	[AsyncStateMachine(typeof(_003CConfirmFunc_003Ed__25))]
	private UniTask<ErrorCode> ConfirmFunc(string inputText)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CConfirmFunc_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj._003C_003E4__this = this;
		obj.inputText = inputText;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConfirmFunc_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateCharacterResult(bool result)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (result)
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "创角界面请求创角成功", default(ReadOnlySpan<(string, object)>));
			LoginModel.Instance.CreateLoginPromise();
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(LoginController.Instance.HandleLoginGame(isSmokeTest: false, result), (Action<bool>)((bool ret) =>
			{
				LoginController.Instance.DisConnect(ret);
				if (!ret)
				{
					LoginController.Instance.CreateCharacterViewToLoginView();
				}
				else
				{
					HideNameView();
					GetItem(3).SetUIActive(false);
					UiLoginSceneManager.Instance.PlayRoleMontage(InitialRoles[(int)SelectedSex.Value], EPerformanceRoleState.CreateRole_Head);
					UiLoginSceneManager.Instance.LoadSequenceAsync(GetResultSequenceName(), () =>
					{
						RecommendQualityModel.Instance.CheckOpenRecommendQuality();
					});
				}
			})));
		}
		else
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "创角界面请求创角失败", default(ReadOnlySpan<(string, object)>));
			TextInputModule.ClearText();
			GetItem(3).SetUIActive(true);
		}
	}

	private string GetResultSequenceName()
	{
		if (SelectedSex == LoginDefine.ELoginSex.Boy)
		{
			return "LevelSequence_MaleTurnHead";
		}
		return "LevelSequence_FemaleTurnHead";
	}
}
