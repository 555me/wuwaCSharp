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

public class MainLineProgressNewUnionView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		CaptionItem,
		Chapter1,
		Chapter2,
		BtnMedal,
		TxtContent,
		TxtTitle,
		TexMedal,
		PnlRedDot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainLineProgressNewUnionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressNewUnionView mainLineProgressNewUnionView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mainLineProgressNewUnionView.CaptionItem = new PopupCaptionItem(mainLineProgressNewUnionView.GetItem(0));
					mainLineProgressNewUnionView.CaptionItem.SetCloseCallBack(mainLineProgressNewUnionView.OnCloseBtnClick);
					mainLineProgressNewUnionView.CaptionItem.SetHelpBtnActive(state: false);
					List<UniTask> list = new List<UniTask>();
					EComponents[] chapterComponents = mainLineProgressNewUnionView.ChapterComponents;
					foreach (EComponents name in chapterComponents)
					{
						MainLineProgressNewUnionChapterItem mainLineProgressNewUnionChapterItem = new MainLineProgressNewUnionChapterItem();
						mainLineProgressNewUnionView.ChapterItems.Add(mainLineProgressNewUnionChapterItem);
						list.Add(mainLineProgressNewUnionChapterItem.CreateThenShowByActorAsync(((UActorComponent)mainLineProgressNewUnionView.GetItem((int)name)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private const string UnlockedMedalTextureId = "T_NewUnionMedalBtnNor";

	private const string LockedMedalTextureId = "T_NewUnionMedalBtnDis";

	private readonly EComponents[] ChapterComponents = new EComponents[2]
	{
		EComponents.Chapter1,
		EComponents.Chapter2
	};

	private readonly List<MainLineProgressNewUnionChapterItem> ChapterItems = new List<MainLineProgressNewUnionChapterItem>();

	private PopupCaptionItem? CaptionItem;

	private int RegionId;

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
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickMedal));
		BtnBindInfo = list2;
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
		AudioSystem.Instance.SetState("music_zhuxian_jindu", "xlb_incomplete", true);
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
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
		string textStringId = text;
		LguiUtil.Instance.SetLocalTextNew(GetText(5), textStringId);
		MainLineProgressModel instance = MainLineProgressModel.Instance;
		string resourceId = (instance.IsBadgeUnlocked(regionId) ? "T_NewUnionMedalBtnNor" : "T_NewUnionMedalBtnDis");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(6));
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(instance.HasRegionBadgeRedDot(regionId));
		}
		string textStringId2;
		if (instance.IsBadgeUnlocked(regionId))
		{
			textStringId2 = "TraveLogue_10001_text";
		}
		else
		{
			value = regionById.Value;
			if (value.IsFinalRegion)
			{
				value = regionById.Value;
				if (value.BadgeChapterIdsLength != 0)
				{
					textStringId2 = "TraveLogue_10003_text";
					goto IL_0152;
				}
			}
			textStringId2 = "TraveLogue_10002_text";
		}
		goto IL_0152;
		IL_0152:
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId2);
		IReadOnlyList<MainLineQuest> chaptersByRegionId = MainLineProgressConfig.Instance.GetChaptersByRegionId(regionId);
		for (int i = 0; i < ChapterItems.Count; i++)
		{
			bool flag = i < chaptersByRegionId.Count;
			UUIItem? item2 = GetItem((int)ChapterComponents[i]);
			if (item2 != null)
			{
				item2.SetUIActive(flag);
			}
			if (flag)
			{
				MainLineQuest val = chaptersByRegionId[i];
				(int, int) chapterProgress = instance.GetChapterProgress(val.Id);
				ChapterItems[i].Refresh(new MainLineProgressChapterItemData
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
			MainLineProgressController.Instance.OpenMedalView(RegionId, needChangeStateColor: false);
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
