using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Roulette.View;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RouletteAssemblyViewProxy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteAssemblyViewProxy _003C_003E4__this;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			RouletteAssemblyViewProxy rouletteAssemblyViewProxy = _003C_003E4__this;
			try
			{
				rouletteAssemblyViewProxy.TypeList = rouletteAssemblyViewProxy.GetTabTypeList();
				rouletteAssemblyViewProxy.CurrentRouletteType = rouletteAssemblyViewProxy.OpenParam.RouletteType ?? rouletteAssemblyViewProxy.TypeList[0];
				if (!rouletteAssemblyViewProxy.TypeList.Contains(rouletteAssemblyViewProxy.CurrentRouletteType))
				{
					rouletteAssemblyViewProxy.CurrentRouletteType = rouletteAssemblyViewProxy.TypeList[0];
				}
				List<ERouletteType>.Enumerator enumerator = rouletteAssemblyViewProxy.TypeList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ERouletteType current = enumerator.Current;
						RouletteComponentAssembly rouletteComponentAssembly = new RouletteComponentAssembly();
						rouletteComponentAssembly.RegisterViewProxy(rouletteAssemblyViewProxy);
						rouletteComponentAssembly.SetRootActor(((UActorComponent)rouletteAssemblyViewProxy.View.RouletteUiItem).GetOwner());
						rouletteAssemblyViewProxy.RouletteComponentMap.Add(current, rouletteComponentAssembly);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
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

	private readonly Dictionary<ERouletteType, RouletteComponentAssembly> RouletteComponentMap = new Dictionary<ERouletteType, RouletteComponentAssembly>();

	protected RouletteAssemblyView View;

	public IRouletteAssemblyOpenParam OpenParam;

	public List<ERouletteType> TypeList = new List<ERouletteType>();

	public Dictionary<ERouletteType, RouletteListDataBase> RouletteListDataMap = new Dictionary<ERouletteType, RouletteListDataBase>();

	public ERouletteType CurrentRouletteType;

	public Dictionary<ERouletteGridType, List<AssemblyGridData>> AssemblyGridDataMap = new Dictionary<ERouletteGridType, List<AssemblyGridData>>();

	public IRouletteListSaveData CurrentRouletteListSaveData;

	public RouletteListDataBase CurrentRouletteDataList
	{
		get
		{
			if (RouletteModel.Instance.RouletteListDataMap.TryGetValue(CurrentRouletteType, out RouletteListDataBase value))
			{
				return value;
			}
			return null;
		}
	}

	public void RegisterView(RouletteAssemblyView view)
	{
		View = view;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	public UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Start()
	{
	}

	public void BeforeShow()
	{
		OpenParam.SelectGridId = null;
		OpenParam.SelectGridIndex = null;
	}

	public void OnRouletteTypeSwitch(ERouletteType rouletteType)
	{
		CurrentRouletteType = rouletteType;
		AssemblyGridDataMap = CurrentRouletteDataList.CreateAssemblyGridData();
		foreach (KeyValuePair<ERouletteType, RouletteComponentAssembly> item in RouletteComponentMap)
		{
			ERouletteType key = item.Key;
			RouletteComponentAssembly value = item.Value;
			if (key != CurrentRouletteType)
			{
				value.DeactivateGridToggleChangeEvent();
			}
		}
		CurrentRouletteListSaveData = CurrentRouletteDataList.GetRouletteListSaveData();
	}

	public RouletteComponentAssembly GetRouletteComponent()
	{
		if (RouletteComponentMap.TryGetValue(CurrentRouletteType, out RouletteComponentAssembly value))
		{
			return value;
		}
		return null;
	}

	public List<(List<int>, ERouletteComponentNode, ERouletteGridType)> GetRouletteDataMap()
	{
		return CurrentRouletteDataList.GetRouletteDataMap();
	}

	public int GetRouletteGridId(int index, ERouletteGridType gridType)
	{
		return CurrentRouletteDataList.GetRouletteGridId(index, gridType, useDisplay: false).GetValueOrDefault();
	}

	public void Destroy()
	{
		foreach (RouletteComponentAssembly value in RouletteComponentMap.Values)
		{
			value.Destroy();
		}
		RouletteComponentMap.Clear();
	}

	public bool CanOpenView()
	{
		return GetTabTypeList().Count > 0;
	}

	private List<ERouletteType> GetTabTypeList()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		List<IRouletteAssemblyTabData> list = new List<IRouletteAssemblyTabData>();
		foreach (KeyValuePair<ERouletteType, RouletteListDataBase> item in RouletteModel.Instance.RouletteListDataMap)
		{
			ERouletteType key = item.Key;
			if (!item.Value.IsRouletteOpen())
			{
				continue;
			}
			Nullable exploreRouletteTypeById = RouletteConfig.Instance.GetExploreRouletteTypeById((int)key);
			if (exploreRouletteTypeById.HasValue)
			{
				ExploreRouletteType valueOrDefault = exploreRouletteTypeById.GetValueOrDefault();
				if (valueOrDefault.ShowInAssemblyView && (valueOrDefault.ShowInPad || (int)Info.Instance.OperationType != 1))
				{
					list.Add(new RouletteAssemblyTabData
					{
						Type = key,
						SortId = valueOrDefault.SortId
					});
				}
			}
		}
		list.Sort((IRouletteAssemblyTabData a, IRouletteAssemblyTabData b) => a.SortId - b.SortId);
		List<ERouletteType> list2 = new List<ERouletteType>();
		foreach (IRouletteAssemblyTabData item2 in list)
		{
			list2.Add(item2.Type);
		}
		return list2;
	}
}
