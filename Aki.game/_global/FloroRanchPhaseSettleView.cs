using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchPhaseSettleView : UiViewBase
{
	private class EComponents
	{
		public const int TextureTitleBg = 0;

		public const int TextTitle = 1;

		public const int TextDescription = 2;

		public const int TextTarget = 3;

		public const int TextCurNum = 4;

		public const int BtnSure = 5;

		public const int BtnText = 6;

		public const int ItemChatBubble = 7;

		public const int TextChatBubble = 8;

		public const int ItemComplete = 9;

		public const int ItemNotComplete = 10;

		public const int SpineRole = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchPhaseSettleView _003C_003E4__this;

		private FloroRanchActivityData _003CactivityData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchPhaseSettleView floroRanchPhaseSettleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e7;
				}
				_003CactivityData_003E5__2 = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
				if (_003CactivityData_003E5__2 != null)
				{
					int playerGender = (int)PlayerInfoModel.Instance.GetPlayerGender();
					FloroRanchActivity floroRanchParamConfig = _003CactivityData_003E5__2.GetFloroRanchParamConfig();
					string[] array = floroRanchParamConfig.Spine();
					string[] array2 = floroRanchParamConfig.SpineSkeletonData();
					int num2 = ((playerGender >= 0 && playerGender < array.Length && playerGender < array2.Length) ? playerGender : 0);
					string atlasPath = array[num2];
					string skeletonPath = array2[num2];
					UniTask val2 = floroRanchPhaseSettleView.SetSpineAssetByPath(atlasPath, skeletonPath, floroRanchPhaseSettleView.GetSpine(11));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00e7;
				}
				goto end_IL_000e;
				IL_00e7:
				val.GetResult();
				bool flag = _003CactivityData_003E5__2.ActivityDataType == EFloroRanchActivityDataType.Weekly;
				float num3 = 0.96f * (flag ? 0.255f : 1f);
				UActorComponent componentByClass = ((UActorComponent)floroRanchPhaseSettleView.GetSpine(11)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				((USceneComponent)((componentByClass is UUIItem) ? componentByClass : null)).SetRelativeScale3D(new FVector(num3, num3, num3));
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CactivityData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CactivityData_003E5__2 = null;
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

	private int EventHandle;

	private long StageTarget;

	private bool IsSuccess;

	private bool IsSettle;

	private Action<bool>? CloseCallback;

	public FloroRanchPhaseSettleView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickSureBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		FloroRanchActivityData currentActivityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		FloroRanchPhaseSettleViewParam floroRanchPhaseSettleViewParam = (FloroRanchPhaseSettleViewParam)OpenParam;
		FloroRanchStageEnd stageEndData = floroRanchPhaseSettleViewParam.StageEndData;
		CloseCallback = floroRanchPhaseSettleViewParam.CloseCallback;
		int curStage = FloroRanchGamePlayModel.Instance.CurStage;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "FloroRanchStageResult", new _003C_003Ez__ReadOnlySingleElementList<object>(curStage));
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		int maxStage = currentActivityData.GetFloroRanchSubDungeonData(subInstanceId).GetMaxStage();
		bool flag = curStage >= maxStage;
		IsSuccess = stageEndData.Win;
		string textStringId = ((flag || !IsSuccess) ? "Farm_Confirm" : "Farm_NewState");
		LguiUtil.Instance.SetLocalTextNew(GetText(6), textStringId);
		StageTarget = FloroRanchGamePlayModel.Instance.GetStageTarget();
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(FloroRanchModel.Instance.GetCoinText(StageTarget), true);
		}
		string coinText = FloroRanchModel.Instance.GetCoinText(stageEndData.TotalCoin);
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(coinText.ToString(), true);
		}
		string textStringId2 = (IsSuccess ? "FloroRanchStageSuccess" : "FloroRanchStageFail");
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId2);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(IsSuccess);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(!IsSuccess);
		}
		ESpineAnimation eSpineAnimation = (IsSuccess ? ESpineAnimation.Success : ESpineAnimation.Fail);
		USpineSkeletonAnimationComponent? spine = GetSpine(11);
		if (spine != null)
		{
			spine.SetAnimation(0, eSpineAnimation.ToString(), true);
		}
		FloroRanchAudioData? floroRanchRandomAudioDataByType = FloroRanchModel.Instance.GetFloroRanchRandomAudioDataByType(IsSuccess ? EFloroRanchAudioType.StageSuccess : EFloroRanchAudioType.StageFail, currentActivityData.GetVoiceCharacterType());
		string text3 = floroRanchRandomAudioDataByType?.GetAudioText();
		string text4 = floroRanchRandomAudioDataByType?.GetAudioEvent();
		if (string.IsNullOrEmpty(text3))
		{
			UUIItem? item3 = GetItem(7);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), text3);
			if (!string.IsNullOrEmpty(text4))
			{
				EventHandle = AudioSystem.Instance.PostEvent(text4);
			}
			UUIItem? item4 = GetItem(7);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
		}
		if (IsSuccess)
		{
			GetSpine(11).SetAnimation(0, "success", false).AnimationComplete.Add((Action<UTrackEntry>)((UTrackEntry? _) =>
			{
				GetSpine(11).SetAnimation(0, "success_loop", true);
			}));
		}
		else
		{
			GetSpine(11).SetAnimation(0, "fail", false).AnimationComplete.Add((Action<UTrackEntry>)((UTrackEntry? _) =>
			{
				GetSpine(11).SetAnimation(0, "fail_loop", true);
			}));
		}
	}

	private void OnClickSureBtn()
	{
		FloroRanchActivityData currentActivityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		int id = currentActivityData.Id;
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		if (IsSuccess)
		{
			FloroRanchController.Instance.SendFloroRanchPlayTributeRequest(id, subInstanceId, (FloroRanchPlayTributeResponse? response) =>
			{
				IsSettle = response.Settle;
				if (EventHandle != 0)
				{
					AudioSystem.Instance.ExecuteAction(EventHandle, (EAudioActionType)0, (Nullable)null);
				}
				CloseMe();
				if (CloseCallback != null)
				{
					CloseCallback(IsSettle);
				}
			});
		}
		else
		{
			if (EventHandle != 0)
			{
				AudioSystem.Instance.ExecuteAction(EventHandle, (EAudioActionType)0, (Nullable)null);
			}
			IsSettle = true;
			CloseMe();
			if (CloseCallback != null)
			{
				CloseCallback(IsSettle);
			}
		}
	}
}
