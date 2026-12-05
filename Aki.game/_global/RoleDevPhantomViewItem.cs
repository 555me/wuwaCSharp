using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleDevPhantomViewItem : UiPanelBase
{
	private enum EComponent
	{
		PanelPhantomDev,
		BtnDevelop,
		BtnPerfectDevelop,
		SubPhantomCircle1,
		SubPhantomCircle2,
		SubPhantomCircle3,
		SubPhantomCircle4,
		SubPhantomCircle5,
		BtnSwitch,
		PanelSuitLayout,
		PanelSuit
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitDevelopButtons_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevPhantomViewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevPhantomViewItem roleDevPhantomViewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevPhantomViewItem.ButtonDevelop = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[1] { roleDevPhantomViewItem.ButtonDevelop.CreateThenShowByActorAsync(((UActorComponent)roleDevPhantomViewItem.GetItem(1)).GetOwner()) });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDevelopButtons_003Ed__24>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitVisionHeadItems_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevPhantomViewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevPhantomViewItem roleDevPhantomViewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					roleDevPhantomViewItem.RoleVisionItems.Clear();
					for (int i = 3; i <= 7; i++)
					{
						RoleDevPhantomHeadItem roleDevPhantomHeadItem = new RoleDevPhantomHeadItem(i - 3);
						list.Add(roleDevPhantomHeadItem.CreateThenShowByActorAsync(((UActorComponent)roleDevPhantomViewItem.GetItem(i)).GetOwner()));
						roleDevPhantomViewItem.RoleVisionItems.Add(roleDevPhantomHeadItem);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitVisionHeadItems_003Ed__14>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevPhantomViewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevPhantomViewItem roleDevPhantomViewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevPhantomViewItem.InitPanelSuit();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						roleDevPhantomViewItem.InitVisionHeadItems(),
						roleDevPhantomViewItem.InitDevelopButtons()
					});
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

	public Action<int>? OnClickToggleCallBack;

	public Func<int, bool>? CanClickCallBack;

	public Action<int>? OnDevelopCallBack;

	public Action<int>? OnPerfectDevelopCallBack;

	public Action<int, int>? OnChangeFetterGroupSuccessCallBack;

	private readonly List<RoleDevPhantomHeadItem> RoleVisionItems = new List<RoleDevPhantomHeadItem>();

	private GenericLayout<RoleDevPhantomSuitItem, RoleDevPhantomSuitItemData>? SuitLayout;

	private ButtonItem? ButtonDevelop;

	public UiBehaviorLevelSequence? UiViewSequence;

	private RoleDevPhantomViewItemDataBase? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIVerticalLayout)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnClickSwitch)) };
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

	protected override void OnBeforeCreateImplement()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiViewSequence);
	}

	[AsyncStateMachine(typeof(_003CInitVisionHeadItems_003Ed__14))]
	private UniTask InitVisionHeadItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitVisionHeadItems_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitVisionHeadItems_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitPanelSuit()
	{
		SuitLayout = new GenericLayout<RoleDevPhantomSuitItem, RoleDevPhantomSuitItemData>((UUILayoutBase)(object)GetVerticalLayout(9), InitSuitLayoutItem);
	}

	private RoleDevPhantomSuitItem InitSuitLayoutItem()
	{
		return new RoleDevPhantomSuitItem();
	}

	public void Refresh(RoleDevPhantomViewItemDataBase data)
	{
		Data = data;
		if (RoleModel.Instance.GetRoleDataById(data.RoleId) == null)
		{
			GetItem(0).SetUIActive(false);
			RefreshSuitList(data.SuitDataList);
			return;
		}
		GetItem(0).SetUIActive(true);
		RefreshSuitList(data.SuitDataList);
		RefreshPhantomItems(data.RoleId);
		RefreshDevelopButtons();
		SetVisionHeadItems();
	}

	private void SetVisionHeadItems()
	{
		int count = RoleVisionItems.Count;
		for (int i = 0; i < count; i++)
		{
			RoleVisionItems[i].SetRoleId(Data.RoleId);
		}
	}

	private void RefreshPhantomItems(int roleId)
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (roleDataById != null)
		{
			List<PhantomDataBase> currentViewShowPhantomList = PhantomBattleModel.Instance.GetCurrentViewShowPhantomList(roleDataById);
			int count = RoleVisionItems.Count;
			for (int i = 0; i < count; i++)
			{
				PhantomDataBase data = ((currentViewShowPhantomList != null && currentViewShowPhantomList.Count > i) ? currentViewShowPhantomList[i] : null);
				RoleVisionItems[i].UpdateItem(data);
			}
		}
	}

	private void RefreshDevelopButtons()
	{
		GetItem(2).SetUIActive(false);
		ButtonDevelop.SetFunction(OnClickDevelop);
		ButtonDevelop.SetLocalTextNew("RoleProject_Button01");
	}

	private void RefreshSuitList(List<RoleDevPhantomSuitItemData> suitDataList)
	{
		if (SuitLayout != null)
		{
			SuitLayout.RefreshByData(suitDataList);
		}
	}

	private void OnClickDevelop(int _)
	{
		RoleDevController.Instance.LogRoleDevSubPageClick(Data.RoleId, ERoleDevMainPage.Phantom, ERoleDevSubPageButton.PhantomGoToCultivation);
		int num = 0;
		PhantomBattleModel.Instance.CurrentEquipmentSelectIndex = num;
		int equipByIndex = PhantomBattleController.Instance.GetEquipByIndex(Data.RoleId, num);
		PhantomBattleModel.Instance.CurrentSelectUniqueId = equipByIndex;
		PhantomUtil.OpenVisionEquipmentView(Data.RoleId, num);
	}

	private void OnClickSwitch()
	{
		RoleDevController.Instance.LogRoleDevSubPageClick(Data.RoleId, ERoleDevMainPage.Phantom, ERoleDevSubPageButton.SwitchScheme);
		VisionRecommendViewOpenParam param = new VisionRecommendViewOpenParam
		{
			RoleId = Data.RoleId,
			IsFromRoleDev = true,
			SuccessCallBack = OnChangeFetterGroupSuccessInternal,
			GetSelectedPlanIdCallBack = OnGetSelectedPlanIdInternal
		};
		UiManager.Instance.OpenView(EUiViewName.VisionNewRecommendView, param);
	}

	[AsyncStateMachine(typeof(_003CInitDevelopButtons_003Ed__24))]
	private UniTask InitDevelopButtons()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDevelopButtons_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDevelopButtons_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnChangeFetterGroupSuccessInternal(int roleId, int planId, int? firstVisionMonsterId)
	{
		Data?.RoleDevViewModel?.SetRoleRecommendPlanId(roleId, planId);
		OnChangeFetterGroupSuccessCallBack?.Invoke(roleId, planId);
	}

	private int OnGetSelectedPlanIdInternal(int roleId)
	{
		return (Data?.RoleDevViewModel?.GetRoleRecommendPlanId(roleId)).GetValueOrDefault();
	}
}
