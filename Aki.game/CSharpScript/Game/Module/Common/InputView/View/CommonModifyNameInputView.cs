using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.InputView.View;

public class CommonModifyNameInputView : CommonInputViewBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public CommonModifyNameInputView _003C_003E4__this;

		public string inputText;
	}

	public CommonModifyNameInputView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add(EEventName.OnModifyNameStateChange, (Action)OnModifyNameStateChange);
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove(EEventName.OnModifyNameStateChange, (Action)OnModifyNameStateChange);
	}

	protected override int GetMaxLimit()
	{
		return 12;
	}

	protected override bool IsAllowMultiLine()
	{
		return false;
	}

	protected override void InitExtraParam()
	{
		RefreshUi();
	}

	protected override void RefreshDuplicateName(string inputText)
	{
		RefreshUi();
	}

	private void RefreshUi()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		EModifyNameState personalModifyNameState = PersonalModel.Instance.GetPersonalModifyNameState();
		SetBottomTipsShowState(state: true);
		switch (personalModifyNameState)
		{
		case EModifyNameState.CanBeModified:
		case EModifyNameState.UnModifiable:
			SetBottomTipsTextAndColor("PersonalProfile_ChangeNameLimit", FColor.FromHex("6E6A62FF"));
			break;
		case EModifyNameState.UnderModification:
			SetBottomTipsTextAndColor("PersonalProfile_ChangeNameProcess", FColor.FromHex("C25757FF"));
			break;
		}
		bool flag = personalModifyNameState == EModifyNameState.CanBeModified;
		bool flag2 = InputText.Text != InputData.InputText;
		bool flag3 = StringUtils.GetStringRealCount(InputText.Text) > GetMaxLimit();
		((UUISelectableComponent)ConfirmButton).SetSelfInteractive((flag & flag2) && !flag3);
	}

	protected override void ExecuteInputConfirm(string inputText)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass8_0 obj = new _003C_003Ec__DisplayClass8_0();
		obj._003C_003E4__this = this;
		obj.inputText = inputText;
		UniTaskExtensions.Forget(Temp(), (Action<Exception>)((Exception exception) =>
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)10, "通用输入框执行出现未知错误", default(ReadOnlySpan<(string, object)>));
		}), true);
		[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass8_0._003C_003CExecuteInputConfirm_003Eg__Temp_007C0_003Ed))]
		UniTask Temp()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass8_0._003C_003CExecuteInputConfirm_003Eg__Temp_007C0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj2._003C_003E4__this = obj;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass8_0._003C_003CExecuteInputConfirm_003Eg__Temp_007C0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		}
	}

	private void OnModifyNameStateChange()
	{
		RefreshUi();
	}
}
