using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MotorcycleControlHudPanel : BattleVisibleChildView
{
	private class SpeedColorObj
	{
		public delegate void UpdateFuncDelegate(in FLinearColor color);

		public readonly Dictionary<EMotorcycleHudColorState, string> ColorMap = new Dictionary<EMotorcycleHudColorState, string>();

		public readonly MotorcycleSpeedColorMachine ColorMachine = new MotorcycleSpeedColorMachine();

		public UpdateFuncDelegate? UpdateFunc;

		public void Init()
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			if (ColorMap.TryGetValue(EMotorcycleHudColorState.Normal, out string value))
			{
				ColorMachine.Init(value);
				UpdateFunc?.Invoke(ColorMachine.GetColor());
			}
		}

		public void Update(float delta)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			if (ColorMachine.Update(delta))
			{
				UpdateFunc?.Invoke(ColorMachine.GetColor());
			}
		}

		public void Clear()
		{
			UpdateFunc = null;
		}
	}

	private enum EChildType
	{
		LeftItem,
		RightItem,
		RotateItem
	}

	private enum EAlphaState
	{
		Normal,
		Transparent
	}

	private enum EVisibleReason
	{
		MotorcycleHudVisible = 1
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleControlHudPanel _003C_003E4__this;

		public string resourceId;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleControlHudPanel motorcycleControlHudPanel = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					val3 = motorcycleControlHudPanel.CreateByResourceIdAsync(resourceId, parentItem);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__31>(ref val2, ref this);
						return;
					}
					goto IL_0084;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ea;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00ea:
					val2.GetResult();
					motorcycleControlHudPanel.InitAlphaParams();
					val = motorcycleControlHudPanel.LoadSpeedColorMPC().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInit_003Ed__31>(ref val, ref this);
						return;
					}
					break;
					IL_0084:
					val2.GetResult();
					motorcycleControlHudPanel.Initialize();
					val3 = motorcycleControlHudPanel.InitializeAsync();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__31>(ref val2, ref this);
						return;
					}
					goto IL_00ea;
				}
				val.GetResult();
				motorcycleControlHudPanel.InitSpeedColorObjs();
				if (BattleUiModel.Instance.MotorcycleData.IsDriving)
				{
					motorcycleControlHudPanel.ShowBattleVisibleChildView();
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
	private struct _003CLoadSpeedColorMPC_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MotorcycleControlHudPanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					MotorcycleControlHudPanel motorcycleControlHudPanel = _003C_003E4__this;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<UMaterialParameterCollection>("/Game/Aki/UI/Framework/MPC/UiActivity/Activity30/MotoParkour/GamePlay/MPC_MotoHUD_MainColor.MPC_MotoHUD_MainColor", (Action<UMaterialParameterCollection, string>)((UMaterialParameterCollection? materialParameterCollection, string _) =>
					{
						motorcycleControlHudPanel.SpeedColorMPC = materialParameterCollection;
						promise.SetResult(true);
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadSpeedColorMPC_003Ed__66>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003COnBeforeHideAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleControlHudPanel _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleControlHudPanel motorcycleControlHudPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool[]> val2;
				if (num != 0)
				{
					motorcycleControlHudPanel.IsEnableAlphaUpdate = false;
					CustomPromise<bool> val = new CustomPromise<bool>();
					LevelSequencePlayer? levelSequencePlayer = motorcycleControlHudPanel.LevelSequencePlayer;
					if (levelSequencePlayer != null)
					{
						UniTaskExtensions.Forget(levelSequencePlayer.PlaySequenceAsync("Close", val));
					}
					val2 = UniTask.WhenAll<bool>(new UniTask<bool>[1] { val.Promise }).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003COnBeforeHideAsync_003Ed__40>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleControlHudPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleControlHudPanel motorcycleControlHudPanel = _003C_003E4__this;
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
						goto IL_0112;
					}
					motorcycleControlHudPanel.LeftSpeedItem = new MotorcycleHudSpeedItem();
					motorcycleControlHudPanel.LeftSpeedItem.IsLeft = true;
					val2 = motorcycleControlHudPanel.LeftSpeedItem.CreateThenShowByActorAsync(((UActorComponent)motorcycleControlHudPanel.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val, ref this);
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
				motorcycleControlHudPanel.RightSpeedItem = new MotorcycleHudSpeedItem();
				val2 = motorcycleControlHudPanel.RightSpeedItem.CreateThenShowByActorAsync(((UActorComponent)motorcycleControlHudPanel.GetItem(1)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val, ref this);
					return;
				}
				goto IL_0112;
				IL_0112:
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

	private const float TICK_INTERVAL = 100f;

	private const string SPEED_COLOR_MPC_PATH = "/Game/Aki/UI/Framework/MPC/UiActivity/Activity30/MotoParkour/GamePlay/MPC_MotoHUD_MainColor.MPC_MotoHUD_MainColor";

	private LevelSequencePlayer? LevelSequencePlayer;

	private MotorcycleHudSpeedItem? LeftSpeedItem;

	private MotorcycleHudSpeedItem? RightSpeedItem;

	private EntityHandle? MotorcycleEntityHandle;

	private VehicleActorComponent? VehicleActorComponent;

	private float NextRefreshSpeedTime;

	private bool IsPlayingFirstPerson;

	private EAlphaState AlphaState;

	private float AlphaAngleRange;

	private float AlphaChangeDuration = 300f;

	private float AlphaTargetValue;

	private bool IsEnableAlphaUpdate;

	private readonly MotorcyclePercentMachine AlphaMachine = new MotorcyclePercentMachine();

	private EMotorcycleHudColorState ColorState;

	private UMaterialParameterCollection? SpeedColorMPC;

	private readonly List<SpeedColorObj> SpeedColorObjs = new List<SpeedColorObj>();

	private UUIItem? RotateItem;

	private float TargetYaw;

	private float CurYaw;

	private float RotateSpeed;

	private float ConfigRotateYaw;

	private float ConfigRotateSpeed;

	private float ConfigRotateBackSpeed;

	private float ConfigRotateOutSpeed;

	private float ConfigSoarPitch;

	private bool IsFirstPersonDisabled;

	private ITagTask? VehicleSoarTagTask;

	private bool IsVehicleSoar;

	[AsyncStateMachine(typeof(_003CInit_003Ed__31))]
	public UniTask Init(UUIItem parentItem, string resourceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.resourceId = resourceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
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
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__33))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitChildType(EBattleUiChild.MotorcycleControlHud);
		ConfigRotateYaw = ConfigCommonParamById.GetFloatConfig("MotorHudRotateYaw").Value;
		ConfigRotateSpeed = ConfigCommonParamById.GetFloatConfig("MotorHudRotateSpeed").Value;
		ConfigRotateBackSpeed = ConfigCommonParamById.GetFloatConfig("MotorHudRotateBackSpeed").Value;
		ConfigRotateOutSpeed = ConfigCommonParamById.GetFloatConfig("MotorHudRotateOutSpeed").Value;
		ConfigSoarPitch = ConfigCommonParamById.GetFloatConfig("MotorHudSoarPitch").Value;
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		RotateItem = GetItem(2);
		AddEvents();
		RefreshMotorcycleSpeed(isStart: true);
		SetVisible(1, BattleUiModel.Instance.MotorcycleData.GetHudVisible());
	}

	public void OnShowBattleChildViewPanel()
	{
	}

	public void OnHideBattleChildViewPanel()
	{
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		RefreshMotorcycleSpeed(isStart: true);
	}

	protected override void OnAfterHide()
	{
		base.OnAfterHide();
		MotorcycleEntityHandle = null;
		VehicleActorComponent = null;
		ClearTagTask();
	}

	protected override void OnAfterShow()
	{
		UpdateAlpha(0f, force: true);
		IsEnableAlphaUpdate = true;
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__40))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		Reset();
		RemoveEvents();
		ClearTagTask();
		SpeedColorMPC = null;
		foreach (SpeedColorObj speedColorObj in SpeedColorObjs)
		{
			speedColorObj.Clear();
		}
		SpeedColorObjs.Clear();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<bool>(EEventName.BattleUiMotorcycleHudVisibleChanged, OnMotorcycleHudVisibleChanged);
		EventSystem.Instance.Add<EMotorcycleHudColorState>(EEventName.BattleUiMotorcycleHudColorStateChanged, OnHudColorStateChanged);
		EventSystem.Instance.Add<ERoleSpecialState, bool>(EEventName.BattleUiRoleSpecialStateChanged, OnBattleUiRoleSpecialStateChanged);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleHudVisibleChanged, (Delegate)new Action<bool>(OnMotorcycleHudVisibleChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleHudColorStateChanged, (Delegate)new Action<EMotorcycleHudColorState>(OnHudColorStateChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiRoleSpecialStateChanged, (Delegate)new Action<ERoleSpecialState, bool>(OnBattleUiRoleSpecialStateChanged));
	}

	private void OnMotorcycleHudVisibleChanged(bool visible)
	{
		SetVisible(1, visible);
	}

	private void OnHudColorStateChanged(EMotorcycleHudColorState state)
	{
		if (ColorState == EMotorcycleHudColorState.Normal && state != EMotorcycleHudColorState.Normal)
		{
			LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
			if (levelSequencePlayer != null && levelSequencePlayer.IsPlayingSequence("BoostOut"))
			{
				LevelSequencePlayer?.StopSequenceByKey("BoostOut");
			}
			LevelSequencePlayer?.PlayLevelSequenceByName("BoostIn");
		}
		else if (ColorState != EMotorcycleHudColorState.Normal && state == EMotorcycleHudColorState.Normal)
		{
			LevelSequencePlayer? levelSequencePlayer2 = LevelSequencePlayer;
			if (levelSequencePlayer2 != null && levelSequencePlayer2.IsPlayingSequence("BoostIn"))
			{
				LevelSequencePlayer?.StopSequenceByKey("BoostIn");
			}
			LevelSequencePlayer?.PlayLevelSequenceByName("BoostOut");
		}
		SetColorState(state);
	}

	private void OnBattleUiRoleSpecialStateChanged(ERoleSpecialState state, bool enable)
	{
		if (state == ERoleSpecialState.MotorcycleFirstPersonDisabled)
		{
			bool value = false;
			BattleUiModel.Instance.GetCurRoleData()?.SpecialStateMap.TryGetValue(state, out value);
			IsFirstPersonDisabled = value;
		}
	}

	private void RefreshMotorcycleSpeed(bool isStart)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		NextRefreshSpeedTime = 100f;
		if (MotorcycleEntityHandle == BattleUiModel.Instance.MotorcycleData.MotorcycleEntityHandle)
		{
			EntityHandle? motorcycleEntityHandle = MotorcycleEntityHandle;
			if (motorcycleEntityHandle != null && motorcycleEntityHandle.Valid)
			{
				goto IL_003f;
			}
		}
		InitMotorcycleEntity();
		goto IL_003f;
		IL_003f:
		UKuroVehicleMovementComponent val = VehicleActorComponent?.VehicleMoveComp?.VehicleMovement;
		if (val == null)
		{
			return;
		}
		UMotorWheelDisplayInfoObject wheelDisplayInfosObj = val.WheelDisplayInfosObj;
		TArray<FMotorWheelDisplayInfo> val2 = ((wheelDisplayInfosObj != null) ? wheelDisplayInfosObj.DisplayInfos : null);
		float num = 0f;
		if (IsVehicleSoar)
		{
			FVector velocity = ((UMovementComponent)val).Velocity;
			num = velocity.Size();
		}
		else if (val2 != null && val2.Num() >= 2)
		{
			FMotorShapeConfig motorShapeConfig = val.MotorShapeConfig;
			num = Math.Max(Math.Abs(val2.Get(0).WheelSpeed * motorShapeConfig.FrontWheelShape.Radius), Math.Abs(val2.Get(1).WheelSpeed * motorShapeConfig.BackWheelShape.Radius));
			if (BattleUiModel.Instance.MotorcycleData.DebugLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("speed0", val2.Get(0).WheelSpeed.ToString("F2"));
				buffer[1] = ("speed1", val2.Get(1).WheelSpeed.ToString("F2"));
				buffer[2] = ("radius0", motorShapeConfig.FrontWheelShape.Radius.ToString("F2"));
				buffer[3] = ("radius1", motorShapeConfig.BackWheelShape.Radius.ToString("F2"));
				instance.Info((ELogModule)35, (ELogAuthor)17, "MotorcycleControlHud WheelInfo", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		float maxSpeed = val.MotorAccelConfig.MaxSpeed;
		LeftSpeedItem.SetSpeed(num, maxSpeed);
		if (IsVehicleSoar)
		{
			float configSoarPitch = ConfigSoarPitch;
			float num2 = MathUtils.Instance.Clamp(VehicleActorComponent.ActorRotationProxy.Pitch, 0f - configSoarPitch, configSoarPitch);
			float num3 = (num2 + configSoarPitch) / (configSoarPitch * 2f) * configSoarPitch;
			RightSpeedItem.SetSpeed(num3, configSoarPitch);
			if (BattleUiModel.Instance.MotorcycleData.DebugLog)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("speed", num);
				buffer2[1] = ("mSpeed", maxSpeed);
				buffer2[2] = ("pitch", num2);
				buffer2[3] = ("value", num3);
				instance2.Info((ELogModule)35, (ELogAuthor)97, "MotorcycleControlHud Soar", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
		else
		{
			float toMax = val.MotorAccelConfig.PowerAccel.ToMax;
			float currentMotorPower = val.GetCurrentMotorPower();
			RightSpeedItem.SetSpeed(currentMotorPower, toMax);
			if (BattleUiModel.Instance.MotorcycleData.DebugLog)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("speed", num);
				buffer3[1] = ("mSpeed", maxSpeed);
				buffer3[2] = ("acc", currentMotorPower);
				buffer3[3] = ("mAcc", toMax);
				instance3.Info((ELogModule)35, (ELogAuthor)17, "MotorcycleControlHud", (ReadOnlySpan<(string, object)>)buffer3);
			}
		}
	}

	private void InitMotorcycleEntity()
	{
		BattleUiMotorcycleData motorcycleData = BattleUiModel.Instance.MotorcycleData;
		MotorcycleEntityHandle = motorcycleData.MotorcycleEntityHandle;
		EntityHandle? motorcycleEntityHandle = MotorcycleEntityHandle;
		VehicleActorComponent = ((motorcycleEntityHandle != null && motorcycleEntityHandle.Valid) ? ((Entity)MotorcycleEntityHandle.Entity).GetComponent<VehicleActorComponent>() : null);
		ClearTagTask();
		if (VehicleActorComponent != null)
		{
			BaseTagComponent component = ((Entity)MotorcycleEntityHandle.Entity).GetComponent<BaseTagComponent>();
			VehicleSoarTagTask = component.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"], (int tagId, bool tagExist) =>
			{
				IsVehicleSoar = tagExist;
				RightSpeedItem?.SetSoarMode(tagExist);
			});
			IsVehicleSoar = component.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"]);
			RightSpeedItem.SetSoarMode(IsVehicleSoar);
		}
	}

	private void ClearTagTask()
	{
		if (VehicleSoarTagTask != null)
		{
			VehicleSoarTagTask.EndTask();
			VehicleSoarTagTask = null;
		}
	}

	public void Tick(float delta)
	{
		if (!IsShowOrShowing)
		{
			return;
		}
		NextRefreshSpeedTime -= delta;
		if (NextRefreshSpeedTime <= 0f)
		{
			RefreshMotorcycleSpeed(isStart: false);
		}
		LeftSpeedItem.Tick(delta);
		RightSpeedItem.Tick(delta);
		if (IsEnableAlphaUpdate)
		{
			UpdateAlpha(delta);
		}
		foreach (SpeedColorObj speedColorObj in SpeedColorObjs)
		{
			speedColorObj.Update(delta);
		}
		OnTickRotateHud(delta);
	}

	private void UpdateAlpha(float delta, bool force = false)
	{
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent != null)
		{
			if (Math.Abs((double)(CameraController.Instance.MainModel.CameraRotator.Yaw * ((float)Math.PI / 180f)) - characterActorComponent.ActorForwardProxy.HeadingAngle()) < (double)AlphaAngleRange)
			{
				SetAlphaState(EAlphaState.Normal, force);
			}
			else
			{
				SetAlphaState(EAlphaState.Transparent, force);
			}
			if (force || AlphaMachine.Update(delta))
			{
				GetRootItem().SetAlpha(AlphaMachine.GetCurPercent());
			}
		}
	}

	private void SetAlphaState(EAlphaState state, bool force = false)
	{
		if (state != AlphaState || force)
		{
			AlphaState = state;
			float num = ((state == EAlphaState.Normal) ? 1f : AlphaTargetValue);
			if (!force)
			{
				AlphaMachine.SetTargetPercent(num);
			}
			else
			{
				AlphaMachine.Init(num, AlphaChangeDuration);
			}
		}
	}

	private void InitAlphaParams()
	{
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("MotorHudAlphaParams");
		if (floatArrayConfig != null)
		{
			if (floatArrayConfig.Count > 0)
			{
				AlphaAngleRange = floatArrayConfig[0] * 0.5f * ((float)Math.PI / 180f);
			}
			if (floatArrayConfig.Count > 1)
			{
				AlphaTargetValue = floatArrayConfig[1];
			}
			if (floatArrayConfig.Count > 2)
			{
				AlphaChangeDuration = floatArrayConfig[2] * (float)TimeUtil.Instance.InverseMillisecond;
			}
		}
	}

	private void SetColorState(EMotorcycleHudColorState state)
	{
		if (ColorState == state)
		{
			return;
		}
		ColorState = state;
		foreach (SpeedColorObj speedColorObj in SpeedColorObjs)
		{
			if (speedColorObj.ColorMap.TryGetValue(state, out string value))
			{
				speedColorObj.ColorMachine.SetTargetColor(value);
			}
		}
	}

	private void OnMainColorUpdate(in FLinearColor color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (SpeedColorMPC != null)
		{
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)GlobalData.World, SpeedColorMPC, FNameUtil.GetDynamicFName("MainColor").Value, ref color);
		}
		LeftSpeedItem?.SetMainColor(in color);
		RightSpeedItem?.SetMainColor(in color);
	}

	private void OnColorAUpdate(in FLinearColor color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (SpeedColorMPC != null)
		{
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)GlobalData.World, SpeedColorMPC, FNameUtil.GetDynamicFName("ColorA").Value, ref color);
		}
	}

	private void OnColorBUpdate(in FLinearColor color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (SpeedColorMPC != null)
		{
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)GlobalData.World, SpeedColorMPC, FNameUtil.GetDynamicFName("ColorB").Value, ref color);
		}
	}

	private void OnPointerColorUpdate(in FLinearColor color)
	{
		LeftSpeedItem?.SetPointerColor(in color);
		RightSpeedItem?.SetPointerColor(in color);
	}

	private void OnTextColorUpdate(in FLinearColor color)
	{
		LeftSpeedItem?.SetNumTextColor(in color);
	}

	private void OnTextStrokeColorUpdate(in FLinearColor color)
	{
		LeftSpeedItem?.SetNumTextStrokeColor(in color);
	}

	private void OnTextGlowColorUpdate(in FLinearColor color)
	{
		LeftSpeedItem?.SetNumTextGlowColor(in color);
	}

	private void OnDecoColorUpdate(in FLinearColor color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (SpeedColorMPC != null)
		{
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)GlobalData.World, SpeedColorMPC, FNameUtil.GetDynamicFName("DecoColor").Value, ref color);
		}
	}

	[AsyncStateMachine(typeof(_003CLoadSpeedColorMPC_003Ed__66))]
	private UniTask<bool> LoadSpeedColorMPC()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSpeedColorMPC_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSpeedColorMPC_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitSpeedColorObjs()
	{
		string[] array = new string[8] { "MotorHudMainColor", "MotorHudColorA", "MotorHudColorB", "MotorHudPointerColor", "MotorHudTextColor", "MotorHudTextStrokeColor", "MotorHudTextGlowColor", "MotorHudDecoColor" };
		SpeedColorObj.UpdateFuncDelegate[] array2 = new SpeedColorObj.UpdateFuncDelegate[8] { OnMainColorUpdate, OnColorAUpdate, OnColorBUpdate, OnPointerColorUpdate, OnTextColorUpdate, OnTextStrokeColorUpdate, OnTextGlowColorUpdate, OnDecoColorUpdate };
		for (int i = 0; i < array.Length; i++)
		{
			SpeedColorObj speedColorObj = new SpeedColorObj();
			speedColorObj.UpdateFunc = array2[i];
			IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig(array[i]);
			if (stringArrayConfig != null)
			{
				for (int j = 0; j < 3; j++)
				{
					if (j < stringArrayConfig.Count && !string.IsNullOrEmpty(stringArrayConfig[j]))
					{
						speedColorObj.ColorMap[(EMotorcycleHudColorState)j] = stringArrayConfig[j];
					}
				}
			}
			speedColorObj.Init();
			SpeedColorObjs.Add(speedColorObj);
		}
	}

	private void OnTickRotateHud(float delta)
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		bool flag = BattleUiModel.Instance.MotorcycleData.IsInFirstPersonMode() && !IsFirstPersonDisabled;
		if (IsPlayingFirstPerson != flag)
		{
			IsPlayingFirstPerson = flag;
			LevelSequencePlayer?.PlaySequencePurely(flag ? "FPVIn" : "FPVOut");
		}
		if (flag)
		{
			float valueOrDefault = InputModel.Instance.GetAxisValues().GetValueOrDefault(EInputAxis.MoveRight, 0f);
			if (valueOrDefault == 0f)
			{
				TargetYaw = 0f;
				RotateSpeed = ConfigRotateBackSpeed;
			}
			else if (valueOrDefault > 0f)
			{
				TargetYaw = 0f - ConfigRotateYaw;
				RotateSpeed = ConfigRotateSpeed;
			}
			else
			{
				TargetYaw = ConfigRotateYaw;
				RotateSpeed = ConfigRotateSpeed;
			}
		}
		else
		{
			TargetYaw = 0f;
			RotateSpeed = ConfigRotateOutSpeed;
		}
		if (CurYaw != TargetYaw)
		{
			if (CurYaw < TargetYaw)
			{
				CurYaw += RotateSpeed * delta;
				CurYaw = Math.Min(CurYaw, TargetYaw);
			}
			else
			{
				CurYaw -= RotateSpeed * delta;
				CurYaw = Math.Max(CurYaw, TargetYaw);
			}
			UUIItem? rotateItem = RotateItem;
			if (rotateItem != null)
			{
				FRotator val = new FRotator
				{
					Yaw = CurYaw
				};
				rotateItem.SetUIRelativeRotation(ref val);
			}
		}
	}
}
