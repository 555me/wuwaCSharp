using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GuideTipsView(UiViewInfo viewInfo) : GuideBaseView(viewInfo)
{
	private enum EGuideTipsView
	{
		UiItemTips,
		ToggleIcon,
		GuideDescNew,
		CountDownItem,
		UiItemBlackBg,
		IconParent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuideTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuideTipsView guideTipsView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
				}
				UUIItem? item = guideTipsView.GetItem(3);
				guideTipsView.UiViewSequence.StopSequenceByKey("Start");
				item.SetUIActive(false);
				guideTipsView.ReplyGameOnlyInputMode();
				if (guideTipsView.IsFinished && guideTipsView.TimeTicker == null)
				{
					guideTipsView.GetItem(1).SetUIActive(true);
					guideTipsView.GetItem(5).SetUIActive(true);
					UniTask val2 = guideTipsView.PlaySequenceAsync("TipsGuideFinished");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00ce;
				}
				goto end_IL_000e;
				IL_00ce:
				val.GetResult();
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

	private Nullable Config;

	private GuideCountDownItem? CountDownItem;

	private bool IsTipsViewReady = true;

	private bool IsDiceGameGuide;

	private FInputModeReply? InputModeReply;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnGuideBaseViewAddEvent()
	{
		EventSystem.Instance.Add<bool>(EEventName.OnShowMouseCursor, OnShowMouseCursor);
	}

	protected override void OnGuideBaseViewRemoveEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnShowMouseCursor, (Delegate)new Action<bool>(OnShowMouseCursor));
	}

	protected override void OnGuideBaseViewAfterHide()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		GuideTips value = Config.Value;
		string[] rawInputEnums = value.InputEnums();
		value = Config.Value;
		UnbindInput(rawInputEnums, value.InputEnums());
		if (UiViewSequence.HasSequenceNameInPlaying("Start"))
		{
			UiViewSequence.StopPrevSequence(needEvent: true, toLastFrame: true);
		}
	}

	protected override void OnBeforeGuideBaseViewCreate()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Config = (GuideTips)GuideStepInfo.ViewData.ViewConf;
		IsDiceGameGuide = UiManager.Instance.IsViewOpen(EUiViewName.DiceGameBattleMainView);
		GuideTips value = Config.Value;
		List<string> list = new List<string>(value.InputEnumsIter());
		BindInput(list, list, ProcessInput);
	}

	protected override void OnGuideBaseViewStart()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(2);
		((UUIItem)text).SetUIActive(false);
		((UUIItem)text).SetUIActive(true);
		GuideDescribeNew guideDescribeNew = new GuideDescribeNew(text);
		GuideTips value = Config.Value;
		string content = value.Content;
		value = Config.Value;
		guideDescribeNew.SetUpText(content, value.Button());
		GuidePrefabDefine.setPrefabText(text, text.GetText());
		UUIItem? item = GetItem(4);
		value = Config.Value;
		float num = MathCommon.Clamp((float)value.UseMask / 100f, 0f, 1f);
		item.SetAlpha(num);
		item.SetRaycastTarget(num > 0f);
	}

	protected override void OnGuideViewAfterShow()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(3);
		if (TotalDuration > 0f)
		{
			CountDownItem = new GuideCountDownItem(TotalDuration);
			CountDownItem.Init(item);
		}
		else
		{
			item.SetUIActive(false);
		}
		GuideTips value = Config.Value;
		List<string> rawInputEnums = new List<string>(value.InputEnumsIter());
		value = Config.Value;
		BindInput(rawInputEnums, new List<string>(value.InputEnumsIter()), ProcessInput);
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__14))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnGuideBaseViewTick(float delta)
	{
		bool flag = ((!IsDiceGameGuide) ? (IsAllowedViewShow() && BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.GuideTipsView) && !HasConflictView()) : (UiManager.Instance.IsViewShow(EUiViewName.DiceGameBattleMainView) && !HasDiceGameConflictView() && !HasConflictView()));
		if (!IsBusy && flag != IsTipsViewReady)
		{
			IsTipsViewReady = flag;
			SetActive(flag);
		}
	}

	private bool HasDiceGameConflictView()
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.DiceGameTipsView) && !UiManager.Instance.IsViewShow(EUiViewName.DiceGameRulesView) && !UiManager.Instance.IsViewShow(EUiViewName.DiceGameResultView) && !UiManager.Instance.IsViewShow(EUiViewName.DiceGameSettlementView))
		{
			return UiManager.Instance.IsViewShow(EUiViewName.DiceGameRewardSettlementView);
		}
		return true;
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideTips value = Config.Value;
		if (!value.UseLoopAnim)
		{
			UiViewSequence.StopSequenceByKey("AutoLoop1");
		}
		else
		{
			UiViewSequence.PlaySequence("AutoLoop1");
		}
	}

	private void OnShowMouseCursor(bool isOn)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		InputDistributeController.Instance.RefreshInputTag();
		if (!isOn || UiManager.Instance.IsViewShow(EUiViewName.GmView) || !IsAllowedViewShow())
		{
			return;
		}
		GuideStep config = GuideStepInfo.Config;
		if (config.TimeScale < 1f)
		{
			TsCharacterController characterController = Global.CharacterController;
			if (characterController != null)
			{
				((APlayerController)characterController).bShowMouseCursor = false;
				SetGameOnlyInputMode();
			}
		}
	}

	private void SetGameOnlyInputMode()
	{
		TsCharacterController characterController = Global.CharacterController;
		if ((UnrealScriptStructProxy)(object)InputModeReply == (UnrealScriptStructProxy)null && !UKuroInputFunctionLibrary.HasInputModeReply(InputModeReply))
		{
			InputModeReply = UKuroInputFunctionLibrary.SetGameOnlyInputMode((APlayerController)(object)characterController, "GuideTipsView设置输入模式");
		}
	}

	private void ReplyGameOnlyInputMode()
	{
		if ((UnrealScriptStructProxy)(object)InputModeReply != (UnrealScriptStructProxy)null)
		{
			UKuroInputFunctionLibrary.ReplyInputMode((APlayerController)(object)Global.CharacterController, InputModeReply);
			InputModeReply = null;
		}
	}

	private void ProcessInput(string? name, float value, InputIdentification _)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (name != null)
		{
			CombineInputMap[name] = value;
			if (!IsAllCombineInputPass())
			{
				return;
			}
		}
		GuideTips value2 = Config.Value;
		string[] rawInputEnums = value2.InputEnums();
		value2 = Config.Value;
		UnbindInput(rawInputEnums, value2.InputEnums());
		DoCloseByFinished();
	}

	protected override void OnDurationChange(float remainDuration)
	{
		if (CountDownItem != null)
		{
			CountDownItem.OnDurationChange(remainDuration);
		}
	}

	private bool IsAllowedViewShow()
	{
		foreach (EUiViewName guideTipsAllowedView in GuideDefine.guideTipsAllowedViews)
		{
			if (UiManager.Instance.IsViewShow(guideTipsAllowedView))
			{
				return true;
			}
		}
		return false;
	}
}
