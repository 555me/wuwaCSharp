using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BusinessTipsPopularityUpView : UiViewBase
{
	private static class EComponentDefine
	{
		public const int Title = 0;

		public const int Name = 1;

		public const int Content = 2;

		public const int ExpItem = 3;

		public const int ConfirmBtn = 4;

		public const int AddValue = 5;

		public const int CurrentValue = 6;

		public const int CurrentBar = 7;

		public const int LastBar = 8;

		public const int LevelUpItem = 9;

		public const int NormalItem = 10;

		public const int RoleSpine = 11;

		public const int LanternItem = 12;

		public const int BgTexture = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBgTexture_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isLevelUp;

		public BusinessTipsPopularityUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsPopularityUpView businessTipsPopularityUpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string resourceId = (isLevelUp ? "EntrustTipsBgBigSuccess" : "EntrustTipsBgNoPromotion");
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
					UniTask val = businessTipsPopularityUpView.SetTextureAsync(resourcePath, businessTipsPopularityUpView.GetTexture(13));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBgTexture_003Ed__20>(ref val2, ref this);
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
	private struct _003CInitRoleSpine_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsPopularityUpView _003C_003E4__this;

		public bool isLevelUp;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsPopularityUpView businessTipsPopularityUpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(businessTipsPopularityUpView.PopularityUpData.RoleId);
					UniTask val = businessTipsPopularityUpView.SetSpineAssetByPath(entrustRoleById.SmallSpineAtlas, entrustRoleById.SmallSpineSkeletonData, businessTipsPopularityUpView.GetSpine(11));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleSpine_003Ed__19>(ref val2, ref this);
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
				ESpineAnimation eSpineAnimation = (isLevelUp ? ESpineAnimation.Success : ESpineAnimation.Idle);
				businessTipsPopularityUpView.GetSpine(11).SetAnimation(0, eSpineAnimation.ToString(), true);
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsPopularityUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsPopularityUpView businessTipsPopularityUpView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0172;
				}
				businessTipsPopularityUpView.PopularityUpData = businessTipsPopularityUpView.OpenParam as MoonChasingPopularityUpData;
				if (businessTipsPopularityUpView.PopularityUpData != null)
				{
					businessTipsPopularityUpView.InitSequenceData();
					businessTipsPopularityUpView.LastBar = businessTipsPopularityUpView.GetSprite(8);
					businessTipsPopularityUpView.CurrentBar = businessTipsPopularityUpView.GetSprite(7);
					businessTipsPopularityUpView.CurrentText = businessTipsPopularityUpView.GetText(6);
					businessTipsPopularityUpView.Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenIntSetterDynamic>((Delegate)new Action<int>(businessTipsPopularityUpView.PlayFillAmount));
					Popularity popularityConfigByValue = MoonChasingBusinessModel.Instance.GetPopularityConfigByValue(businessTipsPopularityUpView.PopularityUpData.CurrentPopularity);
					Popularity popularityConfigByValue2 = MoonChasingBusinessModel.Instance.GetPopularityConfigByValue(businessTipsPopularityUpView.PopularityUpData.LastPopularity);
					businessTipsPopularityUpView.PopularityValue = popularityConfigByValue2.PopularityValue;
					businessTipsPopularityUpView.PlayCount = popularityConfigByValue.Id - popularityConfigByValue2.Id + 1;
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						businessTipsPopularityUpView.InitRoleSpine(businessTipsPopularityUpView.PlayCount > 1),
						businessTipsPopularityUpView.InitBgTexture(businessTipsPopularityUpView.PlayCount > 1)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0172;
				}
				Log.Instance.Error((ELogModule)233, (ELogAuthor)59, "BusinessTipsPopularityUpView无效输入", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0172:
				val.GetResult();
				businessTipsPopularityUpView.InitDialog();
				businessTipsPopularityUpView.InitLantern(businessTipsPopularityUpView.PlayCount > 1);
				businessTipsPopularityUpView.InitTitle();
				businessTipsPopularityUpView.InitBar();
				UUIButtonComponent? button = businessTipsPopularityUpView.GetButton(4);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
				}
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

	protected ULTweener? ExpTweener;

	protected FLTweenIntSetterDynamic? Delegate;

	private MoonChasingPopularityUpData? PopularityUpData;

	protected int PopularityValue;

	private int PlayCount;

	private float TweenTime;

	private UUISprite CurrentBar;

	private UUIText CurrentText;

	private UUISprite LastBar;

	private const float TWEEN_TIME = 2f;

	public BusinessTipsPopularityUpView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUISprite)),
			(8, typeof(UUISprite)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(USpineSkeletonAnimationComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnConfirm)) };
	}

	private void OnConfirm()
	{
		CloseMe();
	}

	private void InitSequenceData()
	{
		if (PopularityUpData.LastPopularity >= PopularityUpData.CurrentPopularity)
		{
			UiViewData uiViewData = new UiViewData();
			uiViewData.StartSequenceName = "Start01";
			UiViewSequence?.SetSequenceName(uiViewData);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterPlayStartSequence()
	{
		UiViewSequence?.PlaySequencePurely("PopStart");
		int currentPopularity = PopularityUpData.CurrentPopularity;
		int lastPopularity = PopularityUpData.LastPopularity;
		int num = currentPopularity - lastPopularity;
		PlayBtnShow();
		if (num > 0)
		{
			StartTween(lastPopularity);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (Delegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(PlayFillAmount));
			Delegate = null;
		}
		StopTween();
		AudioSystem.Instance.ExecuteAction("play_ui_figure_up_2s", (EAudioActionType)0, (Nullable)null);
	}

	protected override void OnAfterDestroy()
	{
		MoonChasingBusinessModel.Instance.SetIsInDelegate(value: false);
	}

	[AsyncStateMachine(typeof(_003CInitRoleSpine_003Ed__19))]
	private UniTask InitRoleSpine(bool isLevelUp)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleSpine_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isLevelUp = isLevelUp;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleSpine_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBgTexture_003Ed__20))]
	private UniTask InitBgTexture(bool isLevelUp)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBgTexture_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isLevelUp = isLevelUp;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBgTexture_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitDialog()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), PopularityUpData.DialogName);
	}

	private void InitLantern(bool isLevelUp)
	{
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(isLevelUp);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(!isLevelUp);
		}
		UUIItem? item3 = GetItem(12);
		if (item3 != null)
		{
			item3.SetUIActive(isLevelUp);
		}
	}

	private void InitTitle()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), PopularityUpData.Title);
	}

	private void InitBar()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Popularity currentPopularityConfig = MoonChasingBusinessModel.Instance.GetCurrentPopularityConfig();
		LguiUtil.Instance.SetLocalTextNew(GetText(1), currentPopularityConfig.PopularityRating);
		int currentPopularity = PopularityUpData.CurrentPopularity;
		int lastPopularity = PopularityUpData.LastPopularity;
		int num = currentPopularity - lastPopularity;
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(num > 0);
		}
		if (num > 0)
		{
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.SetText("+" + num, true);
			}
		}
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			sprite.SetFillAmount((float)lastPopularity / (float)PopularityValue);
		}
		CurrentBar.SetFillAmount((float)lastPopularity / (float)PopularityValue);
		CurrentText.SetText("<color=#ffd52b>" + lastPopularity + "</color>/" + PopularityValue, true);
	}

	private void StartTween(int startValue)
	{
		AudioSystem.Instance.PostEvent("play_ui_figure_up_2s");
		TweenTime = 2f / (float)PlayCount;
		PlayTween(startValue, 1);
	}

	private void PlayTween(int popularityValue, int playCount)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Popularity popularityConfigByValue = MoonChasingBusinessModel.Instance.GetPopularityConfigByValue(popularityValue);
		PopularityValue = popularityConfigByValue.PopularityValue;
		if (PlayCount > playCount)
		{
			CurrentBar.SetFillAmount(1f);
			ExpTweener = ULTweenBPLibrary.IntTo((UObject)(object)GlobalData.World, Delegate, popularityValue, PopularityValue, TweenTime, 0f, (LTweenEase)5);
			ULTweener? expTweener = ExpTweener;
			if (expTweener != null)
			{
				expTweener.OnCompleteCallBack.Bind((Action)(() =>
				{
					OnComplete(PopularityValue, playCount);
				}));
			}
			return;
		}
		int ownCount = MoonChasingModel.Instance.GetPopularityValue();
		CurrentBar.SetFillAmount((float)ownCount / (float)PopularityValue);
		ExpTweener = ULTweenBPLibrary.IntTo((UObject)(object)GlobalData.World, Delegate, popularityValue, ownCount, TweenTime, 0f, (LTweenEase)5);
		ULTweener? expTweener2 = ExpTweener;
		if (expTweener2 != null)
		{
			expTweener2.OnCompleteCallBack.Bind((Action)(() =>
			{
				OnComplete(ownCount, playCount);
			}));
		}
	}

	private void StopTween()
	{
		if (ExpTweener != null)
		{
			ExpTweener.Kill(false);
			ExpTweener = null;
		}
	}

	private void PlayBtnShow()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
		}
		UiViewSequence?.PlaySequencePurely("BtnStart");
	}

	private void PlayFillAmount(int value)
	{
		LastBar.SetFillAmount((float)value / (float)PopularityValue);
		CurrentText.SetText("<color=#ffd52b>" + value + "</color>/" + PopularityValue, true);
	}

	private void OnComplete(int endValue, int playCount)
	{
		StopTween();
		if (playCount < PlayCount)
		{
			PlayTween(endValue, playCount + 1);
			AudioSystem.Instance.PostEvent("play_ui_zhuiyuejie_levelup");
		}
	}
}
