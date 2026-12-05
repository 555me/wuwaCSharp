using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUp37View : ActivitySubViewBase
{
	private class ENode
	{
		public const int BtnHelpInfo = 0;

		public const int TextTime = 1;

		public const int TextTitle = 2;

		public const int BtnMagnifier = 3;

		public const int BtnArrowRight = 4;

		public const int BtnArrowLeft = 5;

		public const int PanelPageHorizontal = 6;

		public const int PanelPage = 7;

		public const int TextTips = 8;

		public const int BtnCommon = 9;

		public const int ItemRedDot = 10;

		public const int PanelDone = 11;

		public const int PanelItem = 12;

		public const int TextTips2 = 13;

		public const int PanelNum = 14;

		public const int TextCurrentScore = 15;

		public const int SpriteProgressBar = 16;

		public const int BtnCommon2 = 17;

		public const int TextureImage = 18;

		public const int PanelVideo = 19;

		public const int TextureVideo = 20;

		public const int MaxTipsItem = 21;

		public const int FirstRewardEffectItem = 22;

		public const int BtnFullScreen = 23;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadVideoMaterial_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUp37View _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUp37View totalTopUp37View = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				if (!totalTopUp37View.VideoMaterialLoaded)
				{
					totalTopUp37View.VideoMaterialLoaded = true;
					string text = UiResourceConfig.Instance?.GetResourcePath("M_VideoTextureMat_TextureClip");
					UniTask val2 = totalTopUp37View.SetTextureCustomMaterialAsync(text ?? "", totalTopUp37View.GetTexture(20));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadVideoMaterial_003Ed__50>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				goto end_IL_000e;
				IL_00a3:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideSelfAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUp37View _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUp37View totalTopUp37View = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					totalTopUp37View.ApplyVolumeState("mute", "离开页签");
					totalTopUp37View.StopMusic();
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideSelfAsync_003Ed__28>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowSelfAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUp37View _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUp37View totalTopUp37View = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					totalTopUp37View.MusicResumed = false;
					totalTopUp37View.ApplyVolumeState("mute", "进页签常态");
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowSelfAsync_003Ed__27>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUp37View _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUp37View totalTopUp37View = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem? item = totalTopUp37View.GetItem(12);
					AActor actor = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					totalTopUp37View.RewardListPanel = new TotalTopUp37RewardListPanel();
					UniTask val = totalTopUp37View.RewardListPanel.CreateByActorAsync(actor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val2, ref this);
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
				totalTopUp37View.RewardListPanel.SetUiActive(visibility: true);
				UUIItem? item2 = totalTopUp37View.GetItem(10);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				AUIBaseActor? rootActor = totalTopUp37View.RootActor;
				if (rootActor != null)
				{
					rootActor.OnSequencePlayEvent.Bind((Action<string, string>)totalTopUp37View.OnSequencePlayEvent);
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

	private const int HELP_ID = 516;

	private const string PROGRESS_SCORE_FORMAT = "<size=64>{0}/</size>{1}";

	private const string VIDEO_NAME = "TotalTopUp37View";

	private const string VIDEO_MATERIAL_ID = "M_VideoTextureMat_TextureClip";

	private const string SWITCH_SEQUENCE_NAME = "Switch";

	private const double ROTATION_SWITCH_INTERVAL = 0.3;

	private const string VIDEO_VOLUME_STATE_GROUP = "ui_video_volume";

	private const string VIDEO_VOLUME_MUTE = "mute";

	private const string VIDEO_VOLUME_NORMAL = "normal";

	private const string VIDEO_VOLUME_NONE = "none";

	private TotalTopUp37RewardListPanel? RewardListPanel;

	private float ProgressBarMaxWidth;

	private int CurrentRotationIndex;

	private int PendingRotationIndex;

	private double NextRotationSwitchTime;

	private float RotationElapsedMs;

	private bool AutoRotateEnabled;

	private readonly List<UUIItem> PageDotSprites = new List<UUIItem>();

	private MediaPlayer? VideoPlayer;

	private bool VideoMaterialLoaded;

	private string CurrentVideoPath = "";

	private string CurrentMusicName = "";

	private int MusicHandle;

	private bool MusicResumed;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIText)),
			(16, typeof(UUISprite)),
			(17, typeof(UUIButtonComponent)),
			(18, typeof(UUITexture)),
			(19, typeof(UUIItem)),
			(20, typeof(UUITexture)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickHelp)),
			(9, new Action(OnClickFirstReward)),
			(17, new Action(OnClickGotoStore)),
			(5, new Action(OnClickArrowLeft)),
			(4, new Action(OnClickArrowRight)),
			(3, new Action(OnClickPreviewReward)),
			(23, new Action(OnClickMagnifier))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (sequenceName == "Switch" && eventName == "Switch")
		{
			ApplyRotationIndex(PendingRotationIndex);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowSelfAsync_003Ed__27))]
	protected override UniTask OnBeforeShowSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowSelfAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowSelfAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideSelfAsync_003Ed__28))]
	protected override UniTask OnBeforeHideSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideSelfAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideSelfAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		ApplyVolumeState("mute", "切走活动页暂停视频与音乐");
		VideoPlayer?.PauseVideo("TotalTopUp37View");
		PauseMusic();
	}

	protected override void OnBeforeShow()
	{
		VideoPlayer?.ResumeVideo("TotalTopUp37View");
		if (MusicResumed)
		{
			ResumeMusic();
		}
	}

	protected override void OnStart()
	{
		UUISprite? sprite = GetSprite(16);
		ProgressBarMaxWidth = ((sprite != null) ? ((UUIItem)sprite).GetWidth() : 0f);
		TotalTopUpData totalTopUpData = ActivityBaseData as TotalTopUpData;
		Refresh(totalTopUpData);
		StartRotation(totalTopUpData.PageViewModel);
	}

	protected override void OnRefreshView()
	{
		TotalTopUpUtil.Debug("TotalTopUp37View刷新", default(ReadOnlySpan<(string, object)>));
		TotalTopUpData data = ActivityBaseData as TotalTopUpData;
		Refresh(data);
	}

	protected override void OnTimer(float gap)
	{
		if (ActivityBaseData is TotalTopUpData totalTopUpData)
		{
			double serverTime = TimeUtil.Instance.GetServerTime();
			double time = (double)totalTopUpData.EndOpenTime - serverTime;
			RefreshTime(time);
			TickRotation(gap);
		}
	}

	private void Refresh(TotalTopUpData data)
	{
		TotalTopUpPageViewModel pageViewModel = data.PageViewModel;
		RewardListPanel?.Refresh(pageViewModel);
		ReapplyCurrentRotationMark();
		RefreshFirstReward(pageViewModel);
		RefreshProgress(pageViewModel);
	}

	private void ReapplyCurrentRotationMark()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TotalTopUpRotation> rotationList = GetRotationList();
		if (CurrentRotationIndex >= 0 && CurrentRotationIndex < rotationList.Count)
		{
			TotalTopUp37RewardListPanel? rewardListPanel = RewardListPanel;
			if (rewardListPanel != null)
			{
				TotalTopUpRotation val = rotationList[CurrentRotationIndex];
				rewardListPanel.MarkPreview(val.Id);
			}
		}
	}

	private void RefreshFirstReward(TotalTopUpPageViewModel viewModel)
	{
		TotalTopUpPageRewardViewModel obj = ((viewModel.RewardViewModels.Count > 0) ? viewModel.RewardViewModels[0] : null);
		bool uIActive = obj != null && obj.State == ETotalTopUpRewardState.CanClaim;
		bool uIActive2 = obj != null && obj.State == ETotalTopUpRewardState.Claimed;
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive2);
		}
		UUIItem? item3 = GetItem(22);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive);
		}
	}

	private void RefreshProgress(TotalTopUpPageViewModel viewModel)
	{
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("CurrentScore", viewModel.CurrentScore);
		buffer[1] = ("NextScore", viewModel.NextScore);
		buffer[2] = ("ProgressPercent", viewModel.ProgressPercent);
		TotalTopUpUtil.Debug("TotalTopUp37View进度刷新", buffer);
		UUIText? text = GetText(15);
		if (text != null)
		{
			text.SetText(StringUtils.Format("<size=64>{0}/</size>{1}", new string[2]
			{
				$"{viewModel.CurrentScore}",
				$"{viewModel.NextScore}"
			}), true);
		}
		UUISprite? sprite = GetSprite(16);
		if (sprite != null)
		{
			((UUIItem)sprite).SetWidth(ProgressBarMaxWidth * viewModel.ProgressPercent);
		}
		bool flag = viewModel.ProgressPercent >= 1f;
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(13);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		UUIItem? item3 = GetItem(14);
		if (item3 != null)
		{
			item3.SetUIActive(!flag);
		}
	}

	private void RefreshTime(double time)
	{
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(time);
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text, "TotalTopUp_1001", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText ?? ""));
	}

	private void StartRotation(TotalTopUpPageViewModel viewModel)
	{
		IReadOnlyList<TotalTopUpRotation> rotationList = viewModel.RotationList;
		if (rotationList.Count <= 0)
		{
			AutoRotateEnabled = false;
			SetRotationBoardActive(active: false);
			return;
		}
		SetRotationBoardActive(active: true);
		InitPageDots(rotationList.Count);
		AutoRotateEnabled = true;
		ApplyRotationIndex(0);
	}

	private void InitPageDots(int count)
	{
		PageDotSprites.Clear();
		UUIItem item = GetItem(7);
		if (item == null)
		{
			return;
		}
		UUIItem parentAsUIItem = item.GetParentAsUIItem();
		AActor owner = ((UActorComponent)item).GetOwner();
		for (int i = 0; i < count; i++)
		{
			UUIItem val = (UUIItem)((i == 0) ? ((object)item) : ((object)DuplicatePageDot(owner, parentAsUIItem)));
			if (val != null)
			{
				UUIItem item2 = val.GetAttachUIChildren().Get(0);
				PageDotSprites.Add(item2);
			}
		}
	}

	private UUIItem? DuplicatePageDot(AActor? templateActor, UUIItem? parentItem)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (templateActor == null)
		{
			return null;
		}
		AActor? val = LguiUtil.Instance.DuplicateActor(templateActor, (USceneComponent?)(object)parentItem);
		UActorComponent obj = ((val != null) ? val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		return (UUIItem?)(object)((obj is UUIItem) ? obj : null);
	}

	private void RefreshPageDot(int currentIndex)
	{
		for (int i = 0; i < PageDotSprites.Count; i++)
		{
			UUIItem val = PageDotSprites[i];
			if (val != null)
			{
				val.SetUIActive(i == currentIndex);
			}
		}
	}

	private void TickRotation(float gap)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TotalTopUpRotation> rotationList = GetRotationList();
		if (AutoRotateEnabled && rotationList.Count > 1 && CurrentRotationIndex >= 0 && CurrentRotationIndex < rotationList.Count)
		{
			TotalTopUpRotation val = rotationList[CurrentRotationIndex];
			RotationElapsedMs += gap;
			if (RotationElapsedMs >= (float)(val.ShowDuration * TimeUtil.Instance.InverseMillisecond))
			{
				int index = (CurrentRotationIndex + 1) % rotationList.Count;
				GotoRotationIndex(index);
			}
		}
	}

	private void GotoRotationIndex(int index)
	{
		double nowSeconds = Time.Instance.NowSeconds;
		if (!(nowSeconds < NextRotationSwitchTime))
		{
			IReadOnlyList<TotalTopUpRotation> rotationList = GetRotationList();
			if (index >= 0 && index < rotationList.Count)
			{
				NextRotationSwitchTime = nowSeconds + 0.3;
				RotationElapsedMs = 0f;
				PendingRotationIndex = index;
				PlaySubViewSequence("Switch");
			}
		}
	}

	private void ApplyRotationIndex(int index)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TotalTopUpRotation> rotationList = GetRotationList();
		if (index >= 0 && index < rotationList.Count)
		{
			CurrentRotationIndex = index;
			RotationElapsedMs = 0f;
			ShowRotationPage(rotationList[index]);
		}
	}

	private void ShowRotationPage(TotalTopUpRotation rotation)
	{
		CurrentMusicName = rotation.MusicName ?? "";
		ShowPreviewContent(rotation.PreviewType, rotation.ResourcePath);
		RewardListPanel?.MarkPreview(rotation.Id);
		RefreshPageDot(CurrentRotationIndex);
		RefreshArrowActive();
		RefreshPreviewName(rotation.PreviewName);
		RefreshPreviewScore(rotation.Id);
	}

	private void ShowPreviewContent(int previewType, string resourcePath)
	{
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Index", CurrentRotationIndex);
		buffer[1] = ("PreviewType", previewType);
		buffer[2] = ("ResourcePath", resourcePath);
		TotalTopUpUtil.Debug("TotalTopUp37View轮播切页", buffer);
		switch (previewType)
		{
		case 1:
			ShowImagePreview(resourcePath);
			break;
		case 2:
			ShowVideoPreview(resourcePath);
			break;
		}
	}

	private void ShowImagePreview(string resourcePath)
	{
		StopVideo();
		StopMusic();
		CurrentVideoPath = "";
		SetButtonUiActive(3, value: false);
		SetButtonUiActive(23, value: false);
		UUIItem? item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUITexture texture = GetTexture(18);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(resourcePath.Length > 0);
		}
		if (resourcePath.Length > 0)
		{
			SetTextureByPath(resourcePath, texture);
		}
	}

	private void ShowVideoPreview(string resourcePath)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(18);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		bool flag = resourcePath.Length > 0;
		CurrentVideoPath = resourcePath;
		UUIItem? item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		SetButtonUiActive(23, flag);
		SetButtonUiActive(3, flag);
		if (!flag)
		{
			return;
		}
		VideoPlayer = VideoPlayer ?? new MediaPlayer(GetTexture(20));
		VideoPlayer.BindCallbackOnVideoEnd(OnVideoLoopEnd);
		if ((int)Info.Instance.PlatformType == 2)
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(LoadVideoMaterial(), (Action)(() =>
			{
				VideoPlayer?.PlayVideo("TotalTopUp37View", resourcePath, isLooping: true);
			})));
		}
		else
		{
			VideoPlayer.PlayVideo("TotalTopUp37View", resourcePath, isLooping: true);
		}
		PlayMusicAndSync();
	}

	[AsyncStateMachine(typeof(_003CLoadVideoMaterial_003Ed__50))]
	private UniTask LoadVideoMaterial()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadVideoMaterial_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadVideoMaterial_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopVideo()
	{
		VideoPlayer?.StopVideo("TotalTopUp37View");
	}

	private void OnVideoLoopEnd(string? videoName)
	{
		TotalTopUpUtil.Debug("[音频]视频循环重置音乐", default(ReadOnlySpan<(string, object)>));
		PlayMusicAndSync();
	}

	private void PlayMusicAndSync()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		StopMusic();
		if (CurrentMusicName.Length > 0)
		{
			MusicHandle = AudioSystem.Instance.PostEvent(CurrentMusicName);
			AudioSystem.Instance.ExecuteAction(MusicHandle, (EAudioActionType)1, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
			int videoPositionMs = GetVideoPositionMs();
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MusicName", CurrentMusicName);
			buffer[1] = ("VideoPositionMs", videoPositionMs);
			buffer[2] = ("MusicResumed", MusicResumed);
			TotalTopUpUtil.Debug("[音频]主页音乐起播并同步", buffer);
			SeekMusicTo(videoPositionMs);
			if (MusicResumed)
			{
				AudioSystem.Instance.ExecuteAction(MusicHandle, (EAudioActionType)2, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = 0
				});
			}
		}
	}

	private void ApplyVolumeState(string state, string reason)
	{
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("State", state);
		buffer[1] = ("Reason", reason);
		TotalTopUpUtil.Debug("[音频]TotalTopUp37View视频音量切换", buffer);
		AudioSystem.Instance.SetState("ui_video_volume", state, true);
	}

	private int GetVideoPositionMs()
	{
		FTimespan val = VideoPlayer?.GetPlayTime();
		if ((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null)
		{
			return 0;
		}
		return (int)UKismetMathLibrary.GetTotalMilliseconds(val);
	}

	private void SeekMusicTo(int positionMs)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentMusicName.Length > 0 && MusicHandle != 0)
		{
			AudioSystem.Instance.SeekOnEvent(CurrentMusicName, positionMs, (Nullable)new SeekOnEventArgs
			{
				Handle = MusicHandle
			});
		}
	}

	private void StopMusic()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (MusicHandle != 0)
		{
			TotalTopUpUtil.Debug("[音频]主页音乐停止", ("MusicHandle", (object)MusicHandle));
			AudioSystem.Instance.ExecuteAction(MusicHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
			MusicHandle = 0;
		}
	}

	private void PauseMusic()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (MusicHandle != 0)
		{
			TotalTopUpUtil.Debug("[音频]主页音乐暂停", ("MusicHandle", (object)MusicHandle));
			AudioSystem.Instance.ExecuteAction(MusicHandle, (EAudioActionType)1, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
		}
	}

	private void ResumeMusic()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (MusicHandle != 0)
		{
			TotalTopUpUtil.Debug("[音频]主页音乐恢复", ("MusicHandle", (object)MusicHandle));
			AudioSystem.Instance.ExecuteAction(MusicHandle, (EAudioActionType)2, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
		}
	}

	private void RefreshPreviewName(string previewName)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), previewName);
	}

	private void RefreshPreviewScore(int rewardId)
	{
		int rewardScore = (ActivityBaseData as TotalTopUpData).PageViewModel.GetRewardScore(rewardId);
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.SetText($"{rewardScore}", true);
		}
	}

	private void RefreshArrowActive()
	{
		bool value = GetRotationList().Count > 1;
		SetButtonUiActive(5, value);
		SetButtonUiActive(4, value);
	}

	private void SetRotationBoardActive(bool active)
	{
		SetButtonUiActive(5, active);
		SetButtonUiActive(4, active);
	}

	private IReadOnlyList<TotalTopUpRotation> GetRotationList()
	{
		return (ActivityBaseData as TotalTopUpData).PageViewModel.RotationList;
	}

	private void OnClickArrowLeft()
	{
		GotoRotationIndex(WrapRotationIndex(CurrentRotationIndex - 1));
	}

	private void OnClickArrowRight()
	{
		GotoRotationIndex(WrapRotationIndex(CurrentRotationIndex + 1));
	}

	private int WrapRotationIndex(int index)
	{
		int count = GetRotationList().Count;
		if (count <= 0)
		{
			return 0;
		}
		return (index % count + count) % count;
	}

	private void OnClickMagnifier()
	{
		if (CurrentVideoPath.Length > 0)
		{
			TryReportVideoOpen();
			AutoRotateEnabled = false;
			ApplyVolumeState("normal", "进全屏");
			if (!MusicResumed)
			{
				MusicResumed = true;
				SeekMusicTo(GetVideoPositionMs());
				ResumeMusic();
			}
			TotalTopUp37VideoFullScreenParam totalTopUp37VideoFullScreenParam = new TotalTopUp37VideoFullScreenParam();
			totalTopUp37VideoFullScreenParam.ResourcePath = CurrentVideoPath;
			totalTopUp37VideoFullScreenParam.OnClose = OnFullScreenClose;
			UiManager.Instance.OpenView(EUiViewName.TotalTopUp37VideoFullScreenView, totalTopUp37VideoFullScreenParam);
		}
	}

	private void TryReportVideoOpen()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (!(ActivityBaseData is TotalTopUpData { PageViewModel: var pageViewModel } totalTopUpData))
		{
			return;
		}
		IReadOnlyList<TotalTopUpRotation> readOnlyList = pageViewModel?.RotationList;
		if (readOnlyList != null && CurrentRotationIndex >= 0 && CurrentRotationIndex < readOnlyList.Count)
		{
			TotalTopUpRotation val = readOnlyList[CurrentRotationIndex];
			if (val.ByteBuffer != null)
			{
				TotalTopUpVideoOpenLogData totalTopUpVideoOpenLogData = new TotalTopUpVideoOpenLogData();
				totalTopUpVideoOpenLogData.i_activity_id = totalTopUpData.Id;
				totalTopUpVideoOpenLogData.i_reward_id = val.Id;
				LogReportController.Instance.LogReport(totalTopUpVideoOpenLogData);
			}
		}
	}

	private void OnClickPreviewReward()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TotalTopUpRotation> rotationList = GetRotationList();
		if (CurrentRotationIndex >= 0 && CurrentRotationIndex < rotationList.Count)
		{
			TotalTopUpPageViewModel pageViewModel = (ActivityBaseData as TotalTopUpData).PageViewModel;
			TotalTopUpRotation val = rotationList[CurrentRotationIndex];
			pageViewModel.GetRewardViewModel(val.Id)?.PreviewReward();
		}
	}

	private void OnFullScreenClose()
	{
		ApplyVolumeState("mute", "全屏回页签常态");
		RotationElapsedMs = 0f;
		AutoRotateEnabled = true;
	}

	private void OnClickHelp()
	{
		HelpController.Instance.OpenHelpById(516);
	}

	private void OnClickFirstReward()
	{
		TotalTopUpData totalTopUpData = ActivityBaseData as TotalTopUpData;
		TotalTopUpPageRewardViewModel totalTopUpPageRewardViewModel = ((totalTopUpData.PageViewModel.RewardViewModels.Count > 0) ? totalTopUpData.PageViewModel.RewardViewModels[0] : null);
		if (totalTopUpPageRewardViewModel != null)
		{
			if (totalTopUpPageRewardViewModel.State == ETotalTopUpRewardState.CanClaim)
			{
				totalTopUpPageRewardViewModel.Claim();
			}
			else
			{
				totalTopUpPageRewardViewModel.PreviewReward();
			}
		}
	}

	private void OnClickGotoStore()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			(ActivityBaseData as TotalTopUpData).PageViewModel.GotoStore();
		});
	}

	protected override void OnBeforeDestroy()
	{
		ApplyVolumeState("none", "销毁兜底");
		StopMusic();
		VideoPlayer?.Clear();
		VideoPlayer = null;
	}
}
