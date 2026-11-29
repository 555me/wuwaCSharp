using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class NormalRewardItem : SignRewardItemBase
{
	private class ENormalRewardItemComponents
	{
		public const int CommonItemGridSmall = 0;

		public const int TxtDay = 1;

		public const int TxtReward = 2;

		public const int Toggle = 3;

		public const int PnlReward = 4;

		public const int SprFrame = 5;

		public const int SprBgDesc = 6;

		public const int SpriteBg = 7;

		public const int RewardEffect = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NormalRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NormalRewardItem normalRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					normalRewardItem.CommonSmallItemGridInner = new SmallItemGrid();
					normalRewardItem.CommonSmallItemGridInner.SkipDestroyActor = true;
					UniTask val = normalRewardItem.CommonSmallItemGridInner.CreateThenShowByActorAsync(((UActorComponent)normalRewardItem.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				normalRewardItem.CommonSmallItemGridInner.GetItemGridExtendToggle().CanExecuteChange.Bind((Func<bool>)(() => false));
				normalRewardItem.CommonSmallItemGridInner.BindOnExtendToggleClicked(normalRewardItem.OnExtendToggleClicked);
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

	private SmallItemGrid? CommonSmallItemGridInner;

	private int ConfigId;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnClickToggle));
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

	protected override void OnBeforeDestroy()
	{
		if (CommonSmallItemGridInner != null)
		{
			AddChild(CommonSmallItemGridInner);
		}
	}

	public void SetDayText(int day)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "DayNum", new _003C_003Ez__ReadOnlySingleElementList<object>(day));
	}

	public void SetStateText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textId);
	}

	public override void RefreshByData(OneItemConfig data, SignState state, int index)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		Index = index;
		ConfigId = data.ItemId;
		SetDayText(index + 1);
		SetStateText(GetRewardStateTextId(state));
		bool uIActive = (int)state == 2;
		bool flag = (CanGetReward = (int)state == 1);
		UUIText text = GetText(2);
		if (text != null)
		{
			bool flag2 = (int)state == 0;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
		GetItem(4).SetUIActive(uIActive);
		((UUIItem)GetSprite(5)).SetUIActive(flag);
		((UUIItem)GetSprite(6)).SetUIActive(flag);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(flag ? "SP_NewSignInSmallItemBg_Reward" : "SP_NewSignInSmallItemBg_Normal");
		SetSpriteByPath(resourcePath, GetSprite(7), setSize: false);
		GetItem(8).SetUIActive(flag);
		RefreshGrid(data, state);
	}

	private void RefreshGrid(OneItemConfig data, SignState state)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		int count = data.Count;
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(ConfigId);
		bool value = (int)state == 1;
		bool value2 = (int)state == 0;
		bool value3 = (int)state == 2;
		switch (itemDataTypeByConfigId)
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(ConfigId);
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
			{
				Data = data
			};
			RoleInfo value4 = roleConfig.Value;
			characterSmallItemGrid.ElementId = value4.ElementId;
			characterSmallItemGrid.ItemConfigId = ConfigId;
			characterSmallItemGrid.BottomText = count.ToString();
			value4 = roleConfig.Value;
			characterSmallItemGrid.QualityId = value4.QualityId;
			characterSmallItemGrid.IsReceivableVisible = value;
			characterSmallItemGrid.IsLockVisible = value2;
			characterSmallItemGrid.IsReceivedVisible = value3;
			CharacterSmallItemGrid parameters3 = characterSmallItemGrid;
			CommonSmallItemGridInner.Apply(parameters3);
			break;
		}
		case InventoryDefine.EItemDataType.PhantomItem:
		{
			PhantomSmallItemGrid parameters2 = new PhantomSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = count.ToString(),
				IsReceivableVisible = value,
				IsLockVisible = value2,
				IsReceivedVisible = value3
			};
			CommonSmallItemGridInner.Apply(parameters2);
			break;
		}
		default:
		{
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = count.ToString(),
				IsReceivableVisible = value,
				IsLockVisible = value2,
				IsReceivedVisible = value3
			};
			CommonSmallItemGridInner.Apply(parameters);
			break;
		}
		}
	}

	private void OnExtendToggleClicked(MediumItemGridExtendCallback callback)
	{
		if (CanGetReward)
		{
			OnClickToGet?.Invoke(Index);
		}
		else
		{
			ActivitySevenDaySignDefine.OpenSignActivityRewardPreviewWhenLocked(ConfigId);
		}
	}
}
