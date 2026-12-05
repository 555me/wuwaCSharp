using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerDescTeamItem : GridProxyAbstract<ShipTowerTeamData>
{
	private static class EChildType
	{
		public const int TxtTitle = 0;

		public const int TxtScore = 1;

		public const int TxtWord = 2;

		public const int TxtMechanismTitle = 3;

		public const int BtnMechanismDetail = 4;

		public const int VLayoutMechanismList = 5;

		public const int SpriteTeamBg = 6;

		public const int SpriteTeamSelect = 7;

		public const int TextureTeamIndex = 8;

		public const int TxtTeamRecommendLv = 9;

		public const int HLayoutRoleList = 10;

		public const int ItemBuff = 11;

		public const int ToggleTeamRoot = 12;

		public const int TxtMechanismDesc = 13;

		public const int MLayout = 14;

		public const int ItemWord = 15;

		public const int TxtTeamName = 16;

		public const int QuickPassItem = 17;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerDescTeamItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerDescTeamItem CS_0024_003C_003E8__locals18 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)CS_0024_003C_003E8__locals18).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				UUIHorizontalLayout horizontalLayout = CS_0024_003C_003E8__locals18.GetHorizontalLayout(10);
				UUIMultiTemplateLayout multiTemplateLayout = CS_0024_003C_003E8__locals18.GetMultiTemplateLayout(14);
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(15)).GetOwner();
				AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
				CS_0024_003C_003E8__locals18.RoleLayout = new GenericLayout<ShipTowerRoleItem, ShipTowerRoleData>((UUILayoutBase)(object)horizontalLayout, CS_0024_003C_003E8__locals18.CreateRoleItem);
				CS_0024_003C_003E8__locals18.WordLayout = new GenericLayout<ShipTowerWordItem, ShipTowerWordItemData>((UUILayoutBase)(object)multiTemplateLayout, CS_0024_003C_003E8__locals18.CreateWordItem, gridActor);
				CS_0024_003C_003E8__locals18.BuffItem = new SmallItemGrid();
				CS_0024_003C_003E8__locals18.BuffItem.Initialize(((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(11)).GetOwner());
				CS_0024_003C_003E8__locals18.BuffItem.BindOnExtendToggleClicked(CS_0024_003C_003E8__locals18.OnClickBuff);
				CS_0024_003C_003E8__locals18.BuffItem.BindEmptySlotButtonCallback((SmallItemGridButtonCallback _) =>
				{
					CS_0024_003C_003E8__locals18.OnClickBuff(null);
				});
				CS_0024_003C_003E8__locals18.BuffItem.BindOnCanExecuteChange((object? _, bool __, EToggleState ___) => false);
				CS_0024_003C_003E8__locals18.GetExtendToggle(12).bLockStateOnSelect = true;
				CS_0024_003C_003E8__locals18.SetTeamToggleIsSelect(isSelect: false);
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

	private ShipTowerTeamData? ItemData;

	private GenericLayout<ShipTowerRoleItem, ShipTowerRoleData> RoleLayout;

	private GenericLayout<ShipTowerWordItem, ShipTowerWordItemData> WordLayout;

	private SmallItemGrid BuffItem;

	public Action<ShipTowerTeamData>? RoleClickCallBack;

	public Action<ShipTowerTeamData>? BuffClickCallBack;

	public Action<ShipTowerTeamData>? MechanismClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIVerticalLayout)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIText)),
			(10, typeof(UUIHorizontalLayout)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIExtendToggle)),
			(14, typeof(UUIMultiTemplateLayout)),
			(13, typeof(UUIText)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickMechanismDetail)),
			(12, new Action<EToggleState>(OnClickTeamRoot))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeCreate()
	{
	}

	protected override void OnStart()
	{
	}

	protected override void OnBeforeDestroy()
	{
	}

	public override void Refresh(ShipTowerTeamData data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(ShipTowerTeamData data)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		Nullable instanceDungeonCfg = data.GetInstanceDungeonCfg();
		Nullable shipTowerStageCfg = data.GetShipTowerStageCfg();
		int recommendLevelByInstId = ShipTowerModel.Instance.GetRecommendLevelByInstId(data.InstId);
		GetText(0).ShowTextNew(data.TeamInstName);
		GetText(16).ShowTextNew(data.TeamName);
		GetText(1).SetText(data.CurrentScore.ToString(), true);
		List<int> list;
		if (!shipTowerStageCfg.HasValue)
		{
			list = new List<int>();
		}
		else
		{
			list = new List<int>();
			int num = 0;
			while (true)
			{
				int num2 = num;
				SlashTowerStageInfo value = shipTowerStageCfg.Value;
				if (num2 >= value.BuffIdLength)
				{
					break;
				}
				List<int> list2 = list;
				value = shipTowerStageCfg.Value;
				list2.Add(value.BuffId(num));
				num++;
			}
		}
		UpdateWords(list);
		GetText(3).ShowTextNew("GhostShipMonster_Text1");
		UUIText? text = GetText(13);
		object obj;
		InstanceDungeon valueOrDefault;
		if (!instanceDungeonCfg.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = instanceDungeonCfg.GetValueOrDefault();
			obj = valueOrDefault.DungeonDesc;
		}
		if (obj == null)
		{
			obj = "";
		}
		text.ShowTextNew((string)obj);
		object obj2;
		if (!instanceDungeonCfg.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = instanceDungeonCfg.GetValueOrDefault();
			obj2 = valueOrDefault.DifficultyIcon;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		SetTextureByPath((string)obj2, GetTexture(8));
		UUIText text2 = GetText(9);
		LguiUtil.Instance.SetLocalTextNew(text2, "GhostShipTeamRecommendLv_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(recommendLevelByInstId));
		int stageId = data.StageId;
		ShipTowerStageData stageDataById = ShipTowerModel.Instance.GetStageDataById(stageId);
		GetItem(17).SetUIActive(stageDataById.IsQuickPass);
		UpdateRoleList();
		UpdateBuff();
	}

	private void OnClickMechanismDetail()
	{
		MechanismClickCallBack?.Invoke(ItemData);
	}

	private void OnClickTeamRoot(EToggleState toggleState)
	{
		RoleClickCallBack?.Invoke(ItemData);
	}

	public void SetTeamToggleIsSelect(bool isSelect)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isSelect ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(12);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	private void UpdateWords(List<int> buffIdList)
	{
		string text = "GhostShipMonster_Text2";
		string text2 = TextConfig.Instance.GetMultiTextByKey(text, text);
		if (buffIdList.Count == 0)
		{
			string text3 = "GhostShipMonsterNull_Text";
			string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(text3, text3);
			text2 = text2 + "  " + multiTextByKey;
		}
		GetText(2).SetText(text2, true);
		WordLayout.RefreshByData(ItemData.GetWordInfoList());
	}

	public void UpdateRoleList()
	{
		RoleLayout.RefreshByData(ItemData.GetUseRoleList());
	}

	public void UpdateBuff()
	{
		int num = ItemData.BuffDataEdit?.ItemId ?? 0;
		if (num > 0)
		{
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = ItemData,
				ItemConfigId = num
			};
			BuffItem.Apply(parameters);
		}
		else
		{
			BuffItem.Apply(new EmptySmallItemGrid());
		}
	}

	private void OnClickBuff(MediumItemGridExtendCallback? _)
	{
		BuffItem.SetSelected(bSelected: false, bForce: true);
		BuffClickCallBack?.Invoke(ItemData);
	}

	private ShipTowerRoleItem CreateRoleItem()
	{
		return new ShipTowerRoleItem();
	}

	private ShipTowerWordItem CreateWordItem()
	{
		return new ShipTowerWordItem();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		string text = configParams[0];
		UUIItem val = null;
		switch (text)
		{
		case "Desc":
		{
			UUIText? text2 = GetText(13);
			val = ((text2 != null) ? ((UUIItem)text2).GetParentAsUIItem() : null);
			break;
		}
		case "Item":
			val = BuffItem.GetRootItem();
			break;
		case "TeamAndItem":
			val = GetGuideUiItem("1");
			break;
		case "TeamAndItemOuter":
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(12);
			val = ((extendToggle != null) ? ((ULGUIBehaviour)extendToggle).GetRootComponent() : null);
			break;
		}
		}
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
