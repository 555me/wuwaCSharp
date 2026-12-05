using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionAssembleItem : UiPanelBase
{
	private enum EComponent
	{
		Item,
		QualitySprite,
		TextureIcon,
		ElementItem,
		RoleItem,
		RoleLightSprite,
		RoleTexture,
		CostText,
		UiItem_ItemRoverElement
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionAssembleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionAssembleItem visionAssembleItem = _003C_003E4__this;
			try
			{
				if ((uint)num > 1u)
				{
					visionAssembleItem.VisionFetterSuitItem = new VisionFetterSuitItem(visionAssembleItem.GetItem(3));
					visionAssembleItem.VisionAssembleMainRoleHeadItem = new VisionAssembleMainRoleHeadItem(visionAssembleItem.GetItem(8));
				}
				try
				{
					Awaiter val;
					UniTask val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_00fd;
						}
						val2 = visionAssembleItem.VisionFetterSuitItem.Init();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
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
					val2 = visionAssembleItem.VisionAssembleMainRoleHeadItem.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00fd;
					IL_00fd:
					val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						visionAssembleItem.GetItem(3).SetUIActive(true);
					}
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

	private VisionFetterSuitItem? VisionFetterSuitItem;

	private VisionAssembleMainRoleHeadItem? VisionAssembleMainRoleHeadItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem))
		};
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

	public void Reset()
	{
		GetItem(0).SetUIActive(false);
	}

	public void Update(int visionId)
	{
		GetItem(0).SetUIActive(true);
		RefreshQualitySprite(visionId);
		RefreshSuitElement(visionId);
		RefreshTextureIcon(visionId);
		SetRoleHead(visionId);
		RefreshCostText(visionId);
	}

	public void SetRoleHead(int visionId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		int? phantomEquipOnRoleId = PhantomBattleModel.Instance.GetPhantomEquipOnRoleId(visionId);
		if (!phantomEquipOnRoleId.HasValue)
		{
			GetItem(4).SetUIActive(false);
			GetItem(8).SetUIActive(false);
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(phantomEquipOnRoleId.Value);
		RoleModel instance = RoleModel.Instance;
		RoleInfo value = roleConfig.Value;
		if (instance.IsMainRole(value.Id))
		{
			VisionAssembleMainRoleHeadItem.Refresh(visionId);
			GetItem(4).SetUIActive(false);
			GetItem(8).SetUIActive(true);
		}
		else
		{
			RefreshRoleItem(visionId);
			GetItem(4).SetUIActive(true);
			GetItem(8).SetUIActive(false);
		}
	}

	private void RefreshRoleItem(int visionId)
	{
		int? phantomEquipOnRoleId = PhantomBattleModel.Instance.GetPhantomEquipOnRoleId(visionId);
		if (!phantomEquipOnRoleId.HasValue)
		{
			GetItem(4).SetUIActive(false);
			return;
		}
		if (RoleModel.Instance.GetRoleDataById(phantomEquipOnRoleId.Value) == null)
		{
			GetItem(4).SetUIActive(false);
			return;
		}
		GetItem(4).SetUIActive(true);
		RefreshLightSprite(visionId);
		RefreshRoleTexture(visionId);
	}

	private void RefreshRoleTexture(int visionId)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		UUITexture roleTexture = GetTexture(6);
		int? phantomEquipOnRoleId = PhantomBattleModel.Instance.GetPhantomEquipOnRoleId(visionId);
		RoleDataBase roleDataBase = (phantomEquipOnRoleId.HasValue ? RoleModel.Instance.GetRoleDataById(phantomEquipOnRoleId.Value) : null);
		if (roleDataBase == null)
		{
			((UUIItem)roleTexture).SetUIActive(false);
			return;
		}
		int roleSkinId = roleDataBase.GetRoleSkinId();
		RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId).Value;
		string card = value.Card;
		SetRoleSkinIcon(card, roleTexture, roleSkinId, null, (bool _) =>
		{
			((UUIItem)roleTexture).SetUIActive(true);
		});
	}

	private void RefreshQualitySprite(int visionId)
	{
		int quality = PhantomBattleModel.Instance.GetPhantomBattleData(visionId).GetQuality();
		string phantomQualityBgSprite = PhantomBattleConfig.Instance.GetPhantomQualityBgSprite(quality);
		SetSpriteByPath(phantomQualityBgSprite, GetSprite(1), setSize: false);
	}

	private void RefreshLightSprite(int visionId)
	{
		string path = ((!PhantomBattleModel.Instance.CheckPhantomIsMain(visionId)) ? UiResourceConfig.Instance.GetResourcePath("SP_ItemHeadBg2") : UiResourceConfig.Instance.GetResourcePath("SP_ItemHeadBg1"));
		SetSpriteByPath(path, GetSprite(5), setSize: false);
	}

	private void RefreshSuitElement(int visionId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(visionId);
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(phantomBattleData.GetFetterGroupId());
		VisionFetterSuitItem.Update(fetterGroupById);
	}

	private void RefreshTextureIcon(int visionId)
	{
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(visionId);
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(phantomBattleData.GetConfigId(useSkin: true));
		SetTextureByPath(itemConfigData.IconMiddle, GetTexture(2));
	}

	private void RefreshCostText(int visionId)
	{
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(visionId);
		GetText(7).SetText(phantomBattleData.GetCost().ToString(), true);
	}
}
