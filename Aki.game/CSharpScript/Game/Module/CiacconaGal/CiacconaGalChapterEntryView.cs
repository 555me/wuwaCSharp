using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalChapterEntryView : UiViewBase
{
	private class EComponentDefine
	{
		public const int ItemCaption = 0;

		public const int LayoutChapter = 1;

		public const int ItemChapter = 2;

		public const int ItemEndingReward = 3;

		public const int ItemProgressReward = 4;

		public const int TextTitle = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalChapterEntryView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalChapterEntryView CS_0024_003C_003E8__locals26 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals26.Caption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals26.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals26.CloseMe();
					});
					CS_0024_003C_003E8__locals26.CiacconaTitleItem = new CiacconaTitleInspirationItem(CiacconaGalModel.Instance.ActivityData);
					CS_0024_003C_003E8__locals26.CiacconaEndingRewardItem = new CiacconaGalRewardButtonItem();
					CS_0024_003C_003E8__locals26.CiacconaProgressRewardItem = new CiacconaGalRewardButtonItem();
					CS_0024_003C_003E8__locals26.CiacconaProgressRewardItem.SetNeedRemainTime(need: true);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						CS_0024_003C_003E8__locals26.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals26.CiacconaTitleItem.CreateThenShowByResourceIdAsync("PnlTimeInfo", CS_0024_003C_003E8__locals26.Caption.GetToggleRootItem()),
						CS_0024_003C_003E8__locals26.CiacconaEndingRewardItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals26.CiacconaProgressRewardItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(4)).GetOwner())
					});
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
				CS_0024_003C_003E8__locals26.CiacconaEndingRewardItem.SetOnClick(CS_0024_003C_003E8__locals26.OnEndingRewardClick);
				string textId = CiacconaGalTextConfig.GetTextId(1010);
				CS_0024_003C_003E8__locals26.CiacconaEndingRewardItem.SetTitle(textId);
				CS_0024_003C_003E8__locals26.CiacconaProgressRewardItem.SetOnClick(CS_0024_003C_003E8__locals26.OnProgressRewardClick);
				string textId2 = CiacconaGalTextConfig.GetTextId(1009);
				CS_0024_003C_003E8__locals26.CiacconaProgressRewardItem.SetTitle(textId2);
				UUIHorizontalLayout horizontalLayout = CS_0024_003C_003E8__locals26.GetHorizontalLayout(1);
				if (horizontalLayout != null)
				{
					CS_0024_003C_003E8__locals26.LayoutChapter = new GenericLayout<CiacconaGalChapterEntryItem, CiacconaGalChapterSlotData>((UUILayoutBase)(object)horizontalLayout, CS_0024_003C_003E8__locals26.GetChapterEntryItem);
					string textId3 = CiacconaGalTextConfig.GetTextId(1007);
					CS_0024_003C_003E8__locals26.Caption.SetTitleByTextIdAndArgNew(textId3);
					string textId4 = CiacconaGalTextConfig.GetTextId(1008);
					LguiUtil.Instance.SetLocalTextNew(CS_0024_003C_003E8__locals26.GetText(5), textId4);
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

	private PopupCaptionItem Caption;

	private GenericLayout<CiacconaGalChapterEntryItem, CiacconaGalChapterSlotData> LayoutChapter;

	private CiacconaTitleInspirationItem CiacconaTitleItem;

	private CiacconaGalRewardButtonItem CiacconaEndingRewardItem;

	private CiacconaGalRewardButtonItem CiacconaProgressRewardItem;

	private CiacconaGalActivityData Data;

	public CiacconaGalChapterEntryView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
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

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		Data = OpenParam as CiacconaGalActivityData;
		List<CiacconaGalChapterSlotData> list = new List<CiacconaGalChapterSlotData>();
		int[] slotIds = Data.SlotIds;
		foreach (int id in slotIds)
		{
			CiacconaGalChapterSlotData chapterSlotDataById = CiacconaGalModel.Instance.GetChapterSlotDataById(id);
			if (chapterSlotDataById != null)
			{
				list.Add(chapterSlotDataById);
			}
		}
		LayoutChapter.RefreshByData(list);
		CiacconaEndingRewardItem.SetRedDotVisible(CiacconaGalModel.Instance.HasAnyEndingReward());
		(int, int) endingProgress = CiacconaGalModel.Instance.GetEndingProgress();
		CiacconaEndingRewardItem.SetProgressText($"{endingProgress.Item1}/{endingProgress.Item2}");
		CiacconaProgressRewardItem.SetRedDotVisible(CiacconaGalModel.Instance.HasAnyProgressReward());
		CiacconaProgressRewardItem.SetUiActive(CiacconaGalModel.Instance.ActivityData.IsInRewardTime);
		(int, int) progressRewardProgress = CiacconaGalModel.Instance.GetProgressRewardProgress();
		CiacconaProgressRewardItem.SetProgressText($"{progressRewardProgress.Item1}/{progressRewardProgress.Item2}");
	}

	private CiacconaGalChapterEntryItem GetChapterEntryItem()
	{
		return new CiacconaGalChapterEntryItem();
	}

	private void OnEndingRewardClick()
	{
		CiacconaGalController.Instance.OpenEndingView();
	}

	private void OnProgressRewardClick()
	{
		CiacconaGalController.Instance.OpenRewardViewByActivityId(Data.Id);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		UUIItem val = LayoutChapter?.GetGridByDisplayIndex(0);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
