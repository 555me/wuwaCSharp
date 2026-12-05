using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class PetalMechanicView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildType
	{
		Item1
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewAllSkillItems_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PetalMechanicView _003C_003E4__this;

		private Awaiter<PetalMechanicSkillItem[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PetalMechanicView petalMechanicView = _003C_003E4__this;
			try
			{
				Awaiter<PetalMechanicSkillItem[]> val;
				if (num != 0)
				{
					val = UniTask.WhenAll<PetalMechanicSkillItem>(new UniTask<PetalMechanicSkillItem>[1] { petalMechanicView.NewSkillItem(((UActorComponent)petalMechanicView.GetItem(0)).GetOwner(), 0) }).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PetalMechanicSkillItem[]>, _003CNewAllSkillItems_003Ed__9>(ref val, ref this);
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
	private struct _003CNewSkillItem_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PetalMechanicSkillItem> _003C_003Et__builder;

		public AActor rootActor;

		public int inputIndex;

		public PetalMechanicView _003C_003E4__this;

		private PetalMechanicSkillItem _003CskillItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PetalMechanicView petalMechanicView = _003C_003E4__this;
			PetalMechanicSkillItem result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CskillItem_003E5__2 = new PetalMechanicSkillItem();
					UniTask val = _003CskillItem_003E5__2.NewByRootActorAsync(rootActor, inputIndex);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewSkillItem_003Ed__10>(ref val2, ref this);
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
				petalMechanicView.SkillItemList.Add(_003CskillItem_003E5__2);
				result = _003CskillItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CskillItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CskillItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PetalMechanicView _003C_003E4__this;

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
			PetalMechanicView petalMechanicView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = petalMechanicView.NewAllSkillItems();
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
				petalMechanicView.RefreshAllSkillItems();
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

	private readonly string[] ActionNameList = new string[1] { "闪避" };

	private readonly List<PetalMechanicSkillItem> SkillItemList = new List<PetalMechanicSkillItem>();

	private BattleUiRoleData? RoleData;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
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
		base.OnStart();
		RefreshRoleData();
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnBattleUiCurRoleDataChanged);
	}

	[AsyncStateMachine(typeof(_003CNewAllSkillItems_003Ed__9))]
	public UniTask NewAllSkillItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllSkillItems_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllSkillItems_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewSkillItem_003Ed__10))]
	private UniTask<PetalMechanicSkillItem> NewSkillItem(AActor rootActor, int inputIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewSkillItem_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PetalMechanicSkillItem>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputIndex = inputIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewSkillItem_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllSkillItems()
	{
		SkillItemList[0].RefreshSkillIconByResId("SP_IconT101");
		SkillItemList[0].SetActionType(EInputAction.闪避);
		SkillItemList[0].RefreshKeyByActionName(ActionNameList[0]);
	}

	protected override void OnAddEventListener()
	{
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.BindActions(ActionNameList, OnInputAction);
		}
		EventSystem.Instance.Add<IClientEventFlyingFlowerUpdateSubtitle>(EEventName.OnFlyingFlowerUpdateSubtitle, OnFlyingFlowerUpdateSubtitle);
	}

	protected override void OnRemoveEventListener()
	{
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.UnBindActions(ActionNameList, OnInputAction);
		}
		EventSystem.Instance.Remove<IClientEventFlyingFlowerUpdateSubtitle>(EEventName.OnFlyingFlowerUpdateSubtitle, OnFlyingFlowerUpdateSubtitle);
	}

	protected override void OnBeforeHide()
	{
		AnimatedScreenTextController.Instance.Stop();
	}

	protected override void OnBeforeDestroy()
	{
		foreach (PetalMechanicSkillItem skillItem in SkillItemList)
		{
			skillItem.Destroy();
		}
		SkillItemList.Clear();
		RemoveEntityEvents();
		EventSystem.Instance.Remove(EEventName.BattleUiCurRoleDataChanged, (Delegate)new Action<int, int>(OnBattleUiCurRoleDataChanged));
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionType != InputDistributeDefine.EActionType.Press)
		{
			return;
		}
		for (int i = 0; i < ActionNameList.Length; i++)
		{
			if (actionName == ActionNameList[i])
			{
				SkillItemList[i].OnInputAction();
				break;
			}
		}
	}

	private void OnBattleUiCurRoleDataChanged(int i, int i1)
	{
		RefreshRoleData();
	}

	private void RefreshRoleData()
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (RoleData != curRoleData)
		{
			RemoveEntityEvents();
			RoleData = curRoleData;
			AddEntityEvents();
		}
	}

	private void AddEntityEvents()
	{
	}

	private void RemoveEntityEvents()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
		RoleData = null;
	}

	protected void ListenForTagAddOrRemove(BaseTagComponent tagComponent, int tagId, BaseTagComponent.TTagSwitchedCallback callback, bool checkExistImmediately = false)
	{
		if (checkExistImmediately && tagComponent.HasTag(tagId))
		{
			callback(tagId, tagExist: true);
		}
		ITagTask tagTask = tagComponent.ListenForTagAddOrRemove(tagId, callback);
		if (tagTask != null)
		{
			TagTaskList.Add(tagTask);
		}
	}

	protected override void OnTick(float delta)
	{
		foreach (PetalMechanicSkillItem skillItem in SkillItemList)
		{
			skillItem.Tick(delta);
		}
	}

	private void OnFlyingFlowerUpdateSubtitle(IClientEventFlyingFlowerUpdateSubtitle @event)
	{
		AnimatedScreenTextController.Instance.PlayByFlow(@event.Flow);
	}
}
