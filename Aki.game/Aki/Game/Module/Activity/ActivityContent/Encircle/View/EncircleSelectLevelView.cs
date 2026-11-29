using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle.View;

public class EncircleSelectLevelView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EncircleSelectLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EncircleSelectLevelView encircleSelectLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					encircleSelectLevelView.CaptionItem = new PopupCaptionItem(encircleSelectLevelView.GetItem(0));
					encircleSelectLevelView.CaptionItem.SetTitle(ConfigMultiTextLang.GetLocalTextNew("Activity_107900002_Title", (string)null) ?? "");
					encircleSelectLevelView.CaptionItem.SetHelpBtnActive(state: true);
					encircleSelectLevelView.CaptionItem.SetCloseCallBack(encircleSelectLevelView.OnClickedCloseButton);
					encircleSelectLevelView.CaptionItem.SetHelpCallBack(encircleSelectLevelView.OnClickHelpBtn);
					int num2 = 8;
					List<UniTask> list = new List<UniTask>();
					int num3 = 0;
					for (int i = 2; i <= num2; i++)
					{
						EncircleSelectLevelItemGrid encircleSelectLevelItemGrid = new EncircleSelectLevelItemGrid();
						encircleSelectLevelItemGrid.SetIndex(num3);
						UUIItem item = encircleSelectLevelView.GetItem(i);
						list.Add(encircleSelectLevelItemGrid.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
						num3++;
						encircleSelectLevelView.SelectItemList.Add(encircleSelectLevelItemGrid);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				encircleSelectLevelView.RefreshScrollPercentage();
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

	private PopupCaptionItem? CaptionItem;

	private readonly List<EncircleSelectLevelItemGrid> SelectItemList = new List<EncircleSelectLevelItemGrid>();

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	public void RefreshView()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		List<IEncircleSelectLevelData> list = new List<IEncircleSelectLevelData>();
		int activityId = ActivityEncircleController.Instance.ActivityId;
		foreach (EncircleChallengeGroup encircleGroup in ActivityEncircleConfig.Instance.GetEncircleGroups(activityId))
		{
			EncircleChallengeGroup current = encircleGroup;
			EncircleSelectLevelData item = new EncircleSelectLevelData
			{
				GroupId = current.Id
			};
			list.Add(item);
		}
		int count = list.Count;
		int count2 = SelectItemList.Count;
		for (int i = 0; i < count2; i++)
		{
			if (i < count)
			{
				SelectItemList[i].RefreshView(list[i]);
				SelectItemList[i].SetUiActive(visibility: true);
			}
			else
			{
				SelectItemList[i].SetUiActive(visibility: false);
			}
		}
	}

	private void RefreshScrollPercentage()
	{
		ActivityEncircleData encircleData = ActivityEncircleController.Instance.GetEncircleData();
		if (encircleData == null)
		{
			return;
		}
		int activityId = ActivityEncircleController.Instance.ActivityId;
		IReadOnlyList<EncircleChallengeGroup> encircleGroups = ActivityEncircleConfig.Instance.GetEncircleGroups(activityId);
		int currentGroupId = encircleData.GetCurrentGroup();
		if (currentGroupId == 0 || encircleGroups == null)
		{
			return;
		}
		UUIScrollViewWithScrollbarComponent scrollItem = GetScrollViewWithScrollbar(1);
		float percentage = (float)currentGroupId / (float)encircleGroups.Count;
		if (!(percentage < 0f))
		{
			((ULGUIBehaviour)scrollItem).OnLateUpdate.Bind((Action<float>)((float _) =>
			{
				int name = 2 + currentGroupId - 1;
				UUIItem item = GetItem(name);
				((UUIScrollViewComponent)scrollItem).SetScrollProgress(1f - percentage + 0.15f);
				((FScriptDelegate)((ULGUIBehaviour)scrollItem).OnLateUpdate).Unbind();
				UiNavigationNewController.Instance.SetNavigationFocusForView(item, checkDirty: true);
			}));
		}
	}

	private void OnClickedCloseButton()
	{
		CloseMe();
	}

	private void OnClickHelpBtn()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ActivityEncircleData encircleData = ActivityEncircleController.Instance.GetEncircleData();
		if (encircleData != null)
		{
			HelpController instance = HelpController.Instance;
			Activity value = encircleData.LocalConfig.Value;
			instance.OpenHelpById(value.HelpId);
		}
	}
}
