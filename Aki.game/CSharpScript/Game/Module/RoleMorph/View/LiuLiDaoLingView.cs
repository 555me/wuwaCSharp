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

namespace CSharpScript.Game.Module.RoleMorph.View;

public class LiuLiDaoLingView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildType
	{
		LeftContainer,
		Item1,
		Item2,
		Item3,
		Item4,
		BtnReset,
		BtnClose,
		BtnHelp
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewAllSkillItems_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LiuLiDaoLingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LiuLiDaoLingView liuLiDaoLingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (!Info.Instance.IsInTouch())
					{
						liuLiDaoLingView.GetItem(0).SetUIActive(false);
					}
					List<UUIItem> list = new List<UUIItem>
					{
						liuLiDaoLingView.GetItem(1),
						liuLiDaoLingView.GetItem(2),
						liuLiDaoLingView.GetItem(3),
						liuLiDaoLingView.GetItem(4)
					};
					List<UniTask> list2 = new List<UniTask>();
					for (int i = 0; i < list.Count; i++)
					{
						list2.Add(UniTask<LiuLiDaoLingSkillItem>.op_Implicit(liuLiDaoLingView.NewSkillItem(((UActorComponent)list[i]).GetOwner(), i)));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewAllSkillItems_003Ed__5>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewSkillItem_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LiuLiDaoLingSkillItem> _003C_003Et__builder;

		public AActor rootActor;

		public int inputIndex;

		public LiuLiDaoLingView _003C_003E4__this;

		private LiuLiDaoLingSkillItem _003CskillItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LiuLiDaoLingView liuLiDaoLingView = _003C_003E4__this;
			LiuLiDaoLingSkillItem result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CskillItem_003E5__2 = new LiuLiDaoLingSkillItem();
					UniTask val = _003CskillItem_003E5__2.CreateThenShowByActorAsync(rootActor, inputIndex);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewSkillItem_003Ed__6>(ref val2, ref this);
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
				liuLiDaoLingView.SkillItemList.Add(_003CskillItem_003E5__2);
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LiuLiDaoLingView _003C_003E4__this;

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
			LiuLiDaoLingView liuLiDaoLingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = liuLiDaoLingView.NewAllSkillItems();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				liuLiDaoLingView.RefreshAllSkillItems();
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

	private readonly List<LiuLiDaoLingSkillItem> SkillItemList = new List<LiuLiDaoLingSkillItem>();

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickReset));
		num++;
		span2[num] = (6, new Action(OnClickClose));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewAllSkillItems_003Ed__5))]
	public UniTask NewAllSkillItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllSkillItems_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllSkillItems_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewSkillItem_003Ed__6))]
	private UniTask<LiuLiDaoLingSkillItem> NewSkillItem(AActor rootActor, int inputIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewSkillItem_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<LiuLiDaoLingSkillItem>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputIndex = inputIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewSkillItem_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllSkillItems()
	{
		SkillItemList[0].RefreshByMoveType(0, EInputAxis.MoveRight, -1f, OnPressItem);
		SkillItemList[1].RefreshByMoveType(1, EInputAxis.MoveRight, 1f, OnPressItem);
		SkillItemList[2].RefreshByMoveType(2, EInputAxis.MoveForward, 1f, OnPressItem);
		SkillItemList[3].RefreshByMoveType(3, EInputAxis.MoveForward, -1f, OnPressItem);
	}

	private void OnPressItem(int index)
	{
		for (int i = 0; i < SkillItemList.Count; i++)
		{
			if (i != index)
			{
				SkillItemList[i].Press(isPress: false);
			}
		}
	}

	protected override void OnAddEventListener()
	{
		InputDistributeController.Instance.BindActions(new List<string> { "UI方向上", "UI方向下", "UI方向左", "UI方向右" }, OnInputAction);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
	}

	protected override void OnRemoveEventListener()
	{
		ClearPress();
		InputDistributeController.Instance.UnBindActions(new List<string> { "UI方向上", "UI方向下", "UI方向左", "UI方向右" }, OnInputAction);
		EventSystem.Instance.Remove<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
	}

	protected override void OnBeforeDestroy()
	{
		foreach (LiuLiDaoLingSkillItem skillItem in SkillItemList)
		{
			skillItem.Destroy();
		}
		SkillItemList.Clear();
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification _)
	{
		if (Info.Instance.IsInGamepad())
		{
			bool isPress = actionType == InputDistributeDefine.EActionType.Press;
			switch (actionName)
			{
			case "UI方向左":
				SkillItemList[0].Press(isPress);
				break;
			case "UI方向右":
				SkillItemList[1].Press(isPress);
				break;
			case "UI方向上":
				SkillItemList[2].Press(isPress);
				break;
			case "UI方向下":
				SkillItemList[3].Press(isPress);
				break;
			}
		}
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)last == 2)
		{
			ClearPress();
		}
	}

	private void ClearPress()
	{
		foreach (LiuLiDaoLingSkillItem skillItem in SkillItemList)
		{
			skillItem.Press(isPress: false);
		}
	}

	private void OnClickReset()
	{
		EventSystem.Instance.Emit(EEventName.ChallengeAgain, "重新挑战");
	}

	private void OnClickClose()
	{
		EventSystem.Instance.Emit(EEventName.ChallengeAgain, "玩法放弃");
	}

	protected override void OnTick(float delta)
	{
		foreach (LiuLiDaoLingSkillItem skillItem in SkillItemList)
		{
			skillItem.Tick(delta);
		}
	}
}
