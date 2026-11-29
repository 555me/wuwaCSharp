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

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkWhiteCatSettlePanel : UiPanelBase
{
	private class EChildType
	{
		public const int BarVerticalItem = 0;

		public const int RecordItem = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkWhiteCatSettlePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkWhiteCatSettlePanel dreamLinkWhiteCatSettlePanel = _003C_003E4__this;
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
						goto IL_026b;
					}
					List<IDreamLinkReachedData> list = new List<IDreamLinkReachedData>();
					if (dreamLinkWhiteCatSettlePanel.Data.LifeScore >= 0)
					{
						list.Add(new DreamLinkReachedData
						{
							Title = "DreamLinkWhiteCatSettleView_LifeScore",
							Score = dreamLinkWhiteCatSettlePanel.Data.LifeScore.ToString(),
							IsReached = false
						});
					}
					if (dreamLinkWhiteCatSettlePanel.Data.TimeScore >= 0)
					{
						list.Add(new DreamLinkReachedData
						{
							Title = "DreamLinkWhiteCatSettleView_TimeScore",
							Score = dreamLinkWhiteCatSettlePanel.Data.TimeScore.ToString(),
							IsReached = false
						});
					}
					if (dreamLinkWhiteCatSettlePanel.Data.StepScore >= 0)
					{
						list.Add(new DreamLinkReachedData
						{
							Title = "DreamLinkWhiteCatSettleView_StepScore",
							Score = dreamLinkWhiteCatSettlePanel.Data.StepScore.ToString(),
							IsReached = false
						});
					}
					list.Add(new DreamLinkReachedData
					{
						Title = "DreamLinkWhiteCatSettleView_PassTime",
						Score = TimeUtil.Instance.GetTimeString(dreamLinkWhiteCatSettlePanel.Data.CostTime),
						IsReached = false
					});
					dreamLinkWhiteCatSettlePanel.Layout = new GenericScrollViewNew<DreamLinkWhiteCatSettleItem, IDreamLinkReachedData>(dreamLinkWhiteCatSettlePanel.GetScrollViewWithScrollbar(0), dreamLinkWhiteCatSettlePanel.OnCreateItem);
					val2 = dreamLinkWhiteCatSettlePanel.Layout.RefreshByDataAsync(list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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
				dreamLinkWhiteCatSettlePanel.RecordPanel = new DreamLinkWhiteCatSettleRecordItem();
				dreamLinkWhiteCatSettlePanel.RecordPanel.Data = new DreamLinkRecordData
				{
					Title = "DreamLinkWhiteCatSettlePanel_RecordTitle",
					Score = dreamLinkWhiteCatSettlePanel.Data.TotalScore.ToString(),
					IsNew = dreamLinkWhiteCatSettlePanel.Data.IsNewRecord
				};
				val2 = dreamLinkWhiteCatSettlePanel.RecordPanel.CreateThenShowByActorAsync(((UActorComponent)dreamLinkWhiteCatSettlePanel.GetItem(1)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_026b;
				IL_026b:
				val.GetResult();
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

	protected GenericScrollViewNew<DreamLinkWhiteCatSettleItem, IDreamLinkReachedData>? Layout;

	protected DreamLinkWhiteCatSettleRecordItem? RecordPanel;

	public RogueBossLinkSettleNotify? Data;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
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

	protected DreamLinkWhiteCatSettleItem OnCreateItem()
	{
		return new DreamLinkWhiteCatSettleItem();
	}
}
