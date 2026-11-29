using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchRecommendTipView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponentDefine
	{
		public const int CloseButton = 0;

		public const int RecommendTipItem = 1;

		public const int RecommendLayout = 2;

		public const int RecommendItemTemplate = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRecommendItem_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchRecommendTipView _003C_003E4__this;

		public FloroRanchUnlockDataBase data;

		private FloroRanchHandBookSmallSlotItem _003CrecommendItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchRecommendTipView floroRanchRecommendTipView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0160;
					}
					_003CrecommendItem_003E5__2 = new FloroRanchHandBookSmallSlotItem();
					_003CrecommendItem_003E5__2.SetActivityDataType(floroRanchRecommendTipView.ActivityDataType);
					_003CrecommendItem_003E5__2.BindClickCallback(floroRanchRecommendTipView.OnClickRecommendItem);
					UUIItem item = floroRanchRecommendTipView.GetItem(3);
					UUIItem item2 = floroRanchRecommendTipView.GetItem(2);
					UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
					val3 = _003CrecommendItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRecommendItem_003Ed__9>(ref val, ref this);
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
				floroRanchRecommendTipView.RecommendItemList.Add(_003CrecommendItem_003E5__2);
				int gridIndex = floroRanchRecommendTipView.RecommendItemList.Count - 1;
				val3 = _003CrecommendItem_003E5__2.RefreshAsync(data, isSelected: false, gridIndex);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRecommendItem_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_0160;
				IL_0160:
				val.GetResult();
				_003CrecommendItem_003E5__2.GetRootItem().SetAlpha(1f);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrecommendItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrecommendItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchRecommendTipView _003C_003E4__this;

		private FloroRanchRecommendTipViewParam _003Cparam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchRecommendTipView floroRanchRecommendTipView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item;
				switch (num)
				{
				default:
				{
					List<UniTask> list = new List<UniTask>();
					floroRanchRecommendTipView.RecommendItemList.Clear();
					floroRanchRecommendTipView.CurSelectIndex = -1;
					_003Cparam_003E5__2 = ((floroRanchRecommendTipView.OpenParam is FloroRanchRecommendTipViewParam floroRanchRecommendTipViewParam) ? floroRanchRecommendTipViewParam : default(FloroRanchRecommendTipViewParam));
					floroRanchRecommendTipView.ActivityDataType = _003Cparam_003E5__2.ActivityDataType;
					floroRanchRecommendTipView.RefreshDataList.Clear();
					if (_003Cparam_003E5__2.RefreshDataList != null && _003Cparam_003E5__2.RefreshDataList.Count > 0)
					{
						floroRanchRecommendTipView.RefreshDataList.AddRange(_003Cparam_003E5__2.RefreshDataList);
					}
					List<FloroRanchUnlockDataBase>.Enumerator enumerator = floroRanchRecommendTipView.RefreshDataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							FloroRanchUnlockDataBase current = enumerator.Current;
							list.Add(floroRanchRecommendTipView.CreateRecommendItem(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0156;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e6;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01e6:
					val.GetResult();
					if (floroRanchRecommendTipView.RefreshDataList.Count > 0)
					{
						val2 = floroRanchRecommendTipView.RefreshRecommendViewAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_0156:
					val.GetResult();
					floroRanchRecommendTipView.RecommendTipItem = new FloroRanchCommonTipItem();
					floroRanchRecommendTipView.RecommendTipItem.TermGroup = ETermExplanationGroup.FloroRanchPopupToy;
					item = floroRanchRecommendTipView.GetItem(1);
					val2 = floroRanchRecommendTipView.RecommendTipItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01e6;
				}
				val.GetResult();
				int defaultIndex = _003Cparam_003E5__2.DefaultIndex;
				floroRanchRecommendTipView.ShowRecommendTip(defaultIndex);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = default;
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
	private struct _003CRefreshRecommendViewAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchRecommendTipView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchRecommendTipView floroRanchRecommendTipView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int num2 = Math.Min(floroRanchRecommendTipView.RecommendItemList.Count, floroRanchRecommendTipView.RefreshDataList.Count);
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < num2; i++)
					{
						list.Add(floroRanchRecommendTipView.RecommendItemList[i].RefreshAsync(floroRanchRecommendTipView.RefreshDataList[i], isSelected: false, i));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRecommendViewAsync_003Ed__10>(ref val2, ref this);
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
				floroRanchRecommendTipView.SetRecommendSlotItemsAlphaVisible();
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

	private readonly List<FloroRanchHandBookSmallSlotItem> RecommendItemList = new List<FloroRanchHandBookSmallSlotItem>();

	private readonly List<FloroRanchUnlockDataBase> RefreshDataList = new List<FloroRanchUnlockDataBase>();

	private int CurSelectIndex = -1;

	private FloroRanchCommonTipItem RecommendTipItem;

	private EFloroRanchActivityDataType ActivityDataType;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickCloseButton));
		BtnBindInfo = list2;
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

	[AsyncStateMachine(typeof(_003CCreateRecommendItem_003Ed__9))]
	private UniTask CreateRecommendItem(FloroRanchUnlockDataBase data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRecommendItem_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRecommendItem_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshRecommendViewAsync_003Ed__10))]
	private UniTask RefreshRecommendViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRecommendViewAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRecommendViewAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetRecommendSlotItemsAlphaVisible()
	{
		foreach (FloroRanchHandBookSmallSlotItem recommendItem in RecommendItemList)
		{
			recommendItem.GetRootItem().SetAlpha(1f);
		}
	}

	private void OnClickRecommendItem(FloroRanchHandBookSmallSlotItem item)
	{
		int num = RecommendItemList.IndexOf(item);
		if (num >= 0)
		{
			ShowRecommendTip(num);
		}
	}

	private void HideRecommendTip()
	{
		if (CurSelectIndex >= 0)
		{
			RecommendItemList[CurSelectIndex]?.OnDeselected(fireEvent: true);
		}
	}

	private void ShowRecommendTip(int index)
	{
		if (index >= 0 && index < RefreshDataList.Count)
		{
			HideRecommendTip();
			CurSelectIndex = index;
			RecommendItemList[index]?.OnSelected(fireEvent: true);
			FloroRanchUnlockDataBase data = RefreshDataList[index];
			FloroRanchCommonTipParam floroRanchCommonTipParam = BuildTipParam(data);
			if (floroRanchCommonTipParam != null)
			{
				RecommendTipItem.RefreshInfoTipByParam(floroRanchCommonTipParam);
			}
		}
	}

	private FloroRanchCommonTipParam? BuildTipParam(FloroRanchUnlockDataBase data)
	{
		if (data is FloroRanchUnlockCardData floroRanchUnlockCardData)
		{
			return new FloroRanchCommonTipParam
			{
				TipType = EFloroRanchCommonTipType.Card,
				CardData = floroRanchUnlockCardData.GetCardData()
			};
		}
		if (data is FloroRanchUnlockToyData floroRanchUnlockToyData)
		{
			return new FloroRanchCommonTipParam
			{
				TipType = EFloroRanchCommonTipType.Toy,
				ToyData = floroRanchUnlockToyData.GetToyData()
			};
		}
		return null;
	}

	private void OnClickCloseButton()
	{
		CloseMe();
		CurSelectIndex = -1;
	}
}
