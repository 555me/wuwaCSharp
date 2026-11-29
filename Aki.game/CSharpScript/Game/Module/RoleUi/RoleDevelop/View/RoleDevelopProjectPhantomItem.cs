using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectPhantomItem : UiPanelBase
{
	private enum EComponentType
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

		public RoleDevelopProjectPhantomItem _003C_003E4__this;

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
			RoleDevelopProjectPhantomItem roleDevelopProjectPhantomItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevelopProjectPhantomItem.VisionFetterSuitItem = new VisionFetterSuitItem();
					UniTask val = roleDevelopProjectPhantomItem.VisionFetterSuitItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectPhantomItem.GetItem(5)).GetOwner());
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

	private RoleDevelopData? DevelopData;

	private int PhantomIncId;

	private VisionFetterSuitItem VisionFetterSuitItem;

	private int Index;

	private bool ClickEnabled = true;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickHeadItem));
		BtnBindInfo = list2;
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

	public void Refresh(RoleDevelopData developData, int phantomIncId, int index, bool clickEnabled = true)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		DevelopData = developData;
		PhantomIncId = phantomIncId;
		Index = index;
		ClickEnabled = clickEnabled;
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(clickEnabled);
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(PhantomIncId);
		if (phantomBattleData == null)
		{
			GetItem(8).SetUIActive(false);
			GetItem(9).SetUIActive(true);
			return;
		}
		GetItem(8).SetUIActive(true);
		GetItem(9).SetUIActive(false);
		VisionFetterSuitItem.Update(phantomBattleData.GetFetterGroupConfig());
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(phantomBattleData.GetConfigId(useSkin: true));
		SetTextureByPath(itemConfigData.Icon, GetTexture(1));
		int quality = phantomBattleData.GetQuality();
		SetSpriteByPath(PhantomBattleConfig.Instance.GetPhantomQualityBgSprite(quality), GetSprite(2), setSize: false);
		GetText(4).SetText(phantomBattleData.GetCost().ToString(), true);
		GetText(7).SetText("+" + phantomBattleData.GetPhantomLevel(), true);
	}

	private void OnClickHeadItem()
	{
		if (DevelopData != null && ClickEnabled)
		{
			int id = DevelopData.GetId();
			PhantomBattleModel.Instance.CurrentEquipmentSelectIndex = Index;
			int equipByIndex = PhantomBattleController.Instance.GetEquipByIndex(id, Index);
			PhantomBattleModel.Instance.CurrentSelectUniqueId = equipByIndex;
			PhantomUtil.OpenVisionEquipmentView(id, Index);
		}
	}
}
