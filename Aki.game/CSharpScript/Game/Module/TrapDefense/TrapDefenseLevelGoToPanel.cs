using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseLevelGoToPanel : UiPanelBase
{
	private class EChildType
	{
		public const int BtnGoTo = 0;

		public const int ItemRootTime = 1;

		public const int TextDownTime = 2;

		public const int ItemRootProgress = 3;

		public const int TextDescProgress = 4;

		public const int TextStarProgress = 5;

		public const int ItemRedDot = 6;

		public const int PanelButton = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseLevelGoToPanel _003C_003E4__this;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseLevelGoToPanel trapDefenseLevelGoToPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = trapDefenseLevelGoToPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__2>(ref val2, ref this);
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

	public TrapDefenseLevelData LevelData;

	[AsyncStateMachine(typeof(_003CInit_003Ed__2))]
	public UniTask Init(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnGoTo));
		BtnBindInfo = list2;
	}

	public void UpdateData(TrapDefenseLevelData data)
	{
		LevelData = data;
		if (data.IsUnlock)
		{
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(data.IsUnlock);
			}
			ShowGotoBtn();
			return;
		}
		bool flag = data.IsReachOpenTime();
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		SetBtnEnabled(enable: true);
		if (!flag)
		{
			SetBtnEnabled(enable: false);
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(data.GetUnlockTimeFormat(), true);
			}
			UUIItem? item3 = GetItem(3);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
		else
		{
			UUIItem? item4 = GetItem(7);
			if (item4 != null)
			{
				item4.SetUIActive(data.IsUnlockCondition);
			}
			if (data.IsUnlockCondition)
			{
				ShowGotoBtn();
			}
			else
			{
				UpdateLockConditionInfo();
			}
		}
	}

	private void ShowGotoBtn()
	{
		SetBtnEnabled(enable: true);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void SetBtnEnabled(bool enable)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(enable);
		}
	}

	public void OnClickBtnGoTo()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Trapdefence_NoOlineTpye");
			return;
		}
		Action cb = () =>
		{
			TrapDefenseModel.Instance.RequestStartChallenge(LevelData);
		};
		if (LevelData.IsLeaved)
		{
			TrapDefenseModel.Instance.RequestStartChallenge(LevelData);
		}
		else if (!TrapDefenseModel.Instance.CheckNextLevelThreshold(LevelData, cb, UiModel.Instance.NormalStack.Peek()))
		{
			TrapDefenseModel.Instance.RequestStartChallenge(LevelData);
		}
	}

	public void UpdateLockConditionInfo()
	{
		var (eLevelGeneralCondition, num, text, dictionary) = LevelData.GetOpenConditionLockCondition();
		switch (eLevelGeneralCondition)
		{
		case ELevelGeneralCondition.TrapDefensePassFullStar:
		{
			SetBtnEnabled(enable: false);
			UUIItem? item5 = GetItem(3);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			UUIItem? item6 = GetItem(1);
			if (item6 != null)
			{
				item6.SetUIActive(true);
			}
			UUIText? text4 = GetText(2);
			if (text4 != null)
			{
				text4.ShowTextNew(text);
			}
			break;
		}
		case ELevelGeneralCondition.TrapDefenseTotalStar:
		{
			int allGetStarByLevel = TrapDefenseModel.Instance.GetAllGetStarByLevel();
			string text2 = $"{allGetStarByLevel}/{num}";
			UUIItem? item3 = GetItem(3);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(1);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			UUIText? text3 = GetText(5);
			if (text3 != null)
			{
				text3.SetText(text2, true);
			}
			SetBtnEnabled(enable: false);
			break;
		}
		case ELevelGeneralCondition.TrapDefenseChallengeStar:
		{
			SetBtnEnabled(enable: false);
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			int key = ((dictionary.TryGetValue("ChallengeId", out var value) && int.TryParse(value, out var result)) ? result : 0);
			TrapDefenseModel.Instance.LevelDataFromIdMap.TryGetValue(key, out TrapDefenseLevelData value2);
			int num2 = value2?.ReachTargetIndexList.Count ?? 0;
			LguiUtil.Instance.SetLocalTextNew(GetText(4), text, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, num }));
			break;
		}
		default:
			ShowGotoBtn();
			break;
		}
	}
}
