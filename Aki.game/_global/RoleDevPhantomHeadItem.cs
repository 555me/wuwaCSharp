using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleDevPhantomHeadItem : UiPanelBase
{
	private enum EComponent
	{
		ButtonHeadItem,
		CircleItemTexture,
		QualitySprite,
		CostItem,
		CostNumText,
		SuitElementItem,
		LevelItem,
		LevelText,
		PanelNor,
		PanelEmpty
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevPhantomHeadItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevPhantomHeadItem roleDevPhantomHeadItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevPhantomHeadItem.VisionFetterSuitItem = new VisionFetterSuitItem();
					UniTask val = roleDevPhantomHeadItem.VisionFetterSuitItem.CreateThenShowByActorAsync(((UActorComponent)roleDevPhantomHeadItem.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private PhantomDataBase? CurrentData;

	private int? CurrentRoleId;

	private readonly int Index;

	private VisionFetterSuitItem? VisionFetterSuitItem;

	public RoleDevPhantomHeadItem(int index)
	{
		Index = index;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickHeadItem)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetRoleId(int roleId)
	{
		CurrentRoleId = roleId;
	}

	public void UpdateItem(PhantomDataBase? data)
	{
		CurrentData = data;
		OnUpdateItem(data);
	}

	protected void OnUpdateItem(PhantomDataBase? data)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (data != null)
		{
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(9);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			RefreshIcon(data);
			RefreshQuality(data);
			RefreshNum(data);
			RefreshLevel(data);
			VisionFetterSuitItem.Update(data.GetFetterGroupConfig());
		}
		else
		{
			UUIItem? item3 = GetItem(8);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(9);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
		}
	}

	private void RefreshIcon(PhantomDataBase data)
	{
		UUITexture texture = GetTexture(1);
		if (texture != null && data != null)
		{
			string text = InventoryConfig.Instance.GetItemConfigData(data.GetConfigId(useSkin: true))?.Icon;
			if (!string.IsNullOrEmpty(text))
			{
				SetTextureByPath(text, texture);
			}
		}
	}

	private void RefreshQuality(PhantomDataBase data)
	{
		UUISprite sprite = GetSprite(2);
		if (sprite != null && data != null)
		{
			int quality = data.GetQuality();
			string phantomQualityBgSprite = PhantomBattleConfig.Instance.GetPhantomQualityBgSprite(quality);
			if (!string.IsNullOrEmpty(phantomQualityBgSprite))
			{
				SetSpriteByPath(phantomQualityBgSprite, sprite, setSize: false);
			}
		}
	}

	private void RefreshNum(PhantomDataBase data)
	{
		UUIText text = GetText(4);
		if (text != null && data != null)
		{
			text.SetText(data.GetCost().ToString(), true);
		}
	}

	private void RefreshLevel(PhantomDataBase data)
	{
		UUIText text = GetText(7);
		if (text != null && data != null)
		{
			text.SetText("+" + data.GetPhantomLevel(), true);
		}
	}

	public PhantomDataBase? GetCurrentData()
	{
		return CurrentData;
	}

	private void OnClickHeadItem()
	{
		if (CurrentRoleId.HasValue)
		{
			int index = Index;
			PhantomBattleModel.Instance.CurrentEquipmentSelectIndex = index;
			int equipByIndex = PhantomBattleController.Instance.GetEquipByIndex(CurrentRoleId.Value, index);
			PhantomBattleModel.Instance.CurrentSelectUniqueId = equipByIndex;
			PhantomUtil.OpenVisionEquipmentView(CurrentRoleId.Value, index);
		}
	}
}
