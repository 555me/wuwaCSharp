using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBehaviorExecutePanel : SolarSchoolChildViewBase, IPanelTickInterface
{
	private class EComponent
	{
		public const int PnlSkillList = 0;

		public const int SkillItem = 1;

		public const int TexPlace = 2;

		public const int TexRole = 3;

		public const int Spine = 4;

		public const int PnlTxt = 5;

		public const int TxtTalk = 6;

		public const int PnlSuccess = 7;

		public const int PnlFail = 8;

		public const int BtnMask = 9;

		public const int FastForwardToggle = 10;
	}

	private static class ESpineAnim
	{
		public const string Idle = "idle";

		public const string SuccessIn = "suc_in";

		public const string SuccessIdle = "suc_idle";

		public const string FailIn = "fl_in";

		public const string FailIdle = "fl_idle";
	}

	private static class ESequence
	{
		public const string Success = "Great_Start";

		public const string Fail = "Bad_Start";

		public const string Switch = "Switch";
	}

	private enum EStage
	{
		Loading,
		Idle,
		Result
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayIdleSpineAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolBehaviorExecutePanel _003C_003E4__this;

		public Nullable behavior;

		public int presentationVersion;

		private USpineSkeletonAnimationComponent _003Cspine_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolBehaviorExecutePanel solarSchoolBehaviorExecutePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bd;
				}
				_003Cspine_003E5__2 = solarSchoolBehaviorExecutePanel.GetSpine(4);
				string spineBasePath = solarSchoolBehaviorExecutePanel.GetSpineBasePath(behavior);
				if (_003Cspine_003E5__2 != null && !string.IsNullOrEmpty(spineBasePath))
				{
					UniTask val2 = solarSchoolBehaviorExecutePanel.SetSpineAssetByPath(spineBasePath + "-atlas", spineBasePath + "-data", _003Cspine_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayIdleSpineAsync_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_00bd;
				}
				solarSchoolBehaviorExecutePanel.EnterIdleStage();
				goto end_IL_000e;
				IL_00bd:
				val.GetResult();
				if (presentationVersion == solarSchoolBehaviorExecutePanel.PresentationVersion && !solarSchoolBehaviorExecutePanel.WaitToDestroy && !solarSchoolBehaviorExecutePanel.IsDestroyOrDestroying)
				{
					if (!((UnrealObject)_003Cspine_003E5__2).IsValid() || ((USpineSkeletonComponent)_003Cspine_003E5__2).SkeletonData == null)
					{
						solarSchoolBehaviorExecutePanel.EnterIdleStage();
					}
					else
					{
						_003Cspine_003E5__2.ClearTracks();
						((USpineSkeletonComponent)_003Cspine_003E5__2).SetToSetupPose();
						_003Cspine_003E5__2.SetAnimation(0, "idle", true);
						_003Cspine_003E5__2.SetTimeScale(solarSchoolBehaviorExecutePanel.PlaybackRate);
						solarSchoolBehaviorExecutePanel.SetSpineVisible(visible: true);
						solarSchoolBehaviorExecutePanel.EnterIdleStage();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cspine_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cspine_003E5__2 = null;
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

	private TsUiBlur? UiBlur;

	private GenericLayout<SolarSchoolSkillItem, SolarSchoolBehaviorSkill>? SkillLayout;

	private bool Finished;

	private EStage Stage;

	private float StageElapsedMs;

	private float FastForwardElapsedMs;

	private bool NeedResultShow;

	private int IdleDurationMs;

	private int IdleLockMs;

	private int ResultLockMs;

	private int FastForwardNoResultTimeMs;

	private int FastForwardResultTimeMs;

	private int PresentationVersion;

	private float PlaybackRate = 1f;

	protected override SolarSchoolRootUiParams CreateRootUiParams()
	{
		return new SolarSchoolRootUiParams
		{
			Caption = new SolarSchoolCaptionParams
			{
				TipCostVisible = true
			}
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickFinish));
		num++;
		span2[num] = (10, new Action<EToggleState>(OnFastForwardChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = GetRootItem();
		object obj;
		if (rootItem == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)rootItem).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null);
		}
		UiBlur = obj as TsUiBlur;
		if (UiBlur != null)
		{
			UiBlur.ApplyItem = GetRootItem();
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(0);
		Func<SolarSchoolSkillItem> gridProxyCreateFunction = () => new SolarSchoolSkillItem();
		AActor owner2 = ((UActorComponent)GetItem(1)).GetOwner();
		SkillLayout = new GenericLayout<SolarSchoolSkillItem, SolarSchoolBehaviorSkill>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
		ApplyBehaviorData();
	}

	public override void OnReopen()
	{
		UiBlur?.SetEnableUiBlur(value: true);
		ApplyBehaviorData();
		ApplyBehaviorPresentation();
		PlaySequence("Switch");
	}

	private void ApplyBehaviorData()
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		GenericLayout<SolarSchoolSkillItem, SolarSchoolBehaviorSkill>? skillLayout = SkillLayout;
		if (skillLayout != null)
		{
			UUIItem? rootUiItem = skillLayout.GetRootUiItem();
			if (rootUiItem != null)
			{
				rootUiItem.SetUIActive(false);
			}
		}
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		SetSpineVisible(visible: false);
		SequencePlayer.StopSequenceByKey("Great_Start");
		SequencePlayer.StopSequenceByKey("Bad_Start");
		Finished = false;
		ClearPresentFinished();
		Stage = EStage.Loading;
		StageElapsedMs = 0f;
		FastForwardElapsedMs = 0f;
		PresentationVersion++;
		if (!(OpenParam is SolarSchoolBehaviorExecuteParam solarSchoolBehaviorExecuteParam))
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 执行行为界面打开参数缺失或类型错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		Nullable behavior = GetBehavior();
		SolarSchoolConfig instance = SolarSchoolConfig.Instance;
		IdleDurationMs = instance.GetParamInt(activityId, "BehaviorIdleDuration", 2000);
		IdleLockMs = instance.GetParamInt(activityId, "BehaviorIdleLockTime", 500);
		ResultLockMs = instance.GetParamInt(activityId, "BehaviorResultLockTime", 1000);
		FastForwardNoResultTimeMs = instance.GetParamInt(activityId, "BehaviorFastForwardNoResultTime", 700);
		FastForwardResultTimeMs = instance.GetParamInt(activityId, "BehaviorFastForwardResultTime", 1000);
		int needResultShow;
		if (!behavior.HasValue)
		{
			needResultShow = 1;
		}
		else
		{
			SolarSchoolBehavior valueOrDefault = behavior.GetValueOrDefault();
			needResultShow = (valueOrDefault.NeedSucShow ? 1 : 0);
		}
		NeedResultShow = (byte)needResultShow != 0;
		SolarSchoolGamePlayModel instance2 = SolarSchoolGamePlayModel.Instance;
		EToggleState val = (EToggleState)(instance2.GetBehaviorFastForwardEnabled() ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(10);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		ApplyPlaybackRate(instance2.GetBehaviorPlaybackRate());
		SetBehaviorInfo(behavior);
		ApplySkillList(behavior, PresentationVersion);
		if (!NeedResultShow)
		{
			solarSchoolBehaviorExecuteParam.OnSettle?.Invoke();
		}
		UniTaskExtensions.Forget(PlayIdleSpineAsync(behavior, PresentationVersion));
	}

	private void ApplySkillList(Nullable behavior, int presentationVersion)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (SkillLayout != null && behavior.HasValue)
		{
			SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
			SolarSchoolBehavior value = behavior.Value;
			List<SolarSchoolBehaviorSkill> skills = instance.GetBehaviorSkills(value.BehaviorId);
			SkillLayout.RefreshByData(skills, () =>
			{
				PlaySkillListEnterAnimation(skills.Count, presentationVersion);
			});
		}
	}

	private void PlaySkillListEnterAnimation(int skillCount, int presentationVersion)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (presentationVersion != PresentationVersion || SkillLayout == null)
		{
			return;
		}
		UUIItem? rootUiItem = SkillLayout.GetRootUiItem();
		if (rootUiItem != null)
		{
			rootUiItem.SetUIActive(skillCount > 0);
		}
		if (skillCount > 0)
		{
			UUIVerticalLayout? verticalLayout = GetVerticalLayout(0);
			object obj;
			if (verticalLayout == null)
			{
				obj = null;
			}
			else
			{
				AActor owner = ((UActorComponent)verticalLayout).GetOwner();
				obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
			}
			object obj2 = ((obj is UUIInturnAnimController) ? obj : null);
			if (obj2 != null)
			{
				((UUIInturnAnimController)obj2).Play("", -1, false);
			}
		}
	}

	private Nullable GetBehavior()
	{
		if (!(OpenParam is SolarSchoolBehaviorExecuteParam solarSchoolBehaviorExecuteParam))
		{
			return null;
		}
		return SolarSchoolConfig.Instance.GetBehaviorRowByLevel(SolarSchoolGamePlayModel.Instance.ActivityId, solarSchoolBehaviorExecuteParam.BehaviorId, solarSchoolBehaviorExecuteParam.Level);
	}

	protected override void OnBeforeShow()
	{
		UiManager.Instance.AddTickView(this);
		UiBlur?.SetEnableUiBlur(value: true);
		ApplyBehaviorPresentation();
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ApplyPlaybackRate(PlaybackRate);
		return UniTask.CompletedTask;
	}

	protected override UniTask OnPlayingShowSequenceAsync()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ApplyPlaybackRate(PlaybackRate);
		return UniTask.CompletedTask;
	}

	protected override UniTask OnPlayingHideSequenceAsync()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ApplyPlaybackRate(PlaybackRate);
		return UniTask.CompletedTask;
	}

	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ApplyPlaybackRate(PlaybackRate);
		return UniTask.CompletedTask;
	}

	private void ApplyBehaviorPresentation()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolRootViewModel solarSchoolViewModel = SolarSchoolViewModel;
		solarSchoolViewModel.RefreshDate?.Invoke();
		Nullable behavior = GetBehavior();
		int num;
		if (!behavior.HasValue)
		{
			num = 0;
		}
		else
		{
			SolarSchoolBehavior valueOrDefault = behavior.GetValueOrDefault();
			num = valueOrDefault.Location;
		}
		int num2 = num;
		if (num2 != 0 && SolarSchoolConfig.Instance.GetLocation(num2).HasValue)
		{
			solarSchoolViewModel.SetBackgroundByLocationId(num2, "Bg_Switch01");
		}
		solarSchoolViewModel.RefreshLocationRole();
	}

	protected override void OnAfterHide()
	{
		UiManager.Instance.RemoveTickView(this);
		UiBlur?.SetEnableUiBlur(value: false);
	}

	[AsyncStateMachine(typeof(_003CPlayIdleSpineAsync_003Ed__33))]
	private UniTask PlayIdleSpineAsync(Nullable behavior, int presentationVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayIdleSpineAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.behavior = behavior;
		obj.presentationVersion = presentationVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayIdleSpineAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetSpineVisible(bool visible)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		USpineSkeletonAnimationComponent spine = GetSpine(4);
		if (spine != null && ((UnrealObject)spine).IsValid())
		{
			((UActorComponent)spine).SetActive(visible, false);
			AActor owner = ((UActorComponent)spine).GetOwner();
			UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
			UActorComponent obj2 = ((obj is UUIItem) ? obj : null);
			if (obj2 != null)
			{
				((UUIItem)obj2).SetUIActive(visible);
			}
		}
	}

	private string GetSpineBasePath(Nullable behavior)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!behavior.HasValue)
		{
			return string.Empty;
		}
		SolarSchoolBehavior value;
		string text;
		if (SolarSchoolGamePlayModel.Instance.GetPlayerGender() != EPlayerGender.Female)
		{
			value = behavior.Value;
			text = value.SpineResMale;
		}
		else
		{
			value = behavior.Value;
			text = value.SpineResFemale;
		}
		if (text == null)
		{
			text = string.Empty;
		}
		return text;
	}

	private void EnterIdleStage()
	{
		Stage = EStage.Idle;
		StageElapsedMs = 0f;
		FastForwardElapsedMs = 0f;
	}

	public void Tick(float delta)
	{
		if (!Finished)
		{
			StageElapsedMs += delta * PlaybackRate;
			if (SolarSchoolGamePlayModel.Instance.GetBehaviorFastForwardEnabled())
			{
				FastForwardElapsedMs += delta * PlaybackRate;
				AutoAdvance();
			}
			else if (Stage == EStage.Idle && NeedResultShow && StageElapsedMs >= (float)IdleDurationMs)
			{
				EnterResultStage();
			}
		}
	}

	public void AfterTick(float delta)
	{
	}

	private void EnterResultStage()
	{
		Stage = EStage.Result;
		StageElapsedMs = 0f;
		FastForwardElapsedMs = 0f;
		SolarSchoolBehaviorExecuteParam obj = OpenParam as SolarSchoolBehaviorExecuteParam;
		bool flag = obj?.Success ?? false;
		obj?.OnSettle?.Invoke();
		UUIItem? item = GetItem(flag ? 7 : 8);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		PlaySequence(flag ? "Great_Start" : "Bad_Start");
		PlayResultSpine(flag);
	}

	private void PlayResultSpine(bool success)
	{
		USpineSkeletonAnimationComponent spine = GetSpine(4);
		if (spine != null && ((UnrealObject)spine).IsValid() && ((USpineSkeletonComponent)spine).SkeletonData != null)
		{
			string text = (success ? "suc_in" : "fl_in");
			string animationName = (success ? "suc_idle" : "fl_idle");
			if (!HasAnimation(spine, text))
			{
				SolarSchoolBehaviorExecuteParam solarSchoolBehaviorExecuteParam = OpenParam as SolarSchoolBehaviorExecuteParam;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("behaviorId", solarSchoolBehaviorExecuteParam?.BehaviorId);
				buffer[1] = ("level", solarSchoolBehaviorExecuteParam?.Level);
				buffer[2] = ("spine", GetSpineBasePath(GetBehavior()));
				buffer[3] = ("success", success);
				buffer[4] = ("animation", text);
				instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 行为配了 NeedSucShow 但 spine 资源缺成败动画", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				SpineAnimationQueue spineAnimationQueue = new SpineAnimationQueue(spine);
				spineAnimationQueue.PushAnimation(0, text, loop: false);
				spineAnimationQueue.PushAnimation(0, animationName, loop: true);
				spine.SetTimeScale(PlaybackRate);
			}
		}
	}

	private void OnFastForwardChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)state == 1 || (int)state == 0)
		{
			bool behaviorFastForwardEnabled = (int)state == 1;
			FastForwardElapsedMs = 0f;
			ApplyPlaybackRate(SolarSchoolGamePlayModel.Instance.SetBehaviorFastForwardEnabled(behaviorFastForwardEnabled));
		}
	}

	private void AutoAdvance()
	{
		if (Stage == EStage.Idle)
		{
			if (NeedResultShow)
			{
				if (StageElapsedMs >= (float)IdleDurationMs)
				{
					EnterResultStage();
				}
			}
			else if (FastForwardElapsedMs >= (float)FastForwardNoResultTimeMs)
			{
				FinishBehaviorPresentation();
			}
		}
		else if (Stage == EStage.Result && FastForwardElapsedMs >= (float)FastForwardResultTimeMs)
		{
			FinishBehaviorPresentation();
		}
	}

	private void ApplyPlaybackRate(float playbackRate)
	{
		PlaybackRate = playbackRate;
		USpineSkeletonAnimationComponent? spine = GetSpine(4);
		if (spine != null)
		{
			spine.SetTimeScale(PlaybackRate);
		}
		string currentSequence = SequencePlayer.GetCurrentSequence();
		if (currentSequence == null)
		{
			return;
		}
		AUIBaseActor? rootActor = RootActor;
		if (rootActor == null)
		{
			return;
		}
		ALevelSequenceActor sequencePlayerByKey = rootActor.GetSequencePlayerByKey(currentSequence);
		if (sequencePlayerByKey != null)
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(PlaybackRate);
			}
		}
	}

	private void PlaySequence(string sequenceName)
	{
		SequencePlayer.PlayOrReplaySequenceByName(sequenceName, blockClick: false, PlaybackRate);
	}

	private bool HasAnimation(USpineSkeletonAnimationComponent spine, string animationName)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<string> enumerator = ((USpineSkeletonComponent)spine).SkeletonData.Animations.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == animationName)
				{
					return true;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return false;
	}

	private void SetBehaviorInfo(Nullable behavior)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (behavior.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(6);
			SolarSchoolBehavior value = behavior.Value;
			instance.TrySetLocalTextNew(text, value.ExcuteDescText);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UiManager.Instance.RemoveTickView(this);
		SkillLayout?.ClearChildren();
		SkillLayout = null;
		SetFinished();
	}

	private void SetFinished()
	{
		if (Finished)
		{
			return;
		}
		Finished = true;
		PresentationVersion++;
		GenericLayout<SolarSchoolSkillItem, SolarSchoolBehaviorSkill>? skillLayout = SkillLayout;
		if (skillLayout != null)
		{
			UUIItem? rootUiItem = skillLayout.GetRootUiItem();
			if (rootUiItem != null)
			{
				rootUiItem.SetUIActive(false);
			}
		}
		((OpenParam as SolarSchoolBehaviorExecuteParam)?.OnFinish)?.Invoke();
	}

	private void OnClickFinish()
	{
		if (Finished)
		{
			return;
		}
		switch (Stage)
		{
		case EStage.Loading:
			return;
		case EStage.Idle:
			if (StageElapsedMs < (float)IdleLockMs)
			{
				return;
			}
			if (NeedResultShow)
			{
				EnterResultStage();
				return;
			}
			break;
		case EStage.Result:
			if (StageElapsedMs < (float)ResultLockMs)
			{
				return;
			}
			break;
		}
		FinishBehaviorPresentation();
	}

	private void FinishBehaviorPresentation()
	{
		SetFinished();
		MarkPresentFinished();
	}
}
