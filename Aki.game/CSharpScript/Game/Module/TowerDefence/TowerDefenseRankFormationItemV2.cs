using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRankFormationItemV2 : GridProxyAbstract<TowerDefenseRankRoleData>
{
	private class EFormationItemComponent
	{
		public const int RoleItem = 0;

		public const int PhantomIconTex = 1;

		public const int OnlineKeyTex = 2;

		public const int FormationItem = 3;

		public const int EmptyItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseRankFormationItemV2 _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRankFormationItemV2 towerDefenseRankFormationItemV = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					towerDefenseRankFormationItemV.ItemGrid = new SmallItemGrid();
					UniTask val = towerDefenseRankFormationItemV.ItemGrid.CreateThenShowByActorAsync(((UActorComponent)towerDefenseRankFormationItemV.GetItem(0)).GetOwner());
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

	private TowerDefenseRankRoleData Data;

	private SmallItemGrid ItemGrid;

	private CharacterSmallItemGrid? CacheGridData;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	private void RefreshOnlineKey()
	{
		UUITexture texture = GetTexture(2);
		if (Data != null && Data.IsOnline)
		{
			((UUIItem)texture).SetUIActive(true);
			string posTexture = TowerDefenseRankItemUtil.Instance.GetPosTexture(Data.Pos);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(posTexture);
			SetTextureByPath(resourcePath, texture);
		}
		else
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	private void RefreshItemGrid()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(Data.RoleSkinId);
		RoleConfig instance = RoleConfig.Instance;
		RoleSkin value = roleSkinConfig.Value;
		Nullable roleConfig = instance.GetRoleConfig(value.RoleId);
		if (CacheGridData == null)
		{
			CacheGridData = new CharacterSmallItemGrid
			{
				Data = null
			};
		}
		CharacterSmallItemGrid? cacheGridData = CacheGridData;
		value = roleSkinConfig.Value;
		cacheGridData.ItemConfigId = value.RoleId;
		CacheGridData.SkinId = Data.RoleSkinId;
		CacheGridData.BottomTextId = "Text_LevelShow_Text";
		CacheGridData.BottomTextParameter = new object[1] { Data.RoleLevel };
		CharacterSmallItemGrid? cacheGridData2 = CacheGridData;
		RoleInfo value2 = roleConfig.Value;
		cacheGridData2.ElementId = value2.ElementId;
		ItemGrid.Apply(CacheGridData);
	}

	private void RefreshPhantomIcon()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefensePhantomById = InstanceDungeonConfig.Instance.GetTowerDefensePhantomById(Data.PhantomId);
		PhantomBattleConfig instance = PhantomBattleConfig.Instance;
		TowerDefencePhantom value = towerDefensePhantomById.Value;
		Nullable phantomItemById = instance.GetPhantomItemById(value.PhantomItemId);
		PhantomItem value2 = phantomItemById.Value;
		SetTextureByPath(value2.IconMiddle, GetTexture(1));
	}

	public override void Refresh(TowerDefenseRankRoleData data, bool isSelected, int gridIndex)
	{
		Data = data;
		bool flag = !data.IsEmpty;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (flag)
		{
			RefreshOnlineKey();
			RefreshItemGrid();
			RefreshPhantomIcon();
		}
	}
}
