using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoMonopolyBuffActiveView : DangoMonopolyViewBase
{
	private enum EChildType
	{
		ItemShow,
		ItemGet,
		ItemShowLayer,
		BtnEmpty
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitDangoActorList_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyBuffActiveView _003C_003E4__this;

		private Awaiter<List<TsUiSceneDangoActor>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyBuffActiveView dangoMonopolyBuffActiveView = _003C_003E4__this;
			try
			{
				Awaiter<List<TsUiSceneDangoActor>> val;
				if (num != 0)
				{
					RacingBetsDangoActorData item = new RacingBetsDangoActorData
					{
						UiModelUseWay = EUiModelUseWay.Dango,
						DangoId = dangoMonopolyBuffActiveView.GetShowDangoId(),
						Odds = 0,
						DangoPointCase = "DangoMonopolyMeet",
						DangoCamera = "",
						DangoOffset = 0f
					};
					val = UiSceneManager.Instance.LoadDangoActorList(new List<IRacingBetsDangoActorData> { item }).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<TsUiSceneDangoActor>>, _003CInitDangoActorList_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				List<TsUiSceneDangoActor> result = val.GetResult();
				dangoMonopolyBuffActiveView.DangoActorList = result;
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyBuffActiveView _003C_003E4__this;

		private DangoMonopolyGridData _003CgridData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyBuffActiveView dangoMonopolyBuffActiveView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					dangoMonopolyBuffActiveView.InitDataParam();
					val2 = ((UiPanelBase)dangoMonopolyBuffActiveView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_007d;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007d;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0114;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0114:
					val.GetResult();
					val2 = dangoMonopolyBuffActiveView.GetPanel.Init(dangoMonopolyBuffActiveView.GetItem(1), _003CgridData_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
					IL_007d:
					val.GetResult();
					dangoMonopolyBuffActiveView.ShowPanel = new DangoMonopolyBuffActiveShowPanel();
					dangoMonopolyBuffActiveView.GetPanel = new DangoMonopolyBuffActiveGetPanel();
					_003CgridData_003E5__2 = dangoMonopolyBuffActiveView.OpenParam.GridData;
					val2 = dangoMonopolyBuffActiveView.ShowPanel.Init(dangoMonopolyBuffActiveView.GetItem(0), _003CgridData_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0114;
				}
				val.GetResult();
				dangoMonopolyBuffActiveView.SetBtnEmptyActive(active: false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgridData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgridData_003E5__2 = null;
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
	private struct _003CUpdateData_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyBuffActiveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyBuffActiveView dangoMonopolyBuffActiveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoMonopolyBuffActiveView.ShowPanel?.SetActive(visibility: true);
					dangoMonopolyBuffActiveView.GetPanel?.SetActive(visibility: true);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dangoMonopolyBuffActiveView.PlaySequenceAsync("Start01"),
						dangoMonopolyBuffActiveView.InitDangoActorList()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateData_003Ed__18>(ref val2, ref this);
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
				dangoMonopolyBuffActiveView.ShowDango();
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

	public DangoMonopolyBuffActiveShowPanel? ShowPanel;

	public DangoMonopolyBuffActiveGetPanel? GetPanel;

	public List<TsUiSceneDangoActor> DangoActorList = new List<TsUiSceneDangoActor>();

	public new DangoMonopolyBuffActiveViewParam? OpenParam => (DangoMonopolyBuffActiveViewParam)base.OpenParam;

	public DangoMonopolyBuffActiveView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickBtnEmpty)) };
	}

	private void InitDataParam()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDangoActorList_003Ed__10))]
	public UniTask InitDangoActorList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDangoActorList_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDangoActorList_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayDangoAni()
	{
		if (DangoActorList.Count != 0)
		{
			TsUiSceneDangoActor tsUiSceneDangoActor = DangoActorList[0];
			int[] activeDangoAniInfo = ActivityDangoMonopolyConfig.Instance.GetActiveDangoAniInfo();
			if (activeDangoAniInfo != null && activeDangoAniInfo.Length >= 2)
			{
				int num = activeDangoAniInfo[0];
				int num2 = activeDangoAniInfo[1];
				tsUiSceneDangoActor.SetState((EDangoState)num, num2);
			}
			DangoData dangoData = DangoManager.Instance.GetDangoData(GetShowDangoId());
			if (dangoData != null && dangoData.DangoVoice != null)
			{
				AudioSystem.Instance.PostEvent(dangoData.DangoVoice);
			}
		}
	}

	private int GetShowDangoId()
	{
		return OpenParam.GridData.GetDangoData()?.Id ?? 0;
	}

	private void DestroyDangoActor()
	{
		foreach (TsUiSceneDangoActor dangoActor in DangoActorList)
		{
			UiSceneManager.Instance.DestroyDangoActor(dangoActor);
		}
		DangoActorList.Clear();
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ActivityData.UpdateBoardGridUiInfoShow(isShow: false));
	}

	protected override void OnBeforeShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UpdateData());
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		DestroyDangoActor();
		DangoMonopolyBuffActiveViewParam? openParam = OpenParam;
		if (openParam != null)
		{
			CustomPromise? promise = openParam.Promise;
			if (promise != null)
			{
				promise.SetResult();
			}
		}
		UniTaskExtensions.Forget(ActivityData.UpdateBoardGridUiInfoShow(isShow: true));
	}

	protected override void OnAfterDestroy()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateData_003Ed__18))]
	public UniTask UpdateData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateData_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateData_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowDango()
	{
		SetBtnEmptyActive(active: true);
		PlayDangoAni();
	}

	public void OnClickClose()
	{
		DangoMonopolyBuffActiveGetPanel? getPanel = GetPanel;
		if (getPanel != null && getPanel.IsShow)
		{
			CloseMe();
		}
	}

	protected override void OnHandleLoadScene()
	{
	}

	private void OnClickBtnEmpty()
	{
		CloseMe();
	}

	public void SetBtnEmptyActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(active);
		}
	}
}
