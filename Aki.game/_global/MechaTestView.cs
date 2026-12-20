using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaTestView : UiViewBase
{
	private enum EComponent
	{
		SubViewRootItem,
		CaptionItem,
		SwitchButton,
		TestPanel,
		MechaList
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaTestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaTestView mechaTestView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaTestView.TestPanel = new MechaTestPanel();
					UniTask val = mechaTestView.TestPanel.CreateThenShowByActorAsync(((UActorComponent)mechaTestView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private SkeletalObserverHandle? VehicleSkeletalHandle;

	private TabComponentWithCaptionItem<CommonTabItem>? CaptionItem;

	private MechaRootViewModel? ViewModel;

	private MechaTestPanel? TestPanel;

	private MechaPreviewData? MechaData;

	public MechaTestView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		ViewModel = OpenParam as MechaRootViewModel;
		if (ViewModel == null)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "MechaRootViewModel为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"MechaTestView")));
			return;
		}
		MechaRootViewModel viewModel = ViewModel;
		viewModel.CameraComponent.Init();
		TestPanel?.SetCameraSwitcher((EMechaStateType state) =>
		{
			viewModel.CameraComponent.SwitchCamera(MechaSystemUtil.GetMechaCameraId(viewModel.GetCurSelectMechaId(), state));
		});
		TestPanel?.SetMechaChanger(() => GetMechaData().GetSuitData(), OnMechaChanged);
		InitCaptionItem();
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (MechaSystemUtil.CreateMecha(ref VehicleSkeletalHandle))
		{
			MechaSystemUtil.AlignMechaToSceneCase(VehicleSkeletalHandle);
			ViewModel?.CameraComponent.SetModelHandle(VehicleSkeletalHandle);
			TestPanel?.SetModelHandle(VehicleSkeletalHandle);
			MechaSystemUtil.LoadMecha(VehicleSkeletalHandle, GetMechaData().BuildLoadParam());
		}
	}

	protected override void OnBeforeShow()
	{
		MechaSystemUtil.ShowMecha(VehicleSkeletalHandle, isShow: true);
		TestPanel?.SetState(EPerformanceMechaState.MechaIdle);
	}

	protected override void OnBeforeDestroy()
	{
		if (CaptionItem != null)
		{
			CaptionItem.Destroy();
			CaptionItem = null;
		}
		if (TestPanel != null)
		{
			TestPanel.Destroy();
			TestPanel = null;
		}
		ViewModel?.CameraComponent.End();
		ViewModel = null;
		MechaData = null;
		MechaSystemUtil.DestroyMecha(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
	}

	private MechaPreviewData GetMechaData()
	{
		return MechaData ?? (MechaData = CreateMechaData(ViewModel.GetCurSelectMechaId()));
	}

	private MechaPreviewData CreateMechaData(int modelId)
	{
		MechaPreviewData mechaPreviewData = new MechaPreviewData(modelId);
		mechaPreviewData.RefreshFromConfig();
		return mechaPreviewData;
	}

	private void OnMechaChanged(int modelId)
	{
		ViewModel.SetCurSelectMechaId(modelId);
		MechaData = CreateMechaData(modelId);
		MechaSystemUtil.LoadMecha(VehicleSkeletalHandle, MechaData.BuildLoadParam());
		ViewModel.CameraComponent.SwitchCamera(MechaSystemUtil.GetMechaCameraId(modelId, EMechaStateType.MechaIdle), blend: false);
	}

	private void InitCaptionItem()
	{
		CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>((UUIItem? _, int? _) => new CommonTabItem(), (int _) =>
		{
		}, (int _) => (CommonTabData?)null);
		CaptionItem = new TabComponentWithCaptionItem<CommonTabItem>(GetItem(1), data, () =>
		{
			CloseMe();
		});
		CaptionItem.SetTabComponentShowState(state: false);
		CaptionItem.SetTitle("机甲测试");
	}
}
