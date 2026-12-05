using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleListComponent : UiPanelBase
{
	private enum ERoleListComponentDefine
	{
		ScrollViewWithScrollbar
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateComponent_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<int> roleList;

		public RoleListComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleListComponent roleListComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<RoleListItemData> list = new List<RoleListItemData>();
					IEnumerator<int> enumerator = roleList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							list.Add(new RoleListItemData
							{
								RoleDataId = current,
								NeedShowTrial = (roleListComponent.RoleSystemUiParams?.RoleListNeedTrial ?? true),
								NeedRedDot = (roleListComponent.RoleSystemUiParams?.RoleListRedDot ?? false),
								TeamPositionType = (roleListComponent.RoleViewAgent?.TeamPositionType).GetValueOrDefault(),
								Source = (roleListComponent.RoleViewAgent?.Source ?? ERoleViewSource.Normal)
							});
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					roleListComponent.DataList = list;
					UniTask val = roleListComponent.ScrollView.RefreshByDataAsync(roleListComponent.DataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateComponent_003Ed__15>(ref val2, ref this);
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

	protected GenericScrollViewNew<RoleListItem, RoleListItemData>? ScrollView;

	protected RoleViewAgent? RoleViewAgent;

	protected List<RoleListItemData>? DataList;

	protected IRoleSystemUiParams? RoleSystemUiParams;

	public int CurSelectDataId
	{
		get
		{
			int selectedGridIndex = ScrollView.GetGenericLayout().GetSelectedGridIndex();
			if (DataList == null || selectedGridIndex < 0 || selectedGridIndex >= DataList.Count)
			{
				return 0;
			}
			return DataList[selectedGridIndex].RoleDataId;
		}
	}

	public GenericScrollViewNew<RoleListItem, RoleListItemData>? GetSelfScrollView()
	{
		return ScrollView;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIScrollViewWithScrollbarComponent)) };
	}

	protected override void OnStart()
	{
		RoleViewAgent = OpenParam as RoleViewAgent;
		if (RoleViewAgent == null)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)59, "RoleViewAgent为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"RoleListComponent")));
		}
		else
		{
			ScrollView = new GenericScrollViewNew<RoleListItem, RoleListItemData>(GetScrollViewWithScrollbar(0), InitRoleItem);
		}
	}

	private RoleListItem InitRoleItem()
	{
		return new RoleListItem
		{
			ToggleCallBack = OnRoleItemToggleCallBack,
			CanToggleExecuteChange = CanToggleExecuteChange
		};
	}

	private bool CanToggleExecuteChange(int gridIndex)
	{
		if (ScrollView.GetGenericLayout().GetSelectedGridIndex() != gridIndex)
		{
			return !UiCameraModel.Instance.IsPlayingAnimation();
		}
		return false;
	}

	private void OnRoleItemToggleCallBack(int gridIndex)
	{
		ScrollView.GetGenericLayout().SelectGridProxy(gridIndex);
		RoleViewAgent.SetCurSelectRoleId(CurSelectDataId);
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		RoleController.Instance.OnSelectedRoleChange(CurSelectDataId, curSelectRoleData.GetRoleSkinId());
		EventSystem.Instance.Emit(EEventName.RoleSystemChangeRole, CurSelectDataId);
	}

	public void UnBindRedDot()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.RoleSystemRoleList);
	}

	public void SetRoleSystemUiParams(IRoleSystemUiParams roleSystemUiParams)
	{
		RoleSystemUiParams = roleSystemUiParams;
	}

	[AsyncStateMachine(typeof(_003CUpdateComponent_003Ed__15))]
	public UniTask UpdateComponent(IReadOnlyList<int> roleList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateComponent_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleList = roleList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateComponent_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int FindDisplayIndex(Predicate<int> match)
	{
		return DataList?.FindIndex((RoleListItemData data) => match(data.RoleDataId)) ?? (-1);
	}

	public void RefreshVisibleItems()
	{
		ScrollView?.GetGenericLayout()?.RefreshWithoutDataSync();
	}

	public void SetCurSelection(int dataId)
	{
		int num = ListExtensions.IndexOf<RoleListItemData>((IReadOnlyList<RoleListItemData>)DataList, (Func<RoleListItemData, bool>)((RoleListItemData a) => a.RoleDataId == dataId));
		if (num >= 0 && num < DataList.Count)
		{
			OnRoleItemToggleCallBack(num);
			UUIItem itemByIndex = ScrollView.GetItemByIndex(num);
			if (itemByIndex != null)
			{
				ScrollView.ScrollTo(itemByIndex);
			}
		}
	}
}
