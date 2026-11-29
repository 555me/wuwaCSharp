using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GolemHackingGameView : UiTickViewBase
{
	private enum EDefine
	{
		CaptionItem,
		MatrixPanel,
		HackingPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GolemHackingGameView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GolemHackingGameView golemHackingGameView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					GolemHackingOpenViewInfo golemHackingOpenViewInfo = (GolemHackingOpenViewInfo)golemHackingGameView.OpenParam;
					golemHackingGameView.IsMainLevel = golemHackingOpenViewInfo.IsMainLevel;
					golemHackingGameView.ConfigId = golemHackingOpenViewInfo.ConfigId;
					golemHackingGameView.CloseCallback = golemHackingOpenViewInfo.CloseCb;
					golemHackingGameView.Proxy = new GolemHackingGameProxy(golemHackingOpenViewInfo.ConfigId);
					golemHackingGameView.Proxy.Init();
					golemHackingGameView.Proxy.OnGameplaySuccessCallback = golemHackingGameView.OnSuccessCallback;
					golemHackingGameView.Caption = new PopupCaptionItem(golemHackingGameView.GetItem(0));
					golemHackingGameView.Caption.SetCloseCallBack(golemHackingGameView.OnClickedClose);
					golemHackingGameView.Caption.SetHelpBtnActive(state: true);
					golemHackingGameView.Caption.SetHelpCallBack(() =>
					{
						HelpController.Instance.OpenHelpById(577);
					});
					golemHackingGameView.ActivityData = GolemHackingController.Instance.GetActivityData();
					if (golemHackingGameView.ActivityData != null)
					{
						golemHackingGameView.ActivityData.SetCurrentId(golemHackingOpenViewInfo.ConfigId);
					}
					List<UniTask> list = new List<UniTask>();
					golemHackingGameView.MatrixPanel = new GolemHackingMatrixPanel(golemHackingGameView.Proxy);
					list.Add(golemHackingGameView.MatrixPanel.CreateThenShowByActorAsync(((UActorComponent)golemHackingGameView.GetItem(1)).GetOwner()));
					golemHackingGameView.HackingPanel = new GolemHackingCodePanel(golemHackingGameView.Proxy);
					list.Add(golemHackingGameView.HackingPanel.CreateThenShowByActorAsync(((UActorComponent)golemHackingGameView.GetItem(2)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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

	private const int HELP_ID = 577;

	protected Action<bool> CloseCallback;

	protected PopupCaptionItem Caption;

	protected GolemHackingGameProxy Proxy;

	protected GolemHackingMatrixPanel MatrixPanel;

	protected GolemHackingCodePanel HackingPanel;

	protected bool IsMainLevel;

	protected int ConfigId;

	protected GolemHackingActivityData? ActivityData;

	public GolemHackingGameView(UiViewInfo info)
		: base(info)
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
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		if (ActivityData != null)
		{
			ActivityData.SetCurrentId(null);
		}
	}

	protected override void OnAfterShow()
	{
		Proxy.SetCanInteractive(value: true);
	}

	protected override void OnTick(float delta)
	{
		MatrixPanel.OnTick(delta);
	}

	private void OnClickedClose()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(IsMainLevel ? EConfirmBoxConfigId.GolemHackingMainLevelExitConfirm : EConfirmBoxConfigId.GolemHackingNormalLevelExitConfirm);
		if (!IsMainLevel)
		{
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				Proxy.Reset();
				Proxy.LogReport(EGolemHackingReportType.Reset, isSuccess: false);
				OpenLogReport();
				Proxy.FailCount = 0;
				Proxy.ResetCount = 0;
			};
		}
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			if (GolemHackingController.Instance.IsActivityOpen)
			{
				Proxy.FailCount++;
				Proxy.LogReport(EGolemHackingReportType.Fail, isSuccess: false);
			}
			CloseCallback(IsMainLevel);
			CloseMe();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnSuccessCallback()
	{
		CloseCallback(obj: true);
		CloseMe();
	}

	private void OpenLogReport()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		GolemHackingController instance = GolemHackingController.Instance;
		if (instance.IsActivityOpen)
		{
			int num = (instance.ActivityOpenTime = (int)TimeUtil.Instance.GetServerTime());
			int cacheLevelId = instance.CacheLevelId;
			GolemHackingLevelInfo levelInfo = instance.GetActivityData().GetLevelInfo(cacheLevelId);
			GolemHackingStartEvent golemHackingStartEvent = new GolemHackingStartEvent
			{
				i_id = cacheLevelId,
				i_type = ((!instance.CacheHardMode) ? 1 : 2),
				s_trace_id = num.ToString()
			};
			bool flag = (int)levelInfo.State == 2;
			golemHackingStartEvent.i_first_pass = ((!flag) ? 1 : 0);
			LogReportController.Instance.LogReport(golemHackingStartEvent);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 2 && configParams[0] == "Left_Col_Panel")
		{
			int index = int.Parse(configParams[1]);
			GolemHackingMatrixVerticalPanel verticalPanelByIndex = MatrixPanel.GetVerticalPanelByIndex(index);
			if (verticalPanelByIndex == null)
			{
				return null;
			}
			return new UUIItem[2]
			{
				verticalPanelByIndex.GetRootItem(),
				verticalPanelByIndex.GetRootItem()
			};
		}
		if (configParams.Length == 2 && (configParams[0] == "Left_Item" || configParams[0] == "New:Left_Item"))
		{
			int index2 = int.Parse(configParams[1]);
			GolemHackingMatrixCodeButton codeButtonByIndex = MatrixPanel.GetCodeButtonByIndex(index2);
			if (codeButtonByIndex == null)
			{
				return null;
			}
			string text = configParams[0];
			if (!(text == "Left_Item"))
			{
				if (text == "New:Left_Item")
				{
					UUIItem codeButtonNavListenerByIndex = MatrixPanel.GetCodeButtonNavListenerByIndex(index2);
					if (codeButtonNavListenerByIndex != null)
					{
						return new UUIItem[2]
						{
							codeButtonByIndex.GetRootItem(),
							codeButtonNavListenerByIndex
						};
					}
				}
				return null;
			}
			return new UUIItem[2]
			{
				codeButtonByIndex.GetRootItem(),
				codeButtonByIndex.GetRootItem()
			};
		}
		if (configParams.Length == 2 && configParams[0] == "Right_Row_Panel")
		{
			int index3 = int.Parse(configParams[1]);
			GolemHackingCodeKeyListItem horizontalPanelByIndex = HackingPanel.GetHorizontalPanelByIndex(index3);
			if (horizontalPanelByIndex == null)
			{
				return null;
			}
			return new UUIItem[2]
			{
				horizontalPanelByIndex.GetRootItem(),
				horizontalPanelByIndex.GetRootItem()
			};
		}
		return null;
	}

	public int GetConfigId()
	{
		return ConfigId;
	}
}
