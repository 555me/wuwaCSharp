using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Roulette.View;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public abstract class RouletteMainViewProxyBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteMainViewProxyBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RouletteMainViewProxyBase rouletteMainViewProxyBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = rouletteMainViewProxyBase.OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	public ERouletteType RouletteType;

	public bool CanSwitchType;

	public ERouletteActionType ActionType = ERouletteActionType.Action1;

	public int? TouchId;

	public RouletteMainView View;

	public ERouletteComponentType RouletteComponentType => RouletteModel.Instance.GetRouletteComponentType(RouletteType);

	public abstract IReadOnlyList<ERouletteType> RouletteTypeList { get; }

	public void RegisterView(RouletteMainView view)
	{
		View = view;
	}

	[AsyncStateMachine(typeof(_003CBeforeStartAsync_003Ed__10))]
	public UniTask BeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Start()
	{
		RouletteType = GetRouletteType();
		CanSwitchType = GetCanSwitchType();
		OnStart();
	}

	public void BeforeShow()
	{
		OnBeforeShow();
	}

	public void AddEventListenerByStart()
	{
		OnAddEventListenerByStart();
	}

	public void RemoveEventListenerByStart()
	{
		OnRemoveEventListenerByStart();
	}

	public void AddEventListener()
	{
		OnAddEventListener();
	}

	public void RemoveEventListener()
	{
		OnRemoveEventListener();
	}

	public bool CanOpenView()
	{
		return OnCanOpenView();
	}

	public RouletteComponentMain GetRouletteComponent()
	{
		return OnGetRouletteComponent();
	}

	public ERouletteType GetRouletteType()
	{
		return OnGetRouletteType();
	}

	public bool GetCanSwitchType()
	{
		return OnGetCanSwitchType();
	}

	public bool GetPanelSwitchOpen()
	{
		return OnGetPanelSwitchOpen();
	}

	public void RouletteTypeSwitch()
	{
		OnRouletteTypeSwitch();
	}

	public virtual Nullable GetToggle1State()
	{
		return null;
	}

	public virtual Nullable GetToggle2State()
	{
		return null;
	}

	public virtual Nullable GetToggle3State()
	{
		return null;
	}

	public bool GetCanOpenAssembly(ERouletteType rouletteType)
	{
		return OnGetCanOpenAssembly(rouletteType);
	}

	public List<(List<int>, ERouletteComponentNode, ERouletteGridType)> GetExploreRouletteDataMap()
	{
		return OnGetExploreRouletteDataMap();
	}

	public int GetRouletteGridId(int index, ERouletteGridType gridType)
	{
		return OnGetRouletteGridId(index, gridType);
	}

	public string GetActionName()
	{
		return OnGetActionName();
	}

	public void RefreshTips()
	{
		OnRefreshTips();
	}

	public void Destroy()
	{
		OnDestroy();
	}

	protected virtual UniTask OnBeforeStartAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnBeforeShow()
	{
	}

	protected virtual void OnAddEventListenerByStart()
	{
	}

	protected virtual void OnRemoveEventListenerByStart()
	{
	}

	protected virtual void OnAddEventListener()
	{
	}

	protected virtual void OnRemoveEventListener()
	{
	}

	protected abstract bool OnCanOpenView();

	protected abstract RouletteComponentMain OnGetRouletteComponent();

	protected abstract ERouletteType OnGetRouletteType();

	protected abstract bool OnGetCanSwitchType();

	protected abstract bool OnGetPanelSwitchOpen();

	protected virtual void OnRouletteTypeSwitch()
	{
		if (RouletteTypeList.Count < 2)
		{
			return;
		}
		for (int i = 0; i < RouletteTypeList.Count; i++)
		{
			if (RouletteTypeList[i] == RouletteType)
			{
				RouletteType = RouletteTypeList[(i + 1) % RouletteTypeList.Count];
				return;
			}
		}
		RouletteType = RouletteTypeList[0];
	}

	protected ERouletteType GetDefaultRouletteType()
	{
		ERouletteType rouletteActionOpenConfig = RouletteModel.Instance.GetRouletteActionOpenConfig(ActionType);
		foreach (ERouletteType rouletteType in RouletteTypeList)
		{
			if (rouletteType == rouletteActionOpenConfig)
			{
				return rouletteType;
			}
		}
		return RouletteTypeList[0];
	}

	protected abstract bool OnGetCanOpenAssembly(ERouletteType rouletteType);

	protected abstract List<(List<int>, ERouletteComponentNode, ERouletteGridType)> OnGetExploreRouletteDataMap();

	protected abstract int OnGetRouletteGridId(int index, ERouletteGridType gridType);

	protected abstract string OnGetActionName();

	protected virtual void OnRefreshTips()
	{
	}

	protected abstract void OnDestroy();
}
