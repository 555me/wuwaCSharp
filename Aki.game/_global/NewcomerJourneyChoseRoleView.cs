using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class NewcomerJourneyChoseRoleView : UiViewBase
{
	private class EComponentDefine
	{
		public const int TitleText = 0;

		public const int SubTitleText = 1;

		public const int ScrollView = 2;

		public const int RoleItem = 3;

		public const int RoleNameText = 4;

		public const int ConfirmBtn = 5;

		public const int SelectText = 6;

		public const int TipsText = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewcomerJourneyChoseRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewcomerJourneyChoseRoleView newcomerJourneyChoseRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					newcomerJourneyChoseRoleView.CurSelectedItem = new SmallItemGrid();
					UniTask val = newcomerJourneyChoseRoleView.CurSelectedItem.CreateThenShowByActorAsync(((UActorComponent)newcomerJourneyChoseRoleView.GetItem(3)).GetOwner());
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
				newcomerJourneyChoseRoleView.SelectionScrollView = new GenericScrollViewNew<NewcomerJourneyRoleSelectItem, int>(newcomerJourneyChoseRoleView.GetScrollViewWithScrollbar(2), newcomerJourneyChoseRoleView.CreateSelectionItem);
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

	private int RoleId;

	private GenericScrollViewNew<NewcomerJourneyRoleSelectItem, int>? SelectionScrollView;

	private SmallItemGrid? CurSelectedItem;

	public NewcomerJourneyChoseRoleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickConfirmBtn));
		BtnBindInfo = list2;
	}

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

	protected override void OnStart()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		ActivityNewcomerJourneyData newcomerJourneyData = ActivityNewcomerJourneyController.Instance.GetNewcomerJourneyData();
		Nullable chapterById = ActivityNewcomerJourneyConfig.Instance.GetChapterById(newcomerJourneyData.ChooseRoleChapterId);
		AdventureTaskChapterV2 value = chapterById.Value;
		List<int> list = new List<int>(value.GetRolesArray());
		SelectionScrollView?.RefreshByData(list, () =>
		{
			int num = 0;
			SelectionScrollView.GetGenericLayout().SelectGridProxy(num);
			OnItemSelect(list[num]);
			RoleId = list[num];
		});
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "NewPlayer_Adventure_005");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "NewPlayer_Adventure_006");
		GetItem(7).SetUIActive(false);
	}

	private void OnClickConfirmBtn()
	{
		ActivityNewcomerJourneyData newcomerJourneyData = ActivityNewcomerJourneyController.Instance.GetNewcomerJourneyData();
		if (newcomerJourneyData.GetCanGetCharacter())
		{
			ActivityNewcomerJourneyController.Instance.GetSelectRole(newcomerJourneyData.Id, newcomerJourneyData.ChooseRoleChapterId, RoleId);
		}
		CloseMe();
	}

	private NewcomerJourneyRoleSelectItem CreateSelectionItem()
	{
		return new NewcomerJourneyRoleSelectItem
		{
			ToggleCallBack = SelectItemByIndex,
			CanToggleChange = CanToggleChange,
			OpenCallBack = AfterOpenRoleView
		};
	}

	private void AfterOpenRoleView()
	{
		CloseMe();
	}

	private void SelectItemByIndex(int gridIndex, int roleId)
	{
		SelectionScrollView?.GetGenericLayout()?.SelectGridProxy(gridIndex);
		OnItemSelect(roleId);
		RoleId = roleId;
	}

	private bool CanToggleChange(int gridIndex)
	{
		return gridIndex != SelectionScrollView?.GetGenericLayout()?.GetSelectedGridIndex();
	}

	private void OnItemSelect(int roleId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		RoleInfo value = roleConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
		CharacterSmallItemGrid parameters = new CharacterSmallItemGrid
		{
			Data = null,
			ItemConfigId = roleId
		};
		CurSelectedItem?.Apply(parameters);
	}
}
