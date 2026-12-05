using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisSelectLevelView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TetrisSelectLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisSelectLevelView tetrisSelectLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					tetrisSelectLevelView.LevelScroll = new GenericLayout<TetrisSelectLevelItemGrid, TetrisSelectGroupData>((UUILayoutBase)(object)tetrisSelectLevelView.GetHorizontalLayout(2), tetrisSelectLevelView.UpdateItem);
					UniTask val = tetrisSelectLevelView.LevelScroll.RefreshByDataAsync(ActivityTetrisController.Instance.GetAllLevelSelectData());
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

	private const int ANIM_ENDCOUNT = 15;

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<TetrisSelectLevelItemGrid, TetrisSelectGroupData> LevelScroll;

	public int ExecuteCount = 1;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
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
		CaptionItem = new PopupCaptionItem(GetItem(0));
		ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
		if (tetrisData != null)
		{
			CaptionItem.SetTitleLocalText(tetrisData.GetTitleTextId());
		}
		else
		{
			CaptionItem.SetTitle(ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_3394563466_Text", (string)null) ?? "");
		}
		CaptionItem.SetHelpBtnActive(state: true);
		CaptionItem.SetCloseCallBack(OnClickedCloseButton);
		CaptionItem.SetHelpCallBack(OnClickHelpBtn);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
	}

	protected override void OnBeforeShow()
	{
		LevelScroll.RefreshByData(ActivityTetrisController.Instance.GetAllLevelSelectData());
		RefreshScrollPercentage();
	}

	private void RefreshScrollPercentage()
	{
		ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
		if (tetrisData == null)
		{
			return;
		}
		List<TetrisSelectGroupData> allLevelSelectData = ActivityTetrisController.Instance.GetAllLevelSelectData();
		if (allLevelSelectData == null || allLevelSelectData.Count == 0)
		{
			return;
		}
		int targetIndex = 0;
		bool flag = false;
		for (int i = 0; i < allLevelSelectData.Count; i++)
		{
			int challengeId = allLevelSelectData[i].ChallengeIds[0];
			if (tetrisData.CheckChallengeIsOpen(challengeId) && tetrisData.CheckPreChallengeComplete(challengeId) && !tetrisData.CheckChallengeComplete(challengeId))
			{
				targetIndex = i;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			for (int j = 0; j < allLevelSelectData.Count; j++)
			{
				TetrisSelectGroupData tetrisSelectGroupData = allLevelSelectData[j];
				if (tetrisSelectGroupData.ChallengeIds.Count > 1)
				{
					int challengeId2 = tetrisSelectGroupData.ChallengeIds[1];
					if (tetrisData.CheckChallengeIsOpen(challengeId2) && tetrisData.CheckPreChallengeComplete(challengeId2) && !tetrisData.CheckChallengeComplete(challengeId2))
					{
						targetIndex = j;
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag)
		{
			for (int num = allLevelSelectData.Count - 1; num >= 0; num--)
			{
				int challengeId3 = allLevelSelectData[num].ChallengeIds[0];
				if (tetrisData.CheckChallengeIsOpen(challengeId3) && tetrisData.CheckPreChallengeComplete(challengeId3))
				{
					targetIndex = num;
					break;
				}
			}
		}
		float percentage = (float)targetIndex / (float)allLevelSelectData.Count;
		UUIScrollViewWithScrollbarComponent scrollItem;
		if (!float.IsNaN(percentage) && allLevelSelectData.Count > 1)
		{
			scrollItem = GetScrollViewWithScrollbar(1);
			((ULGUIBehaviour)scrollItem).OnLateUpdate.Bind((Action<float>)callBack);
		}
		void callBack(float _)
		{
			if (ExecuteCount == 15)
			{
				float num2 = 1f - percentage;
				if (num2 > 0.5f)
				{
					((UUIScrollViewComponent)scrollItem).SetScrollProgress(num2);
				}
				else
				{
					((UUIScrollViewComponent)scrollItem).SetScrollProgress(num2 - 0.25f);
				}
				((FScriptDelegate)((ULGUIBehaviour)scrollItem).OnLateUpdate).Unbind();
				TetrisSelectLevelItemGrid layoutItemByIndex = LevelScroll.GetLayoutItemByIndex(targetIndex);
				if (layoutItemByIndex == null)
				{
					return;
				}
				ExecuteCount = 5;
				if (Info.Instance.IsInGamepad())
				{
					UiNavigationNewController.Instance.SetNavigationFocusForView(layoutItemByIndex.GetGridItem(), checkDirty: true);
				}
			}
			ExecuteCount++;
		}
	}

	private TetrisSelectLevelItemGrid UpdateItem()
	{
		return new TetrisSelectLevelItemGrid();
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		if (closeActivities.Contains(ActivityTetrisController.Instance.ActivityId))
		{
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		}
	}

	private void OnClickedCloseButton()
	{
		UiManager.Instance.CloseView(EUiViewName.TetrisSelectLevelView);
	}

	private void OnClickHelpBtn()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
		if (tetrisData != null)
		{
			Nullable localConfig = tetrisData.LocalConfig;
			if (localConfig.HasValue)
			{
				Activity valueOrDefault = localConfig.GetValueOrDefault();
				HelpController.Instance.OpenHelpById(valueOrDefault.HelpId);
			}
		}
	}
}
