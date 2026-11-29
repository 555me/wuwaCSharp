using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

internal class SolarSpeedRewardPanel : UiPanelBase
{
	private class ERewardComponent
	{
		public const int TabContentLayout = 0;

		public const int TabCellItem = 1;

		public const int RewardContentLayout = 2;

		public const int RewardCellItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSpeedRewardPanel _003C_003E4__this;

		private void MoveNext()
		{
			SolarSpeedRewardPanel solarSpeedRewardPanel = _003C_003E4__this;
			try
			{
				solarSpeedRewardPanel.TabLayout = new GenericLayout<SolarSpeedTabCellPanel, ISolarSpeedTabCellPanelData>((UUILayoutBase)(object)solarSpeedRewardPanel.GetVerticalLayout(0), solarSpeedRewardPanel.BuildSolarSpeedTabCellPanel);
				solarSpeedRewardPanel.RewardLayout = new GenericLayout<SolarSpeedRewardCellPanel, ISolarSpeedRewardCellPanelData>((UUILayoutBase)(object)solarSpeedRewardPanel.GetVerticalLayout(2), solarSpeedRewardPanel.BuildSolarSpeedRewardCellPanel);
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

	private GenericLayout<SolarSpeedTabCellPanel, ISolarSpeedTabCellPanelData> TabLayout;

	private GenericLayout<SolarSpeedRewardCellPanel, ISolarSpeedRewardCellPanelData> RewardLayout;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshByOpenParam();
	}

	public void RefreshByOpenParam()
	{
		ISolarSpeedRewardPanelData solarSpeedRewardPanelData = OpenParam as ISolarSpeedRewardPanelData;
		TabLayout.RefreshByData(solarSpeedRewardPanelData.TabDataList);
		RewardLayout.RefreshByData(solarSpeedRewardPanelData.RewardDataList);
	}

	public void PlayStart(string animName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetVerticalLayout(2)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		((UUIInturnAnimController)((componentByClass is UUIInturnAnimController) ? componentByClass : null)).Play(animName, -1, false);
	}

	private SolarSpeedTabCellPanel BuildSolarSpeedTabCellPanel()
	{
		return new SolarSpeedTabCellPanel();
	}

	private SolarSpeedRewardCellPanel BuildSolarSpeedRewardCellPanel()
	{
		return new SolarSpeedRewardCellPanel();
	}
}
