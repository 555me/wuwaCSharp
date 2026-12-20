using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.VehicleSystem.Data;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.VehicleSystem.View.Item;

public class VehicleSwitchSystemItem(VehicleSwitchSystemItem.Delegate_OnSwitch onSwitch) : GridProxyAbstract<VehicleSystemDisplayData>
{
	private static class EComponents
	{
		public const int TxtName = 0;

		public const int BtnConfirmNewB = 1;

		public const int TxtUnlockCondition = 2;

		public const int PnlLock = 3;

		public const int TexVehicleCard = 4;

		public const int TexVehicleIcon = 5;

		public const int BtnFunctionUnlock = 6;
	}

	public delegate void Delegate_OnSwitch(int functionId);

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDestroyComponents_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VehicleSwitchSystemItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VehicleSwitchSystemItem vehicleSwitchSystemItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					if (vehicleSwitchSystemItem.SwitchButton != null)
					{
						list.Add(UniTask<bool>.op_Implicit(vehicleSwitchSystemItem.SwitchButton.DestroyAsync()));
						vehicleSwitchSystemItem.SwitchButton = null;
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDestroyComponents_003Ed__28>(ref val2, ref this);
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

	private ButtonItem SwitchButton;

	private int FunctionId;

	private int GetWayId;

	private ERedDotName? RedDotName;

	private UUIText TxtName => GetText(0);

	private UUIButtonComponent BtnConfirmNewB => GetButton(1);

	private UUIText TxtUnlockCondition => GetText(2);

	private UUIItem PnlLock => GetItem(3);

	private UUITexture TexVehicleCard => GetTexture(4);

	private UUITexture TexVehicleIcon => GetTexture(5);

	private UUIButtonComponent BtnFunctionUnlock => GetButton(6);

	private UUIItem BtnFunctionUnlockItem => ((ULGUIBehaviour)BtnFunctionUnlock).GetRootComponent();

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnBtnFunctionUnlockClick));
		BtnBindInfo = list2;
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		SwitchButton = new ButtonItem();
		SwitchButton.SetFunction(OnSwitchButtonClick);
		return UniTask.WhenAll(new UniTask[1] { SwitchButton.CreateThenShowByActorAsync(((UActorComponent)BtnConfirmNewB).GetOwner()) });
	}

	protected override void OnStart()
	{
		SwitchButton.SetLocalTextNew("HotKeyText_ChangeTips_Name");
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UnBindRedDot();
		UniTaskExtensions.Forget(DestroyComponents());
	}

	[AsyncStateMachine(typeof(_003CDestroyComponents_003Ed__28))]
	private UniTask DestroyComponents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyComponents_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyComponents_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(VehicleSystemDisplayData displayData, bool isSelected, int gridIndex)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshAsync(displayData, isSelected, gridIndex));
	}

	public override UniTask RefreshAsync(VehicleSystemDisplayData displayData, bool isSelected, int gridIndex)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		FunctionId = displayData.FunctionId;
		BindRedDot();
		LguiUtil.Instance.SetLocalTextNew(TxtName, displayData.TitleTextId);
		if (VehicleSystemModel.Instance.IsOpen(FunctionId))
		{
			PnlLock.SetUIActive(false);
			SwitchButton.SetUiActive(visibility: true);
		}
		else
		{
			PnlLock.SetUIActive(true);
			SwitchButton.SetUiActive(visibility: false);
			GetWayId = displayData.AccessPath;
			Nullable configById = GetWayConfig.Instance.GetConfigById(GetWayId);
			if (configById.HasValue)
			{
				AccessPath valueOrDefault = configById.GetValueOrDefault();
				LguiUtil.Instance.SetLocalTextNew(TxtUnlockCondition, (!string.IsNullOrWhiteSpace(valueOrDefault.Description)) ? valueOrDefault.Description : "GenericPrompt_Unlocked_TipsText");
				BtnFunctionUnlockItem.SetUIActive(valueOrDefault.Type == 2);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(TxtUnlockCondition, "GenericPrompt_Unlocked_TipsText");
				BtnFunctionUnlockItem.SetUIActive(false);
			}
		}
		return UniTask.WhenAll(new UniTask[2]
		{
			SetTextureAsync(displayData.IconPath, TexVehicleIcon),
			SetTextureAsync(displayData.CardBasePath, TexVehicleCard)
		});
	}

	private void BindRedDot()
	{
		UnBindRedDot();
		ERedDotName? functionItemRedDotName = FunctionModel.Instance.GetFunctionItemRedDotName(FunctionId);
		if (functionItemRedDotName.HasValue)
		{
			ERedDotName valueOrDefault = functionItemRedDotName.GetValueOrDefault();
			RedDotName = valueOrDefault;
			SwitchButton.BindGivenUid(RedDotName.Value, 0);
		}
		else
		{
			SwitchButton.SetRedDotVisible(bVisible: false);
		}
	}

	private void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			SwitchButton.UnBindGivenUid(0);
			RedDotName = null;
		}
	}

	private void OnSwitchButtonClick(int _)
	{
		onSwitch(FunctionId);
	}

	private void OnBtnFunctionUnlockClick()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable configById = GetWayConfig.Instance.GetConfigById(GetWayId);
		if (configById.HasValue)
		{
			AccessPath valueOrDefault = configById.GetValueOrDefault();
			if (valueOrDefault.Type == 2)
			{
				SkipTaskManager.RunByConfigId(GetWayId, FunctionId);
			}
		}
	}
}
