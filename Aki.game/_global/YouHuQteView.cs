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

public class YouHuQteView(UiViewInfo viewInfo) : PanelQteView(viewInfo)
{
	private enum EPadChildType
	{
		AnimItem,
		AnimItem1,
		AnimItem2,
		AnimItem3,
		AnimItem4,
		ProgressTexture,
		ProgressEffect,
		BtnItem1,
		BtnItem2,
		BtnItem3,
		BtnItem4
	}

	private enum EDesktopChildType
	{
		AnimItem,
		AnimItem1,
		AnimItem2,
		AnimItem3,
		AnimItem4,
		ProgressTexture,
		ProgressEffect,
		KeyItem1,
		KeyItem2,
		KeyItem3,
		KeyItem4,
		KeyboardEffectItem1,
		KeyboardEffectItem2,
		KeyboardEffectItem3,
		KeyboardEffectItem4,
		GamepadEffectItem1,
		GamepadEffectItem2,
		GamepadEffectItem3,
		GamepadEffectItem4
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public YouHuQteView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			YouHuQteView youHuQteView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (youHuQteView.IsMobile)
					{
						goto IL_016f;
					}
					for (int i = 11; i <= 14; i++)
					{
						youHuQteView.KeyboardEffectList.Add(youHuQteView.GetItem(i));
					}
					for (int j = 15; j <= 18; j++)
					{
						youHuQteView.GamepadEffectList.Add(youHuQteView.GetItem(j));
					}
					List<UniTask> list = new List<UniTask>();
					for (int k = 7; k <= 10; k++)
					{
						UUIItem item = youHuQteView.GetItem(k);
						if (item != null)
						{
							InputMultiKeyItem inputMultiKeyItem = new InputMultiKeyItem();
							youHuQteView.KeyItemList.Add(inputMultiKeyItem);
							list.Add(inputMultiKeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner()));
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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
				for (int l = 0; l < youHuQteView.KeyItemList.Count; l++)
				{
					InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
					{
						ActionOrAxisName = ActionNames[l]
					};
					youHuQteView.KeyItemList[l].RefreshByActionOrAxis(actionOrAxisKeyItem);
					youHuQteView.KeyItemList[l].SetActive(visibility: true);
				}
				goto IL_016f;
				IL_016f:
				youHuQteView.IsQteStart = false;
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

	private readonly List<InputMultiKeyItem> KeyItemList = new List<InputMultiKeyItem>();

	private UUITexture? ProgressTexture;

	private UUINiagara? ProgressEffect;

	private UUIItem? AnimItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly List<LevelSequencePlayer> LevelSequencePlayerList = new List<LevelSequencePlayer>();

	private readonly List<UUIItem> KeyboardEffectList = new List<UUIItem>();

	private readonly List<UUIItem> GamepadEffectList = new List<UUIItem>();

	private TimerHandle? DelayTimer;

	private Number DurationMs = Number.op_Implicit(0);

	private const int STOP_ANIM_TIME = 333;

	[StaticVariableRuleIgnore]
	private static readonly string[] ActionNames = new string[4] { "QTE数字1", "QTE数字2", "QTE数字3", "QTE数字4" };

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		if (IsMobile)
		{
			int num = 11;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			num2++;
			span[num2] = (5, typeof(UUITexture));
			num2++;
			span[num2] = (6, typeof(UUINiagara));
			num2++;
			span[num2] = (7, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (8, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (9, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (10, typeof(UUIButtonComponent));
			ComponentRegisterInfos = list;
		}
		else
		{
			int num2 = 19;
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
			num++;
			span[num] = (5, typeof(UUITexture));
			num++;
			span[num] = (6, typeof(UUINiagara));
			num++;
			span[num] = (7, typeof(UUIItem));
			num++;
			span[num] = (8, typeof(UUIItem));
			num++;
			span[num] = (9, typeof(UUIItem));
			num++;
			span[num] = (10, typeof(UUIItem));
			num++;
			span[num] = (11, typeof(UUIItem));
			num++;
			span[num] = (12, typeof(UUIItem));
			num++;
			span[num] = (13, typeof(UUIItem));
			num++;
			span[num] = (14, typeof(UUIItem));
			num++;
			span[num] = (15, typeof(UUIItem));
			num++;
			span[num] = (16, typeof(UUIItem));
			num++;
			span[num] = (17, typeof(UUIItem));
			num++;
			span[num] = (18, typeof(UUIItem));
			ComponentRegisterInfos = list2;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (IsMobile)
		{
			ProgressTexture = GetTexture(5);
			ProgressEffect = GetUiNiagara(6);
			AnimItem = GetItem(0);
			LevelSequencePlayer = new LevelSequencePlayer(AnimItem);
			LevelSequencePlayerList.Add(new LevelSequencePlayer(GetItem(1)));
			LevelSequencePlayerList.Add(new LevelSequencePlayer(GetItem(2)));
			LevelSequencePlayerList.Add(new LevelSequencePlayer(GetItem(3)));
			LevelSequencePlayerList.Add(new LevelSequencePlayer(GetItem(4)));
			GetButton(7).OnPointDownCallBack.Bind((Action)(() =>
			{
				OnInput(0);
			}));
			GetButton(8).OnPointDownCallBack.Bind((Action)(() =>
			{
				OnInput(1);
			}));
			GetButton(9).OnPointDownCallBack.Bind((Action)(() =>
			{
				OnInput(2);
			}));
			GetButton(10).OnPointDownCallBack.Bind((Action)(() =>
			{
				OnInput(3);
			}));
		}
		else
		{
			ProgressTexture = GetTexture(5);
			ProgressEffect = GetUiNiagara(6);
			AnimItem = GetItem(0);
			LevelSequencePlayer = new LevelSequencePlayer(AnimItem);
			LevelSequencePlayerList.Add(new LevelSequencePlayer(GetItem(1)));
			LevelSequencePlayerList.Add(new LevelSequencePlayer(GetItem(2)));
			LevelSequencePlayerList.Add(new LevelSequencePlayer(GetItem(3)));
			LevelSequencePlayerList.Add(new LevelSequencePlayer(GetItem(4)));
			RefreshEffectVisible();
		}
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		InitQteData();
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		if (PanelQteModel.Instance.IsInQte != true)
		{
			Log.Instance.Info((ELogModule)196, (ELogAuthor)17, "界面打开时qte已经结束了", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.CloseView(EUiViewName.YouHuQteView);
		}
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		if (IsMobile)
		{
			((FScriptDelegate)GetButton(7).OnPointDownCallBack).Unbind();
			((FScriptDelegate)GetButton(8).OnPointDownCallBack).Unbind();
			((FScriptDelegate)GetButton(9).OnPointDownCallBack).Unbind();
			((FScriptDelegate)GetButton(10).OnPointDownCallBack).Unbind();
		}
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		foreach (LevelSequencePlayer levelSequencePlayer in LevelSequencePlayerList)
		{
			levelSequencePlayer.Clear();
		}
		LevelSequencePlayerList.Clear();
		StopDelayTimer();
	}

	protected override void RefreshVisible()
	{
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
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)(OpenParam ?? ((object)0));
		if (PanelQteModel.Instance.IsInQte != true)
		{
			Log.Instance.Info((ELogModule)196, (ELogAuthor)17, "界面打开时qte已经结束了", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.CloseView(EUiViewName.YouHuQteView);
			return;
		}
		PanelQteContext context = PanelQteModel.Instance.GetContext();
		if (num != context.QteHandleId)
		{
			Log.Instance.Error((ELogModule)196, (ELogAuthor)17, "qte handleId 不匹配", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.CloseView(EUiViewName.YouHuQteView);
		}
		else
		{
			DurationMs = Number.op_Implicit(context.Config.Duration * (float)TimeUtil.Instance.InverseMillisecond);
			LevelSequencePlayer?.PlayLevelSequenceByName("Start02");
		}
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (sequenceName == "Start02" && !IsQteEnd)
		{
			int handleId = (int)(OpenParam ?? ((object)0));
			PanelQteModel.Instance.ResetLeftTime(handleId);
			IsQteStart = true;
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		base.OnTick(delta);
		if (!IsPause && !IsQteEnd)
		{
			float num = Math.Max(Number.op_Implicit(PanelQteModel.Instance.GetLeftTimeNoScale() / DurationMs), 0f);
			UUITexture? progressTexture = ProgressTexture;
			if (progressTexture != null)
			{
				progressTexture.SetFillAmount(num);
			}
			UUINiagara? progressEffect = ProgressEffect;
			if (progressEffect != null)
			{
				progressEffect.SetNiagaraVarFloat("Dissolve", num);
			}
		}
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		if (!IsMobile)
		{
			InputDistributeController.Instance.BindActions(ActionNames, OnInputCallback);
		}
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		if (!IsMobile)
		{
			InputDistributeController.Instance.UnBindActions(ActionNames, OnInputCallback);
		}
	}

	private void OnInputCallback(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification identification)
	{
		if (!IsQteEnd && IsQteStart && actionType == InputDistributeDefine.EActionType.Press)
		{
			int num = Array.IndexOf(ActionNames, actionName);
			if (num != -1)
			{
				OnInput(num);
			}
		}
	}

	private void OnInput(int index)
	{
		LevelSequencePlayerList[index].PlayLevelSequenceByName("ButtonPre");
		int num = (int)(OpenParam ?? ((object)0));
		PanelQteContext context = PanelQteModel.Instance.GetContext();
		if (num == context.QteHandleId)
		{
			context.BuffIndex = index;
		}
		PanelQteModel.Instance.SetQteResult(num, success: true);
		PanelQteController.Instance.StopQte(num);
	}

	protected override void InputControllerChangeInner()
	{
		RefreshEffectVisible();
	}

	private void RefreshEffectVisible()
	{
		bool uIActive = Info.Instance.IsInGamepad();
		foreach (UUIItem gamepadEffect in GamepadEffectList)
		{
			gamepadEffect.SetUIActive(uIActive);
		}
		bool uIActive2 = Info.Instance.IsInKeyBoard();
		foreach (UUIItem keyboardEffect in KeyboardEffectList)
		{
			keyboardEffect.SetUIActive(uIActive2);
		}
	}

	protected override void HandleQteEnd()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		if (DelayTimer == null)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Close");
			DelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				DelayTimer = null;
				UiManager.Instance.CloseView(EUiViewName.YouHuQteView);
			}), 333f, (Stat)null, (string)null, true, 1f);
		}
	}
}
