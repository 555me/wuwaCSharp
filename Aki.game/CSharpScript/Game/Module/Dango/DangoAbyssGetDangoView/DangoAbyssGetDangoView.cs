using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Dango.DangoAbyssGetDangoView;

public class DangoAbyssGetDangoView : UiViewBase, IUiViewCameraBehavior
{
	private enum EComponent
	{
		ItemPop,
		ItemGet,
		ItemShowLayer
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssGetDangoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssGetDangoView dangoAbyssGetDangoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					dangoAbyssGetDangoView.TitlePanel = new DangoGetTitlePanel();
					list.Add(dangoAbyssGetDangoView.TitlePanel.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssGetDangoView.GetItem(0)).GetOwner()));
					dangoAbyssGetDangoView.DetailPanel = new DangoGetDetailPanel();
					list.Add(dangoAbyssGetDangoView.DetailPanel.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssGetDangoView.GetItem(1)).GetOwner()));
					dangoAbyssGetDangoView.DetailPanel.OnClickCallback = dangoAbyssGetDangoView.OnClickBtnConfirm;
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	private const int HANDLEINDEX = 99;

	private const string DANGOGET = "DangoGet";

	private DangoGetTitlePanel? TitlePanel;

	private DangoGetDetailPanel? DetailPanel;

	private int CurrentShowIndex;

	private int DLSSPastValue;

	public new DangoAbyssGetDangoViewParams? OpenParam => base.OpenParam as DangoAbyssGetDangoViewParams;

	public DangoAbyssGetDangoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnHandleLoadScene()
	{
		DangoAbyssActorManager.InitIndexDangoSkeletalObserverHandle(99);
	}

	protected override void OnHandleReleaseScene()
	{
		DangoAbyssActorManager.DestroyDangoSkeletalObserverHandle(99);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnClickBtnConfirm()
	{
		CurrentShowIndex++;
		int valueOrDefault = (OpenParam?.DataList?.Length).GetValueOrDefault();
		if (CurrentShowIndex >= valueOrDefault)
		{
			CloseMe();
		}
		else
		{
			RefreshViewByCurrentShowIndex();
		}
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PushCameraHandleByOpenView((EUiViewName)"DangoGet", viewId, operationType);
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PopCameraHandleByCloseView((EUiViewName)"DangoGet", nextViewName, closeViewId, operationType);
	}

	protected override void OnBeforeShow()
	{
		DLSSPastValue = UKismetSystemLibrary.GetConsoleVariableIntValue("r.NGX.DLSS.Enable");
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Enable 0", (APlayerController)null);
		PushCameraHandleByOpenView((EUiViewName)"DangoGet", GetViewId(), EUiCameraHandleOperationType.Blend);
		RefreshViewByCurrentShowIndex();
	}

	private void RefreshViewByCurrentShowIndex()
	{
		DangoAbyssDefine.IDangoUnlockData[] array = OpenParam?.DataList;
		if (array == null || CurrentShowIndex < 0 || CurrentShowIndex >= array.Length)
		{
			CloseMe();
			return;
		}
		PlaySequence("Start01", ShowDango);
		DangoAbyssDefine.IDangoUnlockData dangoUnlockData = array[CurrentShowIndex];
		TitlePanel.RefreshView(dangoUnlockData);
		TitlePanel.SetActive(visibility: true);
		DetailPanel.RefreshView(dangoUnlockData);
		DetailPanel.SetActive(visibility: false);
		DangoAbyssController.Instance.RefreshAbyssDangoModel(99, dangoUnlockData.DangoId, "MonsterCase", null);
	}

	protected override void OnBeforeDestroy()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.NGX.DLSS.Enable {DLSSPastValue}", (APlayerController)null);
	}

	private void ShowDango()
	{
		TitlePanel?.SetActive(visibility: false);
		DetailPanel?.SetActive(visibility: true);
	}
}
