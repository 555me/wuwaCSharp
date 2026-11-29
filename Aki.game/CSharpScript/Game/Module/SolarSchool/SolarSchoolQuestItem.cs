using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ActivityCondition;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestItem : GridProxyAbstract<SolarSchoolQuestItemData>
{
	private class EComponents
	{
		public const int BtnClick = 0;

		public const int TexIcon = 1;

		public const int TxtAddNum = 2;

		public const int TxtName = 3;

		public const int TxtNum = 4;

		public const int BtnHelp = 5;

		public const int PnlDone = 6;

		public const int BtnJump = 7;

		public const int PnlLock = 8;

		public const int TxtDoing = 9;
	}

	private enum ERowState
	{
		Done,
		Goto,
		Doing
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestItem _003C_003E4__this;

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
			SolarSchoolQuestItem solarSchoolQuestItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolQuestItem.GotoBtn = new SolarSchoolBtnItem();
					UniTask val = solarSchoolQuestItem.GotoBtn.CreateThenShowByActorAsync(((UActorComponent)solarSchoolQuestItem.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				solarSchoolQuestItem.GotoBtn.SetClickCallback(solarSchoolQuestItem.OnGotoClick);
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

	private SolarSchoolBtnItem? GotoBtn;

	private SolarSchoolQuestItemData? Data;

	public Action<int>? JumpCallback { get; set; }

	public Action<int>? HelpCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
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
		span2[num] = (5, new Action(OnBtnLookClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(SolarSchoolQuestItemData data, bool isSelected, int gridIndex)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable questReward = SolarSchoolConfig.Instance.GetQuestReward(data.RewardId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		object obj;
		SolarSchoolQuestReward valueOrDefault;
		if (!questReward.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = questReward.GetValueOrDefault();
			obj = valueOrDefault.Desc;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		instance.SetLocalTextNew(text, (string?)obj);
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendLiteral("+");
			int value;
			if (!questReward.HasValue)
			{
				value = 0;
			}
			else
			{
				valueOrDefault = questReward.GetValueOrDefault();
				value = valueOrDefault.RewardProgress;
			}
			defaultInterpolatedStringHandler.AppendFormatted(value);
			text2.SetText(defaultInterpolatedStringHandler.ToStringAndClear(), true);
		}
		UUIText text3 = GetText(4);
		int progress = GetProgress(data, out var target);
		int num;
		if (!questReward.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = questReward.GetValueOrDefault();
			num = valueOrDefault.ConditionId;
		}
		int num2 = num;
		object obj2;
		if (!questReward.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = questReward.GetValueOrDefault();
			obj2 = valueOrDefault.Desc;
		}
		if (obj2 == null)
		{
			obj2 = string.Empty;
		}
		string text4 = (string)obj2;
		if (num2 != 0)
		{
			Nullable conditionConfig = ActivityConditionConfig.Instance.GetConditionConfig(num2);
			if (conditionConfig.HasValue)
			{
				ActivityCondition value2 = conditionConfig.Value;
				text4 = value2.Description;
			}
		}
		if (string.IsNullOrEmpty(text4))
		{
			if (text3 != null)
			{
				text3.SetText(string.Empty, true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text3, text4, new int[2] { progress, target });
		}
		ERowState rowState = GetRowState(data);
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(rowState == ERowState.Done);
		}
		GotoBtn?.SetUiActive(rowState == ERowState.Goto);
		UUIText? text5 = GetText(9);
		if (text5 != null)
		{
			((UUIItem)text5).SetUIActive(rowState == ERowState.Doing);
		}
		SetButtonVisible(5, HasHelp(data));
	}

	public override void Clear()
	{
		Data = null;
	}

	public override object GetKey(SolarSchoolQuestItemData data, int displayIndex)
	{
		return data.RewardId;
	}

	private SolarSchoolSingleQuestData? GetQuestData(SolarSchoolQuestItemData data)
	{
		return SolarSchoolGamePlayModel.Instance.QuestData.GetQuestData(data.QuestId);
	}

	private ERowState GetRowState(SolarSchoolQuestItemData data)
	{
		if (GetQuestData(data).IsRewardFinished(data.RewardId))
		{
			return ERowState.Done;
		}
		if (!HasJump(data))
		{
			return ERowState.Doing;
		}
		return ERowState.Goto;
	}

	private int GetProgress(SolarSchoolQuestItemData data, out int target)
	{
		SolarSchoolQuestRewardData solarSchoolQuestRewardData = GetQuestData(data)?.GetReward(data.RewardId);
		if (solarSchoolQuestRewardData == null)
		{
			target = 1;
			return 0;
		}
		return solarSchoolQuestRewardData.GetProgress(out target);
	}

	private bool HasHelp(SolarSchoolQuestItemData data)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable questReward = SolarSchoolConfig.Instance.GetQuestReward(data.RewardId);
		object value;
		if (!questReward.HasValue)
		{
			value = null;
		}
		else
		{
			SolarSchoolQuestReward valueOrDefault = questReward.GetValueOrDefault();
			value = valueOrDefault.TxtHelpInfo;
		}
		return !string.IsNullOrEmpty((string?)value);
	}

	private bool HasJump(SolarSchoolQuestItemData data)
	{
		if (data.AllowJump)
		{
			return SolarSchoolUtils.CollectQuestRewardJumps(data.RewardId).Count > 0;
		}
		return false;
	}

	private void SetButtonVisible(int component, bool visible)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(component);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(visible);
			}
		}
	}

	private void OnGotoClick()
	{
		if (Data != null && GetRowState(Data) == ERowState.Goto)
		{
			JumpCallback?.Invoke(Data.RewardId);
		}
	}

	private void OnBtnLookClick()
	{
		if (Data != null && HasHelp(Data))
		{
			HelpCallback?.Invoke(Data.RewardId);
		}
	}
}
