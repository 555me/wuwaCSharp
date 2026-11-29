using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Sheriff;

public class SheriffCriminalPanel : WorldMapSecondaryUi
{
	private static class EComponent
	{
		public const int Loop = 0;

		public const int LoopItem = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SheriffCriminalPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SheriffCriminalPanel sheriffCriminalPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0093;
				}
				sheriffCriminalPanel.InitScroll();
				if (sheriffCriminalPanel.UiBgItem != null)
				{
					UniTask val2 = sheriffCriminalPanel.UiBgItem.CreateByResourceIdAsync("UiView_SkyEyeMapMain", sheriffCriminalPanel.ParentUiItem, sheriffCriminalPanel.UsePool);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0093;
				}
				goto end_IL_000e;
				IL_0093:
				val.GetResult();
				UActorComponent componentByClass = sheriffCriminalPanel.GetOriginalActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				UUIItem item = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
				sheriffCriminalPanel.UiBgItem.AttachItem(item, sheriffCriminalPanel.GetRootItem());
				sheriffCriminalPanel.UiBgItem.SetPopupViewBase();
				sheriffCriminalPanel.UiBgItem.OverrideBackBtnCallBack(sheriffCriminalPanel.Close);
				string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_IconMapMonster");
				(sheriffCriminalPanel.UiBgItem as SheriffPopupRightItem)?.SetTitleIcon(resourcePath);
				(int, int) anomalyProgress = SheriffModel.Instance.GetAnomalyProgress();
				string titleText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("FunctionMap_Content_1", (string)null), new string[2]
				{
					anomalyProgress.Item1.ToString(),
					anomalyProgress.Item2.ToString()
				});
				(sheriffCriminalPanel.UiBgItem as SheriffPopupRightItem)?.SetTitleText(titleText);
				sheriffCriminalPanel.AddChild(sheriffCriminalPanel.UiBgItem);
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

	private LoopScrollView<SheriffCriminalListItem, SheriffCriminalInfo>? LoopScroll;

	public override string GetResourceId()
	{
		return "UiItem_SkyEyeMapNpcPopup";
	}

	protected override SheriffPopupRightItem GetPopupRightItem()
	{
		return new SheriffPopupRightItem();
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitScroll()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		LoopScroll = new LoopScrollView<SheriffCriminalListItem, SheriffCriminalInfo>(GetLoopScrollViewComponent(0), (AUIBaseActor)((UActorComponent)GetItem(1)).GetOwner(), CreateGrid);
	}

	private SheriffCriminalListItem CreateGrid()
	{
		return new SheriffCriminalListItem
		{
			ClickCallBack = OnClickCriminal
		};
	}

	private void OnClickCriminal(SheriffCriminalInfo data)
	{
		SheriffAnomalyInfo anomalyInfo = SheriffModel.Instance.GetAnomalyInfo(data.AnomalyId);
		if (anomalyInfo == null)
		{
			return;
		}
		if (anomalyInfo.State == ESheriffAnomalyState.Lock)
		{
			SheriffController.Instance.OpenAnomalyConditionView(data.AnomalyId);
			return;
		}
		CloseWithCallBack(() =>
		{
			EventSystem.Instance.Emit(EEventName.WorldMapNavigate, new NavigateMark
			{
				MarkId = anomalyInfo.MarkId,
				MarkType = EMarkType.SheriffAnomaly,
				Focal = true
			});
		});
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length != 0)
		{
			int zoneId = (int)param[0];
			List<SheriffCriminalInfo> criminalList = SheriffModel.Instance.GetCriminalList(zoneId);
			criminalList.Sort(CompareCriminal);
			LoopScroll?.RefreshByData(criminalList);
		}
	}

	private int CompareCriminal(SheriffCriminalInfo a, SheriffCriminalInfo b)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		SheriffAnomalyInfo anomalyInfo = SheriffModel.Instance.GetAnomalyInfo(a.AnomalyId);
		SheriffAnomalyInfo anomalyInfo2 = SheriffModel.Instance.GetAnomalyInfo(b.AnomalyId);
		int sortGroup = GetSortGroup(anomalyInfo?.State);
		int sortGroup2 = GetSortGroup(anomalyInfo2?.State);
		if (sortGroup != sortGroup2)
		{
			return sortGroup - sortGroup2;
		}
		if (sortGroup == 0 && anomalyInfo != null && anomalyInfo2 != null && anomalyInfo.Progress != anomalyInfo2.Progress)
		{
			return anomalyInfo2.Progress - anomalyInfo.Progress;
		}
		Nullable criminalConfigById = SheriffConfig.Instance.GetCriminalConfigById(a.CriminalId);
		int num;
		SheriffCriminal valueOrDefault;
		if (!criminalConfigById.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = criminalConfigById.GetValueOrDefault();
			num = valueOrDefault.Priority;
		}
		int num2 = num;
		criminalConfigById = SheriffConfig.Instance.GetCriminalConfigById(b.CriminalId);
		int num3;
		if (!criminalConfigById.HasValue)
		{
			num3 = 0;
		}
		else
		{
			valueOrDefault = criminalConfigById.GetValueOrDefault();
			num3 = valueOrDefault.Priority;
		}
		return num3 - num2;
	}

	private int GetSortGroup(ESheriffAnomalyState? state)
	{
		return state switch
		{
			ESheriffAnomalyState.UnOpened => 0, 
			ESheriffAnomalyState.Opened => 0, 
			ESheriffAnomalyState.UnActivated => 1, 
			ESheriffAnomalyState.Lock => 2, 
			ESheriffAnomalyState.Completed => 3, 
			_ => 4, 
		};
	}
}
