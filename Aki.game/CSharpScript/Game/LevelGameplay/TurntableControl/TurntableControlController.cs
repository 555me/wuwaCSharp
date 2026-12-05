using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.TurntableControl;

[Controller(0)]
public class TurntableControlController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenTurntableControlView_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TurntableControlController _003C_003E4__this;

		public int controllerEntityId;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TurntableControlController turntableControlController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f4;
				}
				if (UiManager.Instance.IsViewShow(EUiViewName.TurntableControlView))
				{
					result = true;
				}
				else
				{
					TurntableControlModel instance = TurntableControlModel.Instance;
					if (instance.CurControllerEntity != null)
					{
						turntableControlController.RemoveControllerEntityEvents();
					}
					instance.SetCurControllerEntity(controllerEntityId);
					if (instance?.CurControllerEntityComp != null && instance.CurControllerEntity != null)
					{
						if (!instance.CurControllerEntityComp.IsAllRingsAtTarget())
						{
							instance.CurControllerEntityComp.SetAllowRotate(allow: true);
						}
						turntableControlController.AddControllerEntityEvents();
						val = UiManager.Instance.OpenViewAsync(EUiViewName.TurntableControlView).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenTurntableControlView_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_00f4;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00f4:
				result = val.GetResult().HasValue;
				end_IL_000e:;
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

	private static TurntableControlController? _Instance;

	public static TurntableControlController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandleFail, OnActivateUiCameraAnimationHandleFail);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandleFail, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandleFail));
	}

	private void OnActivateUiCameraAnimationHandleFail(UiCameraHandleData _)
	{
		Log.Instance.Warn((ELogModule)74, (ELogAuthor)40, "[TurntableControlView] 激活UI相机Seq失败，关闭UI", default(ReadOnlySpan<(string, object)>));
		if (UiManager.Instance.IsViewOpen(EUiViewName.TurntableControlView))
		{
			UiManager.Instance.CloseView(EUiViewName.TurntableControlView);
		}
	}

	public override bool Clear()
	{
		RemoveControllerEntityEvents();
		return base.Clear();
	}

	private void AddControllerEntityEvents()
	{
		TurntableControlModel instance = TurntableControlModel.Instance;
		if (instance?.CurControllerEntity != null && !EventSystem.Instance.HasWithTarget((object)instance.CurControllerEntity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(HandleControllerUpdateState)))
		{
			EventSystem.Instance.AddWithTarget((object)instance.CurControllerEntity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(HandleControllerUpdateState));
		}
	}

	private void RemoveControllerEntityEvents()
	{
		TurntableControlModel instance = TurntableControlModel.Instance;
		if (instance?.CurControllerEntity != null && EventSystem.Instance.HasWithTarget((object)instance.CurControllerEntity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(HandleControllerUpdateState)))
		{
			EventSystem.Instance.RemoveWithTarget((object)instance.CurControllerEntity, EEventName.OnSceneItemStateChange, (Delegate)new Action<int, bool>(HandleControllerUpdateState));
		}
	}

	private void HandleControllerUpdateState(int stateId, bool isReady)
	{
		if ((stateId == GameplayTagDefine.EGameplayTagId["关卡.Common.状态.完成"]) & isReady)
		{
			HandleTurntableControlViewClose();
			UiManager.Instance.CloseView(EUiViewName.TurntableControlView);
		}
	}

	[AsyncStateMachine(typeof(_003COpenTurntableControlView_003Ed__7))]
	public UniTask<bool> OpenTurntableControlView(int controllerEntityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenTurntableControlView_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.controllerEntityId = controllerEntityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenTurntableControlView_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void HandleTurntableControlViewClose()
	{
		RemoveControllerEntityEvents();
		TurntableControlModel instance = TurntableControlModel.Instance;
		SceneItemTurntableControllerComponent curControllerEntityComp = instance.CurControllerEntityComp;
		if (curControllerEntityComp != null)
		{
			curControllerEntityComp.TriggerStopAllRingsRotate();
			curControllerEntityComp.DeselectAllRings(updateEffect: true);
			curControllerEntityComp.SetAllowRotate(allow: false);
		}
		instance.ClearCurControllerEntity();
	}

	public Entity? GetControllerEntity()
	{
		return TurntableControlModel.Instance.CurControllerEntity;
	}

	public void StartRotateSelected()
	{
		TurntableControlModel instance = TurntableControlModel.Instance;
		if (instance?.CurControllerEntityComp != null)
		{
			instance.CurControllerEntityComp.TriggerStartSelectedRingsRotate();
		}
	}

	public void StopAllRotate()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		TurntableControlModel instance = TurntableControlModel.Instance;
		if (instance?.CurControllerEntityComp != null && (int)instance.CurControllerEntityComp.GetControlType() == 0)
		{
			instance.CurControllerEntityComp.TriggerStopAllRingsRotate();
		}
	}

	public bool IsAllRingsAtTarget()
	{
		TurntableControlModel instance = TurntableControlModel.Instance;
		if (instance?.CurControllerEntityComp == null)
		{
			return false;
		}
		return instance.CurControllerEntityComp.IsAllRingsAtTarget();
	}

	public bool IsBusyRotating()
	{
		TurntableControlModel instance = TurntableControlModel.Instance;
		if (instance?.CurControllerEntityComp == null)
		{
			return false;
		}
		return instance.CurControllerEntityComp.IsBusyRotating();
	}

	public void SwitchSelectedRing()
	{
		TurntableControlModel instance = TurntableControlModel.Instance;
		if (instance?.CurControllerEntityComp == null)
		{
			return;
		}
		int? ringsNum = instance.CurControllerEntityComp.GetRingsNum();
		for (int i = 0; i < ringsNum.Value; i++)
		{
			if (instance.CurControllerEntityComp.IsRingSelectedByIndex(i))
			{
				int index = ((i + 1 < ringsNum.Value) ? (i + 1) : 0);
				SelectRingByIndex(index, exclusive: true);
				return;
			}
		}
		SelectRingByIndex(0, exclusive: true);
	}

	public void SelectRingByIndex(int index, bool exclusive)
	{
		TurntableControlModel instance = TurntableControlModel.Instance;
		if (instance?.CurControllerEntityComp != null)
		{
			if (exclusive)
			{
				instance.CurControllerEntityComp.DeselectAllRings(updateEffect: false);
				instance.CurControllerEntityComp.SelectRingByIndex(index, updateEffect: false);
				instance.CurControllerEntityComp.UpdateAllRingsSelectedEffect();
			}
			else
			{
				instance.CurControllerEntityComp.SelectRingByIndex(index, updateEffect: true);
			}
		}
	}

	public void DeselectRingByIndex(int index)
	{
		TurntableControlModel instance = TurntableControlModel.Instance;
		if (instance?.CurControllerEntityComp != null)
		{
			instance.CurControllerEntityComp.DeselectRingByIndex(index, updateEffect: true);
		}
	}

	public void ResetRingsAngle()
	{
		TurntableControlModel instance = TurntableControlModel.Instance;
		if (instance?.CurControllerEntityComp != null)
		{
			instance.CurControllerEntityComp.TriggerResetAllRingsToInitAngle();
		}
	}

	public Nullable GetControlType()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		TurntableControlModel instance = TurntableControlModel.Instance;
		if (instance?.CurControllerEntityComp == null)
		{
			return null;
		}
		return instance.CurControllerEntityComp.GetControlType();
	}

	public static TurntableControlController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new TurntableControlController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TurntableControlController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
