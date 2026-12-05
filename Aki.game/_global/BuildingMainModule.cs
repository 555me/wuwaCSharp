using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BuildingMainModule : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int MapItem = 0;

		public const int ZoomItem = 1;

		public const int ScaleSlider = 2;

		public const int ZoomIn = 3;

		public const int ZoomOut = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitMapTile_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BuildingMainModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BuildingMainModule buildingMainModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					buildingMainModule.MapTile = new BuildingMapTileModule(needLoadingFixRole: true, needLoadingShowRoleItem: false);
					UniTask val = buildingMainModule.MapTile.CreateThenShowByActorAsync(((UActorComponent)buildingMainModule.GetDraggable(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMapTile_003Ed__7>(ref val2, ref this);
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
				buildingMainModule.MapTile.SetBuildingItemActive(value: false);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BuildingMainModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BuildingMainModule buildingMainModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = buildingMainModule.InitMapTile();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private BuildingMapTileModule MapTile;

	private BuildingMapMoveComponent MoveComponent;

	private UUISliderComponent Slider;

	protected LongPressButton ZoomIn;

	protected LongPressButton ZoomOut;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIDraggableComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISliderComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent))
		};
	}

	[AsyncStateMachine(typeof(_003CInitMapTile_003Ed__7))]
	private UniTask InitMapTile()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMapTile_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMapTile_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitMoveComponent()
	{
		MoveComponent = new BuildingMapMoveComponent(GetDraggable(0));
		MoveComponent.SetScaleSafeArea(0.44999998807907104, 0.6000000238418579);
		MoveComponent.SetChangeScaleCallback(OnChangeSlider);
	}

	private void InitZoom()
	{
		Slider = GetSlider(2);
		Slider.SetMinValue((float)MoveComponent.MapScaleSafeArea.Min, false, false);
		Slider.SetMaxValue((float)MoveComponent.MapScaleSafeArea.Max, false, false);
		Slider.OnValueChangeCb.Bind((Action<float>)OnSliderValueChange);
		Slider.SetValue((float)MoveComponent.MapScaleSafeArea.Min, true);
		ZoomIn = new LongPressButton(GetButton(3), (float _) =>
		{
			OnZoomIn();
		});
		ZoomOut = new LongPressButton(GetButton(4), (float _) =>
		{
			OnZoomOut();
		});
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitMoveComponent();
		InitZoom();
	}

	public void RefreshModule()
	{
		MapTile.RefreshRole();
	}

	protected override void OnBeforeShow()
	{
		MoveComponent.BindTouch();
		MoveComponent.AddGamepadEvent();
	}

	protected override void OnAfterHide()
	{
		MoveComponent.UnbindTouch();
		MoveComponent.RemoveGamepadEvent();
	}

	protected override void OnBeforeDestroy()
	{
		MoveComponent.Destroy();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		return MapTile.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private void OnChangeSlider(ESetScaleSource source)
	{
		if (source != ESetScaleSource.Slider)
		{
			Slider.SetValue((float)MoveComponent.MapScale, false);
		}
	}

	private void OnZoomOut()
	{
		MoveComponent.LongPressScroll((float)(0.0 - MoveComponent.ScaleStep));
	}

	private void OnZoomIn()
	{
		MoveComponent.LongPressScroll((float)MoveComponent.ScaleStep);
	}

	private void OnSliderValueChange(float value)
	{
		MoveComponent.SliderScroll(value);
	}

	public void HideBuildingModule()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		MapTile.SetBuildingItemActive(value: false);
	}

	public void ShowBuilding()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		MapTile.SetBuildingItemActive(value: true);
	}

	public void RefreshBuilding(int buildingId)
	{
		MapTile.RefreshBuildingItem(buildingId);
	}
}
