using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabEndlessStartView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabEndlessStartView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabEndlessStartView dollGrabEndlessStartView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0215;
				}
				List<IGrabItemData> list = new List<IGrabItemData>();
				IDollGrabInfiniteRewardData endlessRewardData = DollGrabMachineController.Instance.EndlessRewardData;
				bool flag = endlessRewardData?.IsFinalReward ?? false;
				LguiUtil.Instance.SetLocalTextNew(dollGrabEndlessStartView.TxtDescri, "KClaw_Total_Score_Challnege", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
				{
					(endlessRewardData != null) ? ((object)endlessRewardData.TargetAccumulatedScore) : "0",
					(endlessRewardData != null) ? ((object)endlessRewardData.CurrentAccumulatedScore) : "0"
				}));
				if (!flag && endlessRewardData != null)
				{
					UUIItem? pnlScroll = dollGrabEndlessStartView.PnlScroll;
					if (pnlScroll != null)
					{
						pnlScroll.SetUIActive(true);
					}
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					Dictionary<int, int> dropPackagePreview = RewardConfig.Instance.GetDropPackagePreview(endlessRewardData.DropId);
					if (dropPackagePreview != null && dropPackagePreview.Count > 0)
					{
						Dictionary<int, int>.Enumerator enumerator = dropPackagePreview.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<int, int> current = enumerator.Current;
								if (dictionary.ContainsKey(current.Key))
								{
									dictionary[current.Key] = dictionary[current.Key] + current.Value;
								}
								else
								{
									dictionary[current.Key] = current.Value;
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						enumerator = dictionary.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<int, int> current2 = enumerator.Current;
								list.Add(new GrabItemData
								{
									ItemId = current2.Key,
									Count = current2.Value
								});
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						UniTask val2 = dollGrabEndlessStartView.GenericLayout?.RefreshByDataAsync(list) ?? UniTask.CompletedTask;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_0215;
					}
				}
				else
				{
					UUIItem? pnlScroll2 = dollGrabEndlessStartView.PnlScroll;
					if (pnlScroll2 != null)
					{
						pnlScroll2.SetUIActive(false);
					}
				}
				goto end_IL_000e;
				IL_0215:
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

	private GenericLayout<DollGrabEndlessStartItem, IGrabItemData>? GenericLayout;

	private UUIText? TxtDescri;

	private UUIItem? PnlScroll;

	public DollGrabEndlessStartView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnMaskButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GenericLayout = new GenericLayout<DollGrabEndlessStartItem, IGrabItemData>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateDollGrabEndlessStartItem);
		TxtDescri = GetText(3);
		PnlScroll = GetItem(4);
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__6))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DollGrabEndlessStartItem CreateDollGrabEndlessStartItem()
	{
		return new DollGrabEndlessStartItem();
	}

	private void OnMaskButtonClick()
	{
		DollGrabMachineController.Instance.OnClickStart();
		CloseMe();
	}
}
