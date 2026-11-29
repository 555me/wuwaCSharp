using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectOverviewFormationInfoPanel : RoleDevelopProjectOverviewBaseInfoPanel
{
	private enum EComponentType
	{
		FormationLayout,
		FormationItem,
		EmptyPanel,
		JumpButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectOverviewFormationInfoPanel _003C_003E4__this;

		private void MoveNext()
		{
			RoleDevelopProjectOverviewFormationInfoPanel roleDevelopProjectOverviewFormationInfoPanel = _003C_003E4__this;
			try
			{
				UUIVerticalLayout? verticalLayout = roleDevelopProjectOverviewFormationInfoPanel.GetVerticalLayout(0);
				Func<RoleDevelopProjectOverviewFormationItem> gridProxyCreateFunction = () => new RoleDevelopProjectOverviewFormationItem();
				AActor owner = ((UActorComponent)roleDevelopProjectOverviewFormationInfoPanel.GetItem(1)).GetOwner();
				roleDevelopProjectOverviewFormationInfoPanel.FormationLayout = new GenericLayout<RoleDevelopProjectOverviewFormationItem, RoleDevelopOverviewFormationData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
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

	private GenericLayout<RoleDevelopProjectOverviewFormationItem, RoleDevelopOverviewFormationData> FormationLayout;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshPanel(bool forceRefresh)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		int id = Data.GetId();
		List<RoleDevelopTeamRecommendInfo> teamRecommendData = RoleDevelopModel.Instance.GetTeamRecommendData(id);
		List<RoleDevelopOverviewFormationData> list = new List<RoleDevelopOverviewFormationData>();
		if (teamRecommendData != null)
		{
			foreach (RoleDevelopTeamRecommendInfo item in teamRecommendData)
			{
				list.Add(new RoleDevelopOverviewFormationData
				{
					RoleId = id,
					TeamInfo = item
				});
			}
		}
		bool flag = list.Count > 0;
		((ULGUIBehaviour)GetVerticalLayout(0)).RootUIComp.Get().SetUIActive(flag);
		GetItem(2).SetUIActive(!flag);
		FormationLayout.RefreshByData(list);
	}
}
