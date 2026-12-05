using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrBuildBottomPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButton_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrBuildBottomPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrBuildBottomPanel villageInfrBuildBottomPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = villageInfrBuildBottomPanel.Button.CreateThenShowByActorAsync(((UActorComponent)villageInfrBuildBottomPanel.GetButton(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButton_003Ed__9>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrBuildBottomPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrBuildBottomPanel villageInfrBuildBottomPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					villageInfrBuildBottomPanel.SetOpenParam();
					UniTask val = villageInfrBuildBottomPanel.CreateButton();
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

	private int SelectId;

	private EVillageInfrSelectType SelectType;

	private bool IsDelivery;

	private readonly ButtonItem Button = new ButtonItem();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent))
		};
	}

	private InfrV2TreeBuild GetTreeConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return VillageInfrConfig.Instance.GetInfrTreeBuild(SelectId).Value;
	}

	private InfrV2Level GetVillageConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return VillageInfrConfig.Instance.GetInfrLevel(SelectId).Value;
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

	private void SetOpenParam()
	{
		IVillageInfrBuildInfoParam villageInfrBuildInfoParam = OpenParam as IVillageInfrBuildInfoParam;
		SelectType = villageInfrBuildInfoParam.SelectType;
		SelectId = villageInfrBuildInfoParam.SelectId;
		IsDelivery = villageInfrBuildInfoParam.IsDelivery;
	}

	[AsyncStateMachine(typeof(_003CCreateButton_003Ed__9))]
	private UniTask CreateButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButton_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButton_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Refresh();
	}

	public void Refresh(IVillageInfrBuildInfoParam? param = null)
	{
		if (param != null)
		{
			OpenParam = param;
			SetOpenParam();
		}
		RefreshLevel();
		RefreshProgress();
		RefreshMaxLevel();
		RefreshFinishState();
		RefreshButton();
	}

	private void RefreshLevel()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (SelectType != EVillageInfrSelectType.Village)
		{
			GetItem(0).SetUIActive(false);
			return;
		}
		GetItem(0).SetUIActive(true);
		UUIText? text = GetText(1);
		InfrV2Level villageConfig = GetVillageConfig();
		text.ShowTextNew(villageConfig.Name);
	}

	private void RefreshProgress()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo value2;
		if (SelectType == EVillageInfrSelectType.Village)
		{
			if (SelectId >= VillageInfrConfig.Instance.GetInfrMaxLevel())
			{
				GetItem(3).SetUIActive(false);
				return;
			}
			GetItem(3).SetUIActive(true);
			InfrV2Level villageConfig = GetVillageConfig();
			Dictionary<int, int>.Enumerator enumerator = villageConfig.Requirement().GetEnumerator();
			enumerator.MoveNext();
			KeyValuePair<int, int> current = enumerator.Current;
			int key = current.Key;
			int value = current.Value;
			Nullable config = ItemConfig.Instance.GetConfig(key);
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(key);
			value2 = config.Value;
			SetTextureByPath(value2.Icon, GetTexture(4));
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "VillageInfr_Village_Quantityprops", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { itemCountByConfigId, value }));
			return;
		}
		VillageInfrModel instance = VillageInfrModel.Instance;
		if (!instance.GetTreeIsUnlock(SelectId) || instance.GetTreeIsComplete(SelectId))
		{
			GetItem(3).SetUIActive(false);
			return;
		}
		GetItem(3).SetUIActive(true);
		InfrV2TreeBuild treeConfig = GetTreeConfig();
		Dictionary<int, int>.Enumerator enumerator2 = treeConfig.Requirement().GetEnumerator();
		enumerator2.MoveNext();
		KeyValuePair<int, int> current2 = enumerator2.Current;
		int key2 = current2.Key;
		int value3 = current2.Value;
		Nullable config2 = ItemConfig.Instance.GetConfig(key2);
		int itemCountByConfigId2 = InventoryModel.Instance.GetItemCountByConfigId(key2);
		value2 = config2.Value;
		SetTextureByPath(value2.Icon, GetTexture(4));
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "VillageInfr_Village_Quantityprops", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { itemCountByConfigId2, value3 }));
	}

	private void RefreshMaxLevel()
	{
		if (SelectType == EVillageInfrSelectType.Village)
		{
			GetItem(6).SetUIActive(SelectId >= VillageInfrConfig.Instance.GetInfrMaxLevel());
		}
		else
		{
			GetItem(6).SetUIActive(false);
		}
	}

	private void RefreshFinishState()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		if (SelectType == EVillageInfrSelectType.Village)
		{
			GetItem(7).SetUIActive(false);
			return;
		}
		IVillageInfrTreeData treeData = VillageInfrModel.Instance.GetTreeData(SelectId);
		GetItem(7).SetUIActive(treeData != null && (int)treeData.Status == 2);
	}

	private void RefreshButton()
	{
		if (SelectType == EVillageInfrSelectType.Village)
		{
			RefreshVillageButton();
		}
		else
		{
			RefreshTreeButton();
		}
	}

	private void RefreshVillageButton()
	{
		bool canVillageLevelUp = VillageInfrModel.Instance.GetCanVillageLevelUp();
		Button.SetRedDotVisible(canVillageLevelUp);
		Button.SetEnableClick(state: true);
		if (IsDelivery)
		{
			if (canVillageLevelUp)
			{
				Button.SetShowText("VillageInfr_Tree_Achieve");
				return;
			}
			Button.SetShowText("VillageInfr_Tree_InsufficientItem");
			Button.SetEnableClick(state: false);
		}
		else
		{
			Button.SetShowText("VillageInfr_Village_Go");
		}
	}

	private void RefreshTreeButton()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Invalid comparison between Unknown and I4
		VillageInfrModel instance = VillageInfrModel.Instance;
		IVillageInfrTreeData treeData = instance.GetTreeData(SelectId);
		Button.SetRedDotVisible(instance.GetCanTreeLevelUp(SelectId));
		Button.SetEnableClick(state: true);
		if (!instance.GetTreeIsUnlock(SelectId))
		{
			Button.SetShowText("VillageInfr_Tree_Locking");
		}
		else if (!instance.GetCanTreeLevelUp(SelectId))
		{
			if (IsDelivery)
			{
				Button.SetShowText("VillageInfr_Tree_InsufficientItem");
				Button.SetEnableClick(state: false);
			}
			else
			{
				Button.SetShowText("VillageInfr_Tree_Tobuilt");
			}
		}
		else if (IsDelivery)
		{
			Button.SetShowText("VillageInfr_Tree_Achieve");
			Button.SetEnableClick(treeData == null || (int)treeData.Status != 2);
		}
		else
		{
			Button.SetShowText("VillageInfr_Tree_Tobuilt");
		}
	}

	public void SetBottomBtnClickCb(Action cb)
	{
		Button.SetFunction((int _) =>
		{
			cb();
		});
	}
}
