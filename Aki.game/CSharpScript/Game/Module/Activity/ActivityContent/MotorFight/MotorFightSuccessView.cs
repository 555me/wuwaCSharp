using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightSuccessView : UiViewBase
{
	private class EComponents
	{
		public const int TextWaveNum = 0;

		public const int TextWaveScore = 1;

		public const int TextKillNum = 2;

		public const int TextKillScore = 3;

		public const int TextBuffGateNum = 4;

		public const int TextBuffGateScore = 5;

		public const int ArtTextTotalScore = 6;

		public const int ItemNewRecordLabel = 7;

		public const int LayoutReward = 8;

		public const int ItemRewardPanel = 9;

		public const int BtnExit = 10;

		public const int BtnReChallenge = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightSuccessView _003C_003E4__this;

		private MotorFightResult _003Cresult_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightSuccessView motorFightSuccessView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014d;
				}
				_003Cresult_003E5__2 = (MotorFightResult)motorFightSuccessView.OpenParam;
				if (_003Cresult_003E5__2 != null && _003Cresult_003E5__2.ResultCommon != null)
				{
					motorFightSuccessView.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)motorFightSuccessView.GetHorizontalLayout(8), motorFightSuccessView.InitGridItem);
					List<TItem> list = new List<TItem>();
					IEnumerator<KeyValuePair<int, int>> enumerator = _003Cresult_003E5__2.RewardItemMap.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, int> current = enumerator.Current;
							InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(current.Key, 0);
							list.Add(new TItem(itemData, current.Value));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					UniTask val2 = motorFightSuccessView.RewardLayout.RefreshByDataAsync(list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_014d;
				}
				Log.Instance.Error((ELogModule)322, (ELogAuthor)72, "摩托战斗结算数据异常", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_014d:
				val.GetResult();
				int num2 = 0;
				IEnumerator<MotorFightCollectItemInfo> enumerator2 = _003Cresult_003E5__2.ResultCommon.Items.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						MotorFightCollectItemInfo current2 = enumerator2.Current;
						num2 += current2.Count;
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator2?.Dispose();
					}
				}
				UUIItem? item = motorFightSuccessView.GetItem(9);
				if (item != null)
				{
					item.SetUIActive(_003Cresult_003E5__2.IsFirstClear);
				}
				UUIText? text = motorFightSuccessView.GetText(0);
				if (text != null)
				{
					text.SetText($"{_003Cresult_003E5__2.ResultCommon.PassedWaveNum}", true);
				}
				UUIText? text2 = motorFightSuccessView.GetText(2);
				if (text2 != null)
				{
					text2.SetText($"{_003Cresult_003E5__2.ResultCommon.KillMonsterCount + num2}", true);
				}
				UUIText? text3 = motorFightSuccessView.GetText(4);
				if (text3 != null)
				{
					text3.SetText($"{_003Cresult_003E5__2.ResultCommon.SelectedBuffGateCount}", true);
				}
				UUIArtText? artText = motorFightSuccessView.GetArtText(6);
				if (artText != null)
				{
					artText.SetText(_003Cresult_003E5__2.ResultCommon.TotalScore.ToString());
				}
				MotorFightScoreDetailPb scoreDetail = _003Cresult_003E5__2.ResultCommon.ScoreDetail;
				if (scoreDetail != null)
				{
					UUIText? text4 = motorFightSuccessView.GetText(1);
					if (text4 != null)
					{
						text4.SetText($"+{scoreDetail.WaveScore}", true);
					}
					UUIText? text5 = motorFightSuccessView.GetText(3);
					if (text5 != null)
					{
						text5.SetText($"+{scoreDetail.MonsterScore}", true);
					}
					UUIText? text6 = motorFightSuccessView.GetText(5);
					if (text6 != null)
					{
						text6.SetText($"+{scoreDetail.BuffGateScore}", true);
					}
				}
				UUIItem? item2 = motorFightSuccessView.GetItem(7);
				if (item2 != null)
				{
					item2.SetUIActive(_003Cresult_003E5__2.IsBestScore);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresult_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresult_003E5__2 = null;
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

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	public MotorFightSuccessView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIArtText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, new Action(OnExitBtnClick));
		num++;
		span2[num] = (11, new Action(OnReChallengeBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnReChallengeBtnClick()
	{
		MotorFightController.Instance.ReChallengeMotorFightDungeon();
	}

	private void OnExitBtnClick()
	{
		MotorFightController.Instance.LeaveInstanceDungeon();
	}
}
