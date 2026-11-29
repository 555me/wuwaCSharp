using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi.RoleBreach;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleBreakPreviewView : UiViewBase
{
	private enum EComponent
	{
		LevelLayout,
		LevelLayoutTemplate,
		LevelContent,
		ItemLayout,
		ItemLayoutTemplate,
		CostContentItem,
		LeftButton,
		RightButton,
		CloseButton,
		LevelContentItem,
		HasBrokenTip
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleBreakPreviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleBreakPreviewView roleBreakPreviewView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleBreakPreviewView.BoundViewModel = roleBreakPreviewView.OpenParam as RoleBreakPreviewViewModel;
					roleBreakPreviewView.CostContentItemInstance = new CostContentItem(roleBreakPreviewView.BoundViewModel);
					CostContentItem? costContentItemInstance = roleBreakPreviewView.CostContentItemInstance;
					AActor owner = ((UActorComponent)roleBreakPreviewView.GetItem(5)).GetOwner();
					UniTask val = costContentItemInstance.CreateByActorAsync((owner is AUIBaseActor) ? owner : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private GenericLayout<LevelLayoutGrid, ILevelLayoutGridData>? LevelLayoutInstance;

	private GenericLayout<CostMediumItemGrid, ISelectedData>? ItemLayoutInstance;

	private CostContentItem? CostContentItemInstance;

	private RoleBreakPreviewViewModel? BoundViewModel;

	public RoleBreakPreviewView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnClickLeft)),
			(7, new Action(OnClickRight)),
			(8, new Action(OnClickClose))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelLayoutInstance = new GenericLayout<LevelLayoutGrid, ILevelLayoutGridData>((UUILayoutBase)(object)GetHorizontalLayout(0), BoundViewModel.CreateLevelLayoutGrid);
		ItemLayoutInstance = new GenericLayout<CostMediumItemGrid, ISelectedData>((UUILayoutBase)(object)GetHorizontalLayout(3), BoundViewModel.CreateItemLayoutGrid);
		BoundViewModel.BindView(this);
		BoundViewModel.HandleViewOnStart();
	}

	protected override void OnBeforeDestroy()
	{
		BoundViewModel.Dispose();
		BoundViewModel = null;
		LevelLayoutInstance = null;
		ItemLayoutInstance = null;
		CostContentItemInstance = null;
	}

	public void RefreshLevelLayout(ILevelLayoutGridData[] data)
	{
		List<ILevelLayoutGridData> list = new List<ILevelLayoutGridData>(data.Length);
		for (int i = 0; i < data.Length; i++)
		{
			list.Add(data[i]);
		}
		LevelLayoutInstance.RefreshByData(list);
	}

	public void RefreshItemLayout(ISelectedData[] data)
	{
		List<ISelectedData> list = new List<ISelectedData>(data.Length);
		for (int i = 0; i < data.Length; i++)
		{
			list.Add(data[i]);
		}
		ItemLayoutInstance.RefreshByData(list, () =>
		{
			GenericLayout<CostMediumItemGrid, ISelectedData>? itemLayoutInstance = ItemLayoutInstance;
			if (itemLayoutInstance != null)
			{
				UUIInturnAnimController? uiAnimController = itemLayoutInstance.GetUiAnimController();
				if (uiAnimController != null)
				{
					uiAnimController.Play("", -1, false);
				}
			}
		});
	}

	public void RefreshLevelContent(int value)
	{
		GetText(2).SetText(value.ToString(), true);
	}

	public void RefreshLeftButton(bool active)
	{
		((UUISelectableComponent)GetButton(6)).SetSelfInteractive(active);
	}

	public void RefreshRightButton(bool active)
	{
		((UUISelectableComponent)GetButton(7)).SetSelfInteractive(active);
	}

	public void RefreshLevelContentItem(bool active)
	{
		GetItem(9).SetUIActive(active);
	}

	public void RefreshHasBrokenTip(bool active)
	{
		((UUIItem)GetText(10)).SetUIActive(active);
	}

	private void OnClickLeft()
	{
		BoundViewModel.HandleClickLeft();
	}

	private void OnClickRight()
	{
		BoundViewModel.HandleClickRight();
	}

	private void OnClickClose()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		BoundViewModel.HandleViewClosePromise(UiManager.Instance.CloseViewAsync(EUiViewName.RoleBreakPreviewView));
	}
}
