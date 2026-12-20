using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class BuffItemControl : UiControllerBase
{
	private const int TRIAL_ROLE_ID = 10000;

	private static BuffItemControl? _Instance;

	public static BuffItemControl Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24700, (Action<IMessage, CallbackStatus>)NotifyBuffItem);
		Net.Instance.Register((ENotifyMessageId)27882, (Action<IMessage, CallbackStatus>)BuffItemUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24700);
		Net.Instance.UnRegister((ENotifyMessageId)27882);
	}

	public void RequestUseBuffItem(int itemConfigId, int useCount, int useRoleConfigId)
	{
		BuffItemRequest val = BuffItemRequest.Create();
		val.ItemId = itemConfigId;
		val.Num = useCount;
		val.RoleId = useRoleConfigId;
		Log.Instance.Info((ELogModule)113, (ELogAuthor)38, "[Inventory]客户端请求使用Buff道具", new ReadOnlySpan<(string, object)>(("massage", (object)val)));
		Net.Instance.Call((ERequestMessageId)16971, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)responseBuffItem, 0);
		void responseBuffItem(IMessage? msg, CallbackStatus? status)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			BuffItemResponse val2 = (BuffItemResponse)msg;
			if ((int)val2.ErrorCode == 0)
			{
				BuffItem buffItemInfo = val2.BuffItemInfo;
				if (buffItemInfo != null)
				{
					int itemId = buffItemInfo.ItemId;
					long cdTime = buffItemInfo.CdTime;
					double serverTime = TimeUtil.Instance.GetServerTime();
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("endTimeStamp", cdTime);
					buffer[1] = ("nowTimeStamp", serverTime);
					buffer[2] = ("remainingTime", (double)cdTime - serverTime);
					buffer[3] = ("massage", val2);
					instance.Info((ELogModule)113, (ELogAuthor)38, "[Inventory]服务端返回Buff道具数据", (ReadOnlySpan<(string, object)>)buffer);
					string textById = TextConfig.Instance.GetTextById("UseBuffItemText");
					ItemInfo value = InventoryConfig.Instance.GetItemConfig(itemId).Value;
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
					textById = textById.Replace("{0}", localTextNew);
					ScrollingTipsController.Instance.ShowTipsByText(textById);
					BuffItemModel instance2 = BuffItemModel.Instance;
					BuffItemConfig instance3 = BuffItemConfig.Instance;
					instance2.SetCurrentUseBuffItemId(itemId);
					Nullable buffItemConfig = instance3.GetBuffItemConfig(itemId);
					if (!buffItemConfig.HasValue)
					{
						Log.Instance.Info((ELogModule)113, (ELogAuthor)38, "[Inventory]服务端返回Buff道具数据时，s.属性奖励表中找不到对应Buff道具", new ReadOnlySpan<(string, object)>(("massage", (object)val2)));
					}
					else
					{
						BuffItem value2 = buffItemConfig.Value;
						int publicCdGroup = value2.PublicCdGroup;
						if (publicCdGroup > 0)
						{
							IReadOnlyList<BuffItem> buffItemConfigByPublicCdGroup = instance3.GetBuffItemConfigByPublicCdGroup(publicCdGroup);
							Nullable buffItemCdGroup = instance3.GetBuffItemCdGroup(publicCdGroup);
							foreach (BuffItem item in buffItemConfigByPublicCdGroup)
							{
								BuffItem current = item;
								int id = current.Id;
								BuffItemCdGroup value3 = buffItemCdGroup.Value;
								instance2.SetBuffItemCdTimeStamp(id, cdTime, value3.CoolDownTime);
							}
						}
						else
						{
							value2 = buffItemConfig.Value;
							instance2.SetBuffItemCdTimeStamp(itemId, cdTime, value2.Cd);
						}
						EventSystem.Instance.Emit(EEventName.OnUseBuffItem, itemId, cdTime, useCount);
					}
				}
			}
		}
	}

	private void NotifyBuffItem(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BuffItemNotify val = (BuffItemNotify)msg;
		RepeatedField<BuffItem> itemBuffList = val.ItemBuffList;
		if (itemBuffList != null)
		{
			Log.Instance.Info((ELogModule)113, (ELogAuthor)38, "[Inventory]服务端通知Buff道具数据", default(ReadOnlySpan<(string, object)>));
			foreach (BuffItem item in itemBuffList)
			{
				RefreshBuffItem(item);
			}
		}
		RepeatedField<EquipBuffItem> equipItemList = val.EquipItemList;
		if (equipItemList == null)
		{
			return;
		}
		foreach (EquipBuffItem item2 in equipItemList)
		{
			RefreshEquipBuffItem(item2);
		}
	}

	private void BuffItemUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BuffItemUpdateNotify val = (BuffItemUpdateNotify)msg;
		if (val.BuffItem != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ItemId", val.BuffItem.ItemId);
			buffer[1] = ("Cd", val.BuffItem.CdTime);
			instance.Info((ELogModule)113, (ELogAuthor)38, "[Inventory]服务端通知Buff道具进入CD", (ReadOnlySpan<(string, object)>)buffer);
			RefreshBuffItem(val.BuffItem);
		}
		RepeatedField<EquipBuffItem> equipItemList = val.EquipItemList;
		if (equipItemList == null)
		{
			return;
		}
		foreach (EquipBuffItem item in equipItemList)
		{
			RefreshEquipBuffItem(item, notifyUpdate: true);
		}
	}

	private void RefreshBuffItem(BuffItem buffInfo)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		int itemId = buffInfo.ItemId;
		if (itemId == 0)
		{
			return;
		}
		long cdTime = buffInfo.CdTime;
		BuffItemConfig instance = BuffItemConfig.Instance;
		BuffItemModel instance2 = BuffItemModel.Instance;
		Nullable buffItemConfig = instance.GetBuffItemConfig(itemId);
		if (!buffItemConfig.HasValue)
		{
			Log.Instance.Info((ELogModule)113, (ELogAuthor)38, "[Inventory]服务端通知Buff道具进入CD时，s.属性奖励表中找不到对应Buff道具", new ReadOnlySpan<(string, object)>(("ItemId", (object)buffInfo.ItemId)));
			return;
		}
		BuffItem value = buffItemConfig.Value;
		int publicCdGroup = value.PublicCdGroup;
		if (publicCdGroup > 0)
		{
			IReadOnlyList<BuffItem> buffItemConfigByPublicCdGroup = instance.GetBuffItemConfigByPublicCdGroup(publicCdGroup);
			Nullable buffItemCdGroup = instance.GetBuffItemCdGroup(publicCdGroup);
			{
				foreach (BuffItem item in buffItemConfigByPublicCdGroup)
				{
					BuffItem current = item;
					int id = current.Id;
					BuffItemCdGroup value2 = buffItemCdGroup.Value;
					instance2.SetBuffItemCdTimeStamp(id, cdTime, value2.CoolDownTime);
				}
				return;
			}
		}
		value = buffItemConfig.Value;
		instance2.SetBuffItemCdTimeStamp(itemId, cdTime, value.Cd);
	}

	private void RefreshEquipBuffItem(EquipBuffItem itemInfo, bool notifyUpdate = false)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		int itemId = itemInfo.ItemId;
		bool equiped = itemInfo.Equiped;
		bool flag = BuffItemModel.Instance.IsEquippedBuffItem(itemId);
		if (notifyUpdate)
		{
			bool flag2 = !flag & equiped;
			bool flag3 = flag && !equiped;
			if ((flag2 | flag3) && UiManager.Instance.IsViewOpen(EUiViewName.InventoryView))
			{
				IReadOnlyList<BuffEquipItem> buffEquipItemByItemId = BuffItemConfig.Instance.GetBuffEquipItemByItemId(itemId);
				if (buffEquipItemByItemId.Count > 0)
				{
					BuffEquipItem val;
					string text;
					if (!flag2)
					{
						val = buffEquipItemByItemId[0];
						text = val.UnEquipTips;
					}
					else
					{
						val = buffEquipItemByItemId[0];
						text = val.EquipTips;
					}
					string text2 = text;
					if (!StringUtils.IsEmpty(text2))
					{
						ScrollingTipsController.Instance.ShowTipsByTextId(text2);
					}
				}
			}
		}
		BuffItemModel.Instance.SetBuffEquipItem(itemId, equiped);
		EventSystem.Instance.Emit(EEventName.OnEquipBuffItemUpdate, itemId, equiped);
	}

	public void InitializeAllUseBuffItemRoleFromPlayerFormationInstance(int useItemConfigId)
	{
		BuffItemModel instance = BuffItemModel.Instance;
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems(onlyMyRole: true);
		for (int i = 0; i < teamNormalRoleItems.Count; i++)
		{
			SceneTeamItem sceneTeamItem = teamNormalRoleItems[i];
			if (sceneTeamItem.GetConfigId <= 10000)
			{
				int position = i + 1;
				int getConfigId = sceneTeamItem.GetConfigId;
				string roleName = RoleModel.Instance.GetRoleName(getConfigId);
				EntityHandle entityHandle = sceneTeamItem.EntityHandle;
				object obj;
				if (entityHandle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityHandle.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseAttributeComponent>() : null);
				}
				BaseAttributeComponent baseAttributeComponent = (BaseAttributeComponent)obj;
				int roleLevel = 0;
				int maxAttribute = 0;
				int currentAttribute = 0;
				if (baseAttributeComponent != null)
				{
					roleLevel = (int)baseAttributeComponent.GetCurrentValue((EAttributeType)1);
					maxAttribute = (int)baseAttributeComponent.GetCurrentValue((EAttributeType)2);
					currentAttribute = (int)baseAttributeComponent.GetCurrentValue((EAttributeType)3);
				}
				instance.NewUseBuffItemRoleData(roleName, position, getConfigId, roleLevel, currentAttribute, maxAttribute, useItemConfigId, (Entity)(object)entityHandle.Entity);
			}
		}
	}

	public bool TryUseResurrectionItem(int roleConfigId)
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("use_buff_item_id_list");
		InventoryModel instance = InventoryModel.Instance;
		BuffItemModel instance2 = BuffItemModel.Instance;
		BuffItemConfig instance3 = BuffItemConfig.Instance;
		bool flag = true;
		bool flag2 = true;
		double num = 3.402823466E+38;
		foreach (int item in intArrayConfig)
		{
			if (instance.GetItemCountByConfigId(item) <= 0 || !instance3.IsResurrectionItem(item))
			{
				continue;
			}
			flag = false;
			double buffItemRemainCdTime = instance2.GetBuffItemRemainCdTime(item);
			if (buffItemRemainCdTime > 0.0)
			{
				if (buffItemRemainCdTime < num)
				{
					num = buffItemRemainCdTime;
				}
				continue;
			}
			flag2 = false;
			ReviveItemData param = new ReviveItemData(roleConfigId, intArrayConfig, item);
			if (!UiManager.Instance.IsViewShow(EUiViewName.UseReviveItemView))
			{
				UiManager.Instance.OpenView(EUiViewName.UseReviveItemView, param);
			}
			return true;
		}
		if (flag)
		{
			ScrollingTipsController.Instance.ShowTipsById("NotResurrectionItem");
		}
		else if (flag2)
		{
			ScrollingTipsController.Instance.ShowTipsById("AllResurrectionItemInCd", num.ToString("0"));
		}
		return false;
	}

	public static BuffItemControl GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new BuffItemControl();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BuffItemControl()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
