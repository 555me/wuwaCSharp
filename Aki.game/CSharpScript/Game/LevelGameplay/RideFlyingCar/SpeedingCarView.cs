using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.RideFlyingCar;

public class SpeedingCarView : UiTickViewBase
{
	private enum EComponent
	{
		ChangePerspective,
		Interact,
		Skip
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeSkillAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SpeedingCarSkillItem skill;

		public UUIItem root;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = skill.NewByRootActorAsync(((UActorComponent)root).GetOwner());
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeSkillAsync_003Ed__24>(ref val2, ref this);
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
					result = true;
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)122, (ELogAuthor)27, "飞车技能子界面初始化异常", ex, default(ReadOnlySpan<(string, object)>));
					result = false;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpeedingCarView _003C_003E4__this;

		private Awaiter<(bool, bool)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpeedingCarView speedingCarView = _003C_003E4__this;
			try
			{
				Awaiter<(bool, bool)> val;
				if (num != 0)
				{
					if (speedingCarView.Session == null)
					{
						throw new InvalidOperationException("安娜飞车界面缺少玩法参数");
					}
					speedingCarView.PerspectiveButton = new SpeedingCarSkillItem();
					speedingCarView.InteractButton = new SpeedingCarSkillItem();
					speedingCarView.AddChild(speedingCarView.PerspectiveButton);
					speedingCarView.AddChild(speedingCarView.InteractButton);
					val = UniTask.WhenAll<bool, bool>(InitializeSkillAsync(speedingCarView.PerspectiveButton, speedingCarView.GetItem(0)), InitializeSkillAsync(speedingCarView.InteractButton, speedingCarView.GetItem(1))).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, bool)>, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(bool, bool) result = val.GetResult();
				if (!speedingCarView.IsDestroyOrDestroying)
				{
					if (!result.Item1 || !result.Item2)
					{
						throw new InvalidOperationException("飞车技能子界面初始化失败");
					}
					speedingCarView.Initialized = true;
					if (speedingCarView.CloseRequested || speedingCarView.IsDestroyByClear)
					{
						speedingCarView.CloseMe();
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
	private struct _003COnCreateAsyncImplement_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SpeedingCarView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpeedingCarView speedingCarView = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = ((UiPanelBase)speedingCarView).OnCreateAsyncImplement().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnCreateAsyncImplement_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				if (!result)
				{
					speedingCarView.OpenPromise?.SetResult(false);
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	private const string ShadowCacheUpdateIntervalsCVar = "r.Shadow.CacheMode3CacheUpdateIntervals";

	private const string MotionBlurAmountCVar = "r.MotionBlur.Amount";

	private const string LocalRenderSettingCVar = "r.Kuro.EnableKuroLocalRenderSetting";

	private readonly SpeedingCarCamera Camera = new SpeedingCarCamera();

	private readonly SpeedingCarInteractionTracker InteractionTracker = new SpeedingCarInteractionTracker();

	private RideFlyingCarSession? Session;

	private SpeedingCarSkillItem? PerspectiveButton;

	private SpeedingCarSkillItem? InteractButton;

	private BattleUiChildViewData? HiddenBattleUi;

	private string? PreviousShadowCacheUpdateIntervals;

	private float? PreviousMotionBlurAmount;

	private int? PreviousLocalRenderSetting;

	private bool Initialized;

	private bool GameplayStarted;

	private bool? ButtonsVisible;

	private bool? PerspectiveEnabled;

	private bool CloseRequested => Session?.CloseRequested ?? true;

	public SpeedingCarView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnSkip));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		Session = OpenParam as RideFlyingCarSession;
		if (Session != null)
		{
			Session.View = this;
		}
	}

	[AsyncStateMachine(typeof(_003COnCreateAsyncImplement_003Ed__22))]
	protected override UniTask<bool> OnCreateAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsyncImplement_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsyncImplement_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitializeSkillAsync_003Ed__24))]
	private static UniTask<bool> InitializeSkillAsync(SpeedingCarSkillItem skill, UUIItem? root)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeSkillAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.skill = skill;
		obj.root = root;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeSkillAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		if (!Initialized || CloseRequested || IsDestroyOrDestroying || IsDestroyByClear || GameplayStarted)
		{
			return;
		}
		GameplayStarted = true;
		int consoleVariableIntValue = UKismetSystemLibrary.GetConsoleVariableIntValue("r.Kuro.EnableKuroLocalRenderSetting");
		if (consoleVariableIntValue != 0)
		{
			PreviousLocalRenderSetting = consoleVariableIntValue;
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.EnableKuroLocalRenderSetting 0", (APlayerController)null);
		}
		Camera.Initialize(Session.Config);
		if (!CloseRequested && !IsDestroyOrDestroying)
		{
			string empty = string.Empty;
			if (UConsoleCommandBPL.GetConsoleStringVariable("r.Shadow.CacheMode3CacheUpdateIntervals", ref empty))
			{
				PreviousShadowCacheUpdateIntervals = empty;
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.CacheMode3CacheUpdateIntervals 0,0,0,100", (APlayerController)null);
			}
			float consoleVariableFloatValue = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.MotionBlur.Amount");
			if (consoleVariableFloatValue != 0f)
			{
				PreviousMotionBlurAmount = consoleVariableFloatValue;
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MotionBlur.Amount 0", (APlayerController)null);
			}
			InteractionTracker.StateChanged += OnInteractionStateChanged;
			InteractionTracker.Start();
			HiddenBattleUi = BattleUiModel.Instance.ChildViewData;
			HiddenBattleUi?.HideBattleView(EBattleUiVisibleReason.RideFlyingCar, new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[4]
			{
				EBattleUiChild.Mission,
				EBattleUiChild.BattleHud,
				EBattleUiChild.BattleFloat,
				EBattleUiChild.GuideTipsView
			}));
		}
	}

	protected override void OnAfterShow()
	{
		if (Initialized && !CloseRequested && !IsDestroyOrDestroying)
		{
			PerspectiveButton.Init(OnChangePerspective);
			InteractButton.Init(OnInteract);
			RefreshButtons(force: true);
		}
	}

	protected override void OnTick(float delta)
	{
		InteractionTracker.Tick();
		RefreshButtons();
	}

	private void OnInteractionStateChanged()
	{
		RefreshButtons();
	}

	private void RefreshButtons(bool force = false)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (!Initialized || IsDestroyOrDestroying)
		{
			return;
		}
		bool flag = !CloseRequested && !InteractionTracker.IsInteracting;
		if (force || ButtonsVisible != flag)
		{
			ButtonsVisible = flag;
			PerspectiveButton?.SetActive(flag);
			InteractButton?.SetActive(flag);
			UUIButtonComponent? button = GetButton(2);
			if (button != null)
			{
				UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
				if (val != null)
				{
					val.SetUIActive(flag);
				}
			}
		}
		bool flag2 = flag && Camera.CanSwitch;
		if (force || PerspectiveEnabled != flag2)
		{
			PerspectiveEnabled = flag2;
			PerspectiveButton?.SetInteractable(flag2);
		}
	}

	private bool CanUseButtons()
	{
		if (Initialized && IsShowOrShowing && !IsDestroyOrDestroying && !CloseRequested)
		{
			return !InteractionTracker.IsInteracting;
		}
		return false;
	}

	private void OnChangePerspective()
	{
		if (CanUseButtons())
		{
			Camera.SwitchPerspective();
		}
	}

	private void OnInteract()
	{
		if (!CanUseButtons())
		{
			return;
		}
		try
		{
			InputController.Instance.InputAction(CSharpScript.Game.Input.EInputAction.通用交互, EInputState.Press);
		}
		finally
		{
			InputController.Instance.InputAction(CSharpScript.Game.Input.EInputAction.通用交互, EInputState.Release);
		}
	}

	private void OnSkip()
	{
		if (CanUseButtons())
		{
			RideFlyingCarController.Instance.DisableGameplay();
		}
	}

	internal void RequestClose()
	{
		if (!IsDestroyOrDestroying && !WaitToDestroy)
		{
			if (Session == null)
			{
				Session = OpenParam as RideFlyingCarSession;
			}
			if (Session != null)
			{
				Session.CloseRequested = true;
			}
			RefreshButtons();
			if (Initialized)
			{
				CloseMe();
			}
		}
	}

	internal void CloseAfterOpenFailed()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDestroyOrDestroying)
		{
			if (Session == null)
			{
				Session = OpenParam as RideFlyingCarSession;
			}
			if (Session != null)
			{
				Session.CloseRequested = true;
			}
			OpenPromise?.SetResult(false);
			UniTask<bool> val = CloseMeAsync();
			if (IsBusy && !IsDestroyOrDestroying)
			{
				DestroyCompatible();
			}
			UniTaskExtensions.Forget<bool>(val, (Action<Exception>)((Exception exception) =>
			{
				Log.Instance.ErrorWithStack((ELogModule)122, (ELogAuthor)27, "飞车打开失败后关闭异常", exception, default(ReadOnlySpan<(string, object)>));
			}), true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		string previousShadowCacheUpdateIntervals = PreviousShadowCacheUpdateIntervals;
		if (previousShadowCacheUpdateIntervals != null)
		{
			PreviousShadowCacheUpdateIntervals = null;
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.CacheMode3CacheUpdateIntervals \"" + previousShadowCacheUpdateIntervals + "\"", (APlayerController)null);
		}
		float? previousMotionBlurAmount = PreviousMotionBlurAmount;
		if (previousMotionBlurAmount.HasValue)
		{
			float valueOrDefault = previousMotionBlurAmount.GetValueOrDefault();
			PreviousMotionBlurAmount = null;
			string text = valueOrDefault.ToString(CultureInfo.InvariantCulture);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MotionBlur.Amount " + text, (APlayerController)null);
		}
		int? previousLocalRenderSetting = PreviousLocalRenderSetting;
		if (previousLocalRenderSetting.HasValue)
		{
			int valueOrDefault2 = previousLocalRenderSetting.GetValueOrDefault();
			PreviousLocalRenderSetting = null;
			string text2 = valueOrDefault2.ToString(CultureInfo.InvariantCulture);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.EnableKuroLocalRenderSetting " + text2, (APlayerController)null);
		}
		if (Session == null)
		{
			Session = OpenParam as RideFlyingCarSession;
		}
		InteractionTracker.StateChanged -= OnInteractionStateChanged;
		InteractionTracker.Clear();
		Camera.Clear();
		BattleUiChildViewData? hiddenBattleUi = HiddenBattleUi;
		HiddenBattleUi = null;
		hiddenBattleUi?.ShowBattleView(EBattleUiVisibleReason.RideFlyingCar);
		PerspectiveButton = null;
		InteractButton = null;
	}

	protected override void OnAfterDestroy()
	{
		RideFlyingCarSession? session = Session;
		Session = null;
		session?.End();
	}
}
