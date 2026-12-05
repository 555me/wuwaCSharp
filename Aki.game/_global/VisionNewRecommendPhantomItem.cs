using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionNewRecommendPhantomItem : UiPanelBase
{
	private enum EPhantomItem
	{
		Item,
		QualitySprite,
		TextureIcon,
		ElementItem,
		RoleItem,
		RoleLightSprite,
		RoleTexture,
		CostText,
		Button,
		TextLevel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionNewRecommendPhantomItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionNewRecommendPhantomItem visionNewRecommendPhantomItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionNewRecommendPhantomItem.VisionFetterSuitItem = new VisionFetterSuitItem(visionNewRecommendPhantomItem.GetItem(3));
					UniTask val = visionNewRecommendPhantomItem.VisionFetterSuitItem.Init();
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

	private VisionNewRecommendPhantomItemData? CurrentData;

	private VisionFetterSuitItem? VisionFetterSuitItem;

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
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnClickPhantomItem)) };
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

	protected override void OnStart()
	{
		GetItem(4).SetUIActive(false);
	}

	public void Reset()
	{
		GetItem(0).SetUIActive(false);
	}

	public void Update(VisionNewRecommendPhantomItemData data)
	{
		CurrentData = data;
		GetItem(0).SetUIActive(true);
		RefreshQualitySprite();
		RefreshSuitElement();
		RefreshTextureIcon();
		RefreshCostText();
		RefreshLevelText();
	}

	private void RefreshQualitySprite()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomItemById = PhantomBattleConfig.Instance.GetPhantomItemById(CurrentData.PhantomId);
		PhantomBattleConfig instance = PhantomBattleConfig.Instance;
		PhantomItem value = phantomItemById.Value;
		string phantomQualityBgSprite = instance.GetPhantomQualityBgSprite(value.QualityId);
		SetSpriteByPath(phantomQualityBgSprite, GetSprite(1), setSize: false);
	}

	private void RefreshSuitElement()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(CurrentData.FetterGroupId);
		VisionFetterSuitItem.Update(fetterGroupById);
	}

	private void RefreshTextureIcon()
	{
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(CurrentData.PhantomId);
		SetTextureByPath(itemConfigData.IconMiddle, GetTexture(2));
	}

	private void RefreshCostText()
	{
		GetText(7).SetText(CurrentData.Cost.ToString(), true);
	}

	private void RefreshLevelText()
	{
		GetText(9).SetText("+" + CurrentData.Level, true);
	}

	private void OnClickPhantomItem()
	{
		if (CurrentData != null)
		{
			int phantomId = CurrentData.PhantomId;
			int uniqueId = CurrentData.UniqueId;
			if (uniqueId > 0)
			{
				ItemController.Instance.OpenItemTipsByItemUid(uniqueId, phantomId);
			}
			else
			{
				ItemController.Instance.OpenItemTipsByItemId(phantomId);
			}
		}
	}
}
