using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Phantom.Vision.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionDetailComponent : UiPanelBase
{
	private enum EComponent
	{
		UnderPanel,
		InfoPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionDetailComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionDetailComponent visionDetailComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = visionDetailComponent.CreateByActorAsync(((UActorComponent)visionDetailComponent.SourceItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__7>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionDetailComponent _003C_003E4__this;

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
			VisionDetailComponent visionDetailComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionDetailComponent.VisionDetailInfoComponent = new VisionDetailInfoComponent(visionDetailComponent.GetItem(1));
					UniTask val = visionDetailComponent.VisionDetailInfoComponent.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private bool CurrentCompareState;

	private int RoleId;

	private int Cost;

	private PhantomBattleData? CurrentPhantomData;

	private readonly UUIItem? SourceItem;

	private VisionDetailUnderComponent? UnderComponent;

	private VisionDetailInfoComponent? VisionDetailInfoComponent;

	public VisionDetailComponent(UUIItem actor)
	{
		SourceItem = actor;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__7))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UnderComponent = new VisionDetailUnderComponent(GetItem(0));
		VisionDetailInfoComponent.SetClickCallBack(OnClickMainItem);
	}

	public UUIItem? GetTxtItemByIndex(int index)
	{
		return VisionDetailInfoComponent?.GetTxtItemByIndex(index);
	}

	protected void OnClickMainItem()
	{
	}

	public void SetUnderLeftButtonText(string textId)
	{
		UnderComponent.RefreshLeftButtonText(textId);
	}

	public void Update(PhantomBattleData data, int roleId, int cost, bool ifCompare = false)
	{
		CurrentPhantomData = data;
		RoleId = roleId;
		Cost = cost;
		CurrentCompareState = ifCompare;
		RefreshDetailView();
		UnderComponent.Update(data);
	}

	private void RefreshDetailView()
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		int currentCompareState = (CurrentCompareState ? 1 : 0);
		bool ifSimpleState = PhantomBattleModel.Instance.GetIfSimpleState(currentCompareState);
		VisionDetailInfoComponentData visionDetailInfoComponentData = new VisionDetailInfoComponentData();
		visionDetailInfoComponentData.DataBase = CurrentPhantomData;
		visionDetailInfoComponentData.RoleId = RoleId;
		visionDetailInfoComponentData.Cost = Cost;
		int num = -1;
		if (!CurrentCompareState)
		{
			num = PhantomBattleModel.Instance.CurrentEquipmentSelectIndex;
		}
		List<VisionFetterData> previewShowFetterList = CurrentPhantomData.GetPreviewShowFetterList(num, RoleId);
		bool flag = CurrentPhantomData.IfEquipSameNameMonsterOnRole(num, RoleId);
		bool flag2 = CurrentPhantomData.IfEquipOverNeedOnRole(previewShowFetterList);
		bool ifPreview = false;
		PhantomDataBase dataByIndex = RoleModel.Instance.GetRoleInstanceById(RoleId).GetPhantomData().GetDataByIndex(0);
		if (dataByIndex == null || dataByIndex.GetIncrId() != CurrentPhantomData.GetUniqueId())
		{
			ifPreview = true;
		}
		foreach (VisionDetailDesc item in VisionDetailDesc.ConvertVisionSkillDescToDescData(CurrentPhantomData.GetNormalSkillConfig().Value, CurrentPhantomData.GetPhantomLevel(), num == 0 || num == -1, ifPreview, CurrentPhantomData.GetQuality()))
		{
			visionDetailInfoComponentData.AddDescData(item);
		}
		foreach (VisionDetailDesc item2 in VisionDetailDesc.ConvertVisionFetterDataToDetailDescData(previewShowFetterList, flag, flag2, () =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleController.Instance.OpenPhantomBattleFetterView(CurrentPhantomData.GetFetterGroupId(), RoleId);
		}))
		{
			visionDetailInfoComponentData.AddDescData(item2);
		}
		if (CurrentCompareState && visionDetailInfoComponentData.DescData != null)
		{
			foreach (VisionDetailDesc descDatum in visionDetailInfoComponentData.DescData)
			{
				descDatum.AnimationState = false;
				descDatum.CompareState = CurrentCompareState;
			}
		}
		if (flag)
		{
			foreach (VisionDetailDesc item3 in VisionDetailDesc.CreateSameMonsterTips())
			{
				visionDetailInfoComponentData.AddDescData(item3);
			}
		}
		if (flag2)
		{
			foreach (VisionDetailDesc item4 in VisionDetailDesc.CreateOverNeedTips())
			{
				visionDetailInfoComponentData.AddDescData(item4);
			}
		}
		VisionDetailInfoComponent.Refresh(visionDetailInfoComponentData, CurrentCompareState, ifSimpleState);
		VisionDetailInfoComponent.SetActive(visibility: true);
	}

	public void SetButtonPanelShowState(bool state)
	{
		UnderComponent.SetActive(state);
	}

	public void RefreshViewByCompareState(bool state)
	{
		UnderComponent.RefreshViewByCompareState(state);
	}

	public VisionDetailUnderComponent? GetDetailUnderComponent()
	{
		return UnderComponent;
	}
}
