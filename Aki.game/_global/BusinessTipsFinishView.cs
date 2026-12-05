using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BusinessTipsFinishView : UiViewBase
{
	private static class EComponentDefine
	{
		public const int Texture = 0;

		public const int UnChangeItem = 1;

		public const int NewRecordItem = 2;

		public const int FirstReward = 3;

		public const int SecondReward = 4;

		public const int CharacterListItem = 5;

		public const int ConfirmBtn = 6;

		public const int CaptionItem = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCaptionItem_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsFinishView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsFinishView businessTipsFinishView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					businessTipsFinishView.CaptionItem = new PopupCaptionItem(businessTipsFinishView.GetItem(7));
					int coinItemId = BusinessConfig.Instance.GetCoinItemId();
					int wishItemId = BusinessConfig.Instance.GetWishItemId();
					UniTask val = businessTipsFinishView.CaptionItem.SetCurrencyItemList(new int[2] { coinItemId, wishItemId });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaptionItem_003Ed__9>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsFinishView _003C_003E4__this;

		private DelegationResultData _003CresultData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsFinishView businessTipsFinishView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem? item;
				UUIItem? item2;
				Evaluate evaluateByLevel;
				switch (num)
				{
				default:
				{
					AUIBaseActor? rootActor = businessTipsFinishView.RootActor;
					if (rootActor != null)
					{
						rootActor.OnSequencePlayEvent.Bind((Action<string, string>)businessTipsFinishView.PlayNewAudio);
					}
					businessTipsFinishView.InitSequenceData();
					UUIButtonComponent? button = businessTipsFinishView.GetButton(6);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
					}
					businessTipsFinishView.CharacterListModule = new CharacterListModule<CharacterItemWithLine>(businessTipsFinishView.InitCharacterItem);
					int coinItemId = BusinessConfig.Instance.GetCoinItemId();
					int wishItemId = BusinessConfig.Instance.GetWishItemId();
					businessTipsFinishView.FirstReward = new RewardItem(coinItemId);
					businessTipsFinishView.SecondReward = new RewardItem(wishItemId);
					val2 = UniTask.WhenAll(new UniTask[4]
					{
						businessTipsFinishView.CharacterListModule.CreateThenShowByActorAsync(((UActorComponent)businessTipsFinishView.GetItem(5)).GetOwner()),
						businessTipsFinishView.FirstReward.CreateThenShowByActorAsync(((UActorComponent)businessTipsFinishView.GetItem(3)).GetOwner()),
						businessTipsFinishView.SecondReward.CreateThenShowByActorAsync(((UActorComponent)businessTipsFinishView.GetItem(4)).GetOwner()),
						businessTipsFinishView.InitCaptionItem()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_017b;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017b;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fd;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01fd:
					val.GetResult();
					businessTipsFinishView.FirstReward.UpdateItem(_003CresultData_003E5__2.Gold, _003CresultData_003E5__2.BaseGold, _003CresultData_003E5__2.IsTriggerEvent && _003CresultData_003E5__2.IsInvestSuccess);
					businessTipsFinishView.SecondReward.UpdateItem(_003CresultData_003E5__2.Wish, _003CresultData_003E5__2.BaseWish, isNeedRatio: false);
					item = businessTipsFinishView.GetItem(1);
					if (item != null)
					{
						item.SetUIActive(!_003CresultData_003E5__2.IsBest);
					}
					item2 = businessTipsFinishView.GetItem(2);
					if (item2 != null)
					{
						item2.SetUIActive(_003CresultData_003E5__2.IsBest);
					}
					evaluateByLevel = BusinessConfig.Instance.GetEvaluateByLevel(_003CresultData_003E5__2.EvaluationLevel);
					val2 = businessTipsFinishView.SetTextureAsync(evaluateByLevel.Icon, businessTipsFinishView.GetTexture(0));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_017b:
					val.GetResult();
					_003CresultData_003E5__2 = MoonChasingBusinessModel.Instance.GetResultData();
					val2 = businessTipsFinishView.CharacterListModule.RefreshByDataAsync(_003CresultData_003E5__2.GetResultCharacterList());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_01fd;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CresultData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CresultData_003E5__2 = null;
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

	protected CharacterListModule<CharacterItemWithLine>? CharacterListModule;

	protected RewardItem? FirstReward;

	protected RewardItem? SecondReward;

	protected PopupCaptionItem? CaptionItem;

	private TimerHandle? TimerHandle;

	private const int TWEEN_TIME = 1;

	public BusinessTipsFinishView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action(OnConfirm)) };
	}

	[AsyncStateMachine(typeof(_003CInitCaptionItem_003Ed__9))]
	private UniTask InitCaptionItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaptionItem_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaptionItem_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitSequenceData()
	{
		if (MoonChasingBusinessModel.Instance.GetResultData().EvaluationLevel < 7)
		{
			UiViewData uiViewData = new UiViewData();
			uiViewData.StartSequenceName = "Start01";
			UiViewSequence?.SetSequenceName(uiViewData);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		AudioSystem.Instance.PostEvent("play_ui_figure_up_end");
		RewardItem? firstReward = FirstReward;
		if (firstReward != null)
		{
			UniTaskExtensions.Forget(firstReward.ShowAddValue());
		}
		RewardItem? secondReward = SecondReward;
		if (secondReward == null)
		{
			return;
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(secondReward.ShowAddValue(), (Action)(() =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected Obj, but got Unknown
			TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				TimerHandle = null;
				UUIButtonComponent? button = GetButton(6);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
				}
				UiViewSequence?.PlaySequencePurely("AtnStart");
			}), 1000f, (Stat)null, (string)null, true, 1f);
		})));
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		RemoveTimerHandle();
	}

	private void RemoveTimerHandle()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private CharacterItemWithLine InitCharacterItem()
	{
		return new CharacterItemWithLine();
	}

	private void OnConfirm()
	{
		DelegationResultData resultData = MoonChasingBusinessModel.Instance.GetResultData();
		int popularityValue = MoonChasingModel.Instance.GetPopularityValue();
		MoonChasingPopularityUpData popularityUpData = new MoonChasingPopularityUpData(MoonChasingBusinessModel.Instance.GetPlayerRoleId(), title: (resultData.LastPopularity < popularityValue) ? "Moonfiesta_Title1" : "Moonfiesta_Title2", lastPopularity: resultData.LastPopularity, currentPopularity: popularityValue, dialogName: resultData.GetRoleDialog());
		MoonChasingController.Instance.OpenTipsPopularityUpView(popularityUpData);
	}

	private void PlayNewAudio(string sequenceName, string eventName)
	{
		if (eventName == "New01" && MoonChasingBusinessModel.Instance.GetResultData().IsBest)
		{
			AudioSystem.Instance.PostEvent("play_ui_zhuiyuejie_positive");
		}
	}
}
