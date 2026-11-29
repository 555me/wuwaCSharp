using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.NewWorld.Character.Role.Mecha.Utils;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class GrapplingHookPoint : UiPanelBase
{
	private enum EChildType
	{
		CommonItem,
		InterruptItem,
		SkillIcon,
		EffectOnce,
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GrapplingHookPoint _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GrapplingHookPoint grapplingHookPoint = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a8;
				}
				if (!Info.Instance.IsInTouch())
				{
					UUIItem item = grapplingHookPoint.GetItem(4);
					item.SetUIActive(false);
					grapplingHookPoint.KeyItem = new CombineKeyItem();
					grapplingHookPoint.KeyItem.SkipDestroyActor = true;
					UniTask val2 = grapplingHookPoint.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00a8;
				}
				goto end_IL_000e;
				IL_00a8:
				val.GetResult();
				end_IL_000e:;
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

	private FVectorDouble TargetLocation = new FVectorDouble();

	private readonly APlayerController? PlayerController;

	private bool MakerEnabled = true;

	private LevelSequencePlayer? LevelSequencePlayer;

	private CombineKeyItem? KeyItem;

	public GrapplingHookPoint(Vector targetLocation, UUIItem parentItem)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		PlayerController = (APlayerController?)(object)Global.CharacterController;
		TargetLocation.X = targetLocation.X;
		TargetLocation.Y = targetLocation.Y;
		TargetLocation.Z = targetLocation.Z;
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_Gousuo", parentItem, usePool: true));
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((4, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		if (MakerEnabled)
		{
			CombineKeyItem? keyItem = KeyItem;
			if (keyItem != null)
			{
				keyItem.GetRootItem().SetUIActive(true);
			}
		}
		RefreshKeyAction();
		EventSystem.Instance.Add<bool>(EEventName.BattleUiMotorcycleStateChanged, OnMotorcycleStateChanged);
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnPlotSequencePlay);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotSequenceEnd);
	}

	private void OnMotorcycleStateChanged(bool bDriving)
	{
		RefreshKeyAction();
	}

	private void RefreshKeyAction()
	{
		if (KeyItem != null)
		{
			if (MechaFunctionUtils.CurrentIsOnMecha())
			{
				KeyItem.RefreshAction("机甲探索工具");
			}
			else if (BattleUiModel.Instance.MotorcycleData.IsDriving)
			{
				KeyItem.RefreshAction("载具探索工具");
			}
			else
			{
				KeyItem.RefreshAction("幻象1");
			}
		}
	}

	private void OnPlotSequencePlay(PlotInfo? plotInfo)
	{
		if (plotInfo != null && plotInfo.PlotLevel != EPlotLevel.LevelD && plotInfo.PlotLevel != EPlotLevel.LevelE)
		{
			DisableMarker();
		}
	}

	private void OnPlotSequenceEnd(PlotResultInfo plotResult)
	{
		EnableMarker();
	}

	public void EnableMarker()
	{
		if (!MakerEnabled)
		{
			MakerEnabled = true;
			CombineKeyItem? keyItem = KeyItem;
			if (keyItem != null)
			{
				keyItem.GetRootItem().SetUIActive(true);
			}
		}
	}

	public void DisableMarker()
	{
		if (MakerEnabled)
		{
			MakerEnabled = false;
			CombineKeyItem? keyItem = KeyItem;
			if (keyItem != null)
			{
				keyItem.GetRootItem().SetUIActive(false);
			}
		}
	}

	public void UpdateHookPointLocation(in FVectorDouble location)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		TargetLocation = location;
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.Clear();
			LevelSequencePlayer = null;
		}
		if (KeyItem != null)
		{
			KeyItem.Destroy();
			KeyItem = null;
		}
		if (EventSystem.Instance.Has(EEventName.BattleUiMotorcycleStateChanged, (Delegate)new Action<bool>(OnMotorcycleStateChanged)))
		{
			EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleStateChanged, (Delegate)new Action<bool>(OnMotorcycleStateChanged));
		}
		if (EventSystem.Instance.Has(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(OnPlotSequencePlay)))
		{
			EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(OnPlotSequencePlay));
		}
		if (EventSystem.Instance.Has(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotSequenceEnd)))
		{
			EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotSequenceEnd));
		}
	}

	public void AfterTick()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (MakerEnabled)
		{
			Nullable val = ProjectWorldToScreen(in TargetLocation);
			if (val.HasValue)
			{
				SetPosition(val.Value);
			}
		}
	}

	private void SetPosition(in FVector2D position)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(position);
		}
	}

	private Nullable ProjectWorldToScreen(in FVectorDouble worldLocation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		FVector2D val = new FVector2D();
		if (!UGameplayStatics.D_ProjectWorldToScreen(PlayerController, ref worldLocation, ref val, false))
		{
			return null;
		}
		return UiLayer.Instance.UiRootItem.GetCanvasScaler().ConvertPositionFromViewportToLGUICanvas(ref val);
	}
}
