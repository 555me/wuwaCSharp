using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolPrizeDrawingRewardItem : UiPanelBase
{
	private enum EPrizeItemType
	{
		TexIcon,
		TxtName,
		TxtTotal,
		PnlGrid,
		PrizeItem,
		TxtCount,
		BtnIcon
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int itemId;

		public SolarSchoolPrizeDrawingRewardItem _003C_003E4__this;

		public int count;

		public int rewardMaxAmount;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolPrizeDrawingRewardItem solarSchoolPrizeDrawingRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					Nullable item = SolarSchoolConfig.Instance.GetItem(itemId);
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = solarSchoolPrizeDrawingRewardItem.GetText(1);
					object textStringId;
					SolarSchoolItem valueOrDefault;
					if (!item.HasValue)
					{
						textStringId = null;
					}
					else
					{
						valueOrDefault = item.GetValueOrDefault();
						textStringId = valueOrDefault.Name;
					}
					instance.SetLocalTextNew(text, (string?)textStringId);
					UUIText? text2 = solarSchoolPrizeDrawingRewardItem.GetText(5);
					if (text2 != null)
					{
						text2.SetText("x" + count, true);
					}
					object obj;
					if (!item.HasValue)
					{
						obj = null;
					}
					else
					{
						valueOrDefault = item.GetValueOrDefault();
						obj = valueOrDefault.Icon;
					}
					if (obj == null)
					{
						obj = string.Empty;
					}
					solarSchoolPrizeDrawingRewardItem.SetTextureByPath((string)obj, solarSchoolPrizeDrawingRewardItem.GetTexture(0));
					UUIText? text3 = solarSchoolPrizeDrawingRewardItem.GetText(2);
					if (text3 != null)
					{
						text3.SetText("x" + rewardMaxAmount, true);
					}
					List<UniTask> list = new List<UniTask>();
					UUIItem item2 = solarSchoolPrizeDrawingRewardItem.GetItem(4);
					UUIItem parentAsUIItem = item2.GetParentAsUIItem();
					for (int i = 0; i < rewardMaxAmount; i++)
					{
						UUIItem val = LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)parentAsUIItem);
						SolarSchoolPrizeDrawingGotItem solarSchoolPrizeDrawingGotItem = new SolarSchoolPrizeDrawingGotItem();
						solarSchoolPrizeDrawingRewardItem.GotItemList.Add(solarSchoolPrizeDrawingGotItem);
						list.Add(solarSchoolPrizeDrawingGotItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__9>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				for (int j = 0; j < solarSchoolPrizeDrawingRewardItem.GotItemList.Count; j++)
				{
					solarSchoolPrizeDrawingRewardItem.GotItemList[j].SetIndexText(j + 1);
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolPrizeDrawingRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolPrizeDrawingRewardItem solarSchoolPrizeDrawingRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = solarSchoolPrizeDrawingRewardItem.Initialize(solarSchoolPrizeDrawingRewardItem.ItemId, solarSchoolPrizeDrawingRewardItem.Count, solarSchoolPrizeDrawingRewardItem.MaxAmount);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private readonly List<SolarSchoolPrizeDrawingGotItem> GotItemList = new List<SolarSchoolPrizeDrawingGotItem>();

	private readonly int ItemId;

	private readonly int Count;

	private readonly int MaxAmount;

	public SolarSchoolPrizeDrawingRewardItem(int itemId, int count, int maxAmount)
	{
		ItemId = itemId;
		Count = count;
		MaxAmount = maxAmount;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIGridLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickIcon));
		BtnBindInfo = list2;
	}

	private void OnClickIcon()
	{
		SolarSchoolUtils.ShowItemDetailPopup(ItemId);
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

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__9))]
	private UniTask Initialize(int itemId, int count, int rewardMaxAmount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemId = itemId;
		obj.count = count;
		obj.rewardMaxAmount = rewardMaxAmount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(int acquiredCount, bool animBanned = false)
	{
		for (int i = 0; i < GotItemList.Count; i++)
		{
			GotItemList[i].RefreshGotState(i + 1 <= acquiredCount, animBanned);
		}
	}
}
