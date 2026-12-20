using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ExecutionPanel : ExecutionPanelBase
{
	private enum EChildType
	{
		SkillItem,
		AnimStart,
		AnimClose
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExecutionPanel _003C_003E4__this;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExecutionPanel executionPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = executionPanel.CreateByResourceIdAsync("UiItem_FightSkillDeath", parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__12>(ref val2, ref this);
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
				if (!executionPanel.IsDestroyOrDestroying)
				{
					EntityHandle? entityHandle = executionPanel.EntityHandle;
					if (entityHandle != null && entityHandle.Valid && executionPanel.ChildVisible)
					{
						executionPanel.Show();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewSkillItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ExecutionPanel _003C_003E4__this;

		private ExecutionItem _003CskillItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExecutionPanel executionPanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CskillItem_003E5__2 = new ExecutionItem();
					AActor owner = ((UActorComponent)executionPanel.GetItem(0)).GetOwner();
					UniTask val = _003CskillItem_003E5__2.NewByRootActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewSkillItem_003Ed__16>(ref val2, ref this);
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
				executionPanel.SkillItem = _003CskillItem_003E5__2;
				_003CskillItem_003E5__2.Init(executionPanel.OnInteract);
				_003CskillItem_003E5__2.RefreshKeyByActionName("通用交互");
				if (executionPanel.OptionType == ECustomOptionType.Execution)
				{
					_003CskillItem_003E5__2.RefreshSkillIconByResId("SP_IconPutDeath");
				}
				result = true;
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
	private struct _003COnBeforeHideAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExecutionPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected Obj, but got Unknown
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExecutionPanel executionPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					executionPanel.StopTweenAnim(1);
					if (executionPanel.Promise != null)
					{
						Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "重复调用隐藏", default(ReadOnlySpan<(string, object)>));
						executionPanel.Promise.SetResult();
					}
					executionPanel.Promise = new CustomPromise();
					executionPanel.CloseTimer = TimerSystem.Instance.Delay((TTimerAction)executionPanel.OnCloseAnimTimerEnd, 300f, (Stat)null, (string)null, true, 1f);
					executionPanel.PlayTweenAnim(2);
					UniTask promise = executionPanel.Promise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__19>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExecutionPanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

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
			ExecutionPanel executionPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = executionPanel.NewSkillItem().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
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
				executionPanel.AddEvents();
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

	private const float CLOSE_ANIM_TIME = 300f;

	private const EBattleUiChild ChildType = EBattleUiChild.BattleHud;

	private Dictionary<int, List<ULGUIPlayTweenComponent>>? TweenAnimMap;

	private EntityHandle? EntityHandle;

	private ExecutionItem? SkillItem;

	private TimerHandle? CloseTimer;

	private CustomPromise? Promise;

	private BattleUiChildViewData? ChildViewData;

	private bool ChildVisible = true;

	private ECustomOptionType? OptionType = ECustomOptionType.Execution;

	public override void Init(UUIItem parentItem)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		ChildViewData = BattleUiModel.Instance.ChildViewData;
		ChildVisible = ChildViewData.GetChildVisible(EBattleUiChild.BattleHud);
		UniTaskExtensions.Forget(Initialize(parentItem));
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__12))]
	public UniTask Initialize(UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override UUIItem? GetExecutionItem()
	{
		if (!IsShowOrShowing)
		{
			return null;
		}
		return GetItem(0);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewSkillItem_003Ed__16))]
	private UniTask<bool> NewSkillItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewSkillItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewSkillItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(1);
		InitTweenAnim(2);
	}

	protected override void OnAfterShow()
	{
		StopTweenAnim(2);
		PlayTweenAnim(1);
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__19))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseAnimTimerEnd(float _)
	{
		CloseTimer = null;
		Promise.SetResult();
		Promise = null;
	}

	protected override void OnBeforeDestroy()
	{
		if (CloseTimer != null)
		{
			TimerSystem.Instance.Remove(CloseTimer);
			CloseTimer = null;
			Promise.SetResult();
		}
		SkillItem?.Destroy();
		SkillItem = null;
		RemoveEvents();
	}

	private void AddEvents()
	{
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.BindAction("通用交互", OnInputAction);
		}
		ChildViewData.AddCallback(EBattleUiChild.BattleHud, OnBattleChildVisibleChanged);
	}

	private void RemoveEvents()
	{
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.UnBindAction("通用交互", OnInputAction);
		}
		ChildViewData.RemoveCallback(EBattleUiChild.BattleHud, OnBattleChildVisibleChanged);
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionType == InputDistributeDefine.EActionType.Release)
		{
			OnInteract();
		}
	}

	private void OnInteract()
	{
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle == null || !entityHandle.Valid)
		{
			RemoveEntityEvents();
			EntityHandle = null;
			Hide();
			return;
		}
		SkillItem?.OnInputAction();
		PawnInteractBaseComponent component = ((Entity)EntityHandle.Entity).GetComponent<PawnInteractBaseComponent>();
		if (component != null && component.IsPawnInteractive())
		{
			component.InteractPawn();
		}
	}

	private void OnBattleChildVisibleChanged()
	{
		ChildVisible = ChildViewData.GetChildVisible(EBattleUiChild.BattleHud);
		if (ChildVisible)
		{
			EntityHandle? entityHandle = EntityHandle;
			if (entityHandle != null && entityHandle.Valid && !IsShowOrShowing)
			{
				Show();
			}
		}
		else if (!IsHideOrHiding)
		{
			Hide();
		}
	}

	private void InitTweenAnim(int componentType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		TArray<UActorComponent> val = ((UActorComponent)GetItem(componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>(val.Count);
		Enumerator<UActorComponent> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				UActorComponent current = enumerator.Current;
				list.Add((ULGUIPlayTweenComponent)current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (TweenAnimMap == null)
		{
			TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();
		}
		TweenAnimMap[componentType] = list;
	}

	private void PlayTweenAnim(int componentType)
	{
		if (TweenAnimMap == null || !TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Play();
		}
	}

	private void StopTweenAnim(int componentType)
	{
		if (TweenAnimMap == null || !TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Stop();
		}
	}

	public override void ShowByEntity(int entityId, ECustomOptionType? optionType)
	{
		if (OptionType != optionType)
		{
			OptionType = optionType;
			if (OptionType == ECustomOptionType.Execution)
			{
				SkillItem?.RefreshSkillIconByResId("SP_IconPutDeath");
			}
			else if (OptionType == ECustomOptionType.BreakWeakness)
			{
				SkillItem?.RefreshSkillIconByResId("T_MstSkil_1002_UI");
			}
		}
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle == null || entityHandle.Id != entityId)
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
			if (entityById == null)
			{
				OnRemove();
				return;
			}
			RemoveEntityEvents();
			EntityHandle = entityById;
			OnAdd();
		}
	}

	public override void HideByEntity(int entityId)
	{
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle != null && entityHandle.Id == entityId)
		{
			OnRemove();
		}
	}

	private void OnAdd()
	{
		AddEntityEvents();
		if (!IsShowOrShowing && ChildVisible)
		{
			Show();
		}
		BattleUiModel.Instance.SetExecutionInteractEnable(bEnable: true);
		BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.InteractionHint, bVisible: false);
	}

	private void OnRemove()
	{
		RemoveEntityEvents();
		EntityHandle = null;
		if (!IsHideOrHiding)
		{
			Hide();
		}
		BattleUiModel.Instance.SetExecutionInteractEnable(bEnable: false);
		BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.InteractionHint, bVisible: true);
	}

	private void AddEntityEvents()
	{
		if (EntityHandle != null)
		{
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	private void RemoveEntityEvents()
	{
		if (EntityHandle != null)
		{
			EventSystem.Instance.RemoveWithTarget((object)EntityHandle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
	}

	private void OnRemoveEntity(ERemoveEntityType eRemoveEntityType, EntityHandle entityHandle)
	{
		OnRemove();
	}
}
