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

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressMengZhouView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		CaptionItem,
		PnlDarkBg,
		PnlLightBg,
		PnlDarkContent,
		PnlLightContent,
		DarkChapter1,
		DarkChapter2,
		DarkChapter3,
		DarkChapter4,
		BtnMedalDark,
		LightChapter1,
		LightChapter2,
		LightChapter3,
		LightChapter4,
		BtnMedalLight,
		TxtTitleLight,
		TxtContentLight,
		TxtTitleDark,
		TxtContentDark,
		PnlLightRedDot,
		PnlDarkRedDot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainLineProgressMengZhouView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressMengZhouView mainLineProgressMengZhouView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = mainLineProgressMengZhouView.GetItem(0);
					if (((item != null) ? ((UActorComponent)item).GetOwner() : null) != null)
					{
						mainLineProgressMengZhouView.CaptionItem = new PopupCaptionItem(item);
						mainLineProgressMengZhouView.CaptionItem.SetCloseCallBack(mainLineProgressMengZhouView.OnCloseBtnClick);
						mainLineProgressMengZhouView.CaptionItem.SetHelpBtnActive(state: false);
					}
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < mainLineProgressMengZhouView.DarkChapterComponents.Length; i++)
					{
						MainLineProgressMengZhouChapterItem mainLineProgressMengZhouChapterItem = ((i == mainLineProgressMengZhouView.DarkChapterComponents.Length - 1) ? ((MainLineProgressMengZhouChapterItem)new MainLineProgressMengZhouDarkCatItem()) : ((MainLineProgressMengZhouChapterItem)new MainLineProgressMengZhouDarkItem()));
						mainLineProgressMengZhouView.DarkChapterItems.Add(mainLineProgressMengZhouChapterItem);
						list.Add(mainLineProgressMengZhouChapterItem.CreateThenShowByActorAsync(((UActorComponent)mainLineProgressMengZhouView.GetItem((int)mainLineProgressMengZhouView.DarkChapterComponents[i])).GetOwner()));
					}
					for (int j = 0; j < mainLineProgressMengZhouView.LightChapterComponents.Length; j++)
					{
						MainLineProgressMengZhouChapterItem mainLineProgressMengZhouChapterItem2 = ((j == mainLineProgressMengZhouView.LightChapterComponents.Length - 1) ? ((MainLineProgressMengZhouChapterItem)new MainLineProgressMengZhouLightCatItem()) : ((MainLineProgressMengZhouChapterItem)new MainLineProgressMengZhouLightItem()));
						mainLineProgressMengZhouView.LightChapterItems.Add(mainLineProgressMengZhouChapterItem2);
						list.Add(mainLineProgressMengZhouChapterItem2.CreateThenShowByActorAsync(((UActorComponent)mainLineProgressMengZhouView.GetItem((int)mainLineProgressMengZhouView.LightChapterComponents[j])).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainLineProgressMengZhouView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressMengZhouView mainLineProgressMengZhouView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0094;
				}
				if (mainLineProgressMengZhouView.PlaySwitch)
				{
					mainLineProgressMengZhouView.PlaySwitch = false;
					UniTask val2 = mainLineProgressMengZhouView.UiViewSequence.PlaySequenceAsyncNoStopRunning("Transform", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0094;
				}
				goto end_IL_000e;
				IL_0094:
				val.GetResult();
				UUIItem? item = mainLineProgressMengZhouView.GetItem(1);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUIItem? item2 = mainLineProgressMengZhouView.GetItem(3);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				end_IL_000e:;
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

	private readonly EComponents[] DarkChapterComponents = new EComponents[4]
	{
		EComponents.DarkChapter1,
		EComponents.DarkChapter2,
		EComponents.DarkChapter3,
		EComponents.DarkChapter4
	};

	private readonly EComponents[] LightChapterComponents = new EComponents[4]
	{
		EComponents.LightChapter1,
		EComponents.LightChapter2,
		EComponents.LightChapter3,
		EComponents.LightChapter4
	};

	private readonly List<MainLineProgressMengZhouChapterItem> DarkChapterItems = new List<MainLineProgressMengZhouChapterItem>();

	private readonly List<MainLineProgressMengZhouChapterItem> LightChapterItems = new List<MainLineProgressMengZhouChapterItem>();

	private PopupCaptionItem? CaptionItem;

	private int RegionId;

	private bool PlaySwitch;

	protected override void OnRegisterComponent()
	{
		int num = 21;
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
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickMedal));
		num++;
		span2[num] = (14, new Action(OnClickMedal));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		bool flag = PlaySwitch || !MainLineProgressModel.Instance.IsBadgeUnlocked(RegionId);
		AudioSystem.Instance.PostEvent(flag ? "play_ui_travelogue_d_start" : "play_ui_travelogue_l_start");
		MainLineProgressController.Instance.RefreshRegionMusicState(RegionId, "mengzhou_incomplete", "mengzhou_complete");
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__12))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		if (RegionId > 0)
		{
			MainLineProgressController.Instance.MarkRegionBadgeSwitchPlayed(RegionId);
		}
	}

	private void RefreshView()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		int regionId = ((OpenParam is int num) ? num : 0);
		Nullable regionById = MainLineProgressConfig.Instance.GetRegionById(regionId);
		RegionId = regionId;
		if (!regionById.HasValue)
		{
			return;
		}
		PopupCaptionItem? captionItem = CaptionItem;
		MainLineRegion value;
		if (captionItem != null)
		{
			value = regionById.Value;
			captionItem.SetTitleLocalText(value.RegionName);
		}
		MainLineProgressModel instance = MainLineProgressModel.Instance;
		bool flag = instance.IsBadgeUnlocked(regionId);
		PlaySwitch = instance.NeedPlayRegionBadgeSwitch(regionId);
		string textStringId;
		if (flag)
		{
			textStringId = "TraveLogue_10001_text";
		}
		else
		{
			value = regionById.Value;
			if (value.IsFinalRegion)
			{
				value = regionById.Value;
				if (value.BadgeChapterIdsLength != 0)
				{
					textStringId = "TraveLogue_10003_text";
					goto IL_00bb;
				}
			}
			textStringId = "TraveLogue_10002_text";
		}
		goto IL_00bb;
		IL_00bb:
		value = regionById.Value;
		string text;
		if (!value.IsFinalRegion)
		{
			value = regionById.Value;
			text = value.NotFinalBadgeHint;
		}
		else
		{
			value = regionById.Value;
			text = value.FinalBadgeHint;
		}
		string textStringId2 = text;
		LguiUtil.Instance.SetLocalTextNew(GetText(15), textStringId);
		LguiUtil.Instance.SetLocalTextNew(GetText(17), textStringId);
		LguiUtil.Instance.SetLocalTextNew(GetText(16), textStringId2);
		LguiUtil.Instance.SetLocalTextNew(GetText(18), textStringId2);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!flag || PlaySwitch);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(!flag || PlaySwitch);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(4);
		if (item4 != null)
		{
			item4.SetUIActive(flag);
		}
		UUIItem? item5 = GetItem(19);
		if (item5 != null)
		{
			item5.SetUIActive(instance.HasRegionBadgeRedDot(regionId));
		}
		UUIItem? item6 = GetItem(20);
		if (item6 != null)
		{
			item6.SetUIActive(false);
		}
		if (!flag || PlaySwitch)
		{
			RefreshChapters(DarkChapterComponents, DarkChapterItems, regionId);
		}
		if (flag)
		{
			RefreshChapters(LightChapterComponents, LightChapterItems, regionId);
		}
	}

	private void RefreshChapters(EComponents[] components, List<MainLineProgressMengZhouChapterItem> items, int regionId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		MainLineProgressModel instance = MainLineProgressModel.Instance;
		IReadOnlyList<MainLineQuest> chaptersByRegionId = MainLineProgressConfig.Instance.GetChaptersByRegionId(regionId);
		for (int i = 0; i < items.Count; i++)
		{
			bool flag = i < chaptersByRegionId.Count;
			UUIItem? item = GetItem((int)components[i]);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			if (flag)
			{
				MainLineQuest val = chaptersByRegionId[i];
				(int, int) chapterProgress = instance.GetChapterProgress(val.Id);
				items[i].Refresh(new MainLineProgressChapterItemData
				{
					ChapterId = val.Id,
					IsCompleted = instance.IsMainChapterFinished(val.Id),
					Title = val.Title,
					Finished = chapterProgress.Item1.ToString(),
					Total = chapterProgress.Item2.ToString()
				});
			}
		}
	}

	private void OnClickMedal()
	{
		if (RegionId > 0)
		{
			MainLineProgressController.Instance.LogReportBadgeClick(RegionId);
			MainLineProgressController.Instance.OpenMedalView(RegionId);
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
