using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsGamePlayPreviewView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IUiViewCameraBehavior
{
	private class EComponent
	{
		public const int CloseButton = 0;

		public const int RaycastButton = 1;

		public const int DangoPanel = 2;

		public const int DangoItem = 3;

		public const int Drag = 4;

		public const int ToggleHide = 5;

		public const int ItemHidePanel = 6;

		public const int BtnDangoSkill = 7;

		public const int LayoutOrgan = 8;

		public const int ItemOrgan = 9;

		public const int SpriteDetail1Bg = 10;

		public const int SpriteDetail2Bg = 11;

		public const int SpriteDetail3Bg = 12;

		public const int SpriteDetail4Bg = 13;

		public const int SpriteDetail5Bg = 14;

		public const int TextName = 15;

		public const int TextDesc = 16;

		public const int ItemDragTip = 17;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsGamePlayPreviewView _003C_003E4__this;

		private RacingBetsLegMatchData _003ClegMatchData_003E5__2;

		private List<int> _003Clist_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsGamePlayPreviewView racingBetsGamePlayPreviewView = _003C_003E4__this;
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
						goto IL_01fd;
					}
					object openParam = racingBetsGamePlayPreviewView.OpenParam;
					bool flag = default;
					int num2;
					if (openParam is bool)
					{
						flag = (bool)openParam;
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
					racingBetsGamePlayPreviewView.CanCameraInput = (byte)((uint)num2 & (flag ? 1u : 0u)) != 0;
					int dungeonMatchId = RacingBetsModel.Instance.DungeonMatchId;
					_003ClegMatchData_003E5__2 = RacingBetsModel.Instance.GetRacingBetsLegMatchData(dungeonMatchId);
					RacingBetsLegMatches value = RacingBetsConfig.Instance.GetRacingBetsLegMatches(dungeonMatchId).Value;
					_003Clist_003E5__3 = new List<int>(value.GetShowOrganListArray());
					List<UniTask> list = new List<UniTask>();
					if (racingBetsGamePlayPreviewView.CanCameraInput)
					{
						racingBetsGamePlayPreviewView.OrganLayout = new GenericLayout<RacingBetsPreviewViewOrganItem, int>((UUILayoutBase)(object)racingBetsGamePlayPreviewView.GetHorizontalLayout(8), racingBetsGamePlayPreviewView.CreateOrganItem);
						list.Add(racingBetsGamePlayPreviewView.OrganLayout.RefreshByDataAsync(_003Clist_003E5__3));
					}
					racingBetsGamePlayPreviewView.DungeonDangoSortList = RacingBetsModel.Instance.GetDungeonDangoListForGamePreview(_003ClegMatchData_003E5__2);
					racingBetsGamePlayPreviewView.DangoRankPanel = new RacingBetsDangoRankPanel();
					list.Add(racingBetsGamePlayPreviewView.DangoRankPanel.CreateThenShowByActorAsync(((UActorComponent)racingBetsGamePlayPreviewView.GetItem(2)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				val2 = racingBetsGamePlayPreviewView.DangoRankPanel.InitAsync(racingBetsGamePlayPreviewView.DungeonDangoSortList, _003ClegMatchData_003E5__2.Type == 2, _003ClegMatchData_003E5__2.Type == 1);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_01fd;
				IL_01fd:
				val.GetResult();
				if (racingBetsGamePlayPreviewView.CanCameraInput)
				{
					racingBetsGamePlayPreviewView.OnOrganItemClick(0, _003Clist_003E5__3[0]);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClegMatchData_003E5__2 = null;
				_003Clist_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClegMatchData_003E5__2 = null;
			_003Clist_003E5__3 = null;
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

	private bool CanCameraInput;

	private List<RacingBetsDungeonDangoInfo> DungeonDangoSortList = new List<RacingBetsDungeonDangoInfo>();

	private RacingBetsDangoRankPanel DangoRankPanel;

	private GenericLayout<RacingBetsPreviewViewOrganItem, int>? OrganLayout;

	private TimerHandle? TimerHandle;

	private bool IsDragTipShowed;

	private static readonly int[] defaultFreeCameraConfigList;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(4, typeof(UUIDraggableComponent)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIHorizontalLayout)),
			(10, typeof(UUISprite)),
			(11, typeof(UUISprite)),
			(12, typeof(UUISprite)),
			(13, typeof(UUISprite)),
			(14, typeof(UUISprite)),
			(15, typeof(UUIText)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickCloseButton)),
			(5, new Action<EToggleState>(OnToggleClick)),
			(7, new Action(OnDangoSkillBtnClick))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
		InputDistributeController.Instance.BindAxis("UiMoveForward", OnUiMove);
		InputDistributeController.Instance.BindAxis("UiMoveRight", OnUiMove);
		UUIDraggableComponent? draggable = GetDraggable(4);
		if (draggable != null)
		{
			draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? _) =>
			{
				OnMovedCallback();
			}));
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
		InputDistributeController.Instance.UnBindAxis("UiMoveForward", OnUiMove);
		InputDistributeController.Instance.UnBindAxis("UiMoveRight", OnUiMove);
		UUIDraggableComponent? draggable = GetDraggable(4);
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerDownCallBack).Unbind();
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

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PushCameraHandleByOpenView(viewName, viewId);
	}

	protected override void OnBeforeShow()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		int num = ConfigCommonParamById.GetIntConfig("RacingBetsPreviewViewIntervalTime") ?? 5000;
		TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			TimerHandle = null;
			UUIItem? item2 = GetItem(17);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			PlaySequence("DragTipsShow");
			IsDragTipShowed = true;
		}), (float)num, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnBeforeHide()
	{
		TimerHandle? timerHandle = TimerHandle;
		if (timerHandle != null)
		{
			timerHandle.Remove();
		}
		TimerHandle = null;
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		if (CanCameraInput)
		{
			CameraController.Instance.MainModel.FreeCamera?.InputComponent?.ResetInputData();
			CameraController.Instance.MainModel.FreeCamera?.InputComponent?.UnBindAxes();
		}
		UiCameraController.Instance.DeepCopyCamera(CameraController.Instance.MainModel.FreeCamera.DisplayComponent.CameraActor);
		CameraController.Instance.SetViewTarget((AActor?)(object)UiCameraModel.Instance.UiCamera?.GetCameraActor(), "RacingBetsGamePlayPreviewView", 0f, (EViewTargetBlendFunction)0);
		UiCameraController.Instance.PopCameraHandleByCloseView(viewName, nextViewName, closeViewId, operationType);
	}

	private void OnActivateUiCameraAnimationHandle(UiCameraHandleData handleData)
	{
		if (handleData.GetViewName() == EUiViewName.RacingBetsGamePlayPreviewView && CanCameraInput)
		{
			CameraController.Instance.MainModel.FreeCamera.LogicComponent.InitConfig(ToFloatArray(ConfigCommonParamById.GetIntArrayConfig("RacingBetsPreviewViewCameraIdList"), defaultFreeCameraConfigList));
			CameraController.Instance.MainModel.FreeCamera.InputComponent.CanCameraInput = true;
			CameraController.Instance.MainModel.FreeCamera.InputComponent.SetIsMoveBySelf(isMoveBySelf: false);
			CameraController.Instance.MainModel.FreeCamera.InputComponent.BindAxes(GetDraggable(4));
			UiCameraController.Instance.ExitUiCameraMode();
		}
	}

	private RacingBetsPreviewViewOrganItem CreateOrganItem()
	{
		return new RacingBetsPreviewViewOrganItem
		{
			OnToggleCallBack = OnOrganItemClick
		};
	}

	private void OnOrganItemClick(int index, int id)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		OrganLayout?.SelectGridProxy(index);
		Nullable organConfig = RacingBetsConfig.Instance.GetOrganConfig(id);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(15);
		RacingBetsOrgan value = organConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(16);
		value = organConfig.Value;
		instance2.SetLocalTextNew(text2, value.Description);
		int num = 10 + index;
		for (int i = 10; i <= 14; i++)
		{
			UUISprite? sprite = GetSprite(i);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(i == num);
			}
		}
	}

	private void OnClickCloseButton()
	{
		RacingBetsModel.Instance.CloseDangoGamePlayPreviewView();
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		bool hide = (int)state == 1;
		string sequenceName = (hide ? "Hide" : "Show");
		PlaySequence(sequenceName, () =>
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(!hide);
			}
		});
	}

	private void OnDangoSkillBtnClick()
	{
		if (CanCameraInput)
		{
			CameraController.Instance.MainModel.FreeCamera?.InputComponent?.UnBindAxes();
		}
		InputDistributeController.Instance.UnBindAxis("UiMoveForward", OnUiMove);
		InputDistributeController.Instance.UnBindAxis("UiMoveRight", OnUiMove);
		RacingBetsDangoSkillViewParam param = new RacingBetsDangoSkillViewParam
		{
			DangoList = DungeonDangoSortList,
			CloseCallback = OnDangoSkillViewClose
		};
		UiManager.Instance.OpenView(EUiViewName.RacingBetsDangoSkillView, param);
	}

	private void OnDangoSkillViewClose()
	{
		if (CanCameraInput)
		{
			CameraController.Instance.MainModel.FreeCamera?.InputComponent?.BindAxes(GetDraggable(4));
		}
		InputDistributeController.Instance.BindAxis("UiMoveForward", OnUiMove);
		InputDistributeController.Instance.BindAxis("UiMoveRight", OnUiMove);
	}

	private void OnMovedCallback()
	{
		TimerHandle? timerHandle = TimerHandle;
		if (timerHandle != null)
		{
			timerHandle.Remove();
		}
		TimerHandle = null;
		if (IsDragTipShowed)
		{
			PlaySequence("DragTipsHide", () =>
			{
				UUIItem? item = GetItem(17);
				if (item != null)
				{
					item.SetUIActive(false);
				}
			});
		}
		UUIDraggableComponent? draggable = GetDraggable(4);
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerDownCallBack).Unbind();
		}
		InputDistributeController.Instance.UnBindAxis("UiMoveForward", OnUiMove);
		InputDistributeController.Instance.UnBindAxis("UiMoveRight", OnUiMove);
	}

	protected void OnUiMove(string axisName, float value, InputIdentification inputIdentification)
	{
		if (value != 0f)
		{
			OnMovedCallback();
		}
	}

	static RacingBetsGamePlayPreviewView()
	{
		defaultFreeCameraConfigList = new int[1] { 106 };
	}

	private static float[] ToFloatArray(IReadOnlyList<int>? intList, int[] fallback)
	{
		IReadOnlyList<int> readOnlyList = intList ?? fallback;
		float[] array = new float[readOnlyList.Count];
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			array[i] = readOnlyList[i];
		}
		return array;
	}
}
