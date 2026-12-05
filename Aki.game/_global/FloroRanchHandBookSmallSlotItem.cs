using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchHandBookSmallSlotItem : GridProxyAbstract<FloroRanchUnlockDataBase>
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int QualitySprite = 1;

		public const int IconTexture = 2;

		public const int CountDownPanel = 3;

		public const int CountdownText = 4;

		public const int NumPanel = 5;

		public const int NumText = 6;

		public const int LockSprite = 7;

		public const int HidePanel = 8;

		public const int ItemBgSprite = 9;

		public const int IconMaskTexture = 10;

		public const int UnknownPanel = 11;

		public const int ItemPhantomIcon = 12;

		public const int ItemNew = 13;

		public const int ToyRaceItem = 14;

		public const int ToyRaceIcon = 15;

		public const int LevelItem = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchHandBookSmallSlotItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchHandBookSmallSlotItem floroRanchHandBookSmallSlotItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					floroRanchHandBookSmallSlotItem.LevelItem = new FloroRanchToyLevelItem();
					UniTask val = floroRanchHandBookSmallSlotItem.LevelItem.CreateByActorAsync(((UActorComponent)floroRanchHandBookSmallSlotItem.GetItem(16)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchHandBookSmallSlotItem _003C_003E4__this;

		public FloroRanchUnlockDataBase data;

		private string _003Cicon_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchHandBookSmallSlotItem floroRanchHandBookSmallSlotItem = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					floroRanchHandBookSmallSlotItem.Data = data;
					bool isUnLock = data.IsUnLock;
					int id = 0;
					_003Cicon_003E5__2 = "";
					FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData(floroRanchHandBookSmallSlotItem.ActivityDataType);
					if (data is FloroRanchUnlockCardData floroRanchUnlockCardData)
					{
						FloroRanchCardData cardData = floroRanchUnlockCardData.GetCardData();
						id = cardData.GetRarity();
						_003Cicon_003E5__2 = cardData.GetIcon();
						UUIItem? item = floroRanchHandBookSmallSlotItem.GetItem(12);
						if (item != null)
						{
							item.SetUIActive(cardData.IsSpecialPhantom);
						}
						UUIItem? item2 = floroRanchHandBookSmallSlotItem.GetItem(13);
						if (item2 != null)
						{
							item2.SetUIActive(activityData?.IsUnlockDataHasNewTag(data) ?? false);
						}
						UUIItem? item3 = floroRanchHandBookSmallSlotItem.GetItem(14);
						if (item3 != null)
						{
							item3.SetUIActive(false);
						}
						floroRanchHandBookSmallSlotItem.LevelItem.SetActive(visibility: false);
					}
					else if (data is FloroRanchUnlockToyData floroRanchUnlockToyData)
					{
						FloroRanchToyData toyData = floroRanchUnlockToyData.GetToyData();
						id = toyData.GetRarity();
						_003Cicon_003E5__2 = toyData.GetIcon();
						UUIItem? item4 = floroRanchHandBookSmallSlotItem.GetItem(12);
						if (item4 != null)
						{
							item4.SetUIActive(false);
						}
						UUIItem? item5 = floroRanchHandBookSmallSlotItem.GetItem(13);
						if (item5 != null)
						{
							item5.SetUIActive(activityData?.IsUnlockDataHasNewTag(data) ?? false);
						}
						FloroRanchRaceData toyRaceData = toyData.GetToyRaceData();
						if (toyRaceData != null)
						{
							UUIItem? item6 = floroRanchHandBookSmallSlotItem.GetItem(14);
							if (item6 != null)
							{
								item6.SetUIActive(true);
							}
							floroRanchHandBookSmallSlotItem.SetTextureShowUntilLoaded(toyRaceData.SmallIcon, floroRanchHandBookSmallSlotItem.GetTexture(15));
						}
						else
						{
							UUIItem? item7 = floroRanchHandBookSmallSlotItem.GetItem(14);
							if (item7 != null)
							{
								item7.SetUIActive(false);
							}
						}
						floroRanchHandBookSmallSlotItem.LevelItem.SetActive(visibility: false);
					}
					FloroRanchRarityData floroRanchRarity = FloroRanchModel.Instance.GetFloroRanchRarity(id);
					UUITexture? texture = floroRanchHandBookSmallSlotItem.GetTexture(2);
					if (texture != null)
					{
						((UUIItem)texture).SetUIActive(isUnLock);
					}
					UUIItem? item8 = floroRanchHandBookSmallSlotItem.GetItem(11);
					if (item8 != null)
					{
						item8.SetUIActive(!isUnLock);
					}
					floroRanchHandBookSmallSlotItem.GetRootItem().SetAlpha(0f);
					val2 = floroRanchHandBookSmallSlotItem.SetSpriteAsync(floroRanchRarity.GetRaritySmallBg(), floroRanchHandBookSmallSlotItem.GetSprite(1), setSize: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0267;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0267;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02d6;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0267:
					val.GetResult();
					val2 = floroRanchHandBookSmallSlotItem.SetTextureAsync(_003Cicon_003E5__2, floroRanchHandBookSmallSlotItem.GetTexture(2));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_02d6;
					IL_02d6:
					val.GetResult();
					val2 = floroRanchHandBookSmallSlotItem.SetTextureAsync(_003Cicon_003E5__2, floroRanchHandBookSmallSlotItem.GetTexture(10));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cicon_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cicon_003E5__2 = null;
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

	public FloroRanchUnlockDataBase Data;

	private EFloroRanchActivityDataType ActivityDataType;

	private FloroRanchToyLevelItem LevelItem;

	private Action<FloroRanchHandBookSmallSlotItem> OnClickCallback = (FloroRanchHandBookSmallSlotItem item) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(9);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}

	public void SetActivityDataType(EFloroRanchActivityDataType type)
	{
		ActivityDataType = type;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__9))]
	public override UniTask RefreshAsync(FloroRanchUnlockDataBase data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnToggleClick(EToggleState _)
	{
		if (Data is FloroRanchUnlockCardData floroRanchUnlockCardData)
		{
			FloroRanchCardData cardData = floroRanchUnlockCardData.GetCardData();
			if (cardData != null)
			{
				AudioSystem.Instance.PostEvent(cardData.Video);
			}
		}
		OnClickCallback?.Invoke(this);
	}

	public void BindClickCallback(Action<FloroRanchHandBookSmallSlotItem> callback)
	{
		OnClickCallback = callback;
	}

	public override void OnSelected(bool fireEvent)
	{
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, false, false);
		if (Data.IsUnLock)
		{
			FloroRanchModel.Instance.GetActivityData(ActivityDataType)?.MarkUnlockDataAsViewed(Data);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}
}
