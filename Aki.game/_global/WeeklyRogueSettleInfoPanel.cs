using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyRogueSettleInfoPanel : UiPanelBase
{
	private enum EWeeklyRogueSettleInfoPanelDefine
	{
		Layout
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdateData_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass4_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass4_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_008d;
					}
					if (obj._003C_003E4__this.Layout != null)
					{
						UniTask val2 = obj._003C_003E4__this.Layout.RefreshByDataAsync(obj.dataList);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateData_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_008d;
					}
					goto end_IL_000e;
					IL_008d:
					val.GetResult();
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

		public WeeklyRogueSettleInfoPanel _003C_003E4__this;

		public List<WeeklyRogueSettleInfoItemData> dataList;

		[AsyncStateMachine(typeof(_003C_003CUpdateData_003Eb__0_003Ed))]
		internal UniTask _003CUpdateData_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateData_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateData_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private GenericLayout<WeeklyRogueSettleInfoPanelItem, WeeklyRogueSettleInfoItemData>? Layout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIVerticalLayout)) };
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<WeeklyRogueSettleInfoPanelItem, WeeklyRogueSettleInfoItemData>((UUILayoutBase)(object)GetVerticalLayout(0), () => new WeeklyRogueSettleInfoPanelItem());
	}

	public void UpdateData(RogueWeeklyResultNotify data)
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.dataList = new List<WeeklyRogueSettleInfoItemData>();
		CS_0024_003C_003E8__locals7.dataList.Add(new WeeklyRogueSettleInfoItemData
		{
			Title = "WeeklyRogueSettleProgressTitle",
			Content = data.CurLayer + "/" + data.MaxLayer,
			IsScoreUp = false
		});
		if (data.ExtraScore != 0)
		{
			CS_0024_003C_003E8__locals7.dataList.Add(new WeeklyRogueSettleInfoItemData
			{
				Title = "WeRogueNewSettleScore",
				Content = data.Score.ToString(),
				IsScoreUp = false
			});
			CS_0024_003C_003E8__locals7.dataList.Add(new WeeklyRogueSettleInfoItemData
			{
				Title = "WeRogueNewSettleExtraRoomScore",
				Content = data.ExtraScore.ToString(),
				IsScoreUp = false
			});
		}
		CS_0024_003C_003E8__locals7.dataList.Add(new WeeklyRogueSettleInfoItemData
		{
			Title = "WeRogueNewSettleTotalScore",
			Content = (data.Score + data.ExtraScore).ToString(),
			IsScoreUp = data.UseRecommendRole
		});
		UiAsyncTask task = new UiAsyncTask("WeeklyRogueSettleInfoPanel.UpdateData", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass4_0._003C_003CUpdateData_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass4_0._003C_003CUpdateData_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals7;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass4_0._003C_003CUpdateData_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}
}
