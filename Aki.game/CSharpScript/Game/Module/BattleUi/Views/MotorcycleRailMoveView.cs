using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Input;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MotorcycleRailMoveView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildType
	{
		SwitchLeftBtn,
		SwitchRightBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewAllSkillItems_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleRailMoveView _003C_003E4__this;

		private Awaiter<(MoveSkillItem, MoveSkillItem)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleRailMoveView motorcycleRailMoveView = _003C_003E4__this;
			try
			{
				Awaiter<(MoveSkillItem, MoveSkillItem)> val;
				if (num != 0)
				{
					val = UniTask.WhenAll<MoveSkillItem, MoveSkillItem>(motorcycleRailMoveView.NewSkillItem(((UActorComponent)motorcycleRailMoveView.GetItem(0)).GetOwner(), 0), motorcycleRailMoveView.NewSkillItem(((UActorComponent)motorcycleRailMoveView.GetItem(1)).GetOwner(), 1)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(MoveSkillItem, MoveSkillItem)>, _003CNewAllSkillItems_003Ed__13>(ref val, ref this);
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
	private struct _003CNewSkillItem_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MoveSkillItem> _003C_003Et__builder;

		public AActor rootActor;

		public int inputIndex;

		public MotorcycleRailMoveView _003C_003E4__this;

		private MoveSkillItem _003CskillItem_003E5__2;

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
			MotorcycleRailMoveView motorcycleRailMoveView = _003C_003E4__this;
			MoveSkillItem result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CskillItem_003E5__2 = new MoveSkillItem();
					UniTask val = _003CskillItem_003E5__2.NewByRootActorAsync(rootActor, inputIndex);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewSkillItem_003Ed__14>(ref val2, ref this);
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
				motorcycleRailMoveView.SkillItemList.Add(_003CskillItem_003E5__2);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleRailMoveView _003C_003E4__this;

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
			MotorcycleRailMoveView motorcycleRailMoveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = motorcycleRailMoveView.NewAllSkillItems();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				motorcycleRailMoveView.RefreshAllSkillItems();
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

	[StaticVariableRuleIgnore]
	private static readonly string[] ActionNameList = new string[2] { "向左移动", "向右移动" };

	[StaticVariableRuleIgnore]
	private static readonly int SwitchLeftTag = GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.滑轨.能够左跳"];

	[StaticVariableRuleIgnore]
	private static readonly int SwitchRightTag = GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.滑轨.能够右跳"];

	private const int EFFECT_ID = 1003;

	private readonly List<MoveSkillItem> SkillItemList = new List<MoveSkillItem>();

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		RefreshRoleData();
	}

	protected override void OnBeforeShow()
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.RoleSpecialState, new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[5]
		{
			EBattleUiChild.Joystick,
			EBattleUiChild.Formation,
			EBattleUiChild.GamepadFormation,
			EBattleUiChild.MotorcycleMobileJoystick,
			EBattleUiChild.MotorcycleControlHud
		}), bVisible: false);
	}

	protected override void OnAfterHide()
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.RoleSpecialState, new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[5]
		{
			EBattleUiChild.Joystick,
			EBattleUiChild.Formation,
			EBattleUiChild.GamepadFormation,
			EBattleUiChild.MotorcycleMobileJoystick,
			EBattleUiChild.MotorcycleControlHud
		}), bVisible: true);
	}

	[AsyncStateMachine(typeof(_003CNewAllSkillItems_003Ed__13))]
	public UniTask NewAllSkillItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllSkillItems_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllSkillItems_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewSkillItem_003Ed__14))]
	private UniTask<MoveSkillItem> NewSkillItem(AActor rootActor, int inputIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewSkillItem_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MoveSkillItem>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputIndex = inputIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewSkillItem_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllSkillItems()
	{
		SkillItemList[0].RefreshByMoveType(EInputAxis.MoveRight, -1f, autoClearInput: false);
		SkillItemList[1].RefreshByMoveType(EInputAxis.MoveRight, 1f, autoClearInput: false);
		SkillItemList[0].RefreshKeyByActionName(ActionNameList[0]);
		SkillItemList[1].RefreshKeyByActionName(ActionNameList[1]);
		SkillItemList[0].SetCustomSkillItemEnable(bEnable: false);
		SkillItemList[1].SetCustomSkillItemEnable(bEnable: false);
	}

	protected override void OnAddEventListener()
	{
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.BindActions(ActionNameList, OnInputAction);
		}
	}

	protected override void OnRemoveEventListener()
	{
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.UnBindActions(ActionNameList, OnInputAction);
		}
	}

	protected override void OnBeforeDestroy()
	{
		foreach (MoveSkillItem skillItem in SkillItemList)
		{
			skillItem.Destroy();
		}
		SkillItemList.Clear();
		RemoveEntityEvents();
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

	private void RefreshRoleData()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (FormationDataController.Instance.IsPlayerExist(playerId))
		{
			RemoveEntityEvents();
			AddEntityEvents();
		}
	}

	private void AddEntityEvents()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (FormationDataController.Instance.IsPlayerExist(playerId))
		{
			WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
			PlayerTagComponent playerTagComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerTagComponent>() : null);
			if (playerTagComponent != null)
			{
				ListenForTagAddOrRemove(playerTagComponent, SwitchLeftTag, OnSwitchLeftTagChanged, checkExistImmediately: true);
				ListenForTagAddOrRemove(playerTagComponent, SwitchRightTag, OnSwitchRightTagChanged, checkExistImmediately: true);
			}
		}
	}

	private void RemoveEntityEvents()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
	}

	private void ListenForTagAddOrRemove(BaseTagComponent tagComponent, int tagId, BaseTagComponent.TTagSwitchedCallback callback, bool checkExistImmediately = false)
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

	private void OnSwitchLeftTagChanged(int tagId, bool tagExist)
	{
		SkillItemList[0].SetCustomSkillItemEnable(tagExist);
		SkillItemList[0].SetCustomDynamicEffectId(tagExist ? 1003 : 0);
	}

	private void OnSwitchRightTagChanged(int tagId, bool tagExist)
	{
		SkillItemList[1].SetCustomSkillItemEnable(tagExist);
		SkillItemList[1].SetCustomDynamicEffectId(tagExist ? 1003 : 0);
	}

	protected override void OnTick(float delta)
	{
		foreach (MoveSkillItem skillItem in SkillItemList)
		{
			skillItem.Tick(delta);
		}
	}
}
