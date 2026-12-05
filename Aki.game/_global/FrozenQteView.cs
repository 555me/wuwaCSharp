using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FrozenQteView(UiViewInfo viewInfo) : PanelQteView(viewInfo)
{
	private enum EPadChildType
	{
		BtnClickLeft,
		BtnClickRight,
		ItemLeft,
		ItemRight
	}

	private enum EDesktopChildType
	{
		KeyboardItem,
		GamepadItem,
		AnimItem,
		LeftKeyItem,
		RightKeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewKeyItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<InputMultiKeyItem> _003C_003Et__builder;

		public FrozenQteView _003C_003E4__this;

		public int childType;

		private InputMultiKeyItem _003CkeyItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FrozenQteView frozenQteView = _003C_003E4__this;
			InputMultiKeyItem result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CkeyItem_003E5__2 = new InputMultiKeyItem(bListenPlatformChanged: false);
					AActor owner = ((UActorComponent)frozenQteView.GetItem(childType)).GetOwner();
					UniTask val = _003CkeyItem_003E5__2.CreateByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewKeyItem_003Ed__15>(ref val2, ref this);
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
				_003CkeyItem_003E5__2.SetActive(visibility: true);
				result = _003CkeyItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CkeyItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CkeyItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FrozenQteView _003C_003E4__this;

		private Awaiter<InputMultiKeyItem> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FrozenQteView frozenQteView = _003C_003E4__this;
			try
			{
				Awaiter<InputMultiKeyItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0080;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e5;
				}
				if (!Info.Instance.IsInTouch())
				{
					val = frozenQteView.NewKeyItem(3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<InputMultiKeyItem>, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0080;
				}
				goto end_IL_000e;
				IL_00e5:
				InputMultiKeyItem result = val.GetResult();
				frozenQteView.RightKeyItem = result;
				goto end_IL_000e;
				IL_0080:
				result = val.GetResult();
				frozenQteView.LeftKeyItem = result;
				val = frozenQteView.NewKeyItem(4).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<InputMultiKeyItem>, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_00e5;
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

	private int InputCount;

	private int MaxCount;

	private readonly bool[] Input = new bool[2];

	private readonly List<QteAnimItem> AnimItemList = new List<QteAnimItem>();

	private TimerHandle? DelayTimer;

	private QteTipItem? TipItem;

	private InputMultiKeyItem? LeftKeyItem;

	private InputMultiKeyItem? RightKeyItem;

	private const int STOP_ANIM_TIME = 100;

	private const int LOOP_ANIM_TIME = 230;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		if (IsMobile)
		{
			int num = 4;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (1, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}
		else
		{
			int num2 = 5;
			List<(int, Type)> list2 = new List<(int, Type)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = (0, typeof(UUIItem));
			num++;
			span[num] = (1, typeof(UUIItem));
			num++;
			span[num] = (2, typeof(UUIItem));
			num++;
			span[num] = (3, typeof(UUIItem));
			num++;
			span[num] = (4, typeof(UUIItem));
			ComponentRegisterInfos = list2;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewKeyItem_003Ed__15))]
	private UniTask<InputMultiKeyItem> NewKeyItem(int childType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNewKeyItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<InputMultiKeyItem>.Create();
		obj._003C_003E4__this = this;
		obj.childType = childType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewKeyItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (IsMobile)
		{
			UUIButtonComponent? button = GetButton(0);
			UUIButtonComponent button2 = GetButton(1);
			button.OnPointDownCallBack.Bind((Action)(() =>
			{
				OnPress(0);
			}));
			button2.OnPointDownCallBack.Bind((Action)(() =>
			{
				OnPress(1);
			}));
			QteAnimItem qteAnimItem = new QteAnimItem();
			qteAnimItem.Init(GetItem(2));
			qteAnimItem.StartAnim();
			QteAnimItem qteAnimItem2 = new QteAnimItem();
			qteAnimItem2.Init(GetItem(3));
			qteAnimItem2.StartAnim(230f);
			AnimItemList.Add(qteAnimItem);
			AnimItemList.Add(qteAnimItem2);
		}
		else
		{
			QteAnimItem qteAnimItem3 = new QteAnimItem();
			qteAnimItem3.Init(GetItem(2));
			qteAnimItem3.StartAnim();
			AnimItemList.Add(qteAnimItem3);
			InputControllerChangeInner();
		}
		TipItem = new QteTipItem();
		TipItem.Init(RootItem);
		TipItem.Refresh("Text_FrozenQteTip_Text");
		InitQteData();
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		if (PanelQteModel.Instance.IsInQte != true)
		{
			Log.Instance.Info((ELogModule)196, (ELogAuthor)17, "界面打开时qte已经结束了", default(ReadOnlySpan<(string, object)>));
			CloseMe();
		}
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		if (IsMobile)
		{
			UUIButtonComponent button = GetButton(0);
			UUIButtonComponent? button2 = GetButton(1);
			((FScriptDelegate)button.OnPointDownCallBack).Unbind();
			((FScriptDelegate)button2.OnPointDownCallBack).Unbind();
		}
		foreach (QteAnimItem animItem in AnimItemList)
		{
			animItem.Clear();
		}
		StopDelayTimer();
		TipItem.Destroy();
		TipItem = null;
	}

	private void StopDelayTimer()
	{
		if (DelayTimer != null)
		{
			TimerSystem.Instance.Remove(DelayTimer);
			DelayTimer = null;
		}
	}

	private void InitQteData()
	{
		InputCount = 0;
		int num = (int)(OpenParam ?? ((object)0));
		if (PanelQteModel.Instance.IsInQte != true)
		{
			Log.Instance.Info((ELogModule)196, (ELogAuthor)17, "界面打开时qte已经结束了", default(ReadOnlySpan<(string, object)>));
			CloseMe();
			return;
		}
		PanelQteContext context = PanelQteModel.Instance.GetContext();
		if (num != context.QteHandleId)
		{
			Log.Instance.Error((ELogModule)196, (ELogAuthor)17, "qte handleId 不匹配", default(ReadOnlySpan<(string, object)>));
			CloseMe();
			return;
		}
		int maxSuccessCount = context.Config.MaxSuccessCount;
		int minSuccessCount = context.Config.MinSuccessCount;
		MaxCount = (int)Math.Floor(MathUtils.Instance.GetRandomFloatNumber((float)minSuccessCount, (float)(maxSuccessCount + 1)));
		InitCameraShake(context.Config);
		InitBuff(context.Config);
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		if (!IsMobile)
		{
			InputDistributeController.Instance.BindAxis("MoveRight", OnInputCallback);
		}
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		if (!IsMobile)
		{
			InputDistributeController.Instance.UnBindAxis("MoveRight", OnInputCallback);
		}
	}

	protected override void InputControllerChangeInner()
	{
		bool flag = Info.Instance.IsInGamepad();
		UUIItem item = GetItem(0);
		UUIItem? item2 = GetItem(1);
		item.SetUIActive(!flag);
		item2.SetUIActive(flag);
		if (!flag)
		{
			RefreshKeyName(LeftKeyItem, "MoveRight", 0);
			RefreshKeyName(RightKeyItem, "MoveRight", 1);
		}
	}

	private void RefreshKeyName(InputMultiKeyItem? keyItem, string actionName, int index)
	{
		if (keyItem != null)
		{
			InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
			{
				ActionOrAxisName = actionName,
				Index = index
			};
			keyItem.RefreshByActionOrAxis(actionOrAxisKeyItem);
		}
	}

	private void OnInputCallback(string axisName, float value, InputIdentification identification)
	{
		if (!IsQteEnd)
		{
			if (value > 0f)
			{
				AnimItemList[0].PressAnim();
				OnInput(1);
			}
			else if (value < 0f)
			{
				AnimItemList[0].PressAnim();
				OnInput(0);
			}
		}
	}

	private void OnPress(int index)
	{
		if (!IsQteEnd)
		{
			AnimItemList[index].PressAnim();
			OnInput(index);
		}
	}

	private void OnInput(int index)
	{
		Input[index] = true;
		if (Input[0] && Input[1])
		{
			Input[0] = false;
			Input[1] = false;
			InputCount++;
			if (InputCount == MaxCount)
			{
				int handleId = (int)(OpenParam ?? ((object)0));
				PanelQteModel.Instance.SetQteResult(handleId, success: true);
				PanelQteController.Instance.StopQte(handleId);
			}
		}
		PlayCameraShake();
		AddBuff();
	}

	protected override void HandleQteEnd()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		if (DelayTimer != null)
		{
			return;
		}
		foreach (QteAnimItem animItem in AnimItemList)
		{
			animItem.StopAnim();
		}
		DelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			DelayTimer = null;
			CloseMe();
		}), 100f, (Stat)null, (string)null, true, 1f);
	}
}
