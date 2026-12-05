using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BusinessTipsSettlementModule : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int Title = 0;

		public const int ReturnRatio = 1;

		public const int ConfirmBtn = 2;

		public const int CharacterListItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCharacterListModule_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsSettlementModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsSettlementModule businessTipsSettlementModule = _003C_003E4__this;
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
						goto IL_010c;
					}
					businessTipsSettlementModule.CharacterListModule = new CharacterListModule<CharacterItemWithAdd>(businessTipsSettlementModule.InitCharacterItemWithAdd);
					val2 = businessTipsSettlementModule.CharacterListModule.CreateThenShowByActorAsync(((UActorComponent)businessTipsSettlementModule.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCharacterListModule_003Ed__8>(ref val, ref this);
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
				List<CharacterData> resultCharacterList = MoonChasingBusinessModel.Instance.GetResultData().GetResultCharacterList();
				val2 = businessTipsSettlementModule.CharacterListModule.RefreshByDataAsync(resultCharacterList);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCharacterListModule_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_010c;
				IL_010c:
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsSettlementModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsSettlementModule businessTipsSettlementModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					businessTipsSettlementModule.Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(businessTipsSettlementModule.PlayFillAmount));
					businessTipsSettlementModule.ValueDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(businessTipsSettlementModule.PlayCurrentValue));
					UniTask val = businessTipsSettlementModule.InitCharacterListModule();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	protected CharacterListModule<CharacterItemWithAdd>? CharacterListModule;

	protected ULTweener? ExpTweener;

	protected FLTweenFloatSetterDynamic? Delegate;

	protected FLTweenFloatSetterDynamic? ValueDelegate;

	private const float TWEEN_TIME = 1f;

	private const float VALUE_TIME = 0.5f;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnConfirm)) };
	}

	[AsyncStateMachine(typeof(_003CInitCharacterListModule_003Ed__8))]
	private UniTask InitCharacterListModule()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCharacterListModule_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCharacterListModule_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		DelegationResultData resultData = MoonChasingBusinessModel.Instance.GetResultData();
		if (resultData.IsInvestSuccess)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(resultData.Ratio + "%", true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "Moonfiesta_EventSuccess");
		}
		else
		{
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText("100%", true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "Moonfiesta_EventFail");
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (Delegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(PlayFillAmount));
			Delegate = null;
		}
		if (ValueDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(PlayCurrentValue));
			ValueDelegate = null;
		}
		StopTween();
	}

	private void StopTween()
	{
		if (ExpTweener != null)
		{
			ExpTweener.Kill(false);
			ExpTweener = null;
		}
	}

	private void PlayCharacterRunFinishAction()
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.SetLightProgressWidth();
			item.PlayAddAction();
			item.RefreshAddText();
		}
		ExpTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, Delegate, 0f, 1f, 1f, 0f, (LTweenEase)5);
		ULTweener? expTweener = ExpTweener;
		if (expTweener != null)
		{
			expTweener.OnCompleteCallBack.Bind((Action)OnComplete);
		}
		AudioSystem.Instance.PostEvent("play_ui_figure_up_1s");
	}

	private void PlayCharacterEndAction()
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.PlayEndAction();
		}
	}

	private void PlayCurrentValueTween()
	{
		ExpTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, ValueDelegate, 0f, 1f, 0.5f, 0f, (LTweenEase)5);
	}

	private void OnConfirm()
	{
		MoonChasingController.Instance.OpenTipsFinishView();
	}

	private CharacterItemWithAdd InitCharacterItemWithAdd()
	{
		return new CharacterItemWithAdd();
	}

	private void PlayFillAmount(float value)
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.RefreshProgressAdd(value);
			if (value == 1f)
			{
				item.RefreshProgress(value);
				item.SetLightProgressWidth();
			}
		}
	}

	private void PlayCurrentValue(float value)
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.RefreshCurrentValue(value);
		}
	}

	private void OnComplete()
	{
		PlayCharacterEndAction();
		PlayCurrentValueTween();
	}

	public void StartCharacterAnim()
	{
		MoonChasingBusinessModel.Instance.GetResultData().UseInvestProperData();
		PlayCharacterRunFinishAction();
	}
}
