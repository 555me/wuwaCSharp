using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackMarksView : BattleChildView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetOrCreateMarksItem_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<QuickHackMarksItem> _003C_003Et__builder;

		public QuickHackMarksView _003C_003E4__this;

		public EntityHandle owner;

		private QuickHackMarksItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuickHackMarksView quickHackMarksView = _003C_003E4__this;
			QuickHackMarksItem result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				}
				if (quickHackMarksView.MarksItemMap == null || !quickHackMarksView.MarksItemMap.TryGetValue(owner, out QuickHackMarksItem value))
				{
					_003Citem_003E5__2 = new QuickHackMarksItem();
					UniTask val2 = _003Citem_003E5__2.CreateByResourceIdAsync("QuickHackMarksItem", quickHackMarksView.RootItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetOrCreateMarksItem_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00a9;
				}
				result = value;
				goto end_IL_000e;
				IL_00a9:
				val.GetResult();
				result = _003Citem_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CStartMarkAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuickHackMarkInstance mark;

		public QuickHackMarksView _003C_003E4__this;

		private EntityHandle _003CmarkOwner_003E5__2;

		private Awaiter<QuickHackMarksItem> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuickHackMarksView quickHackMarksView = _003C_003E4__this;
			try
			{
				Awaiter<QuickHackMarksItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0146;
				}
				_003CmarkOwner_003E5__2 = mark.GetOwner();
				EntityHandle entityHandle = _003CmarkOwner_003E5__2;
				if (entityHandle != null && entityHandle.Valid)
				{
					val = quickHackMarksView.GetOrCreateMarksItem(_003CmarkOwner_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<QuickHackMarksItem>, _003CStartMarkAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				goto end_IL_000e;
				IL_00a3:
				QuickHackMarksItem result = val.GetResult();
				if (quickHackMarksView.MarksItemMap == null)
				{
					quickHackMarksView.MarksItemMap = new Dictionary<EntityHandle, QuickHackMarksItem>();
				}
				quickHackMarksView.MarksItemMap[_003CmarkOwner_003E5__2] = result;
				result.RegisterMarkOwner(_003CmarkOwner_003E5__2, quickHackMarksView.OnMarksFinish);
				UniTask val3 = result.StartMarkAsync(mark);
				val2 = val3.GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartMarkAsync_003Ed__13>(ref val2, ref this);
					return;
				}
				goto IL_0146;
				IL_0146:
				val2.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmarkOwner_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmarkOwner_003E5__2 = null;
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

	private const int SHOW_MAX_SIZE_PER_UPDATE = 3;

	private Queue<QuickHackMarkInstance>? WaitMarkQueue;

	private Dictionary<EntityHandle, QuickHackMarksItem>? MarksItemMap;

	private Vector? TempVector;

	private Vector2D? TempScreenPosition;

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		QuickHackMarkManager markManager = QuickHackModel.Instance.MarkManager;
		if (markManager != null)
		{
			markManager.UpdateMarks();
			foreach (QuickHackMarkInstance mark in markManager.GetMarks())
			{
				PushMark(mark);
			}
		}
		EventSystem.Instance.Add<QuickHackMarkInstance>(EEventName.OnQuickHackStartMark, OnQuickHackStartMark);
	}

	public override void Reset()
	{
		base.Reset();
		MarksItemMap?.Clear();
		MarksItemMap = null;
		WaitMarkQueue?.Clear();
		WaitMarkQueue = null;
		TempVector = null;
		TempScreenPosition = null;
		EventSystem.Instance.Remove<QuickHackMarkInstance>(EEventName.OnQuickHackStartMark, OnQuickHackStartMark);
	}

	public void OnShowBattleChildViewPanel()
	{
		QuickHackModel.Instance.MarkManager?.UpdateMarks();
	}

	public void Update()
	{
		ConsumeWaitMarks();
		UpdateAllMarksItem();
	}

	private void ConsumeWaitMarks()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (WaitMarkQueue == null || WaitMarkQueue.Size <= 0)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			QuickHackMarkInstance quickHackMarkInstance = WaitMarkQueue.Pop();
			if (quickHackMarkInstance != null)
			{
				UniTaskExtensions.Forget(StartMarkAsync(quickHackMarkInstance));
			}
			if (WaitMarkQueue.Size <= 0)
			{
				break;
			}
		}
	}

	private void UpdateAllMarksItem()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (MarksItemMap == null || MarksItemMap.Count <= 0)
		{
			return;
		}
		QuickHackModel.Instance.MarkManager?.UpdateMarks();
		if (TempVector == null)
		{
			TempVector = Vector.Create();
		}
		if (TempScreenPosition == null)
		{
			TempScreenPosition = Vector2D.Create();
		}
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (var (item, quickHackMarksItem2) in MarksItemMap)
		{
			if (!quickHackMarksItem2.GetWorldLocation(TempVector))
			{
				quickHackMarksItem2.Destroy();
				list.Add(item);
			}
			else if (!HudUnitUtils.PositionUtil.ProjectWorldToScreen(TempVector.ToUeVector(false), TempScreenPosition))
			{
				quickHackMarksItem2.SetActive(visibility: false);
			}
			else
			{
				quickHackMarksItem2.SetActive(visibility: true);
				quickHackMarksItem2.GetRootItem().SetAnchorOffset(TempScreenPosition.ToUeVector2D(false));
			}
		}
		foreach (EntityHandle item2 in list)
		{
			MarksItemMap.Remove(item2);
		}
	}

	private void OnQuickHackStartMark(QuickHackMarkInstance mark)
	{
		PushMark(mark);
	}

	private void PushMark(QuickHackMarkInstance mark)
	{
		if (WaitMarkQueue == null)
		{
			WaitMarkQueue = new Queue<QuickHackMarkInstance>(4);
		}
		WaitMarkQueue.Push(mark);
	}

	[AsyncStateMachine(typeof(_003CStartMarkAsync_003Ed__13))]
	private UniTask StartMarkAsync(QuickHackMarkInstance mark)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartMarkAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mark = mark;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartMarkAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetOrCreateMarksItem_003Ed__14))]
	private UniTask<QuickHackMarksItem> GetOrCreateMarksItem(EntityHandle owner)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetOrCreateMarksItem_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<QuickHackMarksItem>.Create();
		obj._003C_003E4__this = this;
		obj.owner = owner;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetOrCreateMarksItem_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnMarksFinish(EntityHandle owner)
	{
		if (MarksItemMap != null && MarksItemMap.TryGetValue(owner, out QuickHackMarksItem value))
		{
			MarksItemMap.Remove(owner);
			value.Destroy();
		}
	}

	protected override bool DestroyOverride()
	{
		return true;
	}
}
