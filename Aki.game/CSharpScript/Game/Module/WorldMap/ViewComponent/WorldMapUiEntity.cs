using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Base;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapFrameTaskQueue;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapTile;
using CSharpScript.Game.Module.Map.View.SubView;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Module.WorldMap.ViewComponent;

public class WorldMapUiEntity : MapEntity
{
	public static class EPropertyType
	{
		public const int ViewPortSize = 0;

		public const int OutOfViewPortSize = 1;

		public const int MapSize = 2;

		public const int MapId = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCaptureBoxTransitionShotAsync_003Ed__83 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UTexture2D> _003C_003Et__builder;

		private Awaiter<UTexture2D> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UTexture2D result;
			try
			{
				Awaiter<UTexture2D> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_006b;
				}
				if (!Info.Instance.IsPs5Platform())
				{
					val = ScreenShotManager.TakeFullScreenShotToTextureAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture2D>, _003CCaptureBoxTransitionShotAsync_003Ed__83>(ref val, ref this);
						return;
					}
					goto IL_006b;
				}
				FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
				result = ScreenShotManager.CreateTextureFromBuffer(0, 0, (int)viewportSize.X, (int)viewportSize.Y);
				goto end_IL_0007;
				IL_006b:
				result = val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CNavigateSwitchTierAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapUiEntity _003C_003E4__this;

		public int areaId;

		public EWorldMapScaleTier tier;

		public MarkItem landingMark;

