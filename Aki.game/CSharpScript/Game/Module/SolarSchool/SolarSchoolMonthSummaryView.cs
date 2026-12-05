using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMonthSummaryView(UiViewInfo viewInfo) : SolarSchoolHideHudViewBase(viewInfo)
{
	private class EComponents
	{
		public const int AttrItem = 0;

		public const int PnlAttrItem = 1;

		public const int PnlStatisticsItem = 2;

		public const int Layout = 3;

		public const int LayoutItem = 4;

		public const int SaveBtn = 5;

		public const int NextBtn = 6;

		public const int TipsText = 7;

		public const int ContentItem = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolMonthSummaryView _003C_003E4__this;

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
			SolarSchoolMonthSummaryView solarSchoolMonthSummaryView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolMonthSummaryView.AttributePanel = new SolarSchoolSummaryAttributePanel();
					UniTask val = solarSchoolMonthSummaryView.AttributePanel.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMonthSummaryView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				solarSchoolMonthSummaryView.Layout = new GenericLayout<SolarSchoolMonthSummaryItem, SolarSchoolMonthSummaryData>((UUILayoutBase)(object)solarSchoolMonthSummaryView.GetVerticalLayout(3), solarSchoolMonthSummaryView.InitItem);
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
	private struct _003CPlayAttributePanelShowAnim_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolMonthSummaryView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolMonthSummaryView solarSchoolMonthSummaryView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = solarSchoolMonthSummaryView.AttributePanel.PlayShowAnim();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAttributePanelShowAnim_003Ed__17>(ref val2, ref this);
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
				solarSchoolMonthSummaryView.PlaySequence("Start01");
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

	private SolarSchoolSummaryAttributePanel? AttributePanel;

	private GenericLayout<SolarSchoolMonthSummaryItem, SolarSchoolMonthSummaryData>? Layout;

	private Action? CloseCallback;

	private readonly int StatisticsShowAttrStartIndex = 5;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(NextBtnClick));
		BtnBindInfo = list2;
	}

	private void NextBtnClick()
	{
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitAttributePanel()
	{
		List<(ESolarSchoolSecondAttr, int)> list = new List<(ESolarSchoolSecondAttr, int)>();
		SolarSchoolSummaryData monthSummaryData = SolarSchoolGamePlayModel.Instance.SummaryRecordData.MonthSummaryData;
		ESolarSchoolSecondAttr[] attrsShowList = SolarSchoolDefine.AttrsShowList;
		foreach (ESolarSchoolSecondAttr eSolarSchoolSecondAttr in attrsShowList)
		{
			int attrChange = monthSummaryData.GetAttrChange(eSolarSchoolSecondAttr);
			list.Add((eSolarSchoolSecondAttr, attrChange));
		}
		AttributePanel?.SetAttrChangeTuples(list);
		float[] currentAttr = new float[SolarSchoolDefine.AttrsShowList.Length];
		AttributePanel.SetCurrentAttr(currentAttr);
		AttributePanel.SetAttrItemsTextVisible(isVisible: false);
	}

	private SolarSchoolMonthSummaryItem InitItem()
	{
		return new SolarSchoolMonthSummaryItem();
	}

	protected override void OnStart()
	{
		CloseCallback = OpenParam as Action;
		RefreshStatisticsView();
		SetButtonUiActive(5, value: false);
		InitAttributePanel();
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PlayAttributePanelShowAnim());
	}

	private void RefreshStatisticsView()
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		List<SolarSchoolMonthSummaryData> list = new List<SolarSchoolMonthSummaryData>();
		SolarSchoolSummaryData monthSummaryData = SolarSchoolGamePlayModel.Instance.SummaryRecordData.MonthSummaryData;
		for (int i = 0; i < SolarSchoolDefine.SummaryAttrs.Length; i++)
		{
			ESolarSchoolSecondAttr eSolarSchoolSecondAttr = SolarSchoolDefine.SummaryAttrs[i];
			int attrChange = monthSummaryData.GetAttrChange(eSolarSchoolSecondAttr);
			if (i >= StatisticsShowAttrStartIndex && attrChange != 0)
			{
				SolarSchoolMonthSummaryData item = new SolarSchoolMonthSummaryData
				{
					Attr = eSolarSchoolSecondAttr,
					Value = attrChange
				};
				list.Add(item);
			}
			num += attrChange;
		}
		if (monthSummaryData.CompletedNoticeCount > 0)
		{
			SolarSchoolMonthSummaryData item2 = new SolarSchoolMonthSummaryData
			{
				Value = monthSummaryData.CompletedNoticeCount,
				IsNotice = true
			};
			list.Add(item2);
		}
		Layout?.RefreshByData(list);
		Nullable val = FindMonthTipsSpan(num);
		if (val.HasValue)
		{
			string spanParam = GetSpanParam(val.Value, "TextId");
			LguiUtil.Instance.TrySetLocalTextNew(GetText(7), spanParam);
		}
	}

	private string GetSpanParam(SolarSchoolSpan span, string key)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < span.ModifierParamsLength; i++)
		{
			Nullable val = span.ModifierParams(i);
			if (val.HasValue)
			{
				DicStringString value = val.Value;
				if (value.Key == key)
				{
					value = val.Value;
					return value.Value;
				}
			}
		}
		return "";
	}

	private bool IsValueInTipsSpan(SolarSchoolSpan span, int value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!int.TryParse(GetSpanParam(span, "MinValue"), out var result) || !int.TryParse(GetSpanParam(span, "MaxValue"), out var result2))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 月度评语区间缺少 MinValue/MaxValue 参数，检查 SolarSchoolSpan 的 ModifierParams", new ReadOnlySpan<(string, object)>(("spanId", (object)span.Id)));
			return false;
		}
		if (value >= result)
		{
			return value <= result2;
		}
		return false;
	}

	private Nullable FindMonthTipsSpan(int value)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolSpan> spanList = SolarSchoolConfig.Instance.GetSpanList(SolarSchoolGamePlayModel.Instance.ActivityId);
		if (spanList == null)
		{
			return null;
		}
		Nullable result = null;
		foreach (SolarSchoolSpan item in spanList)
		{
			SolarSchoolSpan current = item;
			if (current.ModifierType != "MoonSummaryTips" || !IsValueInTipsSpan(current, value))
			{
				continue;
			}
			if (result.HasValue)
			{
				int priority = current.Priority;
				SolarSchoolSpan value2 = result.Value;
				if (priority <= value2.Priority)
				{
					continue;
				}
			}
			result = current;
		}
		return result;
	}

	[AsyncStateMachine(typeof(_003CPlayAttributePanelShowAnim_003Ed__17))]
	private UniTask PlayAttributePanelShowAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAttributePanelShowAnim_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAttributePanelShowAnim_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		CloseCallback?.Invoke();
		CloseCallback = null;
	}
}
