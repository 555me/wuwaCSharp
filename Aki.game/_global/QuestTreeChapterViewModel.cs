using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BlackScreen;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreeChapterViewModel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshViewByData_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeChapterViewModel _003C_003E4__this;

		public bool useBlackScreen;

		public QuestTreeChapterData data;

		public int? entryZoneId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeChapterViewModel questTreeChapterViewModel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (questTreeChapterViewModel.View != null)
					{
						if (useBlackScreen)
						{
							val2 = BlackScreenController.Instance.AddBlackScreenAsync("Start", "QuestTreeViewRefresh");
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshViewByData_003Ed__38>(ref val, ref this);
								return;
							}
							goto IL_00a4;
						}
						goto IL_00ab;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00a4:
					val.GetResult();
					goto IL_00ab;
					IL_00ab:
					val2 = questTreeChapterViewModel.View.RefreshByData(data, entryZoneId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshViewByData_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0113;
					IL_0113:
					val.GetResult();
					if (useBlackScreen)
					{
						val2 = TimerSystem.GameplayTimeInstance.Wait(500f, (Stat)null);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshViewByData_003Ed__38>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
				}
				val.GetResult();
				BlackScreenController.Instance.RemoveBlackScreen("Close", "QuestTreeViewRefresh");
				end_IL_000e:;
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

	private bool InternalOverrideLockReasonGoto;

	private readonly List<Action<QuestTreeNodeData?>> DelegatesOnSelectedDataChange = new List<Action<QuestTreeNodeData>>();

	private readonly List<Action<QuestTreeNodeData?, bool>> DelegatesOnLocatingNode = new List<Action<QuestTreeNodeData, bool>>();

	private readonly List<Action> DelegatesOnUpdateNode = new List<Action>();

	public float MaxToggleHeight;

	public QuestTreeNodeData? SelectedData;

	public QuestTreeNodeLocatingHelper? LocatingHelper;

	public Dictionary<int, (float, float)> NodeHeightDeltaMap = new Dictionary<int, (float, float)>();

	public QuestTreeChapterView? View;

	public QuestTreeNodeData? LastSelectedDataCache;

	public bool ShouldLocateToDefaultNode = true;

	public bool OverrideLockReasonGoto
	{
		get
		{
			if (View == null)
			{
				return false;
			}
			return InternalOverrideLockReasonGoto;
		}
	}

	public float MaxTopHeight
	{
		get
		{
			float num = 0f;
			foreach (var value in NodeHeightDeltaMap.Values)
			{
				if (value.Item1 > num)
				{
					(num, _) = value;
				}
			}
			return num;
		}
	}

	public float MaxBottomHeight
	{
		get
		{
			float num = 0f;
			foreach (var value in NodeHeightDeltaMap.Values)
			{
				if (value.Item2 > num)
				{
					num = value.Item2;
				}
			}
			return num;
		}
	}

	public void SetOverrideLockReasonGoto(bool value)
	{
		InternalOverrideLockReasonGoto = value;
	}

	protected QuestTreeChapterViewModel()
	{
	}

	public static QuestTreeChapterViewModel Create()
	{
		return new QuestTreeChapterViewModel();
	}

	public void InitLocatingHelper(UUIScrollViewComponent scroll)
	{
		if (LocatingHelper == null)
		{
			LocatingHelper = new QuestTreeNodeLocatingHelper(scroll);
		}
	}

	public void OnViewOpen(QuestTreeChapterView view)
	{
		View = view;
	}

	public void OnViewClose()
	{
		Clear();
		View = null;
	}

	public void Clear()
	{
		DelegatesOnSelectedDataChange.Clear();
		DelegatesOnLocatingNode.Clear();
		DelegatesOnUpdateNode.Clear();
		SelectedData = null;
		LastSelectedDataCache = null;
		ShouldLocateToDefaultNode = true;
		if (LocatingHelper != null)
		{
			LocatingHelper.Clear();
			LocatingHelper = null;
		}
	}

	public void AddOnSelectedDataChange(Action<QuestTreeNodeData?> del)
	{
		DelegatesOnSelectedDataChange.Add(del);
	}

	public void RemoveOnSelectedDataChange(Action<QuestTreeNodeData?> del)
	{
		int num = DelegatesOnSelectedDataChange.IndexOf(del);
		if (num != -1)
		{
			DelegatesOnSelectedDataChange.RemoveAt(num);
		}
	}

	public void SelectData(QuestTreeNodeData? data)
	{
		SelectedData = data;
		if (data != null)
		{
			LastSelectedDataCache = data;
		}
		NotifySelectedDataChange();
	}

	public void AddOnLocatingNode(Action<QuestTreeNodeData?, bool> del)
	{
		DelegatesOnLocatingNode.Add(del);
	}

	public void RemoveOnLocatingNode(Action<QuestTreeNodeData?, bool> del)
	{
		int num = DelegatesOnLocatingNode.IndexOf(del);
		if (num != -1)
		{
			DelegatesOnLocatingNode.RemoveAt(num);
		}
	}

	public void LocateToNode(QuestTreeNodeData? data, bool tween = true)
	{
		foreach (Action<QuestTreeNodeData, bool> item in DelegatesOnLocatingNode)
		{
			item(data, tween);
		}
	}

	public void SetShouldLocateToDefaultNode(bool should)
	{
		ShouldLocateToDefaultNode = should;
	}

	public void RecordHeightBalanceValue(int id, float valueTop, float valueBottom)
	{
		NodeHeightDeltaMap[id] = (valueTop, valueBottom);
	}

	public void RemoveHeightBalanceValue(int id)
	{
		NodeHeightDeltaMap.Remove(id);
	}

	public void RecordToggleHeight(float value)
	{
		if (value > MaxToggleHeight)
		{
			MaxToggleHeight = value;
		}
	}

	private void NotifySelectedDataChange()
	{
		foreach (Action<QuestTreeNodeData> item in DelegatesOnSelectedDataChange)
		{
			item(SelectedData);
		}
	}

	public void AddOnUpdateNode(Action del)
	{
		DelegatesOnUpdateNode.Add(del);
	}

	public void RemoveOnUpdateNode(Action del)
	{
		DelegatesOnUpdateNode.Remove(del);
	}

	public void NotifyUpdateNode()
	{
		foreach (Action item in DelegatesOnUpdateNode)
		{
			item();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshViewByData_003Ed__38))]
	public UniTask RefreshViewByData(QuestTreeChapterData data, bool useBlackScreen = true, int? entryZoneId = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshViewByData_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.useBlackScreen = useBlackScreen;
		obj.entryZoneId = entryZoneId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshViewByData_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
