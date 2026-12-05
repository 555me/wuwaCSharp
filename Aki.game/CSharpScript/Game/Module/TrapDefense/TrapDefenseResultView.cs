using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseResultView : UiViewBase
{
	private class EMainDefine
	{
		public const int GainItemLayout = 0;

		public const int BtnSkill = 1;

		public const int BtnOrgan = 2;

		public const int BtnGain = 3;

		public const int PanelSuccess = 4;

		public const int PanelFail = 5;

		public const int TxtSubTitle = 6;

		public const int BaseInfoLayout = 7;

		public const int BaseInfoItem = 8;

		public const int PanelExpResult = 9;

		public const int ExpResultItem = 10;

		public const int PanelBuffItemLayout = 11;

		public const int BuffItemGroup = 12;

		public const int PanelBottomBtn = 13;

		public const int BtnConfirmContinue = 14;

		public const int BtnConfirmLeave = 15;

		public const int BtnShare = 16;

		public const int ShareItemContent = 17;

		public const int PanelShareTips = 18;

		public const int BgTexture1 = 19;

		public const int BgTexture2 = 20;

		public const int BgLevel = 21;

		public const int TxtSuccess = 22;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseResultView trapDefenseResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					trapDefenseResultView.PassTime = TimeUtil.Instance.DateFormat2(new DateTime((long)TimeUtil.Instance.GetServerTimeStamp()));
					trapDefenseResultView.BtnSkill = new TrapDefenseResultButton();
					list.Add(trapDefenseResultView.BtnSkill.CreateThenShowByActorAsync(((UActorComponent)trapDefenseResultView.GetItem(1)).GetOwner()));
					trapDefenseResultView.BtnSkill.OnClickCb = trapDefenseResultView.OnClickSkill;
					trapDefenseResultView.BtnOrgan = new TrapDefenseResultButton();
					list.Add(trapDefenseResultView.BtnOrgan.CreateThenShowByActorAsync(((UActorComponent)trapDefenseResultView.GetItem(2)).GetOwner()));
					trapDefenseResultView.BtnOrgan.OnClickCb = trapDefenseResultView.OnClickOrgan;
					trapDefenseResultView.BtnGain = new TrapDefenseResultButton();
					list.Add(trapDefenseResultView.BtnGain.CreateThenShowByActorAsync(((UActorComponent)trapDefenseResultView.GetItem(3)).GetOwner()));
					trapDefenseResultView.BtnGain.OnClickCb = trapDefenseResultView.OnClickGain;
					trapDefenseResultView.BtnContinue = new TrapDefenseResultContinueButton();
					trapDefenseResultView.BtnContinue.OnClickCb = trapDefenseResultView.OnClickContinue;
					list.Add(trapDefenseResultView.BtnContinue.CreateThenShowByActorAsync(((UActorComponent)trapDefenseResultView.GetItem(14)).GetOwner()));
					trapDefenseResultView.ShareItem = new TrapDefenseShareTips();
					list.Add(trapDefenseResultView.ShareItem.CreateThenShowByActorAsync(((UActorComponent)trapDefenseResultView.GetItem(17)).GetOwner()));
					string resultImage = TrapDefenseModel.Instance.GetCurInstToLevelData().Config.ResultImage;
					trapDefenseResultView.SetTextureByPath(resultImage, trapDefenseResultView.GetTexture(21));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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
				trapDefenseResultView.BtnGain.SetUiActive(TrapDefenseModel.Instance.GetCurInstIsRogue());
				ITrapDefenseResultViewInfo trapDefenseResultViewInfo = trapDefenseResultView.OpenParam as ITrapDefenseResultViewInfo;
				trapDefenseResultView.ResultData = trapDefenseResultViewInfo.Notify.Result;
				string startSequenceName = (trapDefenseResultViewInfo.NeedShowViewAnim ? "ShowView" : "Start");
				trapDefenseResultView.NeedShowViewAnim = trapDefenseResultViewInfo.NeedShowViewAnim;
				trapDefenseResultView.UiViewSequence.StartSequenceName = startSequenceName;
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
	private struct _003COpenShareView_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UTexture2D> _003C_003Eu__2;

		private Awaiter<int?> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseResultView trapDefenseResultView = _003C_003E4__this;
			try
			{
				if ((uint)num > 2u)
				{
					trapDefenseResultView.SetShareState(state: false);
					EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: false);
				}
				try
				{
					Awaiter val3;
					Awaiter<UTexture2D> val2;
					Awaiter<int?> val;
					UTexture2D result;
					PhotoSaveViewParam param;
					switch (num)
					{
					default:
					{
						UniTask val4 = trapDefenseResultView.WaitFrame();
						val3 = val4.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenShareView_003Ed__24>(ref val3, ref this);
							return;
						}
						goto IL_0098;
					}
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0098;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00fa;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_00fa:
						result = val2.GetResult();
						param = new PhotoSaveViewParam
						{
							ScreenShot = false,
							IsHiddenBattleView = false,
							HandBookPhotoData = null,
							BabelTowerSettlementViewData = null,
							PrepareFullScreenShot = true,
							GachaData = null,
							FragmentMemory = null,
							RoleSkinData = null,
							ExternalTexture = result,
							DateText = trapDefenseResultView.PassTime,
							ShareId = 8,
							LogoConfigName = "TrapDefenseLogo",
							LogoLeft = true
						};
						val = UiManager.Instance.OpenViewAsync(EUiViewName.PhotoSaveView, param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenShareView_003Ed__24>(ref val, ref this);
							return;
						}
						break;
						IL_0098:
						val3.GetResult();
						val2 = ScreenShotManager.TakeFullScreenShotToTextureAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture2D>, _003COpenShareView_003Ed__24>(ref val2, ref this);
							return;
						}
						goto IL_00fa;
					}
					val.GetResult();
				}
				catch (Exception ex)
				{
					if (ex != null)
					{
						Log.Instance.ErrorWithStack((ELogModule)17, (ELogAuthor)44, "打开分享界面异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					}
					else
					{
						Log.Instance.Error((ELogModule)17, (ELogAuthor)44, "打开分享界面异常", new ReadOnlySpan<(string, object)>(("error", (object)ex)));
					}
				}
				finally
				{
					if (num < 0)
					{
						EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: false);
						trapDefenseResultView.SetShareState(state: true);
					}
				}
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
	private struct _003CWaitFrame_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
					{
						promise.TrySetResult();
					}), (Stat)null, (string)null);
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitFrame_003Ed__25>(ref val, ref this);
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

	protected TrapDefenseResultButton BtnSkill;

	protected TrapDefenseResultButton BtnOrgan;

	protected TrapDefenseResultButton BtnGain;

	protected TrapDefenseResultContinueButton BtnContinue;

	protected GenericLayout<TrapDefenseResultInfoItem, ITrapDefensePauseInfo> BattleResultInfo;

	protected TrapDefenseShareTips ShareItem;

	protected GenericLayout<TrapDefenseResultResultItem, ITrapDefenseResultInfo> ExpLayout;

	protected GenericLayout<TrapDefenseResultUnlockTab, ITrapDefenseResultUnlockTab> UnlockLayout;

	protected string PassTime;

	protected TrapDefenseResultInfo ResultData;

	protected bool NeedShowViewAnim;

	public TrapDefenseResultView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 23;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUITexture));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		num2++;
		span[num2] = (22, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (15, new Action(OnClickLeave));
		num++;
		span2[num] = (16, new Action(OnClickShared));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnStartStar));
		EventSystem.Instance.Add(EEventName.TrapDefenseOnSystemInfoNotify, (Action)OnSystemNotify);
		EventSystem.Instance.Add(EEventName.TrapDefenseBdBuffAllUpdate, (Action)OnSystemNotify);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnStartStar));
		EventSystem.Instance.Remove(EEventName.TrapDefenseOnSystemInfoNotify, (Action)OnSystemNotify);
		EventSystem.Instance.Remove(EEventName.TrapDefenseBdBuffAllUpdate, (Action)OnSystemNotify);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(7);
		Func<TrapDefenseResultInfoItem> gridProxyCreateFunction = CreateItem;
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		BattleResultInfo = new GenericLayout<TrapDefenseResultInfoItem, ITrapDefensePauseInfo>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		ExpLayout = new GenericLayout<TrapDefenseResultResultItem, ITrapDefenseResultInfo>((UUILayoutBase)(object)GetVerticalLayout(9), CreateExpItem);
		UnlockLayout = new GenericLayout<TrapDefenseResultUnlockTab, ITrapDefenseResultUnlockTab>((UUILayoutBase)(object)GetVerticalLayout(11), CreateAwardTab);
	}

	protected override void OnBeforeShow()
	{
		BindRedDot();
		TrapDefenseLevelData curInstToLevelData = TrapDefenseModel.Instance.GetCurInstToLevelData();
		string textStringId = curInstToLevelData.Config.ModeType switch
		{
			1 => "TowerDefense_Ending_MainTypeTitle_Text", 
			2 => "TowerDefense_Ending_RougeTypeTitle_Text", 
			3 => "TowerDefense_Ending_RougeTypeTitle_Text", 
			_ => "TowerDefense_Ending_RougeTypeTitle_Text", 
		};
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(curInstToLevelData.Config.Name, curInstToLevelData.Config.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(multiTextByKey));
		OnSuccessResult(ResultData.Success || curInstToLevelData.Config.ModeType == 3);
		RefreshExpLayout();
		InitUnlockLayout();
		BtnContinue.SetUiActive(visibility: true);
		TrapDefenseLevelData nextLevelData = TrapDefenseModel.Instance.GetNextLevelData(curInstToLevelData);
		if (nextLevelData != null && nextLevelData.IsUnlock && ResultData.Success)
		{
			BtnContinue.ShowText("TrapDefense_Result_Continue");
		}
		else
		{
			BtnContinue.ShowText("TrapDefense_Result_Retry");
		}
		List<ITrapDefensePauseInfo> list = new List<ITrapDefensePauseInfo>();
		list.Add(new TrapDefensePauseInfo
		{
			Type = ETrapDefensePauseInfoType.Health,
			Value = ResultData.Health
		});
		list.Add(new TrapDefensePauseInfo
		{
			Type = ETrapDefensePauseInfoType.BatchPassed,
			Value = ResultData.Wave,
			MaxBatch = ResultData.MaxWave
		});
		BattleResultInfo.RefreshByData(list, null, playGridAnim: true);
	}

	protected override void OnBeforeHide()
	{
		foreach (TrapDefenseResultResultItem layoutItem in ExpLayout.GetLayoutItemList())
		{
			layoutItem.EndStarAnim();
		}
		UnbindRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		BtnSkill = null;
		BtnOrgan = null;
		BtnGain = null;
		BattleResultInfo = null;
		ExpLayout = null;
		UnlockLayout = null;
		ShareItem = null;
		ResultData = null;
	}

	protected void BindRedDot()
	{
		BtnSkill.BindRedDot(ERedDotName.TrapDefenseTalentTree);
	}

	protected void UnbindRedDot()
	{
		BtnSkill.UnBindRedDot();
	}

	protected void OnSuccessResult(bool isSuccess)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(isSuccess);
		}
		if (isSuccess)
		{
			string textStringId = ((TrapDefenseModel.Instance.GetCurInstToLevelData().Config.ModeType == 3) ? "TrapDefenseChallengeSuccess_Endless" : "TrapDefenseChallengeSuccess_Normal");
			LguiUtil.Instance.SetLocalTextNew(GetText(22), textStringId);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!isSuccess);
		}
		string resourceId = (isSuccess ? "TrapDefenseResultSuccess1" : "TrapDefenseResultFail1");
		string resourceId2 = (isSuccess ? "TrapDefenseResultSuccess2" : "TrapDefenseResultFail2");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(resourceId2);
		SetTextureByPath(resourcePath, GetTexture(19));
		SetTextureByPath(resourcePath2, GetTexture(20));
		bool flag = ChannelController.Instance.CouldShare();
		UUIButtonComponent? button = GetButton(16);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(isSuccess & flag);
		}
		bool flag2 = ChannelModel.Instance.CouldGetShareReward(EShareActionId.TrapDefense);
		UUIItem? item3 = GetItem(18);
		if (item3 != null)
		{
			item3.SetUIActive(flag2 & isSuccess);
		}
	}

	[AsyncStateMachine(typeof(_003COpenShareView_003Ed__24))]
	private UniTask OpenShareView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenShareView_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenShareView_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitFrame_003Ed__25))]
	private UniTask WaitFrame()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitFrame_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitFrame_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetShareState(bool state)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(state);
		}
		UUIItem? item2 = GetItem(13);
		if (item2 != null)
		{
			item2.SetUIActive(state);
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(9);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(state);
		}
		UUIItem? item3 = GetItem(18);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		RefreshUnlockLayout(state);
	}

	private void RefreshExpLayout()
	{
		List<ITrapDefenseResultInfo> list = new List<ITrapDefenseResultInfo>();
		int starRatingConditionsLength = TrapDefenseModel.Instance.GetCurInstToLevelData().Config.StarRatingConditionsLength;
		int value = (NeedShowViewAnim ? ResultData.FinalTarget.Count : ResultData.PreTarget.Count);
		TrapDefenseResultInfo item = new TrapDefenseResultInfo
		{
			Type = ETrapDefenseResultType.Star,
			Value = starRatingConditionsLength,
			History = value,
			Total = ResultData.FinalTarget.Count
		};
		list.Add(item);
		if (ResultData.RewardLevelUpPoint > 0)
		{
			TrapDefenseResultInfo item2 = new TrapDefenseResultInfo
			{
				Type = ETrapDefenseResultType.Coin,
				Value = ResultData.RewardLevelUpPoint
			};
			list.Add(item2);
		}
		ExpLayout?.RefreshByData(list, null, playGridAnim: true);
	}

	private void InitUnlockLayout()
	{
		List<ITrapDefenseResultUnlockTab> unlockList = GetUnlockList();
		List<ITrapDefenseResultUnlockTab> sharedList = GetSharedList();
		List<ITrapDefenseResultUnlockTab> list = new List<ITrapDefenseResultUnlockTab>();
		list.AddRange(unlockList);
		list.AddRange(sharedList);
		UnlockLayout?.RefreshByData(list, () =>
		{
			RefreshUnlockLayout(isUnlock: true);
		}, playGridAnim: true);
	}

	private List<ITrapDefenseResultUnlockTab> GetUnlockList()
	{
		List<ITrapDefenseResultUnlockTab> list = new List<ITrapDefenseResultUnlockTab>();
		List<ITrapDefenseResultUnlockInfo> list2 = new List<ITrapDefenseResultUnlockInfo>();
		List<ITrapDefenseResultUnlockInfo> list3 = new List<ITrapDefenseResultUnlockInfo>();
		bool? isNewUnlock = (NeedShowViewAnim ? ((bool?)null) : new bool?(true));
		foreach (int item6 in ResultData.UnlockAuxiliary)
		{
			ITrapDefenseMachineIdInfo info = new ITrapDefenseMachineIdInfo
			{
				MachineType = ETrapDefenseMachineType.Auxiliary,
				DataType = item6,
				Level = 1,
				Branch = 0
			};
			TrapDefenseResultUnlockInfo item = new TrapDefenseResultUnlockInfo
			{
				Type = ETrapDefenseResultUnlockType.Organ,
				Id = TrapDefenseModel.Instance.ComposeMachineId(info),
				IsNewUnlock = isNewUnlock
			};
			list2.Add(item);
		}
		foreach (int item7 in ResultData.UnlockBuilding)
		{
			ITrapDefenseMachineIdInfo info2 = new ITrapDefenseMachineIdInfo
			{
				MachineType = ETrapDefenseMachineType.Building,
				DataType = item7,
				Level = 1,
				Branch = 0
			};
			TrapDefenseResultUnlockInfo item2 = new TrapDefenseResultUnlockInfo
			{
				Type = ETrapDefenseResultUnlockType.Organ,
				Id = TrapDefenseModel.Instance.ComposeMachineId(info2),
				IsNewUnlock = isNewUnlock
			};
			list2.Add(item2);
		}
		if (list2.Count > 0)
		{
			ITrapDefenseResultUnlockTab item3 = new ITrapDefenseResultUnlockTab
			{
				Type = ETrapDefenseResultUnlockType.Organ,
				DataList = list2
			};
			list.Add(item3);
		}
		foreach (int unlockBd in ResultData.UnlockBds)
		{
			TrapDefenseResultUnlockInfo item4 = new TrapDefenseResultUnlockInfo
			{
				Type = ETrapDefenseResultUnlockType.Bd,
				Id = unlockBd,
				IsNewUnlock = isNewUnlock
			};
			list3.Add(item4);
		}
		if (list3.Count > 0)
		{
			ITrapDefenseResultUnlockTab item5 = new ITrapDefenseResultUnlockTab
			{
				Type = ETrapDefenseResultUnlockType.Bd,
				DataList = list3
			};
			list.Add(item5);
		}
		return list;
	}

	private List<ITrapDefenseResultUnlockTab> GetSharedList()
	{
		List<ITrapDefenseResultUnlockTab> list = new List<ITrapDefenseResultUnlockTab>();
		List<ITrapDefenseResultUnlockInfo> list2 = new List<ITrapDefenseResultUnlockInfo>();
		List<ITrapDefenseResultUnlockInfo> list3 = new List<ITrapDefenseResultUnlockInfo>();
		foreach (TrapDefenseBuildingSlotData slotDatum in TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetSlotData())
		{
			TrapDefenseBuildingDevelopItemData slotData = slotDatum.GetSlotData();
			if (slotData != null)
			{
				ITrapDefenseMachineIdInfo info = new ITrapDefenseMachineIdInfo
				{
					MachineType = (slotData.IsBuilding ? ETrapDefenseMachineType.Building : ETrapDefenseMachineType.Auxiliary),
					DataType = slotData.GetDataType(),
					Level = slotData.GetLevel(),
					Branch = slotData.GetBranch()
				};
				TrapDefenseResultUnlockInfo item = new TrapDefenseResultUnlockInfo
				{
					Type = ETrapDefenseResultUnlockType.OrganShare,
					Id = TrapDefenseModel.Instance.ComposeMachineId(info)
				};
				list2.Add(item);
			}
		}
		if (list2.Count > 0)
		{
			ITrapDefenseResultUnlockTab item2 = new ITrapDefenseResultUnlockTab
			{
				Type = ETrapDefenseResultUnlockType.OrganShare,
				DataList = list2
			};
			list.Add(item2);
		}
		foreach (var (id, trapDefenseBdData2) in TrapDefenseModel.Instance.RougeModeData.BdDataMap)
		{
			if (trapDefenseBdData2.GetCurrentActiveProgressNum() != 0 && !trapDefenseBdData2.IsZeroBdType())
			{
				TrapDefenseResultUnlockInfo item3 = new TrapDefenseResultUnlockInfo
				{
					Type = ETrapDefenseResultUnlockType.BdShare,
					Id = id,
					NeedUnlockBar = false,
					ForShare = true
				};
				list3.Add(item3);
				if (list3.Count >= 4)
				{
					break;
				}
			}
		}
		if (list3.Count > 0)
		{
			ITrapDefenseResultUnlockTab item4 = new ITrapDefenseResultUnlockTab
			{
				Type = ETrapDefenseResultUnlockType.BdShare,
				DataList = list3
			};
			list.Add(item4);
		}
		return list;
	}

	private void RefreshUnlockLayout(bool isUnlock)
	{
		foreach (TrapDefenseResultUnlockTab layoutItem in UnlockLayout.GetLayoutItemList())
		{
			layoutItem.SetUiActive(layoutItem.IsShared != isUnlock);
		}
	}

	private void OnClickSkill()
	{
		TrapDefenseModel.Instance.OpenViewTalentTree();
	}

	private void OnClickOrgan()
	{
		TrapDefenseController.Instance.OpenOrganDevelop(isInDungeon: false, this);
	}

	private void OnClickGain()
	{
		TrapDefenseModel.Instance.OpenViewBdSum();
	}

	private void OnClickContinue()
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		AudioSystem.Instance.ExecuteAction("play_2_6_tower_defence_music_ingame", (EAudioActionType)0, (Nullable)null);
		TrapDefenseLevelData levelData = TrapDefenseModel.Instance.GetCurInstToLevelData();
		if (levelData == null)
		{
			return;
		}
		TrapDefenseLevelData nextLevelData = TrapDefenseModel.Instance.GetNextLevelData(levelData);
		if (ResultData.Success && nextLevelData != null && nextLevelData.IsUnlock)
		{
			if (nextLevelData.Config.ModeType == 1)
			{
				TrapDefenseModel.Instance.OpenViewMainLevelMode(nextLevelData.Id, (ETrapDefenseDifficultyLevel)nextLevelData.Config.Difficulty, false);
			}
			else
			{
				TrapDefenseModel.Instance.OpenViewRougeLevelMode(nextLevelData.Id, false);
			}
		}
		else if (!TrapDefenseModel.Instance.CheckNextLevelThreshold(levelData, cb, this))
		{
			UniTaskExtensions.Forget<bool>(TrapDefenseController.Instance.RequestChallenge(levelData));
		}
		void cb()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(TrapDefenseController.Instance.RequestChallenge(levelData));
		}
	}

	private void OnClickLeave()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		AudioSystem.Instance.ExecuteAction("play_2_6_tower_defence_music_ingame", (EAudioActionType)0, (Nullable)null);
		TrapDefenseModel.Instance.NeedOpenMainView = true;
		UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0));
	}

	private void OnClickShared()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OpenShareView());
	}

	private TrapDefenseResultInfoItem CreateItem()
	{
		return new TrapDefenseResultInfoItem();
	}

	private TrapDefenseResultResultItem CreateExpItem()
	{
		return new TrapDefenseResultResultItem();
	}

	private TrapDefenseResultUnlockTab CreateAwardTab()
	{
		return new TrapDefenseResultUnlockTab();
	}

	private void OnStartStar(string name)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		if (name != "Start")
		{
			return;
		}
		foreach (TrapDefenseResultResultItem layoutItem in ExpLayout.GetLayoutItemList())
		{
			layoutItem.PlayStarIn();
		}
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			foreach (TrapDefenseResultUnlockTab layoutItem2 in UnlockLayout.GetLayoutItemList())
			{
				layoutItem2.PlayUnlockAnim();
			}
		}), 500f, (Stat)null, (string)null, true, 1f);
	}

	private void OnSystemNotify()
	{
		InitUnlockLayout();
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "HighestRecord")
		{
			UUIItem val = ExpLayout?.GetItemByIndex(0);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
