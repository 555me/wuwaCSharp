using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class LguiEventSystemManager : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LguiEventSystemManager _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LguiEventSystemManager lguiEventSystemManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<AActor> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0146;
					}
					if (lguiEventSystemManager.IsInitializing)
					{
						goto IL_00c2;
					}
					lguiEventSystemManager.IsInitializing = true;
					val2 = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_LGUIEventSystem_Actor", null, null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CInitialize_003Ed__4>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val2.GetResult();
				if (result != null)
				{
					lguiEventSystemManager.LguiEventSystemActorInternal = result as TsLguiEventSystemActor;
					LguiUtil.Instance.SetActorIsPermanent((AActor?)(object)lguiEventSystemManager.LguiEventSystemActorInternal, isPermanent: true, hasChild: true);
					goto IL_00c2;
				}
				goto end_IL_000e;
				IL_00c2:
				EventSystem.Instance.Emit(EEventName.LoadLguiEventSystemActor);
				lguiEventSystemManager.LguiEventSystemActorInternal?.InitializeLguiEventSystemActor();
				EventSystem.Instance.Emit(EEventName.InitializeLguiEventSystemActor);
				val = UniTask.CompletedTask.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__4>(ref val, ref this);
					return;
				}
				goto IL_0146;
				IL_0146:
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

	private TsLguiEventSystemActor? LguiEventSystemActorInternal;

	private bool IsInitializing;

	private static LguiEventSystemManager? _instance;

	public ULGUIEventSystem? LguiEventSystem
	{
		get
		{
			TsLguiEventSystemActor? lguiEventSystemActorInternal = LguiEventSystemActorInternal;
			if (lguiEventSystemActorInternal == null)
			{
				return null;
			}
			return ((ALGUIEventSystemActor)lguiEventSystemActorInternal).EventSystem;
		}
	}

	public TsLguiEventSystemActor? LguiEventSystemActor => LguiEventSystemActorInternal;

	public static LguiEventSystemManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LguiEventSystemManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__4))]
	public UniTask Initialize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Clear()
	{
		EventSystem.Instance.Emit(EEventName.DestroyLguiEventSystemActor);
		LguiEventSystemActorInternal?.ResetLguiEventSystemActor();
	}

	public void ClickedMouse(string actionName, InputDistributeDefine.EActionType actionType)
	{
		TsLguiEventSystemActor lguiEventSystemActorInternal = LguiEventSystemActorInternal;
		if (lguiEventSystemActorInternal == null || !((UnrealObject)lguiEventSystemActorInternal).IsValid())
		{
			return;
		}
		bool triggerPress = actionType == InputDistributeDefine.EActionType.Press;
		if (!(actionName == "UI左键点击"))
		{
			if (actionName == "UI右键点击")
			{
				lguiEventSystemActorInternal.InputTrigger(triggerPress, (EMouseButtonType)2);
			}
		}
		else
		{
			lguiEventSystemActorInternal.InputTrigger(triggerPress, (EMouseButtonType)0);
		}
	}

	public void InputNavigation(string actionName, InputDistributeDefine.EActionType actionType)
	{
		TsLguiEventSystemActor lguiEventSystemActorInternal = LguiEventSystemActorInternal;
		if (lguiEventSystemActorInternal != null && ((UnrealObject)lguiEventSystemActorInternal).IsValid())
		{
			bool pressOrRelease = actionType == InputDistributeDefine.EActionType.Press;
			switch (actionName)
			{
			case "UI方向上":
				lguiEventSystemActorInternal.InputNavigation((ELGUINavigationDirection)3, pressOrRelease);
				break;
			case "UI方向下":
				lguiEventSystemActorInternal.InputNavigation((ELGUINavigationDirection)4, pressOrRelease);
				break;
			case "UI方向左":
				lguiEventSystemActorInternal.InputNavigation((ELGUINavigationDirection)1, pressOrRelease);
				break;
			case "UI方向右":
				lguiEventSystemActorInternal.InputNavigation((ELGUINavigationDirection)2, pressOrRelease);
				break;
			}
		}
	}

	public void RefreshCurrentInputModule()
	{
		LguiEventSystemActorInternal?.RefreshCurrentInputModule();
	}

	public void InputWheelAxis(string axisName, float value)
	{
		LguiEventSystemActorInternal?.InputScroll(value);
	}

	public void InputWheelAxisByGamepad(float value)
	{
		LguiEventSystemActorInternal?.InputScrollByGamepad(value);
	}

	public void InputTouchTrigger(bool bTouchPress, int touchId, FVector touchPosition)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		LguiEventSystemActorInternal?.InputTouchTrigger(bTouchPress, touchId, touchPosition);
	}

	public void InputLguiTouchMove(int touchId, FVector touchPosition)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		LguiEventSystemActorInternal?.InputTouchMove(touchId, touchPosition);
	}

	public void SetEventDataPrevPosition(float x, float y)
	{
		LguiEventSystemActorInternal?.SetPrevMousePosition(x, y);
	}

	public UUIItem? GetNowHitComponent()
	{
		return LguiEventSystemActorInternal?.GetNowHitComponent();
	}

	public string? GetNowHitComponentName()
	{
		UUIItem nowHitComponent = GetNowHitComponent();
		if (nowHitComponent == null)
		{
			return null;
		}
		return nowHitComponent.GetDisplayName();
	}

	public ULGUIPointerEventData? GetPointerEventData(int pointerId, bool createIfNotExist = false)
	{
		return LguiEventSystemActorInternal?.GetPointerEventData(pointerId, createIfNotExist);
	}

	public Nullable GetPointerEventDataPosition(int pointerId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ULGUIPointerEventData pointerEventData = GetPointerEventData(pointerId);
		if (pointerEventData == null)
		{
			return null;
		}
		return pointerEventData.pointerPosition;
	}

	public bool IsPressComponentIsValid(int pointerId)
	{
		ULGUIPointerEventData pointerEventData = GetPointerEventData(pointerId);
		if (pointerEventData == null)
		{
			return false;
		}
		if (pointerEventData.enterComponent != null)
		{
			return pointerEventData.pressComponent != null;
		}
		return false;
	}

	public bool IsNowTriggerPressed(int pointerId)
	{
		ULGUIPointerEventData pointerEventData = GetPointerEventData(pointerId);
		if (pointerEventData == null)
		{
			return false;
		}
		return pointerEventData.nowIsTriggerPressed;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LguiEventSystemManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LguiEventSystemManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
