using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeInstanceEntrySelectView : UiViewBase
{
	private class ERoguelikeInstanceEntrySelectView
	{
		public const int LeftLayout = 0;

		public const int RightLayout = 1;

		public const int TxtBuffNumber = 2;

		public const int TxtSelectBuffNumber = 3;

		public const int BtnConfirm = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeInstanceEntrySelectView _003C_003E4__this;

		private List<RougePopularEntrie> _003CrightData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeInstanceEntrySelectView roguelikeInstanceEntrySelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01e4;
					}
					object? openParam = roguelikeInstanceEntrySelectView.OpenParam;
					SelectIndexList = new HashSet<int>((IEnumerable<int>)((PopularEntrie)((openParam is PopularEntrie) ? openParam : null)).Entries);
					roguelikeInstanceEntrySelectView.LeftLayout = new GenericLayout<RoguelikeInstanceEntrySelectItem, RougePopularEntrie>((UUILayoutBase)(object)roguelikeInstanceEntrySelectView.GetVerticalLayout(0), roguelikeInstanceEntrySelectView.OnCreateBuffItem);
					roguelikeInstanceEntrySelectView.RightLayout = new GenericLayout<RoguelikeInstanceEntrySelectItem, RougePopularEntrie>((UUILayoutBase)(object)roguelikeInstanceEntrySelectView.GetVerticalLayout(1), roguelikeInstanceEntrySelectView.OnCreateBuffItem);
					List<RougePopularEntrie> list = new List<RougePopularEntrie>();
					_003CrightData_003E5__2 = new List<RougePopularEntrie>();
					IEnumerator<RougePopularEntrie> enumerator = RoguelikeConfig.Instance.GetRoguelikePopularEntries().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RougePopularEntrie current = enumerator.Current;
							int[] array = current.Insts();
							object? openParam2 = roguelikeInstanceEntrySelectView.OpenParam;
							if (Array.IndexOf(array, ((PopularEntrie)((openParam2 is PopularEntrie) ? openParam2 : null)).InstId) >= 0)
							{
								if (current.Category == 0)
								{
									_003CrightData_003E5__2.Add(current);
								}
								else if (current.Category == 1)
								{
									list.Add(current);
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					val2 = roguelikeInstanceEntrySelectView.LeftLayout.RefreshByDataAsync(list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = roguelikeInstanceEntrySelectView.RightLayout.RefreshByDataAsync(_003CrightData_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_01e4;
				IL_01e4:
				val.GetResult();
				roguelikeInstanceEntrySelectView.RefreshBuffTxt(isFirstIn: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrightData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrightData_003E5__2 = null;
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

	public GenericLayout<RoguelikeInstanceEntrySelectItem, RougePopularEntrie>? LeftLayout;

	public GenericLayout<RoguelikeInstanceEntrySelectItem, RougePopularEntrie>? RightLayout;

	public TimerHandle? TextChangeAnimationTimerHandle;

	[StaticVariableRuleIgnore]
	public static HashSet<int>? SelectIndexList;

	public float CurRate;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnBtnConfirmClick));
		BtnBindInfo = list2;
	}

	public RoguelikeInstanceEntrySelectView(UiViewInfo info)
		: base(info)
	{
	}

	private void OnBtnConfirmClick()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeController instance = RoguelikeController.Instance;
		object? openParam = OpenParam;
		UniTaskExtensions.ContinueWith(instance.RoguelikePopularEntriesChangeRequest(((PopularEntrie)((openParam is PopularEntrie) ? openParam : null)).InstId, new List<int>(SelectIndexList)), (Action)(() =>
		{
			CloseMe();
		}));
	}

	private bool CheckCanExecuteChange(UUIExtendToggle extendToggle)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if ((int)extendToggle.GetToggleState() == 1)
		{
			return true;
		}
		RoguelikeConfig instance = RoguelikeConfig.Instance;
		int seasonId = ActivityRogueController.Instance.GetCurrentActivityData().SeasonData.SeasonId;
		object? openParam = OpenParam;
		RoguePopularEntrieArg value = instance.GetRoguePopularEntrieArg(seasonId, ((PopularEntrie)((openParam is PopularEntrie) ? openParam : null)).InstId).Value;
		int slot = value.Slot;
		if (SelectIndexList.Count >= slot)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Roguelike_Instance_Entry_Select_MAX_COUNT");
			return false;
		}
		return true;
	}

	private void OnSelectBuff(int index, bool isSelected, UUIExtendToggle toggle)
	{
		if (!isSelected)
		{
			SelectIndexList.Remove(index);
		}
		else
		{
			SelectIndexList.Add(index);
		}
		RefreshBuffTxt();
	}

	private RoguelikeInstanceEntrySelectItem OnCreateBuffItem()
	{
		return new RoguelikeInstanceEntrySelectItem
		{
			OnSelectBuff = OnSelectBuff,
			CheckCanExecuteChange = CheckCanExecuteChange
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		SelectIndexList = null;
		if (TextChangeAnimationTimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TextChangeAnimationTimerHandle);
		}
	}

	protected void RefreshBuffTxt(bool isFirstIn = false)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		float rate = 10000f;
		int displayDefaultRate = 100;
		foreach (int selectIndex in SelectIndexList)
		{
			Nullable roguelikePopularEntriesById = RoguelikeConfig.Instance.GetRoguelikePopularEntriesById(selectIndex);
			if (roguelikePopularEntriesById.HasValue)
			{
				float num = rate;
				RougePopularEntrie value = roguelikePopularEntriesById.Value;
				rate = num + (float)value.Rate;
			}
		}
		rate /= 100f;
		if (isFirstIn)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "Rogue_Entry_Multiple", new _003C_003Ez__ReadOnlySingleElementList<object>(rate));
			CurRate = rate;
			FColor color = FColor.FromHex("6e6a62");
			if (rate > (float)displayDefaultRate)
			{
				color = FColor.FromHex("c25757");
			}
			else if (rate < (float)displayDefaultRate)
			{
				color = FColor.FromHex("36cd33");
			}
			UUIText? text = GetText(2);
			if (text != null)
			{
				((UUIItem)text).SetColor(color);
			}
		}
		else
		{
			if (TextChangeAnimationTimerHandle != null)
			{
				TimerSystem.GameplayTimeInstance.Remove(TextChangeAnimationTimerHandle);
			}
			float time = 0f;
			TextChangeAnimationTimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float delta) =>
			{
				//IL_00db: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
				//IL_0111: Unknown result type (might be due to invalid IL or missing references)
				//IL_0116: Unknown result type (might be due to invalid IL or missing references)
				//IL_0165: Unknown result type (might be due to invalid IL or missing references)
				if (CurRate < rate)
				{
					CurRate++;
				}
				else if (CurRate > rate)
				{
					CurRate--;
				}
				UUIText? text2 = GetText(2);
				if (text2 != null)
				{
					text2.SetText($"x{CurRate}%", true);
				}
				time = time + delta + 100f;
				if (time >= 500f)
				{
					FColor color2 = FColor.FromHex("6e6a62");
					if (rate > (float)displayDefaultRate)
					{
						color2 = FColor.FromHex("c25757");
					}
					else if (rate < (float)displayDefaultRate)
					{
						color2 = FColor.FromHex("36cd33");
					}
					CurRate = rate;
					LguiUtil.Instance.SetLocalTextNew(GetText(2), "Rogue_Entry_Multiple", new _003C_003Ez__ReadOnlySingleElementList<object>(rate));
					UUIText? text3 = GetText(2);
					if (text3 != null)
					{
						((UUIItem)text3).SetColor(color2);
					}
					TimerSystem.GameplayTimeInstance.Remove(TextChangeAnimationTimerHandle);
				}
			}), 100f, 5f, (Stat)null, (string)null, true);
		}
		RoguelikeConfig instance = RoguelikeConfig.Instance;
		int seasonId = ActivityRogueController.Instance.GetCurrentActivityData().SeasonData.SeasonId;
		object? openParam = OpenParam;
		Nullable roguePopularEntrieArg = instance.GetRoguePopularEntrieArg(seasonId, ((PopularEntrie)((openParam is PopularEntrie) ? openParam : null)).InstId);
		if (roguePopularEntrieArg.HasValue)
		{
			RoguePopularEntrieArg value2 = roguePopularEntrieArg.Value;
			int slot = value2.Slot;
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "Roguelike_Instance_Entry_Select_Buff_Number", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { SelectIndexList.Count, slot }));
		}
	}
}