		private BaseMap _003Cmap_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapUiEntity worldMapUiEntity = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0194;
				}
				WorldMapModel instance = WorldMapModel.Instance;
				instance.SetNavigateBoxArea(worldMapUiEntity.MapId, areaId);
				UniTask val2;
				if (tier != instance.ScaleTier)
				{
					bool num2 = instance.ScaleTier != EWorldMapScaleTier.Other && tier != EWorldMapScaleTier.Other;
					worldMapUiEntity.ScaleComponent.SetScaleTier(tier, EMapScaleSetType.Navigate);
					if (num2)
					{
						val2 = worldMapUiEntity.SwitchTierAsync(tier, landingMark);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNavigateSwitchTierAsync_003Ed__78>(ref val, ref this);
							return;
						}
						goto IL_00d4;
					}
					worldMapUiEntity.ScaleComponent.Initialize();
				}
				_003Cmap_003E5__2 = worldMapUiEntity.Map;
				if (_003Cmap_003E5__2 != null)
				{
					worldMapUiEntity.IsBoxTransitioning = true;
					worldMapUiEntity.MoveComponent.KillTweening();
					worldMapUiEntity.SetBoxTransitionMarkLayerActive(active: false);
					_003Cmap_003E5__2.AutoPilotLine?.RefreshFindPathLine();
					val2 = worldMapUiEntity.RebuildTilesAndMoveAsync(tier, landingMark);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNavigateSwitchTierAsync_003Ed__78>(ref val, ref this);
						return;
					}
					goto IL_0194;
				}
				goto end_IL_000e;
				IL_00d4:
				val.GetResult();
				goto end_IL_000e;
				IL_0194:
				val.GetResult();
				if (worldMapUiEntity.Map == _003Cmap_003E5__2)
				{
					worldMapUiEntity.SetBoxTransitionMarkLayerActive(active: true);
				}
				worldMapUiEntity.IsBoxTransitioning = false;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmap_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmap_003E5__2 = null;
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
	private struct _003CPlayBoxTransitionAsync_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapUiEntity _003C_003E4__this;

		public EWorldMapScaleTier tier;

		public MarkItem landingMark;

		private BaseMap _003Cmap_003E5__2;

		private UniTask _003CsequenceTask_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UTexture2D> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapUiEntity worldMapUiEntity = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<UTexture2D> val2;
				UTexture2D result;
				switch (num)
				{
				default:
					_003Cmap_003E5__2 = worldMapUiEntity.Map;
					if (_003Cmap_003E5__2 != null)
					{
						worldMapUiEntity.IsBoxTransitioning = true;
						val3 = worldMapUiEntity.BoxTransitionPlaySequenceFunction?.Invoke("InfoHide", blockClick: true) ?? UniTask.CompletedTask;
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBoxTransitionAsync_003Ed__80>(ref val, ref this);
							return;
						}
						goto IL_00b9;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b9;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0134;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0235;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02ad;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0235:
					val.GetResult();
					if (worldMapUiEntity.Map == _003Cmap_003E5__2)
					{
						val = _003CsequenceTask_003E5__3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBoxTransitionAsync_003Ed__80>(ref val, ref this);
							return;
						}
						goto IL_02ad;
					}
					worldMapUiEntity.IsBoxTransitioning = false;
					goto end_IL_000e;
					IL_0134:
					result = val2.GetResult();
					if (worldMapUiEntity.Map == _003Cmap_003E5__2)
					{
						UUITexture? boxScreenCaptureTexture = worldMapUiEntity.BoxScreenCaptureTexture;
						if (boxScreenCaptureTexture != null)
						{
							((UUITextureBase)boxScreenCaptureTexture).SetTexture((UTexture)(object)result);
						}
						worldMapUiEntity.SetBoxTransitionMarkLayerActive(active: false);
						worldMapUiEntity.ScaleComponent.ApplyMapScaleToView();
						worldMapUiEntity.MoveComponent.KillTweening();
						_003Cmap_003E5__2.AutoPilotLine?.RefreshFindPathLine();
						string sequenceName = ((tier == EWorldMapScaleTier.Box) ? "BoxIn" : "BoxOut");
						_003CsequenceTask_003E5__3 = worldMapUiEntity.BoxTransitionPlaySequenceFunction?.Invoke(sequenceName, blockClick: true) ?? UniTask.CompletedTask;
						val3 = worldMapUiEntity.RebuildTilesAndMoveAsync(tier, landingMark);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBoxTransitionAsync_003Ed__80>(ref val, ref this);
							return;
						}
						goto IL_0235;
					}
					worldMapUiEntity.IsBoxTransitioning = false;
					goto end_IL_000e;
					IL_02ad:
					val.GetResult();
					if (worldMapUiEntity.Map == _003Cmap_003E5__2)
					{
						worldMapUiEntity.SetBoxTransitionMarkLayerActive(active: true);
						val3 = worldMapUiEntity.BoxTransitionPlaySequenceFunction?.Invoke("InfoShow", blockClick: true) ?? UniTask.CompletedTask;
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBoxTransitionAsync_003Ed__80>(ref val, ref this);
							return;
						}
						break;
					}
					worldMapUiEntity.IsBoxTransitioning = false;
					goto end_IL_000e;
					IL_00b9:
					val.GetResult();
					if (worldMapUiEntity.Map == _003Cmap_003E5__2)
					{
						val2 = CaptureBoxTransitionShotAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture2D>, _003CPlayBoxTransitionAsync_003Ed__80>(ref val2, ref this);
							return;
						}
						goto IL_0134;
					}
					worldMapUiEntity.IsBoxTransitioning = false;
					goto end_IL_000e;
				}
				val.GetResult();
				worldMapUiEntity.IsBoxTransitioning = false;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmap_003E5__2 = null;
				_003CsequenceTask_003E5__3 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmap_003E5__2 = null;
			_003CsequenceTask_003E5__3 = default;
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
	private struct _003CRebuildTilesAndMoveAsync_003Ed__81 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapUiEntity _003C_003E4__this;

		public MarkItem landingMark;

		public EWorldMapScaleTier tier;

		private BaseMap _003Cmap_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapUiEntity worldMapUiEntity = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				}
				_003Cmap_003E5__2 = worldMapUiEntity.Map;
				if (_003Cmap_003E5__2 != null)
				{
					worldMapUiEntity.ReloadComponent<WorldMapStreamingComponent>(EMapComponent.WorldMapStreaming);
					UniTask val2 = _003Cmap_003E5__2.MapTileMgr.RebuildTilesAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRebuildTilesAndMoveAsync_003Ed__81>(ref val, ref this);
						return;
					}
					goto IL_0092;
				}
				goto end_IL_000e;
				IL_0092:
				val.GetResult();
				if (worldMapUiEntity.Map == _003Cmap_003E5__2)
				{
					worldMapUiEntity.RecalculateMapSize();
					if (landingMark == null)
					{
						worldMapUiEntity.MoveToBoxTierArea(tier);
					}
					MarkItem markItem = landingMark;
					if (markItem != null && !markItem.IsDestroy)
					{
						worldMapUiEntity.MoveComponent.PushMap(landingMark, bUseTween: false);
					}
					worldMapUiEntity.UpdateMarkItems();
					worldMapUiEntity.WorldMapStreamingComponent.BindAll(_003Cmap_003E5__2.GetAllMapTileItems() ?? new List<MapTileItem>());
					worldMapUiEntity.WorldMapStreamingComponent.Update();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmap_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmap_003E5__2 = null;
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
	private struct _003CUpdateMarkItemsAsync_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapUiEntity _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapUiEntity worldMapUiEntity = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Dictionary<EMarkType, Dictionary<int, MarkItem>> allMarkItems = worldMapUiEntity.Map.GetAllMarkItems();
					List<UniTask> list = new List<UniTask>();
					Dictionary<EMarkType, Dictionary<int, MarkItem>>.ValueCollection.Enumerator enumerator = allMarkItems.Values.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							Dictionary<int, MarkItem>.ValueCollection.Enumerator enumerator2 = enumerator.Current.Values.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									MarkItem current = enumerator2.Current;
									if (MapDefine.MapLoadDirectlyConfigMarkSet.Contains(current.MarkType))
									{
										list.Add(worldMapUiEntity.UpdateSingleMarkItemAsync(current, forceViewUpdate: true));
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateMarkItemsAsync_003Ed__98>(ref val2, ref this);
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
	private struct _003CUpdateSingleMarkItemAsync_003Ed__103 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapUiEntity _003C_003E4__this;

		public bool forceViewUpdate;

		public MarkItem markItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapUiEntity worldMapUiEntity = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					WorldMapScaleComponent scaleComponent = worldMapUiEntity.ScaleComponent;
					UpdateSingleMarkItemParam param = new UpdateSingleMarkItemParam
					{
						MapUiPosition = worldMapUiEntity.MoveComponent.MapUiPosition,
						MapScale = scaleComponent.MapScale,
						PlayerWorldPosition = worldMapUiEntity.PlayerComponent.PlayerWorldPosition,
						IsDragging = worldMapUiEntity.InteractComponent.IsDragging,
						IsScaleDirty = scaleComponent.IsScaleDirty,
						ForceViewUpdate = forceViewUpdate
					};
					UniTask val = worldMapUiEntity.UpdateSingleMarkItemInternal(markItem, param);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateSingleMarkItemAsync_003Ed__103>(ref val2, ref this);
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
	private struct _003CUpdateSingleMarkItemInternal_003Ed__104 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapUiEntity _003C_003E4__this;

		public MarkItem markItem;

		public UpdateSingleMarkItemParam param;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapUiEntity worldMapUiEntity = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f2;
				}
				if (worldMapUiEntity.MarkItemUpdateCheck(markItem))
				{
					markItem.LogicUpdate(worldMapUiEntity.PlayerComponent.PlayerWorldPosition);
					if (markItem.ShowMarkViewDirty || param.ForceViewUpdate)
					{
						UniTask val2 = markItem.ViewUpdateAsync(param.PlayerWorldPosition, param.IsDragging, param.IsScaleDirty);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateSingleMarkItemInternal_003Ed__104>(ref val, ref this);
							return;
						}
						goto IL_00f2;
					}
					goto IL_010b;
				}
				markItem.SetShowMarkView(value: false);
				markItem.CreateOrCycleView();
				goto end_IL_000e;
				IL_010b:
				if (markItem.View != null)
				{
					float mapScale = param.MapScale;
					Vector2D displayUiPosition = markItem.GetDisplayUiPosition(mapScale);
					if (!markItem.CanOutOfBound)
					{
						markItem.IsOutOfBound = false;
						markItem.SetAnchorOffset(displayUiPosition);
					}
					else
					{
						Vector2D mapUiPosition = param.MapUiPosition;
						Vector2D val3 = Vector2D.Create();
						displayUiPosition.Multiply((double)mapScale, val3).Addition(mapUiPosition, val3);
						(Vector2D, bool) tuple = worldMapUiEntity.ClampToMarkEdge(val3);
						var (val4, _) = tuple;
						if (tuple.Item2)
						{
							markItem.SetOutOfBoundDirection(val4);
							markItem.SetAnchorOffset(val4.Subtraction(mapUiPosition, val4).Division((double)mapScale, val4));
							markItem.IsOutOfBound = true;
						}
						else
						{
							markItem.IsOutOfBound = false;
							markItem.SetAnchorOffset(displayUiPosition);
						}
					}
				}
				goto end_IL_000e;
				IL_00f2:
				val.GetResult();
				worldMapUiEntity.MapGamePlayRequestPreemptiveFrameQueue.TryAddMarkTask(markItem);
				goto IL_010b;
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

	private const float RAD_2_DEG = 180f / (float)Math.PI;

	private const float DEG_PI_4 = 90f;

	private BaseMap? _mapInner;

	private UKuroWorldMapUIParams? _uiParamsInner;

	public MarkItem? ClickedItem;

	private readonly MapGamePlayRequestPreemptiveFrameQueue MapGamePlayRequestPreemptiveFrameQueue = new MapGamePlayRequestPreemptiveFrameQueue(200);

	private readonly MapUpdateTaskPreemptiveFrameQueue MapUpdateTaskFrameQueue = new MapUpdateTaskPreemptiveFrameQueue(1500);

	public Vector2D? MarkEdgeSize;

	public UiViewBase? OwnerView { get; set; }

	public BaseMap? Map
	{
		get
		{
			return _mapInner;
		}
		set
		{
			_mapInner = value;
			if (value != null)
			{
				RecalculateMapSize();
			}
		}
	}

	public FVector2D ViewPortSize
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			return PropertyMap.TryGet(OneOf<int, string>.op_Implicit(0), OneOf<Vector2D, FVector2D, int>.op_Implicit(Vector2D.ZeroVector)).AsT2;
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			PropertyMap.Set(OneOf<int, string>.op_Implicit(0), OneOf<Vector2D, FVector2D, int>.op_Implicit(value));
		}
	}

	public Vector2D OutOfViewPortSize
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			return PropertyMap.TryGet(OneOf<int, string>.op_Implicit(1), OneOf<Vector2D, FVector2D, int>.op_Implicit(Vector2D.Create(0.0, 0.0))).AsT1;
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			PropertyMap.Set(OneOf<int, string>.op_Implicit(1), OneOf<Vector2D, FVector2D, int>.op_Implicit(value));
		}
	}

	public Vector2D MapSize
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			return PropertyMap.TryGet(OneOf<int, string>.op_Implicit(2), OneOf<Vector2D, FVector2D, int>.op_Implicit(Vector2D.Create(0.0, 0.0))).AsT1;
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			PropertyMap.Set(OneOf<int, string>.op_Implicit(2), OneOf<Vector2D, FVector2D, int>.op_Implicit(value));
		}
	}

	public UKuroWorldMapUIParams UiParams
	{
		get
		{
			return _uiParamsInner;
		}
		set
		{
			_uiParamsInner = value;
		}
	}

	public IWorldMapViewOpenParams? OpenParams { get; set; }

	public int MapId
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			return PropertyMap.TryGet(OneOf<int, string>.op_Implicit(3), OneOf<Vector2D, FVector2D, int>.op_Implicit(OpenParams?.MapId ?? 8)).AsT3;
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			PropertyMap.Set(OneOf<int, string>.op_Implicit(3), OneOf<Vector2D, FVector2D, int>.op_Implicit(value));
		}
	}

	public bool IsInPlayerMap
	{
		get
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			MapModel instance = MapModel.Instance;
			AreaConfig instance2 = AreaConfig.Instance;
			AreaModel instance3 = AreaModel.Instance;
			int currentAreaId = instance3.GetCurrentAreaId(EAreaLevel.Extra);
			Area val;
			if (currentAreaId != 0)
			{
				Nullable areaInfo = instance2.GetAreaInfo(currentAreaId);
				if (areaInfo.HasValue)
				{
					val = areaInfo.GetValueOrDefault();
					if (val.IsPlayerPosNeedCheck)
					{
						val = areaInfo.Value;
						if (val.MapConfigId == MapId)
						{
							return true;
						}
					}
				}
			}
			int currentAreaId2 = instance3.GetCurrentAreaId(EAreaLevel.FirstLevel);
			if (currentAreaId2 != 0)
			{
				Nullable areaInfo2 = instance2.GetAreaInfo(currentAreaId2);
				if (areaInfo2.HasValue)
				{
					val = areaInfo2.Value;
					return val.MapConfigId == MapId;
				}
			}
			int? lastHighLevelArea = instance.LastHighLevelArea;
			if (!lastHighLevelArea.HasValue)
			{
				return instance.CurrentWorldMapConfigId == MapId;
			}
			Nullable areaInfo3 = instance2.GetAreaInfo(instance2.GetLevelOneAreaId(lastHighLevelArea.Value));
			if (areaInfo3.HasValue)
			{
				val = areaInfo3.Value;
				return val.MapConfigId == MapId;
			}
			return instance.CurrentWorldMapConfigId == MapId;
		}
	}

	public bool IsInPlayerGravity => MapModel.Instance.CurrentPlayerGravity == WorldMapModel.Instance.WorldMapSelectGravity;

	public TWorldMapPlaySequenceFunction? BoxTransitionPlaySequenceFunction { get; set; }

	public UUITexture? BoxScreenCaptureTexture { get; set; }

	public WorldMapSecondaryUiComponent SecondaryUiComponent => GetComponent<WorldMapSecondaryUiComponent>(EMapComponent.WorldMapSecondaryUi);

	public WorldMapInteractComponent InteractComponent => GetComponent<WorldMapInteractComponent>(EMapComponent.WorldMapInteract);

	public WorldMapMoveComponent MoveComponent => GetComponent<WorldMapMoveComponent>(EMapComponent.WorldMapMove);

	public WorldMapScaleComponent ScaleComponent => GetComponent<WorldMapScaleComponent>(EMapComponent.WorldMapScale);

	public WorldMapPlayerComponent PlayerComponent => GetComponent<WorldMapPlayerComponent>(EMapComponent.WorldMapPlayer);

	public WorldMapMultiFloorComponent MultiFloorComponent => GetComponent<WorldMapMultiFloorComponent>(EMapComponent.WorldMapMultiFloor);

	public WorldMapQuickNavigateComponent QuickNavigateComponent => GetComponent<WorldMapQuickNavigateComponent>(EMapComponent.WorldMapQuickNavigate);

	public WorldMapStreamingComponent WorldMapStreamingComponent => GetComponent<WorldMapStreamingComponent>(EMapComponent.WorldMapStreaming);

	public WorldMapAlterMapComponent WorldMapAlterMapComponent => GetComponent<WorldMapAlterMapComponent>(EMapComponent.WorldMapAlterMap);

	public WorldMapExtraUiPanelComponent WorldMapExtraUiPanelComponent => GetComponent<WorldMapExtraUiPanelComponent>(EMapComponent.WorldMapExtraUiPanel);

	public bool IsBoxTransitioning { get; private set; }

	public void RecalculateMapSize()
	{
		Vector2D val = Map.MapTileMgr?.GetMapSizeOverride();
		if (val != null)
		{
			MapSize = val;
			return;
		}
		UUIItem rootItem = Map.GetRootItem();
		MapSize = Vector2D.Create((double)rootItem.GetWidth(), (double)rootItem.GetHeight());
	}

	protected override void OnInit()
	{
		Reset();
	}

	public void Reset(bool focus = true)
	{
		ScaleComponent.Initialize();
		InitSelfPlayerMark();
		if (!SecondaryUiComponent.IsSecondaryUiOpening)
		{
			IWorldMapViewOpenParams openParams = OpenParams;
			if (openParams != null && (openParams.IsNotFocusTween ?? false))
			{
				MarkItem markItem = Map.GetMarkItem(OpenParams.MarkType, OpenParams.MarkId.Value);
				if (markItem != null)
				{
					OpenParams.StartScale = ScaleComponent.MapScale;
					OpenParams.StartWorldPosition = Vector2D.Create((0.0 - markItem.UiPosition.X) * (double)OpenParams.StartScale.Value, (0.0 - markItem.UiPosition.Y) * (double)OpenParams.StartScale.Value);
				}
			}
			IWorldMapViewOpenParams? openParams2 = OpenParams;
			if (openParams2 != null && openParams2.StartScale.HasValue)
			{
				ScaleComponent.SetMapScale(OpenParams.StartScale.Value, EMapScaleSetType.Other, sendEvent: false);
			}
			if (OpenParams?.StartWorldPosition != null || OpenParams?.DebugWorldPosition != null)
			{
				if (focus)
				{
					if (OpenParams?.StartWorldPosition != null)
					{
						MoveComponent.SetMapPosition(OpenParams.StartWorldPosition, bUseTween: false);
					}
					else if (OpenParams?.DebugWorldPosition != null)
					{
						MoveComponent.PushMapByUiPosition(OpenParams.DebugWorldPosition, bUseTween: false);
					}
				}
			}
			else if (MapModel.Instance.CurrentInWorld)
			{
				if (IsInPlayerMap)
				{
					UpdateSelfPlayerMark();
					if (focus)
					{
						MoveComponent.FocusPlayer(PlayerComponent.PlayerUiPosition, bUseTween: false, EClampType.ClampToSafeArea);
					}
				}
			}
			else
			{
				SetPlayerInstancePosition(focus);
			}
		}
		WorldMapStreamingComponent.BindAll(Map.GetAllMapTileItems());
		WorldMapStreamingComponent.Update();
		OnPlayerMarkPositionChanged();
		UpdateMarkItems();
		SecondaryUiComponent.AllSecondaryPanelsUpdateMap();
	}

	public void RegisterComponents()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ViewPortSize = LGuiExtension.GetUiViewportSize();
		AddComponent<WorldMapExtraUiPanelComponent>(EMapComponent.WorldMapExtraUiPanel);
		AddComponent<WorldMapSecondaryUiComponent>(EMapComponent.WorldMapSecondaryUi);
		AddComponent<WorldMapInteractComponent>(EMapComponent.WorldMapInteract);
		AddComponent<WorldMapMoveComponent>(EMapComponent.WorldMapMove);
		AddComponent<WorldMapPlayerComponent>(EMapComponent.WorldMapPlayer);
		AddComponent<WorldMapMultiFloorComponent>(EMapComponent.WorldMapMultiFloor);
		AddComponent<WorldMapQuickNavigateComponent>(EMapComponent.WorldMapQuickNavigate);
		AddComponent<WorldMapStreamingComponent>(EMapComponent.WorldMapStreaming);
		AddComponent<WorldMapAlterMapComponent>(EMapComponent.WorldMapAlterMap);
		AddComponent<WorldMapScaleComponent>(EMapComponent.WorldMapScale).ScaleChangeEvent = OnWorldMapScaleChanged;
		EventSystem.Instance.Add(EEventName.OnMarkItemTrackStateChange, (Delegate)new Action<MarkItem>(OnMarkItemTrackStateChanged));
		EventSystem.Instance.Add(EEventName.OnMarkItemAutoPilotTrackStateChange, (Delegate)new Action<EMarkType, int>(OnMarkItemAutoPilotTrackStateChanged));
		EventSystem.Instance.Add<EMarkType, int, bool>(EEventName.MarkForceVisibleChanged, OnMarkForceVisibleChanged);
		EventSystem.Instance.Add<int, Vector>(EEventName.ScenePlayerLocationChanged, OnPlayerMarkPositionChanged);
		EventSystem.Instance.Add(EEventName.OnMapMarkTaskComplete, (Delegate)new Action<EMarkType, int>(OnMarkTaskComplete));
		EventSystem.Instance.Add(EEventName.WorldMapPositionChanged, (Action)OnWorldMapPositionChanged);
		EventSystem.Instance.Add(EEventName.WorldMapUpdateMultiMap, (Action)OnWorldMapUpdateMultiMapChanged);
		EventSystem.Instance.Add<int>(EEventName.WorldMapSelectMultiMap, OnSubMapChanged);
		EventSystem.Instance.Add<EWorldMapScaleTier, EMapScaleSetType>(EEventName.WorldMapScaleTierChanged, OnWorldMapScaleTierChanged);
	}

	protected override void OnDispose()
	{
		EventSystem.Instance.Remove(EEventName.OnMarkItemTrackStateChange, (Delegate)new Action<MarkItem>(OnMarkItemTrackStateChanged));
		EventSystem.Instance.Remove(EEventName.OnMarkItemAutoPilotTrackStateChange, (Delegate)new Action<EMarkType, int>(OnMarkItemAutoPilotTrackStateChanged));
		EventSystem.Instance.Remove(EEventName.MarkForceVisibleChanged, (Delegate)new Action<EMarkType, int, bool>(OnMarkForceVisibleChanged));
		EventSystem.Instance.Remove(EEventName.ScenePlayerLocationChanged, (Delegate)new _003C_003Ef__AnonymousDelegate9<int, Vector>(OnPlayerMarkPositionChanged));
		EventSystem.Instance.Remove(EEventName.OnMapMarkTaskComplete, (Delegate)new Action<EMarkType, int>(OnMarkTaskComplete));
		EventSystem.Instance.Remove(EEventName.WorldMapPositionChanged, (Action)OnWorldMapPositionChanged);
		EventSystem.Instance.Remove(EEventName.WorldMapUpdateMultiMap, (Action)OnWorldMapUpdateMultiMapChanged);
		EventSystem.Instance.Remove(EEventName.WorldMapSelectMultiMap, (Delegate)new Action<int>(OnSubMapChanged));
		EventSystem.Instance.Remove(EEventName.WorldMapScaleTierChanged, (Delegate)new Action<EWorldMapScaleTier, EMapScaleSetType>(OnWorldMapScaleTierChanged));
		MapGamePlayRequestPreemptiveFrameQueue.Dispose();
		MapUpdateTaskFrameQueue.Dispose();
		Map = null;
		IsBoxTransitioning = false;
	}

	protected override void OnTick()
	{
		Map?.Tick();
		MapGamePlayRequestPreemptiveFrameQueue.Process();
		WorldMapStreamingComponent.RefreshViewportCache();
		MapUpdateTaskFrameQueue.Process();
	}

	public void CancelAllTasks()
	{
		MapGamePlayRequestPreemptiveFrameQueue.Dispose();
		MapUpdateTaskFrameQueue.Dispose();
	}

	private void OnWorldMapScaleTierChanged(EWorldMapScaleTier tier, EMapScaleSetType type)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if ((type != EMapScaleSetType.Initialize && type != EMapScaleSetType.Navigate) || 1 == 0)
		{
			UniTaskExtensions.Forget(SwitchTierAsync(tier, null));
		}
	}

	[AsyncStateMachine(typeof(_003CNavigateSwitchTierAsync_003Ed__78))]
	public UniTask NavigateSwitchTierAsync(EWorldMapScaleTier tier, int areaId, MarkItem? landingMark)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CNavigateSwitchTierAsync_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tier = tier;
		obj.areaId = areaId;
		obj.landingMark = landingMark;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNavigateSwitchTierAsync_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask SwitchTierAsync(EWorldMapScaleTier tier, MarkItem? landingMark)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		ScaleComponent.OnScaleTierChanged();
		return PlayBoxTransitionAsync(tier, landingMark);
	}

	[AsyncStateMachine(typeof(_003CPlayBoxTransitionAsync_003Ed__80))]
	private UniTask PlayBoxTransitionAsync(EWorldMapScaleTier tier, MarkItem? landingMark)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBoxTransitionAsync_003Ed__80 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tier = tier;
		obj.landingMark = landingMark;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBoxTransitionAsync_003Ed__80>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRebuildTilesAndMoveAsync_003Ed__81))]
	private UniTask RebuildTilesAndMoveAsync(EWorldMapScaleTier tier, MarkItem? landingMark)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRebuildTilesAndMoveAsync_003Ed__81 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tier = tier;
		obj.landingMark = landingMark;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebuildTilesAndMoveAsync_003Ed__81>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetBoxTransitionMarkLayerActive(bool active)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		BaseMap map = Map;
		if (map == null)
		{
			return;
		}
		map.MarkContainer.SetUIActive(active);
		map.AutoPilotLine?.SetUiActive(active);
		if (active)
		{
			InitSelfPlayerMark();
			UpdateMarkItems(true);
			map.MapRangePanel?.CheckExploreMarkRangeInfo();
			return;
		}
		map.SelfPlayerNode.SetUIActive(false);
		MapRangePanel? mapRangePanel = map.MapRangePanel;
		if (mapRangePanel != null)
		{
			UniTaskExtensions.Forget(mapRangePanel.SetRangeComponentHide(isClearInfo: false));
		}
	}

	[AsyncStateMachine(typeof(_003CCaptureBoxTransitionShotAsync_003Ed__83))]
	private static UniTask<UTexture2D> CaptureBoxTransitionShotAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCaptureBoxTransitionShotAsync_003Ed__83 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UTexture2D>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCaptureBoxTransitionShotAsync_003Ed__83>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void MoveToBoxTierArea(EWorldMapScaleTier tier)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<int> displayAreaList = WorldMapModel.Instance.GetDisplayAreaList(MapId);
		if (displayAreaList != null)
		{
			foreach (int item in displayAreaList)
			{
				Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(item);
				if (!areaInfo.HasValue)
				{
					continue;
				}
				Area value = areaInfo.Value;
				if (value.DeliveryMarkId != 0)
				{
					BaseMap? map = Map;
					value = areaInfo.Value;
					int deliveryMarkType = value.DeliveryMarkType;
					value = areaInfo.Value;
					MarkItem markItem = map.GetMarkItem((EMarkType)deliveryMarkType, value.DeliveryMarkId);
					if (markItem != null)
					{
						MoveComponent.PushMap(markItem, bUseTween: false);
						return;
					}
				}
			}
		}
		MapLogger.Warn((ELogAuthor)87, "[地图系统]匣子切档没有可落点的区域标记", ("档位", (object)tier));
	}

	private void OnWorldMapScaleChanged(float oldScale, float newScale, EMapScaleSetType type)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (ClickedItem == null)
		{
			Vector2D targetPosition = null;
			Vector2D val = Vector2D.Create((IVector2D)(object)Map.GetRootItem().GetAnchorOffset());
			Vector2D tweenTarget = MoveComponent.TweenTarget;
			Vector2D val2 = null;
			if ((uint)(type - 1) <= 4u)
			{
				val2 = GetScaleAnchoredPosition();
			}
			float num = ((oldScale == 0f) ? 1f : (newScale / oldScale));
			Vector2D focusPosition;
			if (val2 != null)
			{
				focusPosition = val.Subtraction(val2, val).Multiply((double)num, val).Addition(val2, val);
				if (tweenTarget != null)
				{
					targetPosition = tweenTarget.Subtraction(val2, tweenTarget).Multiply((double)num, tweenTarget).Addition(val2, tweenTarget);
				}
			}
			else
			{
				focusPosition = val.Multiply((double)num, val);
				if (tweenTarget != null)
				{
					targetPosition = tweenTarget.Multiply((double)num, val);
				}
			}
			MoveComponent.SetMapPositionCauseByScaling(focusPosition, targetPosition, EClampType.ClampToDangerousArea);
		}
		else
		{
			MoveComponent.PushMap(ClickedItem, bUseTween: false);
		}
		Map?.AutoPilotLine?.RefreshFindPathLine();
	}

	private Vector2D? GetScaleAnchoredPosition()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (!(Global.PlayerController is TsBasePlayerController tsBasePlayerController))
		{
			return null;
		}
		Vector2D val = null;
		if (Info.Instance.IsInKeyBoard())
		{
			val = Vector2D.Create((IVector2D)(object)tsBasePlayerController.GetCursorPosition());
		}
		else if (Info.Instance.IsInTouch())
		{
			val = InteractComponent.MultiTouchOriginCenter;
		}
		if (val == null)
		{
			return null;
		}
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		if (canvasScaler == null)
		{
			return null;
		}
		FVector2D val2 = val.ToUeVector2D(false);
		FVector2D val3 = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val2);
		Vector2D viewportSize = LGuiExtension.GetViewportSize();
		viewportSize.Set((double)val3.X - viewportSize.X / 2.0, (double)val3.Y - viewportSize.Y / 2.0);
		return viewportSize;
	}

	public void InitSelfPlayerMark()
	{
		if (WorldMapExtraUiPanelComponent.IsExtraUiViewOpened)
		{
			BaseMap? map = Map;
			if (map != null)
			{
				map.SelfPlayerNode.SetUIActive(WorldMapExtraUiPanelComponent.IsShowPlayerMark);
			}
			return;
		}
		bool flag = IsInPlayerMap && WorldMapModel.Instance.IsPlayerInDisplayArea(MapId);
		UUIItem selfPlayerNode = Map.SelfPlayerNode;
		selfPlayerNode.SetUIActive(flag);
		if (flag)
		{
			selfPlayerNode.SetAsLastHierarchy();
		}
		UpdateSelfPlayerGravity();
	}

	private void UpdateSelfPlayerGravity()
	{
		bool flag = WorldMapModel.Instance.IsGravityMap(MapId);
		UUIItem playerArrow = Map.PlayerArrow;
		if (flag && !IsInPlayerGravity)
		{
			playerArrow.SetAlpha(0.4f);
			Map.SetPlayerGravityActive(active: true, MapModel.Instance.CurrentPlayerGravity);
		}
		else
		{
			playerArrow.SetAlpha(1f);
			Map.SetPlayerGravityActive(active: false);
		}
	}

	public void UpdateSelfPlayerMark()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldMapExtraUiPanelComponent.IsExtraUiViewOpened || WorldMapExtraUiPanelComponent.IsShowPlayerMark)
		{
			PlayerComponent.UpdatePlayerPosition();
			float playerRotation = PlayerComponent.PlayerRotation;
			Vector2D? playerUiPosition = PlayerComponent.PlayerUiPosition;
			float mapScale = ScaleComponent.MapScale;
			UUIItem playerArrow = Map.PlayerArrow;
			FRotator val = new FRotator(0f, playerRotation, 0f);
			playerArrow.SetUIRelativeRotation(ref val);
			Vector2D mapUiPosition = MoveComponent.MapUiPosition;
			Vector2D val2 = Vector2D.Create();
			playerUiPosition.Multiply((double)mapScale, val2).Addition(mapUiPosition, val2);
			(Vector2D, bool) tuple = ClampToMarkEdge(val2);
			Vector2D item = tuple.Item1;
			bool item2 = tuple.Item2;
			UUIItem playerOutOfBoundIndicator = Map.PlayerOutOfBoundIndicator;
			if (item2)
			{
				PlayerComponent.PlayerOutOfBound = true;
				Vector2D val3 = item.Subtraction(mapUiPosition, item).Division((double)mapScale, item);
				Map.SelfPlayerNode.SetAnchorOffset(val3.ToUeVector2D(false));
				float num = (float)(Math.Atan2(val2.Y, val2.X) * 57.2957763671875 - 90.0);
				val = new FRotator(0f, num, 0f);
				playerOutOfBoundIndicator.SetUIRelativeRotation(ref val);
			}
			else
			{
				PlayerComponent.PlayerOutOfBound = false;
				Map.SelfPlayerNode.SetAnchorOffset(PlayerComponent.PlayerUiPosition.ToUeVector2D(false));
			}
			playerOutOfBoundIndicator.SetUIActive(item2);
		}
	}

	private void SetPlayerInstancePosition(bool focus = true)
	{
		UpdateSelfPlayerMark();
		if (focus)
		{
			Vector2D lastBigScenePlayerUiPosition = MapUtil.GetLastBigScenePlayerUiPosition();
			MoveComponent.FocusPlayer(lastBigScenePlayerUiPosition, bUseTween: false, EClampType.ClampToSafeArea);
		}
	}

	public (Vector2D, bool) ClampToMarkEdge(Vector2D offset)
	{
		Vector2D markEdgeSize = MarkEdgeSize;
		if (Math.Abs(offset.X) < markEdgeSize.X && Math.Abs(offset.Y) < markEdgeSize.Y)
		{
			return (offset, false);
		}
		Vector2D val = Vector2D.Create();
		if (Math.Abs(offset.X / offset.Y) > markEdgeSize.X / markEdgeSize.Y)
		{
			offset.Multiply(markEdgeSize.X / Math.Abs(offset.X), val);
		}
		else
		{
			offset.Multiply(markEdgeSize.Y / Math.Abs(offset.Y), val);
		}
		return (val, true);
	}

	private void OnMarkItemTrackStateChanged(MarkItem markItem)
	{
		if (!markItem.IsDestroy)
		{
			UpdateSingleMarkItem(markItem, forceViewUpdate: true);
		}
	}

	private void OnMarkItemAutoPilotTrackStateChanged(EMarkType markType, int markId)
	{
		MarkItem markItem = Map.GetMarkItem(markType, markId);
		if (markItem != null && !markItem.IsDestroy)
		{
			UpdateSingleMarkItem(markItem, forceViewUpdate: true);
		}
	}

	private void OnMarkForceVisibleChanged(EMarkType markType, int markId, bool visible)
	{
		UpdateMarkItems();
	}

	private void OnSubMapChanged(int selectMultiMapId)
	{
		UpdateMarkItems();
	}

	public void UpdateMarkItems(bool? forceViewUpdate = null)
	{
		UpdateSelfPlayerMark();
		WorldMapStreamingComponent.RefreshViewportCache();
		foreach (Dictionary<int, MarkItem> value in Map.GetAllMarkItems().Values)
		{
			foreach (MarkItem value2 in value.Values)
			{
				QueueExecutionUpdateSingleMarkItem(value2, forceViewUpdate == true);
			}
		}
		ScaleComponent.FlushScaleDirty();
	}

	[AsyncStateMachine(typeof(_003CUpdateMarkItemsAsync_003Ed__98))]
	public UniTask UpdateMarkItemsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateMarkItemsAsync_003Ed__98 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateMarkItemsAsync_003Ed__98>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnMarkTaskComplete(EMarkType markType, int markId)
	{
		MarkItem markItem = Map.GetMarkItem(markType, markId);
		if (markItem != null && !markItem.IsDestroy)
		{
			UpdateSingleMarkItem(markItem);
		}
	}

	private bool MarkItemUpdateCheck(MarkItem markItem)
	{
		if (!markItem.PermanentUpdate)
		{
			return WorldMapStreamingComponent.HandleStreamingUpdate(markItem);
		}
		return true;
	}

	private void QueueExecutionUpdateSingleMarkItem(MarkItem markItem, bool forceViewUpdate = false)
	{
		WorldMapScaleComponent scaleComponent = ScaleComponent;
		bool isScaleDirty = scaleComponent.IsScaleDirty;
		if (isScaleDirty || markItem.PermanentUpdate)
		{
			UpdateSingleMarkItem(markItem, forceViewUpdate: true);
			return;
		}
		if (!WorldMapStreamingComponent.IsInStreamingRange(markItem))
		{
			markItem.SetShowMarkView(value: false);
			markItem.CreateOrCycleView();
			return;
		}
		UpdateSingleMarkItemParam param = new UpdateSingleMarkItemParam
		{
			MapUiPosition = MoveComponent.MapUiPosition,
			MapScale = scaleComponent.MapScale,
			PlayerWorldPosition = PlayerComponent.PlayerWorldPosition,
			IsDragging = InteractComponent.IsDragging,
			IsScaleDirty = isScaleDirty,
			ForceViewUpdate = forceViewUpdate
		};
		MapMarkPreemptiveFrameTask task = new MapMarkPreemptiveFrameTask
		{
			Priority = 0,
			Execute = () =>
			{
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				if (!markItem.IsDestroy)
				{
					UniTaskExtensions.Forget(UpdateSingleMarkItemInternal(markItem, param));
				}
			},
			MarkId = markItem.MarkId,
			MarkType = markItem.MarkType
		};
		MapUpdateTaskFrameQueue.AddTask(task);
	}

	public void UpdateSingleMarkItem(MarkItem markItem, bool forceViewUpdate = false)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		WorldMapScaleComponent scaleComponent = ScaleComponent;
		UpdateSingleMarkItemParam param = new UpdateSingleMarkItemParam
		{
			MapUiPosition = MoveComponent.MapUiPosition,
			MapScale = scaleComponent.MapScale,
			PlayerWorldPosition = PlayerComponent.PlayerWorldPosition,
			IsDragging = InteractComponent.IsDragging,
			IsScaleDirty = scaleComponent.IsScaleDirty,
			ForceViewUpdate = forceViewUpdate
		};
		UniTaskExtensions.Forget(UpdateSingleMarkItemInternal(markItem, param));
	}

	[AsyncStateMachine(typeof(_003CUpdateSingleMarkItemAsync_003Ed__103))]
	public UniTask UpdateSingleMarkItemAsync(MarkItem markItem, bool forceViewUpdate = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateSingleMarkItemAsync_003Ed__103 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.markItem = markItem;
		obj.forceViewUpdate = forceViewUpdate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateSingleMarkItemAsync_003Ed__103>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateSingleMarkItemInternal_003Ed__104))]
	private UniTask UpdateSingleMarkItemInternal(MarkItem markItem, UpdateSingleMarkItemParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateSingleMarkItemInternal_003Ed__104 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.markItem = markItem;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateSingleMarkItemInternal_003Ed__104>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPlayerMarkPositionChanged(int _1 = 0, Vector? _2 = null)
	{
		if (Map == null)
		{
			return;
		}
		Dictionary<int, MarkItem> markItemsByType = Map.GetMarkItemsByType(EMarkType.OtherPlayers);
		if (markItemsByType == null || markItemsByType.Count == 0)
		{
			return;
		}
		foreach (MarkItem value in markItemsByType.Values)
		{
			UpdateSingleMarkItem(value);
		}
	}

	private void OnWorldMapPositionChanged()
	{
		WorldMapStreamingComponent.Update();
		UpdateMarkItems(true);
	}

	private void OnWorldMapUpdateMultiMapChanged()
	{
		MultiFloorComponent.UpdateMultiMap();
	}
}
