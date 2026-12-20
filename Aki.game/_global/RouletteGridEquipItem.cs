using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class RouletteGridEquipItem : RouletteGridBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteGridEquipItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RouletteGridEquipItem rouletteGridEquipItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016c;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0215;
				}
				Nullable itemConfig;
				UniTask val3;
				if (rouletteGridEquipItem.Data != null)
				{
					rouletteGridEquipItem.Data.ShowNum = false;
					if (rouletteGridEquipItem.IsDataValid())
					{
						int id = rouletteGridEquipItem.Data.Id;
						itemConfig = InventoryConfig.Instance.GetItemConfig(id);
						Nullable config = SpecialItemConfig.Instance.GetConfig(id);
						if (!itemConfig.HasValue)
						{
							Log.Instance.Error((ELogModule)61, (ELogAuthor)38, "[FuncMenuWheel]轮盘道具格子对应ItemId不存在", new ReadOnlySpan<(string, object)>(("ItemId", (object)id)));
						}
						Nullable val2 = config;
						if (val2.HasValue)
						{
							SpecialItem value = val2.Value;
							if (!value.NeedShowNum)
							{
								goto IL_00db;
							}
						}
						rouletteGridEquipItem.Data.ShowNum = true;
						int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(id);
						rouletteGridEquipItem.Data.DataNum = itemCountByConfigId;
						goto IL_00db;
					}
					if (rouletteGridEquipItem.Data.State == EGridBehavior.Normal)
					{
						rouletteGridEquipItem.Data.Name = rouletteGridEquipItem.GetItemEmptyNameTextIdByRouletteType();
						rouletteGridEquipItem.IsIconTexture = false;
						string stringConfig = ConfigCommonParamById.GetStringConfig("Roulette_EmptyItem_Sprite");
						if (stringConfig != "")
						{
							val3 = rouletteGridEquipItem.LoadSpriteIcon(stringConfig);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__0>(ref val, ref this);
								return;
							}
							goto IL_0215;
						}
					}
				}
				goto end_IL_000e;
				IL_016c:
				val.GetResult();
				goto end_IL_000e;
				IL_00db:
				if (itemConfig.HasValue)
				{
					RouletteData? data = rouletteGridEquipItem.Data;
					ItemInfo value2 = itemConfig.Value;
					data.Name = value2.Name;
				}
				rouletteGridEquipItem.IsIconTexture = true;
				val3 = rouletteGridEquipItem.LoadIconByItemId(rouletteGridEquipItem.Data.Id);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__0>(ref val, ref this);
					return;
				}
				goto IL_016c;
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

	[AsyncStateMachine(typeof(_003CInit_003Ed__0))]
	protected override UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnSelect(bool bSelect)
	{
		if (!bSelect || Data == null || Data.State != EGridBehavior.Normal)
		{
			return;
		}
		if (Data.Id == 0)
		{
			RouletteController.Instance.OpenEmptyTips();
		}
		else
		{
			if (!IsDataValid())
			{
				return;
			}
			CharacterExploreModel.Instance.SetExploreSkillId(3001, EExploreSkillLayer.Roulette, "RouletteGridEquipItem.OnSelect");
			RouletteController.Instance.EquipItemSetRequest(Data.Id, (bool success) =>
			{
				if (success)
				{
					AudioSystem.Instance.PostEvent("play_ui_fx_spl_roulette_new_equip");
				}
			});
		}
	}

	private string GetItemEmptyNameTextIdByRouletteType()
	{
		return RouletteModel.Instance.GetCurrentExploreRouletteListData().RouletteType switch
		{
			ERouletteType.Explore => "ExploreTools_10001_Name", 
			ERouletteType.Mecha => "ExploreTools_10002_Name", 
			_ => "ExploreTools_10001_Name", 
		};
	}
}
