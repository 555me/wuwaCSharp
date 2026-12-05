using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View;

public class PinballRankView : UiViewBase
{
	private enum EComponent
	{
		ItemCaption,
		LoopViewRank,
		ItemRank,
		ItemMyRank,
		Content
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballRankView _003C_003E4__this;

		private PinballRankData _003CdisplayMyRankData_003E5__2;

		private List<PinballRankData> _003CrankDataList_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRankView pinballRankView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				PinballRankData myRankData;
				bool flag;
				List<PinballRankData>.Enumerator enumerator;
				UUIItem? item2;
				UUILoopScrollViewComponent? loopScrollViewComponent;
				AActor owner;
				switch (num)
				{
				default:
					pinballRankView.PinballActivityData = pinballRankView.OpenParam as PinballActivityData;
					val2 = PinballController.Instance.RequestRankDataList(pinballRankView.PinballActivityData);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_0096;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_028e;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0368;
					}
					IL_0368:
					val.GetResult();
					break;
					IL_0096:
					val.GetResult();
					pinballRankView.CaptionItem = new PopupCaptionItem(pinballRankView.GetItem(0));
					pinballRankView.CaptionItem.SetCloseCallBack(pinballRankView.OnCloseBtnClick);
					pinballRankView.CaptionItem.SetHelpCallBack(pinballRankView.OnHelpBtnClick);
					myRankData = pinballRankView.PinballActivityData.GetMyRankData();
					if (myRankData != null)
					{
						pinballRankView.PinballActivityData.ApplyLocalTowerRankFallbackToMyRank(myRankData);
						pinballRankView.PinballActivityData.TryFillMyRankFormationFromLocal(myRankData);
					}
					_003CdisplayMyRankData_003E5__2 = myRankData ?? new PinballRankData(isMyRank: true);
					if (myRankData == null)
					{
						_003CdisplayMyRankData_003E5__2.SetMyRankData(null);
						pinballRankView.PinballActivityData.ApplyLocalTowerRankFallbackToMyRank(_003CdisplayMyRankData_003E5__2);
						pinballRankView.PinballActivityData.TryFillMyRankFormationFromLocal(_003CdisplayMyRankData_003E5__2);
					}
					_003CrankDataList_003E5__3 = pinballRankView.PinballActivityData.GetRankList();
					flag = false;
					enumerator = _003CrankDataList_003E5__3.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.IsMyRank)
							{
								flag = true;
								break;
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
					if (_003CdisplayMyRankData_003E5__2.HasData && !flag)
					{
						List<PinballRankData> list = new List<PinballRankData>(_003CrankDataList_003E5__3);
						list.Add(_003CdisplayMyRankData_003E5__2);
						list.Sort((PinballRankData a, PinballRankData b) => (a.TowerLevel != b.TowerLevel) ? (b.TowerLevel - a.TowerLevel) : (a.CostTime - b.CostTime));
						for (int num2 = 0; num2 < list.Count; num2++)
						{
							list[num2].Ranking = num2 + 1;
						}
						_003CrankDataList_003E5__3 = list;
					}
					pinballRankView.MyRankItem = new PinballRankItem();
					val2 = pinballRankView.MyRankItem.CreateThenShowByActorAsync(((UActorComponent)pinballRankView.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_028e;
					IL_028e:
					val.GetResult();
					if (_003CrankDataList_003E5__3.Count == 0)
					{
						UUIItem? item = pinballRankView.GetItem(1);
						if (item != null)
						{
							item.SetUIActive(false);
						}
						break;
					}
					item2 = pinballRankView.GetItem(1);
					if (item2 != null)
					{
						item2.SetUIActive(true);
					}
					loopScrollViewComponent = pinballRankView.GetLoopScrollViewComponent(1);
					owner = ((UActorComponent)pinballRankView.GetItem(2)).GetOwner();
					pinballRankView.RankScrollView = new LoopScrollView<PinballRankItem, PinballRankData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), pinballRankView.CreateItem);
					val2 = pinballRankView.RankScrollView.RefreshByDataAsync(_003CrankDataList_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_0368;
				}
				int num3 = -1;
				for (int num4 = 0; num4 < _003CrankDataList_003E5__3.Count; num4++)
				{
					if (_003CrankDataList_003E5__3[num4].IsMyRank)
					{
						num3 = num4;
						break;
					}
				}
				pinballRankView.MyRankItem.Refresh(_003CdisplayMyRankData_003E5__2, isSelected: false, (num3 >= 0) ? num3 : 0);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdisplayMyRankData_003E5__2 = null;
				_003CrankDataList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdisplayMyRankData_003E5__2 = null;
			_003CrankDataList_003E5__3 = null;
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

	private PinballActivityData? PinballActivityData;

	private PopupCaptionItem? CaptionItem;

	private LoopScrollView<PinballRankItem, PinballRankData>? RankScrollView;

	private PinballRankItem? MyRankItem;

	public PinballRankView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private PinballRankItem CreateItem()
	{
		return new PinballRankItem();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnHelpBtnClick()
	{
		HelpController.Instance.OpenHelpById(557);
	}
}
