using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class RailSlideView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildType
	{
		Item1,
		Item2
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewAllSkillItems_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RailSlideView _003C_003E4__this;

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
			RailSlideView railSlideView = _003C_003E4__this;
			try
			{
				Awaiter<(MoveSkillItem, MoveSkillItem)> val;
				if (num != 0)
				{
					val = UniTask.WhenAll<MoveSkillItem, MoveSkillItem>(railSlideView.NewSkillItem(((UActorComponent)railSlideView.GetItem(0)).GetOwner(), 0), railSlideView.NewSkillItem(((UActorComponent)railSlideView.GetItem(1)).GetOwner(), 1)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(MoveSkillItem, MoveSkillItem)>, _003CNewAllSkillItems_003Ed__15>(ref val, ref this);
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
	private struct _003CNewSkillItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MoveSkillItem> _003C_003Et__builder;

		public AActor rootActor;

		public int inputIndex;

		public RailSlideView _003C_003E4__this;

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
			RailSlideView railSlideView = _003C_003E4__this;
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
				railSlideView.SkillItemList.Add(_003CskillItem_003E5__2);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RailSlideView _003C_003E4__this;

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
			RailSlideView railSlideView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = railSlideView.NewAllSkillItems();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				railSlideView.RefreshAllSkillItems();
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
	private static readonly int Tag1 = GameplayTagDefine.EGameplayTagId["关卡.关卡运动.关卡运动类型.滑轨.能够左跳"];

	[StaticVariableRuleIgnore]
	private static readonly int Tag2 = GameplayTagDefine.EGameplayTagId["关卡.关卡运动.关卡运动类型.滑轨.能够右跳"];

	[StaticVariableRuleIgnore]
	private static readonly int ForbidMoveTagId = GameplayTagDefine.EGameplayTagId["关卡.关卡运动.关卡运动类型.滑轨UI.隐藏跳跃按键"];

	private const int EFFECT_ID = 1003;

	private readonly List<MoveSkillItem> SkillItemList = new List<MoveSkillItem>();

	private BattleUiRoleData? RoleData;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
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

	protected override void OnStart()
	{
		base.OnStart();
		RefreshRoleData();
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnBattleUiCurRoleDataChanged);
	}

	protected override void OnBeforeShow()
	{
		BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.RoleSpecialState, EBattleUiChild.Joystick, bVisible: false);
	}

	protected override void OnAfterHide()
	{
		BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.RoleSpecialState, EBattleUiChild.Joystick, bVisible: true);
	}

	[AsyncStateMachine(typeof(_003CNewAllSkillItems_003Ed__15))]
	public UniTask NewAllSkillItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllSkillItems_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllSkillItems_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewSkillItem_003Ed__16))]
	private UniTask<MoveSkillItem> NewSkillItem(AActor rootActor, int inputIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewSkillItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MoveSkillItem>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputIndex = inputIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewSkillItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllSkillItems()
	{
		SkillItemList[0].RefreshByMoveType(EInputAxis.MoveRight, -1f, autoClearInput: false);
		SkillItemList[1].RefreshByMoveType(EInputAxis.MoveRight, 1f, autoClearInput: false);
		SkillItemList[0].RefreshKeyByActionName(ActionNameList[0]);
		SkillItemList[1].RefreshKeyByActionName(ActionNameList[1]);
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
		if (RoleData != null)
		{
			BaseTagComponent gameplayTagComponent = RoleData.GameplayTagComponent;
			if (gameplayTagComponent != null)
			{
				ListenForTagAddOrRemove(gameplayTagComponent, Tag1, OnEnableTag1Changed, checkExistImmediately: true);
				ListenForTagAddOrRemove(gameplayTagComponent, Tag2, OnEnableTag2Changed, checkExistImmediately: true);
				ListenForTagAddOrRemove(gameplayTagComponent, ForbidMoveTagId, OnForbidMoveTagIdChanged, checkExistImmediately: true);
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
		RoleData = null;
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

	private void OnEnableTag1Changed(int tagId, bool tagExist)
	{
		SkillItemList[0].SetCustomDynamicEffectId(tagExist ? 1003 : 0);
	}

	private void OnEnableTag2Changed(int tagId, bool tagExist)
	{
		SkillItemList[1].SetCustomDynamicEffectId(tagExist ? 1003 : 0);
	}

	private void OnForbidMoveTagIdChanged(int tagId, bool tagExist)
	{
		SkillItemList[0].SetUiActive(!tagExist);
		SkillItemList[1].SetUiActive(!tagExist);
	}

	protected override void OnTick(float delta)
	{
		foreach (MoveSkillItem skillItem in SkillItemList)
		{
			skillItem.Tick(delta);
		}
	}
}
