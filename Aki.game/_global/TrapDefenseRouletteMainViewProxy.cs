using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Roulette.View;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseRouletteMainViewProxy : RouletteMainViewProxyBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseRouletteMainViewProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseRouletteMainViewProxy trapDefenseRouletteMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					trapDefenseRouletteMainViewProxy.ItemTips = new TrapDefenseRouletteItemTips();
					UniTask val = trapDefenseRouletteMainViewProxy.ItemTips.CreateByResourceIdAsync("UiItem_PropEffect", trapDefenseRouletteMainViewProxy.View.GetRootItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private readonly List<(List<int>, ERouletteComponentNode, ERouletteGridType)> TrapDefenseExploreRouletteMap = new List<(List<int>, ERouletteComponentNode, ERouletteGridType)>
	{
		(new List<int> { 1 }, ERouletteComponentNode.RouletteItem1, ERouletteGridType.Explore),
		(new List<int> { 2 }, ERouletteComponentNode.RouletteItem2, ERouletteGridType.Explore),
		(new List<int> { 3 }, ERouletteComponentNode.RouletteItem3, ERouletteGridType.Explore),
		(new List<int> { 4 }, ERouletteComponentNode.RouletteItem4, ERouletteGridType.Explore),
		(new List<int> { 5 }, ERouletteComponentNode.RouletteItem5, ERouletteGridType.Explore),
		(new List<int> { 6 }, ERouletteComponentNode.RouletteItem6, ERouletteGridType.Explore),
		(new List<int> { 7 }, ERouletteComponentNode.RouletteItem7, ERouletteGridType.Explore),
		(new List<int> { 8 }, ERouletteComponentNode.RouletteItem8, ERouletteGridType.Explore)
	};

	private RouletteComponentMainExplore? RouletteComponentExplore;

	protected TrapDefenseRouletteItemTips ItemTips;

	public override IReadOnlyList<ERouletteType> RouletteTypeList { get; } = new _003C_003Ez__ReadOnlySingleElementList<ERouletteType>(ERouletteType.Explore);

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		if (!Info.Instance.IsInTouch())
		{
			string actionName = GetActionName();
			if (!InputDistributeModel.Instance.IsActionInPress(actionName))
			{
				View.CloseSelf();
			}
		}
	}

	protected override bool OnCanOpenView()
	{
		if (RouletteModel.Instance.IsExploreRouletteOpen(checkTips: true))
		{
			return TrapDefenseModel.Instance.GetCurInstToLevelDataHasShop();
		}
		return false;
	}

	protected override RouletteComponentMain OnGetRouletteComponent()
	{
		if (RouletteComponentExplore == null)
		{
			RouletteComponentExplore = new RouletteComponentMainExplore();
			RouletteComponentExplore.RegisterViewProxy(this);
			RouletteComponentExplore.SetRootActor(((UActorComponent)View.RouletteUiItem).GetOwner());
		}
		return RouletteComponentExplore;
	}

	protected override ERouletteType OnGetRouletteType()
	{
		return ERouletteType.Explore;
	}

	protected override bool OnGetCanSwitchType()
	{
		return false;
	}

	protected override bool OnGetPanelSwitchOpen()
	{
		return false;
	}

	protected override bool OnGetCanOpenAssembly(ERouletteType rouletteType)
	{
		return false;
	}

	protected override List<(List<int>, ERouletteComponentNode, ERouletteGridType)> OnGetExploreRouletteDataMap()
	{
		return TrapDefenseExploreRouletteMap;
	}

	protected override int OnGetRouletteGridId(int index, ERouletteGridType gridType)
	{
		if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(RouletteType, out RouletteListDataBase value))
		{
			return value.GetRouletteGridId(index, gridType, useDisplay: true).GetValueOrDefault();
		}
		return 0;
	}

	protected override string OnGetActionName()
	{
		return "塔防轮盘";
	}

	protected override void OnRefreshTips()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		RouletteGridBase rouletteGridBase = RouletteComponentExplore?.GetCurrentGrid();
		if (rouletteGridBase != null && rouletteGridBase.Data != null && rouletteGridBase.Data.Id > 0)
		{
			int id = rouletteGridBase.Data.Id;
			Nullable trapDefenseItemByExploreToolId = TrapDefenseConfig.Instance.GetTrapDefenseItemByExploreToolId(id);
			TrapDefenseRouletteItemTips itemTips = ItemTips;
			object tips;
			if (!trapDefenseItemByExploreToolId.HasValue)
			{
				tips = null;
			}
			else
			{
				TrapDefenseItem valueOrDefault = trapDefenseItemByExploreToolId.GetValueOrDefault();
				tips = valueOrDefault.Desc;
			}
			itemTips.RefreshTips((string?)tips);
		}
		else
		{
			ItemTips.RefreshTips(null);
		}
	}

	protected override void OnDestroy()
	{
		if (RouletteComponentExplore != null)
		{
			RouletteComponentExplore.Destroy();
			RouletteComponentExplore = null;
		}
	}
}
