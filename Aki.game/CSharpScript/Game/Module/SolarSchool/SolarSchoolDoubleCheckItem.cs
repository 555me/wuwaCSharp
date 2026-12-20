using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ActivityCondition;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolDoubleCheckItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnConfirm = 0;

		public const int PnlTips = 1;

		public const int TxtTips = 2;

		public const int TxtTakeup = 3;

		public const int FatigueItem = 4;

		public const int PnlAttribute = 5;

		public const int SvDefault = 6;

		public const int PnlItem = 7;

		public const int PnlDescri = 8;

		public const int TxtDescri = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolDoubleCheckItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolDoubleCheckItem solarSchoolDoubleCheckItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolDoubleCheckItem.FatigueItem = new SolarSchoolAttrDeltaItem();
					UniTask val = solarSchoolDoubleCheckItem.FatigueItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolDoubleCheckItem.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private Action? ConfirmCallback;

	private SolarSchoolAttrDeltaItem? FatigueItem;

	private GenericScrollViewNew<SolarSchoolAttrDeltaItem, SolarSchoolAttrDeltaItemData>? AttrScroll;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnConfirmClick));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(6);
		Func<SolarSchoolAttrDeltaItem> gridProxyCreateFunction = () => new SolarSchoolAttrDeltaItem();
		AActor owner = ((UActorComponent)GetItem(7)).GetOwner();
		AttrScroll = new GenericScrollViewNew<SolarSchoolAttrDeltaItem, SolarSchoolAttrDeltaItemData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public void ShowBehaviorCheck(int behaviorId, Action onConfirm)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		bool flag = CheckCanExecute(behaviorId, out string failTextId);
		ConfirmCallback = (flag ? onConfirm : null);
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
		bool flag2 = !flag && !string.IsNullOrEmpty(failTextId);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		if (flag2)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), failTextId);
		}
		Nullable currentLevelRow = instance.PlayerData.GetCurrentLevelRow(behaviorId);
		if (!currentLevelRow.HasValue)
		{
			RefreshDetail(string.Empty, string.Empty, 0, 0, new List<SolarSchoolAttrDeltaItemData>());
			return;
		}
		int fatigueDelta = 0;
		List<SolarSchoolAttrDeltaItemData> list = new List<SolarSchoolAttrDeltaItemData>();
		foreach (var (eSolarSchoolSecondAttr, num) in instance.GetBehaviorSuccessAttrDeltas(currentLevelRow.Value))
		{
			if (eSolarSchoolSecondAttr == ESolarSchoolSecondAttr.Fatigue)
			{
				fatigueDelta = num;
			}
			else
			{
				list.Add(new SolarSchoolAttrDeltaItemData(eSolarSchoolSecondAttr, num));
			}
		}
		string occupyTagText = SolarSchoolUtils.GetOccupyTagText(instance.GetBehaviorOccupySlot(currentLevelRow));
		SolarSchoolBehavior value = currentLevelRow.Value;
		RefreshDetail(occupyTagText, SolarSchoolUtils.GetTextWithPlaceholder(value.ShortDescText), fatigueDelta, instance.GetFatigueAfterBehavior(behaviorId), list);
	}

	private bool CheckCanExecute(int behaviorId, out string failTextId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (!instance.CanExecuteBehavior(behaviorId))
		{
			Nullable currentLevelRow = instance.PlayerData.GetCurrentLevelRow(behaviorId);
			SolarSchoolBehavior val;
			Nullable val2;
			if (currentLevelRow.HasValue)
			{
				ActivityConditionConfig instance2 = ActivityConditionConfig.Instance;
				val = currentLevelRow.Value;
				val2 = instance2.GetConditionGroupConfig(val.ExecuteConditionGroupId);
			}
			else
			{
				val2 = null;
			}
			Nullable val3 = val2;
			object obj;
			if (!val3.HasValue)
			{
				obj = null;
			}
			else
			{
				ActivityConditionGroup valueOrDefault = val3.GetValueOrDefault();
				obj = valueOrDefault.HintText;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			failTextId = (string)obj;
			if (string.IsNullOrEmpty(failTextId))
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("behaviorId", behaviorId);
				ref(string, object) reference = ref buffer[1];
				int num;
				if (!currentLevelRow.HasValue)
				{
					num = 0;
				}
				else
				{
					val = currentLevelRow.GetValueOrDefault();
					num = val.ExecuteConditionGroupId;
				}
				reference = ("conditionGroupId", num);
				instance3.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 行为不可执行但缺少提示文本，检查行为等级行与条件组 HintText", (ReadOnlySpan<(string, object)>)buffer);
			}
			return false;
		}
		if (instance.IsBehaviorFatigueOverflow(behaviorId))
		{
			failTextId = "SolarSchool_Tired_1";
			return false;
		}
		failTextId = string.Empty;
		return true;
	}

	private void RefreshDetail(string takeupText, string descText, int fatigueDelta, int fatigueAfter, List<SolarSchoolAttrDeltaItemData> attrDeltas)
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(takeupText, true);
		}
		FatigueItem?.Refresh(new SolarSchoolAttrDeltaItemData(ESolarSchoolSecondAttr.Fatigue, fatigueDelta, fatigueAfter), isSelected: false, 0);
		bool flag = !string.IsNullOrEmpty(descText);
		if (flag)
		{
			attrDeltas = new List<SolarSchoolAttrDeltaItemData>();
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(attrDeltas.Count > 0);
		}
		AttrScroll?.RefreshByData(attrDeltas);
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIText? text2 = GetText(9);
		if (text2 != null)
		{
			text2.SetText(descText, true);
		}
	}

	public void CancelCheck()
	{
		ConfirmCallback = null;
	}

	private void OnConfirmClick()
	{
		Action? confirmCallback = ConfirmCallback;
		ConfirmCallback = null;
		confirmCallback?.Invoke();
	}
}
