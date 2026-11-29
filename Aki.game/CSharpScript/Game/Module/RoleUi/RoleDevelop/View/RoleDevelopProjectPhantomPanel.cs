using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectPhantomPanel : RoleDevelopProjectBasePanel
{
	private enum EComponentType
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
	private struct _003CInitButtonItem_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectPhantomPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectPhantomPanel roleDevelopProjectPhantomPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevelopProjectPhantomPanel.ButtonDevelop = new ButtonItem();
					UniTask val = roleDevelopProjectPhantomPanel.ButtonDevelop.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectPhantomPanel.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtonItem_003Ed__10>(ref val2, ref this);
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
				roleDevelopProjectPhantomPanel.ButtonDevelop.SetFunction(roleDevelopProjectPhantomPanel.OnClickDevelop);
				roleDevelopProjectPhantomPanel.ButtonDevelop.SetLocalTextNew("RoleProject_Button01");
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
	private struct _003CInitPhantomItems_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectPhantomPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectPhantomPanel roleDevelopProjectPhantomPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 3; i <= 7; i++)
					{
						RoleDevelopProjectPhantomItem roleDevelopProjectPhantomItem = new RoleDevelopProjectPhantomItem();
						list.Add(roleDevelopProjectPhantomItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectPhantomPanel.GetItem(i)).GetOwner()));
						roleDevelopProjectPhantomPanel.PhantomItems.Add(roleDevelopProjectPhantomItem);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPhantomItems_003Ed__9>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectPhantomPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectPhantomPanel roleDevelopProjectPhantomPanel = _003C_003E4__this;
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
						goto IL_00d0;
					}
					roleDevelopProjectPhantomPanel.InitLayout();
					val2 = roleDevelopProjectPhantomPanel.InitPhantomItems();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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
				val2 = roleDevelopProjectPhantomPanel.InitButtonItem();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_00d0;
				IL_00d0:
				val.GetResult();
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

	private List<RoleDevelopProjectPhantomItem> PhantomItems = new List<RoleDevelopProjectPhantomItem>();

	private ButtonItem ButtonDevelop;

	public int SelectPlanId;

	public int? SelectFirstVisionMonsterId = 0;

	private int FetterInitRoleId;

	private GenericLayout<RoleDevelopProjectPhantomSuitItem, RoleDevelopPhantomSuitData> PhantomSuitLayout;

	protected override void OnRegisterComponent()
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
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickSwitchButton));
		BtnBindInfo = list2;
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

	[AsyncStateMachine(typeof(_003CInitPhantomItems_003Ed__9))]
	private UniTask InitPhantomItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPhantomItems_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPhantomItems_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitButtonItem_003Ed__10))]
	private UniTask InitButtonItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButtonItem_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButtonItem_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitLayout()
	{
		PhantomSuitLayout = new GenericLayout<RoleDevelopProjectPhantomSuitItem, RoleDevelopPhantomSuitData>((UUILayoutBase)(object)GetVerticalLayout(9), CreatePhantomSuitItem);
	}

	protected override void OnDataChanged()
	{
		int id = Data.GetId();
		if (FetterInitRoleId != id)
		{
			RoleDevelopRoleBaseData developRoleData = Data.GetDevelopRoleData();
			SelectPlanId = developRoleData.GetRecommendPlanId();
			SelectFirstVisionMonsterId = developRoleData.GetRecommendFirstVisionMonsterId();
			FetterInitRoleId = id;
		}
	}

	protected override void OnRefreshView(bool forceRefresh)
	{
		if (RoleDevelopUtil.IsAnyProspectRole(Data.GetId()))
		{
			RootItem.SetUIActive(false);
			return;
		}
		RootItem.SetUIActive(true);
		RoleDevelopRoleBaseData developRoleData = Data.GetDevelopRoleData();
		UUIItem item = GetItem(0);
		RefreshPhantomSuitList(forceRefresh);
		if (!developRoleData.CanDevelopPhantom())
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		GetItem(2).SetUIActive(false);
		RefreshPhantomItems();
	}

	private void RefreshPhantomSuitList(bool forceRefresh)
	{
		if (!forceRefresh && PhantomSuitLayout.GetDisplayGridNum() > 0)
		{
			PhantomSuitLayout.RefreshWithoutDataSync();
			return;
		}
		List<RoleDevelopPhantomSuitData> recommendPhantomSuits = Data.GetDevelopRoleData().GetRecommendPhantomSuits(SelectPlanId, SelectFirstVisionMonsterId);
		if (recommendPhantomSuits.Count > 0)
		{
			recommendPhantomSuits[0].IsNeedFetterButton = true;
		}
		PhantomSuitLayout.RefreshByData(recommendPhantomSuits);
	}

	private void RefreshPhantomItems()
	{
		RoleDevelopData data = Data;
		List<int> phantomIdList = data.GetDevelopRoleData().GetPhantomIdList();
		for (int i = 0; i < PhantomItems.Count; i++)
		{
			PhantomItems[i].Refresh(data, (i < phantomIdList.Count) ? phantomIdList[i] : 0, i);
		}
	}

	private void OnClickSwitchButton()
	{
		if (Data != null)
		{
			VisionRecommendViewOpenParam param = new VisionRecommendViewOpenParam
			{
				RoleId = Data.GetId(),
				IsFromRoleDev = true,
				SuccessCallBack = OnChangeFetterGroupSuccessCallBack,
				GetSelectedPlanIdCallBack = OnGetSelectedPlanIdCallBack,
				GetSelectedFirstVisionMonsterIdCallBack = OnGetSelectedFirstVisionMonsterIdCallBack
			};
			UiManager.Instance.OpenView(EUiViewName.VisionNewRecommendView, param);
			RoleController.Instance.LogRoleDevelopClick(Data.GetId(), ERoleDevelopCategoryType.Phantom, ERoleDevelopLogSubPage.PhantomDevelopSwitchSuit);
		}
	}

	private void OnClickDevelop(int value)
	{
		if (Data != null)
		{
			int id = Data.GetId();
			int num = 0;
			PhantomBattleModel.Instance.CurrentEquipmentSelectIndex = num;
			int equipByIndex = PhantomBattleController.Instance.GetEquipByIndex(id, num);
			PhantomBattleModel.Instance.CurrentSelectUniqueId = equipByIndex;
			PhantomUtil.OpenVisionEquipmentView(id, num);
			RoleController.Instance.LogRoleDevelopClick(id, ERoleDevelopCategoryType.Phantom, ERoleDevelopLogSubPage.PhantomDevelopJump);
		}
	}

	private RoleDevelopProjectPhantomSuitItem CreatePhantomSuitItem()
	{
		return new RoleDevelopProjectPhantomSuitItem();
	}

	private void OnChangeFetterGroupSuccessCallBack(int roleId, int planId, int? firstVisionMonsterId)
	{
		SelectPlanId = planId;
		SelectFirstVisionMonsterId = firstVisionMonsterId;
		RefreshPhantomSuitList(forceRefresh: true);
		if (RoleDevelopModel.Instance.DevTargetRoleId == roleId)
		{
			RoleController.Instance.RequestUpdateDevelopTarget(roleId, ERoleDevelopUpdateTargetSource.RoleDevelop, planId, firstVisionMonsterId);
		}
	}

	private int OnGetSelectedPlanIdCallBack(int roleId)
	{
		return SelectPlanId;
	}

	private int OnGetSelectedFirstVisionMonsterIdCallBack(int roleId)
	{
		return SelectFirstVisionMonsterId.GetValueOrDefault();
	}
}
