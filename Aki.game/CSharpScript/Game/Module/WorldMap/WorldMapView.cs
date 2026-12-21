using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.AberrantWeather;
using Aki.Game.Module.Activity.ActivityContent.RedNameMonster;
using Aki.Game.Module.WorldMap.SubViews.Common;
using Aki.Protocol.Debug;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.DollGrabMachine;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapLifeEvent;
using CSharpScript.Game.Module.MingSu;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.VillageInfr;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal.View;
using CSharpScript.Game.Module.WorldMap.SubItems;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Module.WorldMap.SubViews.Common;
using CSharpScript.Game.Module.WorldMap.SubViews.CustomMarkPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.TrackMenu;
using CSharpScript.Game.Module.WorldMap.SubViews.UnderseaExperimentField;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Ui.WorldMap.View.Component;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Module.WorldMap;

public class WorldMapView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	public static class EMapComponents
	{
		public const int LeftUi = 0;

		public const int ScaleSlider = 1;

		public const int ZoomOut = 2;

		public const int ZoomIn = 3;

		public const int FloorSelection = 4;

		public const int CloseBtn = 5;

		public const int BtnMarkToggle = 6;

		public const int SwitchFog = 7;

		public const int MarkEdge = 8;

		public const int MapRoot = 9;

		public const int CurrencyItem = 10;

		public const int Cursor = 11;

		public const int ParamsItem = 12;

		public const int TowerItem = 13;

		public const int PanelHud = 14;

		public const int MultiMapFloorLayout = 15;

		public const int MultiMapFloorContainer = 16;

		public const int MapChangeBtn = 17;

		public const int TxtCountryName = 18;

		public const int BtnGravityChange = 19;

		public const int InverseTowerCtrl = 20;

		public const int DebugTxt = 21;

		public const int UnderseaOverview = 22;

		public const int ExploreInfoItem = 23;

		public const int BarTerminal = 24;

		public const int PanelContent = 25;

		public const int BoxSliderPanel = 26;

		public const int BoxThresholdSprite = 27;

		public const int BoxSliderHandle = 28;

		public const int BoxSwitchBtn = 29;

		public const int BoxScreenCapture = 30;

		public const int BtnMapWeatherSwitch = 31;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnCloseSecondaryUiByClickOtherMarkCall_003Eg__getMarkTupleFunc_007C124_1_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(MarkItem, UUIItem)> _003C_003Et__builder;

		public MarkItem markItem;

		private Awaiter<UUIItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			(MarkItem, UUIItem) result2;
			try
			{
				Awaiter<UUIItem> val;
				if (num != 0)
				{
					val = markItem.GetRootItemAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UUIItem>, _003C_003COnCloseSecondaryUiByClickOtherMarkCall_003Eg__getMarkTupleFunc_007C124_1_003Ed>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UUIItem result = val.GetResult();
				result2 = (markItem, result);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003C_003COnPointerUp_003Eg__getMarkTupleFunc_007C113_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(MarkItem, UUIItem)> _003C_003Et__builder;

		public MarkItem markItem;

		private Awaiter<UUIItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			(MarkItem, UUIItem) result2;
			try
			{
				Awaiter<UUIItem> val;
				if (num != 0)
				{
					val = markItem.GetRootItemAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UUIItem>, _003C_003COnPointerUp_003Eg__getMarkTupleFunc_007C113_0_003Ed>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UUIItem result = val.GetResult();
				result2 = (markItem, result);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003C_003CRegisterLogicComponents_003Eb__97_2_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		public string sequenceName;

		public bool blockClick;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = worldMapView.PlaySequenceAsync(sequenceName, blockClick);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRegisterLogicComponents_003Eb__97_2_003Ed>(ref val2, ref this);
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
	private struct _003CChangeMapAfterAsync_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		public WorldMapChangeMapParams changeMapParams;

		private int _003CmapId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					EventSystem.Instance.Emit(EEventName.WorldMapBeforeChangeMap);
					worldMapView.ExploreInfoItem.DestroyMapNotes();
					_003CmapId_003E5__2 = changeMapParams.MapId;
					if (_003CmapId_003E5__2 == 0)
					{
						int? areaId = changeMapParams.AreaId;
						if (areaId.HasValue && areaId.GetValueOrDefault() > 0)
						{
							Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(changeMapParams.AreaId.Value);
							int num2;
							if (!areaInfo.HasValue)
							{
								num2 = 0;
							}
							else
							{
								Area valueOrDefault = areaInfo.GetValueOrDefault();
								num2 = valueOrDefault.MapConfigId;
							}
							_003CmapId_003E5__2 = num2;
						}
					}
					int navigateAreaId = ResolveNavigateAreaId(changeMapParams.AreaId, changeMapParams.MarkId, changeMapParams.MarkType);
					UniTask val = worldMapView.WorldMapUiEntity.WorldMapAlterMapComponent.ChangeMapAsync(_003CmapId_003E5__2, changeMapParams.Gravity, navigateAreaId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeMapAfterAsync_003Ed__94>(ref val2, ref this);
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
				worldMapView.ShowParams = new WorldMapViewOpenParams
				{
					MarkId = changeMapParams.MarkId,
					MarkType = changeMapParams.MarkType,
					MapId = _003CmapId_003E5__2,
					AreaId = changeMapParams.AreaId
				};
				worldMapView.SetupParams();
				worldMapView.WorldMapPeriodicActivityItem.Refresh(worldMapView.InEightMap());
				worldMapView.WorldMapUiEntity.UiParams = worldMapView.UiParams;
				worldMapView.WorldMapUiEntity.OpenParams = worldMapView.ShowParams;
				worldMapView.WorldMapUiEntity.MapId = worldMapView.OpenParamMapId;
				worldMapView.WorldMapUiEntity.ScaleComponent.Initialize();
				worldMapView.ExploreInfoItem.SetMapNotesState(bIsShow: true);
				worldMapView.UpdateAreaProgress();
				worldMapView.ExploreInfoItem.UpdateNoteOrPlayProgress();
				worldMapView.UpdateGravityBtn();
				worldMapView.UpdateCustomizedThumbnail();
				worldMapView.LifeEventDispatcher.OnWorldMapBeforeShow();
				EventSystem.Instance.Emit(EEventName.WorldMapAfterChangeMap);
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
	private struct _003CChangeMapAfterFocusPlayer_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					MapModel instance = MapModel.Instance;
					AreaConfig instance2 = AreaConfig.Instance;
					int num2 = instance.GetDungeonWorldMapConfigId(CreatureModel.Instance.GetInstanceId());
					if (!WorldMapConfig.Instance.IsMapInWorld(num2) && instance.LastHighLevelArea != 0)
					{
						int levelOneAreaId = instance2.GetLevelOneAreaId(instance.LastHighLevelArea.Value);
						Nullable areaInfo = instance2.GetAreaInfo(levelOneAreaId);
						int num3;
						if (!areaInfo.HasValue)
						{
							num3 = num2;
						}
						else
						{
							Area valueOrDefault = areaInfo.GetValueOrDefault();
							num3 = valueOrDefault.MapConfigId;
						}
						num2 = num3;
					}
					EMapGravityDirection currentPlayerGravity = instance.CurrentPlayerGravity;
					UniTask val = worldMapView.ChangeMapAfterAsync(new WorldMapChangeMapParams
					{
						MapId = num2,
						Gravity = currentPlayerGravity,
						MarkId = 0,
						MarkType = EMarkType.None
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeMapAfterFocusPlayer_003Ed__96>(ref val2, ref this);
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
				worldMapView.MapFocusPlayer();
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
	private struct _003CChangeMapAsyncAfterFocalMark_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		public WorldMapChangeMapParams changeMapParams;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = worldMapView.ChangeMapAfterAsync(changeMapParams);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeMapAsyncAfterFocalMark_003Ed__93>(ref val2, ref this);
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
				worldMapView.NavigateToMarkInternal(worldMapView.ShowParams.MarkId.Value, worldMapView.ShowParams.MarkType, changeMapParams.Focal == true, changeMapParams.FocusTween ?? true, changeMapParams.NeedTempShow, changeMapParams.AreaId);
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
	private struct _003CChangeMapAsyncAfterFocalMarkAndShowRange_003Ed__140 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		public NavigateMarkShowRange navigate;

		public int mapId;

		public EMapGravityDirection? gravity;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_013a;
					}
					val2 = worldMapView.ChangeMapAfterAsync(new WorldMapChangeMapParams
					{
						MarkId = navigate.MarkId,
						MarkType = navigate.MarkType,
						MapId = mapId,
						Focal = false,
						FocusTween = (navigate.FocusTween ?? true),
						Gravity = gravity
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeMapAsyncAfterFocalMarkAndShowRange_003Ed__140>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = worldMapView.ShowRangeByMarkItem(navigate);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeMapAsyncAfterFocalMarkAndShowRange_003Ed__140>(ref val, ref this);
					return;
				}
				goto IL_013a;
				IL_013a:
				val.GetResult();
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
	private struct _003CCreateActivityListItemUiObj_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					WorldMapModel.Instance.UpdateActivityListItemData();
					UUIItem item = CS_0024_003C_003E8__locals8.GetItem(13);
					UniTask val = CS_0024_003C_003E8__locals8.WorldMapPeriodicActivityItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateActivityListItemUiObj_003Ed__58>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals8.WorldMapPeriodicActivityItem.Refresh(CS_0024_003C_003E8__locals8.InEightMap());
				CS_0024_003C_003E8__locals8.WorldMapPeriodicActivityItem.SetOnClickBtnCb(() =>
				{
					CS_0024_003C_003E8__locals8.CloseSecondaryUi(() =>
					{
						CS_0024_003C_003E8__locals8.WorldMapUiEntity?.SecondaryUiComponent.ShowMapPeriodicActivityPanel(CS_0024_003C_003E8__locals8.GetItem(25));
					});
				});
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
	private struct _003CCreateChangeGravityButton_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					worldMapView.WorldMapChangeGravityButtonItem = new WorldMapChangeGravityButtonItem();
					UniTask val = worldMapView.WorldMapChangeGravityButtonItem.CreateThenShowByActorAsync(((UActorComponent)worldMapView.GetButton(19)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateChangeGravityButton_003Ed__61>(ref val2, ref this);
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
				worldMapView.WorldMapChangeGravityButtonItem.SetFunction(worldMapView.OnChangeGravityBtnClick);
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
	private struct _003CCreateCurrencyItemUiObj_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = worldMapView.PowerCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem", worldMapView.GetItem(10).GetParentAsUIItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCurrencyItemUiObj_003Ed__54>(ref val2, ref this);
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
				worldMapView.PowerCurrencyItem.ShowWithoutText(5);
				worldMapView.PowerCurrencyItem.SetButtonFunction(worldMapView.OpenPowerView);
				worldMapView.PowerCurrencyItem.SetActive(FunctionModel.Instance.IsOpen(EFunctionType.PowerModule));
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
	private struct _003CCreateCursorItemUiObj_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = worldMapView.CursorButton.Initialize(worldMapView.GetItem(11), worldMapView.OnJoystickCheck);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCursorItemUiObj_003Ed__56>(ref val2, ref this);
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
				worldMapView.SetCursorActive(active: true);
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
	private struct _003CCreateExploreItemUiObj_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ExploreInfoItem exploreInfoItem = worldMapView.ExploreInfoItem;
					UUIItem? item = worldMapView.GetItem(23);
					IWorldMapViewOpenParams? showParams = worldMapView.ShowParams;
					int? jumpAreaId;
					if (showParams == null)
					{
						jumpAreaId = null;
					}
					else
					{
						int[]? focusExplorePlayPoint = showParams.FocusExplorePlayPoint;
						jumpAreaId = ((focusExplorePlayPoint != null) ? new int?(focusExplorePlayPoint[0]) : ((int?)null));
					}
					UniTask val = exploreInfoItem.Init(item, jumpAreaId, worldMapView.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateExploreItemUiObj_003Ed__57>(ref val2, ref this);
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
	private struct _003CCreateHonamiMarkSelectPanel_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0086;
				}
				if (worldMapView.ShowMode == EWorldMapShowMode.HonamiStory)
				{
					UniTask val2 = worldMapView.HonamiMarkSelectPanel.CreateThenShowByResourceIdAsync("UiItem_HonamiActiveExplore", worldMapView.GetItem(14));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateHonamiMarkSelectPanel_003Ed__65>(ref val, ref this);
						return;
					}
					goto IL_0086;
				}
				goto end_IL_000e;
				IL_0086:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateMapUiObj_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int instanceIdByWorldMapId = MapModel.Instance.GetInstanceIdByWorldMapId(worldMapView.OpenParamMapId);
					int mapId = MapModel.Instance.GetDungeonWorldMapConfigId(instanceIdByWorldMapId);
					EMapGravityDirection value = WorldMapModel.Instance.WorldMapGravity;
					if (worldMapView.ShowParams != null)
					{
						int? markId = worldMapView.ShowParams.MarkId;
						if (markId.HasValue && markId.GetValueOrDefault() != 0)
						{
							mapId = MapModel.Instance.GetMarkMapConfigId(worldMapView.ShowParams.MarkId.Value, worldMapView.ShowParams.MarkType);
							value = MapModel.Instance.GetMarkMapGravity(worldMapView.ShowParams.MarkId.Value, worldMapView.ShowParams.MarkType);
						}
					}
					EMapGravityDirection value2 = WorldMapModel.Instance.SetWorldMapSelectedGravity(mapId, value);
					worldMapView.Map = new BaseMap(new MapConstructorParams
					{
						InstanceId = instanceIdByWorldMapId,
						MapType = EMapType.WorldMap,
						MapDefaultScale = worldMapView.MapScale,
						Gravity = value2,
						ClickRange = worldMapView.UiParams.MarkMenuRectSize
					});
					worldMapView.LifeEventDispatcher = new MapLifeEventDispatcher(worldMapView.Map);
					UniTask val = worldMapView.Map.CreateThenShowByResourceIdAsync("UiItem_Map_Prefab", worldMapView.GetItem(9));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMapUiObj_003Ed__53>(ref val2, ref this);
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
	private struct _003CCreatePowerCurrencyItemUiObj_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem? item = worldMapView.GetItem(10);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UniTask val = worldMapView.OverPowerCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem", worldMapView.GetItem(10).GetParentAsUIItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePowerCurrencyItemUiObj_003Ed__55>(ref val2, ref this);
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
				worldMapView.OverPowerCurrencyItem.ShowWithoutText(6);
				worldMapView.OverPowerCurrencyItem.RefreshAddButtonActive();
				worldMapView.OverPowerCurrencyItem.SetActive(FunctionModel.Instance.IsOpen(EFunctionType.PowerStore));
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
	private struct _003CCreateRegionalTerminalBar_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					worldMapView.RegionalTerminalBar.OpenParam = worldMapView.ShowParams?.RegionalTerminalBarItemParams;
					UniTask val = worldMapView.RegionalTerminalBar.CreateByActorAsync(((UActorComponent)worldMapView.GetItem(24)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRegionalTerminalBar_003Ed__66>(ref val2, ref this);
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
	private struct _003CCreateShowAreaOpenEffect_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0108;
				}
				IWorldMapViewOpenParams worldMapViewOpenParams = worldMapView.OpenParam as IWorldMapViewOpenParams;
				worldMapView.OpenFogId = (worldMapViewOpenParams?.OpenFogId).GetValueOrDefault();
				worldMapView.ShowFogEffectInstant = worldMapViewOpenParams?.ShowFogEffectInstant == true;
				worldMapView.IsNotNeedUnLockEffect = worldMapViewOpenParams?.IsNotNeedUnLockEffect == true;
				if (worldMapView.OpenFogId > 0)
				{
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_MapUnlock", worldMapView.RootItem, null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CCreateShowAreaOpenEffect_003Ed__59>(ref val, ref this);
						return;
					}
					goto IL_0108;
				}
				goto end_IL_000e;
				IL_0108:
				AActor result = val.GetResult();
				if (result != null)
				{
					UActorComponent componentByClass = result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					worldMapView.UnLockItem = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
					worldMapView.UnLockItem.SetUIActive(false);
					worldMapView.UnLockSequence = new LevelSequencePlayer(worldMapView.UnLockItem);
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateUnderseaOverview_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = CS_0024_003C_003E8__locals6.GetItem(22);
					CS_0024_003C_003E8__locals6.UnderseaOverviewItem = new UnderseaOverviewItem();
					UniTask val = CS_0024_003C_003E8__locals6.UnderseaOverviewItem.Initialize(item, (int markId) =>
					{
						MarkItem markItem = CS_0024_003C_003E8__locals6.Map?.GetMarkItem(EMarkType.None, markId);
						if (markItem != null)
						{
							CS_0024_003C_003E8__locals6.ResetFocusInteract();
							CS_0024_003C_003E8__locals6.OnNavigateFocalMarkItem(markItem.MarkId, markItem.MarkType, focal: false, focusTween: true);
						}
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateUnderseaOverview_003Ed__60>(ref val2, ref this);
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
	private struct _003CCreateWeatherSwitchButton_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				UUIButtonComponent? button = CS_0024_003C_003E8__locals5.GetButton(31);
				AActor val2 = ((button != null) ? ((UActorComponent)button).GetOwner() : null);
				if (val2 != null)
				{
					CS_0024_003C_003E8__locals5.AberrantWeatherButtonItem = new WorldMapAberrantWeatherButtonItem();
					UniTask val3 = CS_0024_003C_003E8__locals5.AberrantWeatherButtonItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateWeatherSwitchButton_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_0096;
				}
				goto end_IL_000e;
				IL_0096:
				val.GetResult();
				CS_0024_003C_003E8__locals5.AberrantWeatherButtonItem.SetFunction(() =>
				{
					AberrantWeatherController.Instance.ReportSwitchEntranceLog(EAberrantWeatherSwitchEntrance.WorldMapButton);
					CS_0024_003C_003E8__locals5.OnWeatherSwitchBtnClick();
				});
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFocusPlayerAcrossTierAsync_003Ed__153 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		public int areaId;

		private WorldMapUiEntity _003CuiEntity_003E5__2;

		private BaseMap _003Cmap_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d6;
				}
				_003CuiEntity_003E5__2 = worldMapView.WorldMapUiEntity;
				_003Cmap_003E5__3 = _003CuiEntity_003E5__2?.Map;
				if (_003CuiEntity_003E5__2 != null)
				{
					EWorldMapScaleTier tier = WorldMapModel.GetAreaScaleTier(areaId) ?? WorldMapModel.Instance.ScaleTier;
					UniTask val2 = _003CuiEntity_003E5__2.NavigateSwitchTierAsync(tier, areaId, null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFocusPlayerAcrossTierAsync_003Ed__153>(ref val, ref this);
						return;
					}
					goto IL_00d6;
				}
				goto end_IL_000e;
				IL_00d6:
				val.GetResult();
				if (worldMapView.WorldMapUiEntity == _003CuiEntity_003E5__2 && _003CuiEntity_003E5__2.Map == _003Cmap_003E5__3)
				{
					worldMapView.FocusPlayerInCurrentTier(areaId);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CuiEntity_003E5__2 = null;
				_003Cmap_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CuiEntity_003E5__2 = null;
			_003Cmap_003E5__3 = null;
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
	private struct _003CLoadAllUiObjAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private bool[] _003CsuccessList_003E5__2;

		private Awaiter<bool[]> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool[]> val2;
				Awaiter val;
				UniTask val3;
				bool[] result;
				switch (num)
				{
				default:
					val2 = UniTask.WhenAll<bool>(new UniTask<bool>[7]
					{
						ExploreProgressController.Instance.AllExploreProgressAsyncRequest(UiDefine.UI_REQUEST_TIMEOUT),
						LordGymController.Instance.LordGymInfoRequest(UiDefine.UI_REQUEST_TIMEOUT),
						TowerController.Instance.RefreshTower(UiDefine.UI_REQUEST_TIMEOUT),
						MingSuController.SendDarkCoastDeliveryRequestAsync(),
						LevelPlayReportController.Instance.RequestSimpleTrackReportAsync(),
						DollGrabShowcaseController.Instance.RequestDollMachineMapInfoAsync(),
						worldMapView.RequestInfrV2Info()
					}).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CLoadAllUiObjAsync_003Ed__51>(ref val2, ref this);
						return;
					}
					goto IL_00fd;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fd;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0224;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0224:
					val.GetResult();
					worldMapView.CreateZoomButtonUiObj();
					worldMapView.CreateMultiMapFloorLayout();
					val3 = worldMapView.LifeEventDispatcher.OnWorldMapBeforeStartAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadAllUiObjAsync_003Ed__51>(ref val, ref this);
						return;
					}
					break;
					IL_00fd:
					result = val2.GetResult();
					_003CsuccessList_003E5__2 = result;
					PowerController.Instance.SendUpdatePowerRequest(new int[2] { 5, 6 });
					val3 = UniTask.WhenAll(new UniTask[12]
					{
						worldMapView.CreateMapUiObj(),
						worldMapView.CreateCursorItemUiObj(),
						worldMapView.CreateExploreItemUiObj(),
						worldMapView.CreateActivityListItemUiObj(),
						worldMapView.CreatePowerCurrencyItemUiObj(),
						worldMapView.CreateCurrencyItemUiObj(),
						worldMapView.CreateShowAreaOpenEffect(),
						worldMapView.CreateUnderseaOverview(),
						worldMapView.CreateChangeGravityButton(),
						worldMapView.CreateWeatherSwitchButton(),
						worldMapView.CreateHonamiMarkSelectPanel(),
						worldMapView.CreateRegionalTerminalBar()
					});
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadAllUiObjAsync_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_0224;
				}
				val.GetResult();
				result = _003CsuccessList_003E5__2;
				int num2 = 0;
				while (true)
				{
					if (num2 < result.Length)
					{
						if (!result[num2])
						{
							result2 = false;
							break;
						}
						num2++;
						continue;
					}
					result2 = true;
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsuccessList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsuccessList_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CNavigateAcrossTierAsync_003Ed__132 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		public EWorldMapScaleTier tier;

		public int areaId;

		public MarkItem markItem;

		public bool focal;

		public int markId;

		private WorldMapUiEntity _003CuiEntity_003E5__2;

		private BaseMap _003Cmap_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				_003CuiEntity_003E5__2 = worldMapView.WorldMapUiEntity;
				_003Cmap_003E5__3 = _003CuiEntity_003E5__2?.Map;
				if (_003Cmap_003E5__3 != null)
				{
					UniTask val2 = _003CuiEntity_003E5__2.NavigateSwitchTierAsync(tier, areaId, markItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNavigateAcrossTierAsync_003Ed__132>(ref val, ref this);
						return;
					}
					goto IL_00b3;
				}
				goto end_IL_000e;
				IL_00b3:
				val.GetResult();
				if (worldMapView.WorldMapUiEntity == _003CuiEntity_003E5__2 && _003CuiEntity_003E5__2.Map == _003Cmap_003E5__3 && !markItem.IsDestroy && focal && markItem.MarkType != EMarkType.AreaMark)
				{
					worldMapView.FocalMarkItem(markItem.MarkType, markId);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CuiEntity_003E5__2 = null;
				_003Cmap_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CuiEntity_003E5__2 = null;
			_003Cmap_003E5__3 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					ExploreProgressModel.Instance.LoadLocalShowNoteIdMap();
					worldMapView.ShowParams = worldMapView.OpenParam as IWorldMapViewOpenParams;
					worldMapView.SetupParams();
					worldMapView.InitShowMode();
					AActor owner = ((UActorComponent)worldMapView.GetItem(12)).GetOwner();
					UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroWorldMapUIParams.StaticClass())) : null);
					worldMapView.UiParams = (UKuroWorldMapUIParams?)(object)((obj is UKuroWorldMapUIParams) ? obj : null);
					val = worldMapView.LoadAllUiObjAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__44>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					worldMapView.CloseMe();
				}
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
	private struct _003COnCloseSecondaryUiByClickOtherMarkCall_003Ed__124 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<MarkItem> clickedItems;

		public WorldMapView _003C_003E4__this;

		public Vector2D clickedPosition;

		private MarkItem[] _003CoutOfBoundItems_003E5__2;

		private MarkItem _003CclosestItem_003E5__3;

		private double _003CminDistance_003E5__4;

		private Awaiter<UUIItem?> _003C_003Eu__1;

		private Awaiter<(MarkItem, UUIItem)[]> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter<UUIItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0103;
				}
				Awaiter<(MarkItem, UUIItem)[]> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c5;
				}
				_003CoutOfBoundItems_003E5__2 = NoLinq.WhereToArray<MarkItem>((IEnumerable<MarkItem>)clickedItems, (Func<MarkItem, bool>)((MarkItem markItem2) => markItem2.IsOutOfBound));
				if (_003CoutOfBoundItems_003E5__2.Length != 0)
				{
					_003CclosestItem_003E5__3 = _003CoutOfBoundItems_003E5__2[0];
					val = _003CclosestItem_003E5__3.GetRootItemAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UUIItem>, _003COnCloseSecondaryUiByClickOtherMarkCall_003Ed__124>(ref val, ref this);
						return;
					}
					goto IL_0103;
				}
				worldMapView.WorldMapUiEntity?.SecondaryUiComponent.ShowMarkMenu(worldMapView.GetItem(25), clickedItems);
				worldMapView.Map?.SetClickRangeVisible(visible: true, clickedPosition);
				goto end_IL_000e;
				IL_0103:
				UUIItem result = val.GetResult();
				_003CminDistance_003E5__4 = Vector2D.Distance(clickedPosition, Vector2D.Create((IVector2D)(object)result.GetAnchorOffset()));
				List<UniTask<(MarkItem, UUIItem)>> list = new List<UniTask<(MarkItem, UUIItem)>>();
				MarkItem[] array = _003CoutOfBoundItems_003E5__2;
				foreach (MarkItem markItem in array)
				{
					if (markItem.View != null)
					{
						list.Add(_003COnCloseSecondaryUiByClickOtherMarkCall_003Eg__getMarkTupleFunc_007C124_1(markItem));
					}
				}
				val2 = UniTask.WhenAll<(MarkItem, UUIItem)>((IEnumerable<UniTask<(MarkItem, UUIItem)>>)list).GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(MarkItem, UUIItem)[]>, _003COnCloseSecondaryUiByClickOtherMarkCall_003Ed__124>(ref val2, ref this);
					return;
				}
				goto IL_01c5;
				IL_01c5:
				(MarkItem, UUIItem)[] result2 = val2.GetResult();
				for (int num2 = 0; num2 < result2.Length; num2++)
				{
					(MarkItem, UUIItem) tuple = result2[num2];
					MarkItem item = tuple.Item1;
					UUIItem item2 = tuple.Item2;
					double num3 = Vector2D.Distance(clickedPosition, Vector2D.Create((IVector2D)(object)item2.GetAnchorOffset()));
					if (_003CminDistance_003E5__4 > num3)
					{
						_003CclosestItem_003E5__3 = item;
						_003CminDistance_003E5__4 = num3;
					}
				}
				Vector2D val3 = Vector2D.Create(_003CclosestItem_003E5__3.UiPosition.X, _003CclosestItem_003E5__3.UiPosition.Y);
				val3.UnaryNegation(val3);
				val3.MultiplyEqual((double)worldMapView.MapScale);
				worldMapView.WorldMapUiEntity?.MoveComponent.SetMapPosition(val3, bUseTween: false, EClampType.ClampToSafeArea);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CoutOfBoundItems_003E5__2 = null;
				_003CclosestItem_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CoutOfBoundItems_003E5__2 = null;
			_003CclosestItem_003E5__3 = null;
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
	private struct _003COnDestroyAsyncImplementImplement_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00dc;
					}
					if (worldMapView.Map == null)
					{
						goto IL_0088;
					}
					val2 = worldMapView.Map.DeadPromise.Promise;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__92>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_0088;
				IL_00dc:
				val.GetResult();
				goto end_IL_000e;
				IL_0088:
				val2 = ((UiViewBase)worldMapView).OnDestroyAsyncImplementImplement();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__92>(ref val, ref this);
					return;
				}
				goto IL_00dc;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingStartSequenceAsync_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = worldMapView.WorldMapUiEntity.UpdateMarkItemsAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__73>(ref val2, ref this);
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
	private struct _003CRequestInfrV2Info_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0073;
				}
				if (FunctionModel.Instance.IsOpen(EFunctionType.VillageInfr))
				{
					val = VillageInfrController.Instance.RequestInfrV2Info().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestInfrV2Info_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_0073;
				}
				result = true;
				goto end_IL_0007;
				IL_0073:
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
	private struct _003CResumeMapAndRecommendSequence_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? waitTime;

		public WorldMapView _003C_003E4__this;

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
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (!waitTime.HasValue)
					{
						goto IL_0089;
					}
					UniTask val = TimerSystem.GameplayTimeInstance.Wait(waitTime.Value, (Stat)null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResumeMapAndRecommendSequence_003Ed__76>(ref val2, ref this);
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
				goto IL_0089;
				IL_0089:
				if (!worldMapView.IsDestroyOrDestroying)
				{
					worldMapView.ExploreInfoItem.ResumeMapNoteSequence();
					worldMapView.ExploreInfoItem.ResumeRecommendSequence();
				}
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
	private struct _003CShowRangeByMarkItem_003Ed__141 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NavigateMarkShowRange navigate;

		public WorldMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapView worldMapView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0201;
				}
				Nullable configMark = MapConfig.Instance.GetConfigMark(navigate.MarkId);
				Vector val2 = null;
				if (configMark.HasValue)
				{
					if (MapModel.Instance.IsMarkFogUnlock(navigate.MarkId))
					{
						TTrackTarget configMarkTrackTarget = MapModel.Instance.GetConfigMarkTrackTarget(navigate.MarkId);
						MapMark value = configMark.Value;
						val2 = MapUtil.GetTrackUiPositionByTrackTargetConfig(configMarkTrackTarget, value.RelativeDungeonId);
						goto IL_0102;
					}
					GenericPromptController.Instance.ShowPromptByCode("MapAreaIsLock");
				}
				else
				{
					DynamicMarkCreateInfo mark = MapModel.Instance.GetMark(navigate.MarkType, navigate.MarkId);
					if (mark != null)
					{
						val2 = MapUtil.GetTrackUiPositionByTrackTargetConfig(mark.TrackTarget, mark.InstanceDungeonId ?? mark.MapId);
						goto IL_0102;
					}
					GenericPromptController.Instance.ShowPromptByCode("MapAreaIsLock");
				}
				goto end_IL_000e;
				IL_0102:
				MarkItem markItem = worldMapView.Map?.GetMarkItem(navigate.MarkType, navigate.MarkId);
				bool bUseTween = navigate.FocusTween ?? true;
				Vector2D pos = Vector2D.Create((IVector2D)(object)val2);
				if (markItem == null)
				{
					worldMapView.WorldMapUiEntity?.MoveComponent.PushMapByUiPosition(val2, bUseTween);
				}
				else
				{
					worldMapView.WorldMapUiEntity?.MoveComponent.PushMap(markItem, bUseTween);
				}
				UniTask val3 = worldMapView.WorldMapUiEntity.Map.MapRangePanel.SetRangeComponentShow(pos, navigate.Width, navigate.Height);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowRangeByMarkItem_003Ed__141>(ref val, ref this);
					return;
				}
				goto IL_0201;
				IL_0201:
				val.GetResult();
				if (navigate.Tips != null)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId(navigate.Tips);
				}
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

	protected WorldMapUiEntity? WorldMapUiEntity;

	private BaseMap? Map;

	private UKuroWorldMapUIParams? UiParams;

	private IWorldMapViewOpenParams? ShowParams;

	private EWorldMapShowMode ShowMode;

	private MarkItem? SequenceMarkItem;

	private readonly PowerCurrencyItem PowerCurrencyItem = new PowerCurrencyItem();

	private readonly PowerCurrencyItem OverPowerCurrencyItem = new PowerCurrencyItem();

	private List<MarkItem>? ClickedItems = new List<MarkItem>();

	private readonly Vector2D ClickedPosition = new Vector2D();

	private LongPressButton ZoomInButton;

	private LongPressButton ZoomOutButton;

	private (double, MarkItem?) MinRangeAndItem = (0.0, null);

	private MarkItem? LastDarkTideHoverMark;

	private readonly HandleCursorButton CursorButton = new HandleCursorButton();

	private bool IsCursorHiddenByExtraUi;

	private readonly ExploreInfoItem ExploreInfoItem = new ExploreInfoItem();

	private readonly WorldMapPeriodicActivityItem WorldMapPeriodicActivityItem = new WorldMapPeriodicActivityItem();

	private readonly HonamiMarkSelectPanel HonamiMarkSelectPanel = new HonamiMarkSelectPanel();

	private UnderseaOverviewItem UnderseaOverviewItem;

	private UUIItem UnLockItem;

	private readonly Dictionary<UUIItem, LevelSequencePlayer> ClickItemLevelSequenceMap = new Dictionary<UUIItem, LevelSequencePlayer>();

	private MapLifeEventDispatcher LifeEventDispatcher;

	private GenericLayout<WorldMapSubMapItem, MultiMap> MultiMapFloorLayout;

	private readonly RegionalTerminalBarItem RegionalTerminalBar = new RegionalTerminalBarItem();

	private LevelSequencePlayer HudSequencer;

	private LevelSequencePlayer UnLockSequence;

	private int OpenFogId;

	private bool ShowFogEffectInstant;

	private bool IsNotNeedUnLockEffect;

	private int OpenParamMapId;

	private bool IsCloseThenOpenSecondaryUi;

	private bool IsWaitNoteAndRecommend;

	private WorldMapChangeGravityButtonItem WorldMapChangeGravityButtonItem;

	private WorldMapAberrantWeatherButtonItem? AberrantWeatherButtonItem;

	private const int MARKICON_HALFSIZE = 70;

	private const int MAX_INT32_NUMBER = int.MaxValue;

	private readonly string[] _psoCvars = new string[2] { "r.PSO.IgnoreCreationHints", "r.PSO.CompilationMode" };

	private readonly Dictionary<string, int> _cachedPsoCvarValues = new Dictionary<string, int>();

	private const int VIEW_PORT_BUFFER_REGION = 400;

	private readonly HashSet<EUiViewName> ExtraSecondaryUiViewMap = new HashSet<EUiViewName>
	{
		EUiViewName.PowerView,
		EUiViewName.ExploreProgressView,
		EUiViewName.MapExploreDetailView
	};

	public float MapScale => WorldMapModel.Instance.MapScale;

	private bool InEightMap()
	{
		return OpenParamMapId == 8;
	}

	protected override void OnRegisterComponent()
	{
		int num = 32;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISliderComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIText));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUISprite));
		num2++;
		span[num2] = (28, typeof(UUITexture));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUITexture));
		num2++;
		span[num2] = (31, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnCloseBtnClick));
		num++;
		span2[num] = (17, new Action(OnChangeMapBtnClick));
		num++;
		span2[num] = (6, new Action(OnMarkToggleBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__44))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitShowMode()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(CreatureModel.Instance.GetInstanceId());
		InstanceDungeon value = config.Value;
		ShowMode = (EWorldMapShowMode)value.MapShowMode;
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			ShowMode = EWorldMapShowMode.Base;
		}
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			ShowMode = EWorldMapShowMode.Recall;
		}
		PowerCurrencyItem.SetWorldMapSelfShow(ShowMode);
		OverPowerCurrencyItem.SetWorldMapSelfShow(ShowMode);
		WorldMapPeriodicActivityItem.SetWorldMapSelfShow(ShowMode);
		ExploreInfoItem.SetWorldMapSelfShow(ShowMode);
		RegionalTerminalBar.SetWorldMapSelfShow(ShowMode);
	}

	private void SetupParams()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (ShowParams != null)
		{
			if (!ShowParams.MapId.HasValue)
			{
				int? num = (ShowParams as IWorldMapAreaOpenParams)?.AreaId;
				if (num.HasValue && num.GetValueOrDefault() > 0)
				{
					Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(num.Value);
					int? num2;
					if (!areaInfo.HasValue)
					{
						num2 = null;
					}
					else
					{
						Area valueOrDefault = areaInfo.GetValueOrDefault();
						num2 = valueOrDefault.MapConfigId;
					}
					int? mapId = num2;
					if (mapId.HasValue && mapId.GetValueOrDefault() > 0)
					{
						ShowParams.MapId = mapId;
					}
				}
			}
			int? markId = ShowParams.MarkId;
			if (markId.HasValue && markId.GetValueOrDefault() != 0 && !ShowParams.MapId.HasValue)
			{
				int? markId2 = ShowParams.MarkId;
				EMarkType markType = ShowParams.MarkType;
				int markMapConfigId = MapModel.Instance.GetMarkMapConfigId(markId2.Value, markType);
				ShowParams.MapId = markMapConfigId;
			}
			if (!ShowParams.MapId.HasValue)
			{
				ShowParams.MapId = MapModel.Instance.CurrentWorldMapConfigId;
			}
			OpenParamMapId = ShowParams.MapId.GetValueOrDefault();
		}
		else
		{
			OpenParamMapId = MapModel.Instance.CurrentWorldMapConfigId;
		}
		if (OpenParamMapId == 0 || !WorldMapConfig.Instance.IsMapInWorld(OpenParamMapId))
		{
			InstanceIdToMapId();
		}
		WorldMapModel.Instance.WorldMapId = OpenParamMapId;
		int navigateAreaId = ((ShowParams != null) ? ResolveNavigateAreaId((ShowParams as IWorldMapAreaOpenParams)?.AreaId, ShowParams.MarkId, ShowParams.MarkType) : 0);
		WarnIfAreaConflict(ShowParams);
		WorldMapModel.Instance.InitScaleTier(null, navigateAreaId);
		WorldMapModel.Instance.ResetMapScale();
	}

	private static int GetNavigateAreaId(int? markId, EMarkType markType)
	{
		if (!markId.HasValue || markId.GetValueOrDefault() == 0)
		{
			return 0;
		}
		return MapModel.Instance.GetWorldMapMarkAreaId(markId.Value, markType);
	}

	private static int ResolveNavigateAreaId(int? explicitAreaId, int? markId, EMarkType markType)
	{
		if (explicitAreaId.HasValue && explicitAreaId.GetValueOrDefault() > 0)
		{
			return explicitAreaId.Value;
		}
		return GetNavigateAreaId(markId, markType);
	}

	private static void WarnIfAreaConflict(IWorldMapViewOpenParams? openParams)
	{
		if (!(openParams is IWorldMapAreaOpenParams { AreaId: var areaId }) || !areaId.HasValue || areaId.GetValueOrDefault() <= 0)
		{
			return;
		}
		int? markId = openParams.MarkId;
		if (markId.HasValue && markId.GetValueOrDefault() > 0)
		{
			int navigateAreaId = GetNavigateAreaId(openParams.MarkId, openParams.MarkType);
			if (navigateAreaId != 0 && navigateAreaId != areaId.Value)
			{
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("AreaId", areaId.Value);
				buffer[1] = ("MarkAreaId", navigateAreaId);
				buffer[2] = ("MarkId", openParams.MarkId.GetValueOrDefault());
				MapLogger.WarnOnce("WorldMapAreaConflict", (ELogAuthor)124, "[地图系统]->显式区域与标记所属区域不一致，按显式区域决定档位，标记仅用于聚焦", buffer);
			}
		}
	}

	private void InstanceIdToMapId()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		MapModel instance = MapModel.Instance;
		AreaConfig instance2 = AreaConfig.Instance;
		int num = instance.GetDungeonWorldMapConfigId(CreatureModel.Instance.GetInstanceId());
		ILastBigSceneMiniMapInfo lastBigSceneMiniMapInfo = WorldMapModel.Instance.LastBigSceneMiniMapInfo;
		if (!WorldMapConfig.Instance.IsMapInWorld(num) && instance.LastHighLevelArea != 0)
		{
			int levelOneAreaId = instance2.GetLevelOneAreaId(instance.LastHighLevelArea.Value);
			Nullable areaInfo = instance2.GetAreaInfo(levelOneAreaId);
			int num2;
			if (!areaInfo.HasValue)
			{
				num2 = num;
			}
			else
			{
				Area valueOrDefault = areaInfo.GetValueOrDefault();
				num2 = valueOrDefault.MapConfigId;
			}
			num = num2;
		}
		OpenParamMapId = num;
		if (!WorldMapConfig.Instance.IsMapInWorld(num))
		{
			OpenParamMapId = 8;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("MapId:", OpenParamMapId);
			buffer[1] = ("lastBigSceneMiniMapInfo", lastBigSceneMiniMapInfo);
			MapLogger.Error((ELogAuthor)87, "[地图系统]->获取上一次大世界区域配置失败", buffer);
		}
	}

	[AsyncStateMachine(typeof(_003CLoadAllUiObjAsync_003Ed__51))]
	private UniTask<bool> LoadAllUiObjAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAllUiObjAsync_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAllUiObjAsync_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestInfrV2Info_003Ed__52))]
	private UniTask<bool> RequestInfrV2Info()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestInfrV2Info_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestInfrV2Info_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMapUiObj_003Ed__53))]
	private UniTask CreateMapUiObj()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMapUiObj_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMapUiObj_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCurrencyItemUiObj_003Ed__54))]
	private UniTask CreateCurrencyItemUiObj()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCurrencyItemUiObj_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCurrencyItemUiObj_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreatePowerCurrencyItemUiObj_003Ed__55))]
	private UniTask CreatePowerCurrencyItemUiObj()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePowerCurrencyItemUiObj_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePowerCurrencyItemUiObj_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCursorItemUiObj_003Ed__56))]
	private UniTask CreateCursorItemUiObj()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCursorItemUiObj_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCursorItemUiObj_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateExploreItemUiObj_003Ed__57))]
	private UniTask CreateExploreItemUiObj()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateExploreItemUiObj_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateExploreItemUiObj_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateActivityListItemUiObj_003Ed__58))]
	private UniTask CreateActivityListItemUiObj()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateActivityListItemUiObj_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateActivityListItemUiObj_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateShowAreaOpenEffect_003Ed__59))]
	private UniTask CreateShowAreaOpenEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateShowAreaOpenEffect_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateShowAreaOpenEffect_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateUnderseaOverview_003Ed__60))]
	private UniTask CreateUnderseaOverview()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateUnderseaOverview_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateUnderseaOverview_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateChangeGravityButton_003Ed__61))]
	private UniTask CreateChangeGravityButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateChangeGravityButton_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateChangeGravityButton_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateWeatherSwitchButton_003Ed__62))]
	private UniTask CreateWeatherSwitchButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateWeatherSwitchButton_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateWeatherSwitchButton_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateZoomButtonUiObj()
	{
		ZoomInButton = new LongPressButton(GetButton(2), OnZoomOut);
		ZoomOutButton = new LongPressButton(GetButton(3), OnZoomIn);
	}

	private void CreateMultiMapFloorLayout()
	{
		MultiMapFloorLayout = new GenericLayout<WorldMapSubMapItem, MultiMap>((UUILayoutBase)(object)GetVerticalLayout(15), () => new WorldMapSubMapItem());
	}

	[AsyncStateMachine(typeof(_003CCreateHonamiMarkSelectPanel_003Ed__65))]
	private UniTask CreateHonamiMarkSelectPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateHonamiMarkSelectPanel_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateHonamiMarkSelectPanel_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateRegionalTerminalBar_003Ed__66))]
	private UniTask CreateRegionalTerminalBar()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRegionalTerminalBar_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRegionalTerminalBar_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<MarkItem>(EEventName.MarkMenuClickItem, OnMarkMenuClickItem);
		EventSystem.Instance.Add<EUiViewName>(EEventName.OpenViewBegined, OnOpenViewBegin);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add<Vector2D>(EEventName.WorldMapPointerDrag, OnPointerDrag);
		EventSystem.Instance.Add<float, EMapScaleSetType>(EEventName.WorldMapFingerExpandClose, IncreaseMapScale);
		EventSystem.Instance.Add<float, EMapScaleSetType>(EEventName.WorldMapWheelAxisInput, IncreaseMapScale);
		EventSystem.Instance.Add<float, EMapScaleSetType>(EEventName.WorldMapHandleTriggerAxisInput, IncreaseMapScale);
		EventSystem.Instance.Add<float, EMapScaleSetType>(EEventName.WorldMapZoomBtnInput, IncreaseMapScale);
		EventSystem.Instance.Add<ULGUIPointerEventData>(EEventName.WorldMapPointerUp, OnPointerUp);
		EventSystem.Instance.Add<bool>(EEventName.WorldMapSecondaryUiClosed, OnSecondaryUiClosed);
		EventSystem.Instance.Add(EEventName.WorldMapSecondaryUiOpened, (Action)OnSecondaryUiOpened);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		EventSystem.Instance.Add(EEventName.WorldMapFocusPlayer, (Action)OnWorldMapFocusPlayer);
		EventSystem.Instance.Add(EEventName.WorldMapShowTrackList, (Action)OnWorldMapShowTrackList);
		EventSystem.Instance.Add<ITrackMenuItemData>(EEventName.TrackMenuClickItem, OnTrackMenuClickItem);
		EventSystem.Instance.Add(EEventName.GetAreaProgress, (Action)UpdateAreaProgress);
		EventSystem.Instance.Add<EMarkType, int>(EEventName.OnWorldMapTrackMarkItem, OnWorldMapTrackMarkItem);
		EventSystem.Instance.Add<DynamicMarkCreateInfo>(EEventName.CreateMapMark, OnCreateMarkItem);
		EventSystem.Instance.Add<MarkItem>(EEventName.AddMapMark, OnAddMarkItem);
		EventSystem.Instance.Add<EMarkType, int>(EEventName.RemoveMapMark, OnRemoveMarkItem);
		EventSystem.Instance.Add(EEventName.BlackScreenFadeOnPlotToWorldMap, (Action)HandleUnLockEffect);
		EventSystem.Instance.Add<int, EMarkType, bool, bool, bool?>(EEventName.WorldMapFocalMarkItem, OnNavigateFocalMarkItem);
		EventSystem.Instance.Add<WorldMapChangeMapParams>(EEventName.ChangeWorldMap, OnChangeWorldMap);
		EventSystem.Instance.Add<bool>(EEventName.ToggleShowCustomMark, EventToggleShowCustomMark);
		EventSystem.Instance.Add<bool>(EEventName.ToggleShowCompletedPlayMark, EventToggleShowCompletedPlayMark);
		EventSystem.Instance.Add<NavigateMarkShowRange>(EEventName.NavigateMarkAndShowRange, EventNavigateMarkAndShowRange);
		EventSystem.Instance.Add<int, EExploreType?>(EEventName.OpenExploreAreaDetailViewFromMap, EventOpenExploreAreaDetailViewFromMap);
		EventSystem.Instance.Add<EWorldMapExtraUiPanelName, object>(EEventName.OpenExtraUiFromMap, EventOpenExtraUiFromMap);
		EventSystem.Instance.Add(EEventName.CloseAllExtraUiFromMap, (Action)EventCloseAllExtraUiFromMap);
		EventSystem.Instance.Add<int>(EEventName.MapOpenFogChange, OnMapOpenFogChange);
		EventSystem.Instance.Add(EEventName.WorldMapActivityListDataUpdate, (Action)OnWorldMapActivityListDataUpdate);
		EventSystem.Instance.Add<bool>(EEventName.SetWorldMapCursorButtonVisible, SetWorldMapCursorButtonVisible);
		EventSystem.Instance.Add(EEventName.OnAberrantWeatherInfoUpdated, (Action)OnAberrantWeatherInfoUpdated);
		EventSystem.Instance.Add(EEventName.WorldMapPositionChanged, (Action)RefreshWeatherSwitchBtnVisible);
		EventSystem.Instance.Add(EEventName.WorldMapAfterChangeMap, (Action)RefreshWeatherSwitchBtnVisible);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<MarkItem>(EEventName.MarkMenuClickItem, OnMarkMenuClickItem);
		EventSystem.Instance.Remove<EUiViewName>(EEventName.OpenViewBegined, OnOpenViewBegin);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Remove<Vector2D>(EEventName.WorldMapPointerDrag, OnPointerDrag);
		EventSystem.Instance.Remove<float, EMapScaleSetType>(EEventName.WorldMapFingerExpandClose, IncreaseMapScale);
		EventSystem.Instance.Remove<float, EMapScaleSetType>(EEventName.WorldMapWheelAxisInput, IncreaseMapScale);
		EventSystem.Instance.Remove<float, EMapScaleSetType>(EEventName.WorldMapHandleTriggerAxisInput, IncreaseMapScale);
		EventSystem.Instance.Remove<float, EMapScaleSetType>(EEventName.WorldMapZoomBtnInput, IncreaseMapScale);
		EventSystem.Instance.Remove<ULGUIPointerEventData>(EEventName.WorldMapPointerUp, OnPointerUp);
		EventSystem.Instance.Remove<bool>(EEventName.WorldMapSecondaryUiClosed, OnSecondaryUiClosed);
		EventSystem.Instance.Remove(EEventName.WorldMapSecondaryUiOpened, (Action)OnSecondaryUiOpened);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		EventSystem.Instance.Remove(EEventName.WorldMapFocusPlayer, (Action)OnWorldMapFocusPlayer);
		EventSystem.Instance.Remove(EEventName.WorldMapShowTrackList, (Action)OnWorldMapShowTrackList);
		EventSystem.Instance.Remove<ITrackMenuItemData>(EEventName.TrackMenuClickItem, OnTrackMenuClickItem);
		EventSystem.Instance.Remove(EEventName.GetAreaProgress, (Action)UpdateAreaProgress);
		EventSystem.Instance.Remove<EMarkType, int>(EEventName.OnWorldMapTrackMarkItem, OnWorldMapTrackMarkItem);
		EventSystem.Instance.Remove<DynamicMarkCreateInfo>(EEventName.CreateMapMark, OnCreateMarkItem);
		EventSystem.Instance.Remove<MarkItem>(EEventName.AddMapMark, OnAddMarkItem);
		EventSystem.Instance.Remove<EMarkType, int>(EEventName.RemoveMapMark, OnRemoveMarkItem);
		EventSystem.Instance.Remove(EEventName.BlackScreenFadeOnPlotToWorldMap, (Action)HandleUnLockEffect);
		EventSystem.Instance.Remove<int, EMarkType, bool, bool, bool?>(EEventName.WorldMapFocalMarkItem, OnNavigateFocalMarkItem);
		EventSystem.Instance.Remove<WorldMapChangeMapParams>(EEventName.ChangeWorldMap, OnChangeWorldMap);
		EventSystem.Instance.Remove<bool>(EEventName.ToggleShowCustomMark, EventToggleShowCustomMark);
		EventSystem.Instance.Remove<bool>(EEventName.ToggleShowCompletedPlayMark, EventToggleShowCompletedPlayMark);
		EventSystem.Instance.Remove<NavigateMarkShowRange>(EEventName.NavigateMarkAndShowRange, EventNavigateMarkAndShowRange);
		EventSystem.Instance.Remove<int, EExploreType?>(EEventName.OpenExploreAreaDetailViewFromMap, EventOpenExploreAreaDetailViewFromMap);
		EventSystem.Instance.Remove<EWorldMapExtraUiPanelName, object>(EEventName.OpenExtraUiFromMap, EventOpenExtraUiFromMap);
		EventSystem.Instance.Remove(EEventName.CloseAllExtraUiFromMap, (Action)EventCloseAllExtraUiFromMap);
		EventSystem.Instance.Remove<int>(EEventName.MapOpenFogChange, OnMapOpenFogChange);
		EventSystem.Instance.Remove(EEventName.WorldMapActivityListDataUpdate, (Action)OnWorldMapActivityListDataUpdate);
		EventSystem.Instance.Remove<bool>(EEventName.SetWorldMapCursorButtonVisible, SetWorldMapCursorButtonVisible);
		EventSystem.Instance.Remove(EEventName.OnAberrantWeatherInfoUpdated, (Action)OnAberrantWeatherInfoUpdated);
		EventSystem.Instance.Remove(EEventName.WorldMapPositionChanged, (Action)RefreshWeatherSwitchBtnVisible);
		EventSystem.Instance.Remove(EEventName.WorldMapAfterChangeMap, (Action)RefreshWeatherSwitchBtnVisible);
	}

	protected override void OnStart()
	{
		RegisterLogicComponents();
		CheckAndCleanInvalidCustomMarks();
		HudSequencer = new LevelSequencePlayer(GetItem(14));
		HudSequencer.BindSequenceCloseEvent(OnHudSequenceEnd);
		GetText(18).ShowTextNew("ChangeMapBtn_Text");
		ExploreInfoItem.SetInfo(WorldMapUiEntity, CloseSecondaryUi);
		ExploreInfoItem.UpdateBtnRedOrNew(isRed: false, isNew: false);
		((UUIItem)GetText(21)).SetUIActive(WorldMapModel.Instance.EnableDebug);
		RefreshAllItemShow();
	}

	private void RefreshAllItemShow()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		PowerCurrencyItem.RefreshWorldMapSelfShow(ShowMode);
		OverPowerCurrencyItem.RefreshWorldMapSelfShow(ShowMode);
		WorldMapPeriodicActivityItem.RefreshWorldMapSelfShow(ShowMode);
		ExploreInfoItem.RefreshWorldMapSelfShow(ShowMode);
		RegionalTerminalBar.RefreshWorldMapSelfShow(ShowMode);
		UUIItem val = ((ULGUIBehaviour)GetButton(17)).RootUIComp.Get();
		EWorldMapShowMode showMode = ShowMode;
		bool uIActive = ((showMode == EWorldMapShowMode.Default || showMode == EWorldMapShowMode.Recall) ? true : false);
		val.SetUIActive(uIActive);
		RefreshWeatherSwitchBtn();
	}

	protected override void OnBeforeShow()
	{
		InitSize();
		OverridePsoCvars();
		WorldMapUiEntity?.Init();
		WorldMapUiEntity.MultiFloorComponent.MultiMapFloorContainer = GetItem(16);
		ExploreInfoItem.SetMapNotesState(bIsShow: true);
		UpdateAreaProgress();
		UpdateGravityBtn();
		UpdateCustomizedThumbnail();
		RefreshWeatherSwitchBtn();
		if (OpenFogId > 0)
		{
			Map?.HandleFogAreaOpen(OpenFogId);
		}
		LifeEventDispatcher.OnWorldMapBeforeShow();
		WorldMapUiEntity.UpdateMarkItems();
		IWorldMapViewOpenParams showParams = ShowParams;
		if (showParams != null)
		{
			if (showParams.SkipToExtraUiName.HasValue)
			{
				OpenExtraUi(showParams.SkipToExtraUiName.Value, showParams.SkipToExtraUiParam);
			}
			if (showParams.SkipToAberrantWeatherPanel == true)
			{
				OnWeatherSwitchBtnClick();
			}
			int? markId = showParams.MarkId;
			if (markId.HasValue && markId.GetValueOrDefault() != 0)
			{
				MarkItem markItem = Map?.GetMarkItem(showParams.MarkType, showParams.MarkId.Value);
				if (markItem != null)
				{
					MapHelper.CheckAndShowCrossMapTips(showParams.MarkId.Value, showParams.MarkType, markItem.TrackAreaId, markItem.WorldPosition);
					WorldMapUiEntity.QuickNavigateComponent.NavigateTo(showParams.MarkId.Value, showParams.MarkType, showParams.IsNotFocal != true, showParams.IsNotFocusTween != true);
				}
			}
			if (showParams.FocusExplorePlayPoint != null)
			{
				int areaId = showParams.FocusExplorePlayPoint[0];
				int exploreType = showParams.FocusExplorePlayPoint[1];
				ExploreProgressModel.Instance.SetTrackExploreAreaItemData(areaId, exploreType);
				ExploreProgressModel.Instance.CheckTrackExploreAreaItemData();
			}
			if (ShowParams?.SkipToExploreAreaDetailView != null)
			{
				int areaId2 = ShowParams.SkipToExploreAreaDetailView[0];
				EExploreType value = (EExploreType)ShowParams.SkipToExploreAreaDetailView[1];
				OpenMapExploreAreaDetailView(areaId2, value);
			}
			IWorldMapViewOpenParams? showParams2 = ShowParams;
			if (showParams2 != null && showParams2.NeedRefreshMultiFloor == true)
			{
				WorldMapUiEntity.MultiFloorComponent.InitMultiMap();
			}
		}
		else
		{
			WorldMapUiEntity.MultiFloorComponent.InitMultiMap();
		}
		UpdateExtraSecondaryUiOpen();
		IsWaitNoteAndRecommend = WorldMapUiEntity.SecondaryUiComponent.IsSecondaryUiOpening;
		if (!IsWaitNoteAndRecommend)
		{
			ExploreInfoItem.UpdateNoteOrPlayProgress();
		}
		if (RegionalTerminalBar.IsAvailableShow())
		{
			RegionalTerminalBar.BeforeShow();
		}
	}

	private void InitSize()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		WorldMapUiEntity.PlayerComponent.PlayerRotation = 0f;
		float num = GetItem(8).GetWidth() / RootItem.GetWidth();
		float num2 = GetItem(8).GetHeight() / RootItem.GetHeight();
		Vector2D viewportSize = LGuiExtension.GetViewportSize();
		WorldMapUiEntity.MarkEdgeSize = new Vector2D(viewportSize.X / 2.0 * (double)num - 70.0, viewportSize.Y / 2.0 * (double)num2 - 70.0);
		WorldMapUiEntity.OutOfViewPortSize = Vector2D.Create((viewportSize.X / 2.0 + 400.0) * (double)num, (viewportSize.Y / 2.0 + 400.0) * (double)num2);
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__73))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__73 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__73>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		WorldMapUiEntity?.WorldMapExtraUiPanelComponent.NotifyOwnerViewAfterShow();
		EventSystem.Instance.Emit(EEventName.WorldMapViewOpened);
		ShowParams = null;
		LifeEventDispatcher.OnWorldMapAfterShow();
		WorldMapUiEntity.MultiFloorComponent.UpdateMultiMap();
		ExploreProgressModel.Instance.CheckTrackExploreAreaItemData();
		if (ShowFogEffectInstant)
		{
			HandleUnLockEffect();
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!IsWaitNoteAndRecommend)
		{
			ResumeMapAndRecommendSequence();
		}
	}

	[AsyncStateMachine(typeof(_003CResumeMapAndRecommendSequence_003Ed__76))]
	private UniTask ResumeMapAndRecommendSequence(float? waitTime = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CResumeMapAndRecommendSequence_003Ed__76 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.waitTime = waitTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResumeMapAndRecommendSequence_003Ed__76>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HandleUnLockEffect()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (OpenFogId > 0)
		{
			OpenFogId = 0;
			ShowFogEffectInstant = false;
			BaseMap? map = Map;
			Nullable val = ((map != null) ? new Nullable(map.SelfPlayerNode.GetLGUISpaceAbsolutePosition()) : ((Nullable)null));
			if (val.HasValue)
			{
				UUIItem unLockItem = UnLockItem;
				FVector value = val.Value;
				unLockItem.SetLGUISpaceAbsolutePosition(ref value);
			}
			UnLockItem.SetUIActive(!IsNotNeedUnLockEffect);
			UnLockSequence.PlayLevelSequenceByName("Start", blockClick: true);
			Map?.HandleMapTileDelegate();
		}
	}

	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return NotifyExtraUiHideSequenceAsync();
	}

	protected override UniTask OnPlayingHideSequenceAsync()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return NotifyExtraUiHideSequenceAsync();
	}

	private UniTask NotifyExtraUiHideSequenceAsync()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return WorldMapUiEntity?.WorldMapExtraUiPanelComponent.NotifyOwnerViewHideSequenceAsync() ?? UniTask.CompletedTask;
	}

	protected override UUIItem OnGetBlurRootItem()
	{
		return WorldMapUiEntity?.WorldMapExtraUiPanelComponent.CurrentPanel?.GetBlurRootItem() ?? base.OnGetBlurRootItem();
	}

	protected override void OnBeforeHide()
	{
		RestorePsoCvars();
		if (RegionalTerminalBar.IsAvailableShow())
		{
			RegionalTerminalBar.BeforeHide();
		}
		Map?.UnBindMapTileDelegate();
		ShowParams = null;
		WorldMapModel.Instance.SetNavigateBoxArea(0, 0);
	}

	private void OverridePsoCvars()
	{
		string[] psoCvars = _psoCvars;
		foreach (string text in psoCvars)
		{
			_cachedPsoCvarValues[text] = UKismetSystemLibrary.GetConsoleVariableIntValue(text);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, text + " 1", (APlayerController)null);
		}
	}

	private void RestorePsoCvars()
	{
		foreach (KeyValuePair<string, int> cachedPsoCvarValue in _cachedPsoCvarValues)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"{cachedPsoCvarValue.Key} {cachedPsoCvarValue.Value}", (APlayerController)null);
		}
		_cachedPsoCvarValues.Clear();
	}

	protected override void OnTick(float delta)
	{
		if (WorldMapUiEntity != null && WorldMapUiEntity?.Map != null)
		{
			WorldMapUiEntity.Tick(delta);
			RefreshWeatherSwitchBtnProgress();
			if (ClickedItems == null)
			{
				ClickedItems = new List<MarkItem>();
			}
			WorldMapUiEntity.InteractComponent.CheckTouch();
			WorldMapUiEntity.MoveComponent.TickMoveDirty();
			JoystickCheck();
		}
	}

	[Conditional("DEBUG")]
	private void DrawDebug()
	{
	}

	private void CalculateJoystickClickItems()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInGamepad())
		{
			return;
		}
		FVectorDouble val = ((USceneComponent)CursorButton.GetRootItem()).D_K2_GetComponentLocation();
		FTransformDouble val2 = ((USceneComponent)Map.MapRootItem).D_K2_GetComponentToWorld();
		FVectorDouble val3 = UKismetMathLibrary.D_InverseTransformLocation(ref val2, val);
		ClickedPosition.Set(val3.X, val3.Y);
		MinRangeAndItem.Item1 = 2147483647.0;
		ClickedItems = new List<MarkItem>();
		Dictionary<EMarkType, Dictionary<int, MarkItem>> dictionary = Map?.GetAllMarkItems();
		bool singleTest = dictionary.Count <= 1;
		foreach (Dictionary<int, MarkItem> value in dictionary.Values)
		{
			foreach (MarkItem value2 in value.Values)
			{
				if (value2.View == null)
				{
					continue;
				}
				(bool, double) tuple = InClickRangeByUiPosition(ClickedPosition, Vector2D.Create(value2.UiPosition.X, value2.UiPosition.Y), singleTest, true, WorldMapUiEntity.WorldMapExtraUiPanelComponent.GetCustomClickRange());
				bool item = tuple.Item1;
				double item2 = tuple.Item2;
				bool interactiveFlag = value2.GetInteractiveFlag();
				if (item & interactiveFlag)
				{
					if (MinRangeAndItem.Item1 > item2)
					{
						MinRangeAndItem.Item1 = item2;
						MinRangeAndItem.Item2 = value2;
					}
					ClickedItems.Add(value2);
				}
			}
		}
		CursorButton.SetSelected(isSet: false);
	}

	private void HandleJoystickMoving(bool forceExecute = false)
	{
		if ((Info.Instance.IsInGamepad() && WorldMapUiEntity.InteractComponent.IsJoystickMoving && !WorldMapUiEntity.MoveComponent.IsDragMoveDisabled) | forceExecute)
		{
			WorldMapUiEntity.MoveComponent.KillTweening();
			CalculateJoystickClickItems();
		}
	}

	private void HandleJoystickNoMoving()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInGamepad() || WorldMapUiEntity.InteractComponent.IsJoystickMoving || WorldMapUiEntity.InteractComponent.IsJoystickZoom)
		{
			return;
		}
		if (WorldMapUiEntity.InteractComponent.IsJoystickFocus)
		{
			if (WorldMapUiEntity.MoveComponent.IsTweeningMove)
			{
				return;
			}
			WorldMapUiEntity.InteractComponent.SetJoystickFocus(value: false);
			CalculateJoystickClickItems();
		}
		if (ClickedItems.Count > 0 && WorldMapUiEntity.ClickedItem == null)
		{
			CursorButton.SetSelected(isSet: true);
			WorldMapUiEntity.MoveComponent.SetMapPosition(MinRangeAndItem.Item2, bUseTween: true, EClampType.NotClamp, UiParams.TweenTypeEase, UiParams.GamePadTweenTime);
		}
	}

	private void JoystickCheck(bool forceExecute = false)
	{
		HandleJoystickMoving(forceExecute);
		HandleJoystickNoMoving();
	}

	protected override void OnBeforeDestroy()
	{
		CloseSecondaryUi();
		UnRegisterLogicComponents();
		ExploreInfoItem.DestroyMapNotes();
		ExploreInfoItem.DestroyMapPlayPoints();
		WorldMapController.Instance.ClearFocalMarkItem();
		ZoomInButton.OnDestroy();
		ZoomOutButton.OnDestroy();
		UnLockSequence?.Clear();
		HudSequencer?.Clear();
		ClickedItems = null;
		PowerCurrencyItem.Destroy();
		OverPowerCurrencyItem.Destroy();
		Map?.Destroy();
		CursorButton.Destroy();
		WorldMapModel.Instance.WorldMapAxisInteractValidation.Reset();
		WorldMapModel.Instance.WorldMapId = null;
		WorldMapModel.Instance.WorldMapCurrentMultiMapId = null;
		WorldMapModel.Instance.WorldExtraUiCount = 0;
		WorldMapModel.Instance.IsCanAutoPilotTrack = true;
		WorldMapModel.Instance.IsMapRangeVisible = true;
		WorldMapModel.Instance.IsMultiMapVisible = true;
		MapModel.Instance.ClearPendingAddTempMapMarkList();
		MapModel.Instance?.ClearExtraUiMarkType(EMapType.WorldMap);
		MapModel.Instance?.ClearExtraUiMarkId(EMapType.WorldMap);
		MapModel.Instance?.ClearExtraUiTileRange(EMapType.WorldMap);
		LevelPlayReportModel.Instance.ResetDetailRequestFlag();
		ExploreProgressModel.Instance.WorldMapViewClose();
		ExploreProgressModel.Instance.SaveToLocalShowNoteIdMap();
		EventSystem.Instance.Emit(EEventName.OnWorldMapClose);
	}

	[AsyncStateMachine(typeof(_003COnDestroyAsyncImplementImplement_003Ed__92))]
	protected override UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplementImplement_003Ed__92 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplementImplement_003Ed__92>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CChangeMapAsyncAfterFocalMark_003Ed__93))]
	private UniTask ChangeMapAsyncAfterFocalMark(WorldMapChangeMapParams changeMapParams)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeMapAsyncAfterFocalMark_003Ed__93 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.changeMapParams = changeMapParams;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeMapAsyncAfterFocalMark_003Ed__93>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CChangeMapAfterAsync_003Ed__94))]
	private UniTask ChangeMapAfterAsync(WorldMapChangeMapParams changeMapParams)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeMapAfterAsync_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.changeMapParams = changeMapParams;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeMapAfterAsync_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask ChangeWorldMapAsync(WorldMapChangeMapParams changeMapParams)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return ChangeMapAfterAsync(changeMapParams);
	}

	[AsyncStateMachine(typeof(_003CChangeMapAfterFocusPlayer_003Ed__96))]
	private UniTask ChangeMapAfterFocusPlayer()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeMapAfterFocusPlayer_003Ed__96 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeMapAfterFocusPlayer_003Ed__96>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RegisterLogicComponents()
	{
		WorldMapUiEntity = new WorldMapUiEntity();
		WorldMapUiEntity.OwnerView = this;
		WorldMapUiEntity.Map = Map;
		WorldMapUiEntity.UiParams = UiParams;
		WorldMapUiEntity.OpenParams = ShowParams;
		WorldMapUiEntity.MapId = OpenParamMapId;
		WorldMapUiEntity.RegisterComponents();
		WorldMapUiEntity.ScaleComponent.ScaleSlider = GetSlider(1);
		WorldMapScaleComponent scaleComponent = WorldMapUiEntity.ScaleComponent;
		scaleComponent.BoxPanel = GetItem(26);
		scaleComponent.BoxThresholdSprite = GetSprite(27);
		scaleComponent.BoxHandleTexture = GetTexture(28);
		scaleComponent.BoxSwitchButton = new ButtonItem(GetItem(29));
		scaleComponent.BoxSwitchButton.SetFunction((int _) =>
		{
			OnBoxSwitchBtnClick();
		});
		scaleComponent.BoxBarSequencer = new LevelSequencePlayer(GetItem(26));
		scaleComponent.SetHandleTextureFunction = (string path, UUITexture texture) =>
		{
			SetTextureByPath(path, texture);
		};
		WorldMapUiEntity.MultiFloorComponent.MultiMapFloorLayout = MultiMapFloorLayout;
		TWorldMapPlaySequenceFunction tWorldMapPlaySequenceFunction = [AsyncStateMachine(typeof(_003C_003CRegisterLogicComponents_003Eb__97_2_003Ed))] (string sequenceName, bool blockClick) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRegisterLogicComponents_003Eb__97_2_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.sequenceName = sequenceName;
			obj.blockClick = blockClick;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRegisterLogicComponents_003Eb__97_2_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		WorldMapUiEntity.MultiFloorComponent.WorldMapViewPlaySequenceFunction = tWorldMapPlaySequenceFunction;
		WorldMapUiEntity.WorldMapAlterMapComponent.WorldMapViewPlaySequenceFunction = tWorldMapPlaySequenceFunction;
		WorldMapUiEntity.BoxTransitionPlaySequenceFunction = tWorldMapPlaySequenceFunction;
		WorldMapUiEntity.BoxScreenCaptureTexture = GetTexture(30);
		WorldMapUiEntity.WorldMapAlterMapComponent.InverseTowerCtrlRoot = GetItem(20);
		WorldMapUiEntity.WorldMapAlterMapComponent.InverseTowerCtrlRoot.SetUIActive(false);
		WorldMapUiEntity.WorldMapExtraUiPanelComponent.OnExtraUiViewOpened = OnExtraUiViewOpened;
		WorldMapUiEntity.WorldMapExtraUiPanelComponent.OnExtraUiViewClosed = OnExtraUiViewClosed;
	}

	private void UnRegisterLogicComponents()
	{
		WorldMapUiEntity.Dispose();
		WorldMapUiEntity = null;
	}

	private void ShowPanel(MarkItem clickedItem, ECustomMarkPanelMode customPanelMode = ECustomMarkPanelMode.Modify)
	{
		if (Info.Instance.IsInGamepad())
		{
			WorldMapUiEntity.MoveComponent.PushMap(clickedItem, bUseTween: true, EClampType.NotClamp);
		}
		else
		{
			WorldMapUiEntity.MoveComponent.PushMap(clickedItem, bUseTween: true, EClampType.ClampToSafeArea);
		}
		WorldMapUiEntity.SecondaryUiComponent.ShowPanel(clickedItem, GetItem(25), (int)customPanelMode);
	}

	private void UpdateExtraSecondaryUiOpen()
	{
		bool extraSecondaryUiOpen = false;
		foreach (EUiViewName item in ExtraSecondaryUiViewMap)
		{
			if (UiManager.Instance.IsViewOpen(item))
			{
				extraSecondaryUiOpen = true;
				break;
			}
		}
		WorldMapUiEntity.SecondaryUiComponent.ExtraSecondaryUiOpen = extraSecondaryUiOpen;
	}

	private void OnOpenViewBegin(EUiViewName viewName)
	{
		if (ExtraSecondaryUiViewMap.Contains(viewName))
		{
			CloseSecondaryUi(null, playSequence: false);
			WorldMapUiEntity.SecondaryUiComponent.ExtraSecondaryUiOpen = true;
			OnSecondaryUiOpened();
		}
	}

	private void OnCloseView(EUiViewName viewName, int i)
	{
		if (ExtraSecondaryUiViewMap.Contains(viewName))
		{
			WorldMapUiEntity.SecondaryUiComponent.ExtraSecondaryUiOpen = false;
			if (!WorldMapUiEntity.SecondaryUiComponent.IsSecondaryUiOpening)
			{
				OnSecondaryUiClosed();
			}
		}
	}

	private void CloseSecondaryUi(Action? onClosed = null, bool playSequence = true)
	{
		if (WorldMapUiEntity?.ClickedItem != null && WorldMapUiEntity.ClickedItem.IsIgnoreScaleShow)
		{
			WorldMapUiEntity.ClickedItem.IsIgnoreScaleShow = false;
			WorldMapUiEntity.ClickedItem.SetSelected(value: false);
			WorldMapUiEntity.UpdateSingleMarkItem(WorldMapUiEntity.ClickedItem, forceViewUpdate: true);
		}
		if (WorldMapUiEntity.SecondaryUiComponent.ExtraSecondaryUiOpen)
		{
			foreach (EUiViewName item in ExtraSecondaryUiViewMap)
			{
				if (UiManager.Instance.IsViewOpen(item))
				{
					UiManager.Instance.CloseView(item);
				}
			}
		}
		if (!WorldMapUiEntity.SecondaryUiComponent.IsInternalSecondaryUiOpen())
		{
			onClosed?.Invoke();
			return;
		}
		WorldMapUiEntity.MultiFloorComponent.UpdateMultiMap();
		WorldMapUiEntity.SecondaryUiComponent.CloseUi(onClosed, playSequence);
	}

	private void OpenPowerView(int index)
	{
		CloseSecondaryUi(() =>
		{
			PowerController.Instance.OpenPowerView();
		});
	}

	private void OnSecondaryUiClosed(bool bIsForce = false)
	{
		Map?.SetClickRangeVisible(visible: false);
		if (WorldMapUiEntity.ClickedItem != null)
		{
			WorldMapUiEntity.ClickedItem.IsIgnoreScaleShow = false;
			WorldMapUiEntity.ClickedItem.SetSelected(value: false);
			WorldMapUiEntity.UpdateSingleMarkItem(WorldMapUiEntity.ClickedItem, forceViewUpdate: true);
			WorldMapUiEntity.ClickedItem = null;
		}
		RemoveUncommittedCustomMark();
		WorldMapUiEntity.UpdateMarkItems();
		ExploreInfoItem.SetMapNotesState(bIsShow: true);
		if (!WorldMapUiEntity.WorldMapExtraUiPanelComponent.ShowTopPanel() && (!IsCloseThenOpenSecondaryUi | bIsForce))
		{
			HudSequencer.StopCurrentSequence();
			GetItem(14).SetUIActive(true);
			EventSystem.Instance.Emit(EEventName.WorldMapPanelHudVisibleChanged, p1: true);
			HudSequencer.PlayLevelSequenceByName("Show");
		}
		JoystickCheck(Info.Instance.IsInGamepad());
		SetCursorActive(active: true);
		CheckWaitNoteAndRecommend();
	}

	private void CheckWaitNoteAndRecommend()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (IsWaitNoteAndRecommend && !WorldMapUiEntity.SecondaryUiComponent.IsSecondaryUiOpening)
		{
			int num = 500;
			IsWaitNoteAndRecommend = false;
			ExploreInfoItem.UpdateNoteOrPlayProgress();
			ResumeMapAndRecommendSequence(num);
		}
	}

	private void OnSecondaryUiOpened()
	{
		ExploreInfoItem.SetMapNotesState(bIsShow: false);
		if (!WorldMapUiEntity.WorldMapExtraUiPanelComponent.HideTopPanel())
		{
			UUIItem item = GetItem(14);
			if (!IsCloseThenOpenSecondaryUi || (item != null && item.IsUIActiveSelf()))
			{
				HudSequencer.StopCurrentSequence();
				HudSequencer.PlayLevelSequenceByName("Hide");
			}
			IsCloseThenOpenSecondaryUi = false;
		}
		CursorButton.SetCursorActive(value: false);
	}

	private void OnHudSequenceEnd(string param)
	{
		if (param == "Hide")
		{
			GetItem(14).SetUIActive(false);
			EventSystem.Instance.Emit(EEventName.WorldMapPanelHudVisibleChanged, p1: false);
		}
	}

	private void OnPointerDrag(Vector2D delta)
	{
		if (!WorldMapUiEntity.MoveComponent.IsDragMoveDisabled)
		{
			WorldMapUiEntity? worldMapUiEntity = WorldMapUiEntity;
			if (worldMapUiEntity == null || !worldMapUiEntity.WorldMapExtraUiPanelComponent.OnPointerDrag(delta))
			{
				CloseSecondaryUi();
			}
		}
	}

	private void OnPointerUp(ULGUIPointerEventData eventData)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		if ((int)eventData.mouseButtonType == 2)
		{
			return;
		}
		if (WorldMapUiEntity.WorldMapExtraUiPanelComponent.IsClickOnlyCloseSecondaryUi)
		{
			CloseSecondaryUi();
		}
		else
		{
			if (WorldMapUiEntity.SecondaryUiComponent.ExtraSecondaryUiOpen)
			{
				return;
			}
			FVector localPointInPlane = eventData.GetLocalPointInPlane();
			Vector2D clickedPosition = Vector2D.Create((double)localPointInPlane.X, (double)localPointInPlane.Y);
			if (WorldMapUiEntity.IsInPlayerMap && WorldMapUiEntity.PlayerComponent.PlayerOutOfBound && InClickRange(clickedPosition, Map?.SelfPlayerNode, singleTest: true).Item1)
			{
				MapFocusPlayer();
				return;
			}
			List<MarkItem> clickedItems = new List<MarkItem>();
			Vector clickPosition = Vector.Create((double)localPointInPlane.X, (double)localPointInPlane.Y, (double)localPointInPlane.Z);
			int? customClickRange = WorldMapUiEntity.WorldMapExtraUiPanelComponent.GetCustomClickRange();
			int cellRadius = 1;
			if (customClickRange.HasValue)
			{
				float num = Math.Max(Math.Max(50f, UiParams.MarkMenuRectSize), customClickRange.Value);
				cellRadius = Math.Max(1, (int)Math.Ceiling(num / (MapScale * 50f)));
			}
			List<MarkItem> list = Map?.GetMarkItemsByClickPosition(clickPosition, cellRadius);
			List<UniTask<(MarkItem, UUIItem)>> list2 = new List<UniTask<(MarkItem, UUIItem)>>();
			List<UniTask<(MarkItem, UUIItem)>> list3 = new List<UniTask<(MarkItem, UUIItem)>>();
			foreach (MarkItem item in list)
			{
				if (item.View != null && item.GetInteractiveFlag() && !item.IsOutOfBound)
				{
					list2.Add(getMarkTupleFunc(item));
				}
			}
			bool singleClickTest = list2.Count <= 1;
			UniTask val = UniTaskExtensions.ContinueWith<(MarkItem, UUIItem)[]>(UniTask.WhenAll<(MarkItem, UUIItem)>((IEnumerable<UniTask<(MarkItem, UUIItem)>>)list2), (Action<(MarkItem, UUIItem)[]>)(((MarkItem, UUIItem)[] markTupleItemList) =>
			{
				for (int i = 0; i < markTupleItemList.Length; i++)
				{
					(MarkItem, UUIItem) tuple = markTupleItemList[i];
					if (InClickRange(clickedPosition, tuple.Item2, singleClickTest, WorldMapUiEntity.WorldMapExtraUiPanelComponent.GetCustomClickRange()).Item1)
					{
						clickedItems.Add(tuple.Item1);
					}
				}
			}));
			foreach (Dictionary<int, MarkItem> item2 in Map?.GetAllMarkItems().Values)
			{
				foreach (MarkItem value in item2.Values)
				{
					if (value.View != null && value.IsOutOfBound)
					{
						list3.Add(getMarkTupleFunc(value));
					}
				}
			}
			singleClickTest = list3.Count <= 1;
			UniTask val2 = UniTaskExtensions.ContinueWith<(MarkItem, UUIItem)[]>(UniTask.WhenAll<(MarkItem, UUIItem)>((IEnumerable<UniTask<(MarkItem, UUIItem)>>)list3), (Action<(MarkItem, UUIItem)[]>)(((MarkItem, UUIItem)[] markTupleItemList) =>
			{
				for (int i = 0; i < markTupleItemList.Length; i++)
				{
					(MarkItem, UUIItem) tuple = markTupleItemList[i];
					if (InClickRange(clickedPosition, tuple.Item2, singleClickTest, WorldMapUiEntity.WorldMapExtraUiPanelComponent.GetCustomClickRange()).Item1)
					{
						clickedItems.Add(tuple.Item1);
					}
				}
			}));
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(UniTask.WhenAll(new UniTask[2] { val2, val }), (Action)(() =>
			{
				bool flag = false;
				foreach (MarkItem item3 in clickedItems)
				{
					if (item3.IsOutOfBound)
					{
						flag = true;
						break;
					}
				}
				List<MarkItem> list4;
				if (flag)
				{
					list4 = new List<MarkItem>();
					foreach (MarkItem item4 in clickedItems)
					{
						if (item4.IsOutOfBound)
						{
							list4.Add(item4);
						}
					}
				}
				else
				{
					list4 = clickedItems;
				}
				if (list4.Count == 0)
				{
					ClickEmpty(clickedPosition);
				}
				else if (list4.Count == 1)
				{
					ClickSingleMark(list4[0]);
				}
				else if (list4.Count > 1)
				{
					ClickMarks(list4, clickedPosition);
				}
			})));
		}
		[AsyncStateMachine(typeof(_003C_003COnPointerUp_003Eg__getMarkTupleFunc_007C113_0_003Ed))]
		static UniTask<(MarkItem, UUIItem)> getMarkTupleFunc(MarkItem markItem)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnPointerUp_003Eg__getMarkTupleFunc_007C113_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(MarkItem, UUIItem)>.Create();
			obj.markItem = markItem;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnPointerUp_003Eg__getMarkTupleFunc_007C113_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private (bool, double) InClickRange(Vector2D clickedPosition, UUIItem? item, bool singleTest, int? customClickRange = null)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return InClickRangeByUiPosition(clickedPosition, Vector2D.Create((IVector2D)(object)((item != null) ? new Nullable(item.GetAnchorOffset()) : ((Nullable)null))), singleTest, null, customClickRange);
	}

	private (bool, double) InClickRangeByUiPosition(Vector2D clickedPosition, Vector2D targetPosition, bool singleTest, bool? isJoystick = null, int? customClickRange = null)
	{
		double num = Vector2D.Distance(clickedPosition, targetPosition);
		double num2 = (singleTest ? (customClickRange ?? 50) : UiParams.MarkMenuRectSize);
		if (isJoystick == true)
		{
			num2 *= (double)WorldMapModel.Instance.JoystickClickMultiplier;
		}
		return (num * (double)MapScale <= num2, num);
	}

	private void ClickEmpty(Vector2D clickedPosition)
	{
		WorldMapUiEntity? worldMapUiEntity = WorldMapUiEntity;
		if (worldMapUiEntity != null && worldMapUiEntity.MoveComponent.IsTweeningMove)
		{
			WorldMapUiEntity.MoveComponent.KillTweening();
		}
		WorldMapUiEntity? worldMapUiEntity2 = WorldMapUiEntity;
		if (worldMapUiEntity2 != null && worldMapUiEntity2.WorldMapExtraUiPanelComponent.ClickEmpty(clickedPosition))
		{
			return;
		}
		WorldMapModel instance = WorldMapModel.Instance;
		if (instance.CurrentFocalMarkId.HasValue && instance.CurrentFocalMarkId != 0 && instance.CurrentFocalMarkType.HasValue)
		{
			Map?.SetMarkUnFocal(instance.CurrentFocalMarkType.Value, instance.CurrentFocalMarkId.Value);
		}
		WorldMapController.Instance.ClearFocalMarkItem();
		if (WorldMapUiEntity.SecondaryUiComponent.IsSecondaryUiOpening)
		{
			IsCloseThenOpenSecondaryUi = false;
			WorldMapUiEntity.UpdateMarkItems();
			CloseSecondaryUi();
		}
		else if (MapModel.Instance.GetMarkCountByType(EMarkType.Custom) == instance.CustomMarkSize)
		{
			ScrollingTipsController.Instance.ShowTipsById("WorldMapTagFull");
		}
		else if (instance.CustomMarksIsShow && !instance.EnableInstanceDungeonFilterMark && !instance.IsCustomMarkDisabled && ShowMode != EWorldMapShowMode.Base && ShowMode != EWorldMapShowMode.Recall)
		{
			WorldMapUiEntity.ClickedItem = CreateNewCustomMarkItem(clickedPosition);
			if (WorldMapUiEntity.ClickedItem != null)
			{
				WorldMapUiEntity.ClickedItem.IsIgnoreScaleShow = true;
				WorldMapUiEntity.ClickedItem.IsCanShowView = true;
				ShowPanel(WorldMapUiEntity.ClickedItem, ECustomMarkPanelMode.Create);
			}
			AudioSystem.Instance.PostEvent("play_ui_ia_spl_map_click_com");
		}
	}

	private void RemoveUncommittedCustomMark()
	{
		Dictionary<int, MarkItem> markItemsByType = Map.GetMarkItemsByType(EMarkType.Custom);
		if (markItemsByType == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (MarkItem value in markItemsByType.Values)
		{
			if (value is CustomMarkItem { IsNewCustomMarkItem: not false })
			{
				list.Add(value.MarkId);
			}
		}
		foreach (int item in list)
		{
			EventSystem.Instance.Emit(EEventName.RemoveMapMark, EMarkType.Custom, item);
		}
	}

	private CustomMarkItem CreateNewCustomMarkItem(Vector2D position)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		double x = position.X;
		double y = position.Y;
		Nullable newCustomMarkPosition = MapController.Instance.GetNewCustomMarkPosition(x, 0.0 - y);
		DynamicMarkCreateInfo dynamicMarkCreateInfo = new DynamicMarkCreateInfo(new DynamicMarkCreateParams
		{
			MarkId = 1,
			TrackTarget = (newCustomMarkPosition.Value.IsT1 ? ((TTrackTarget)newCustomMarkPosition.Value.AsT1) : ((TTrackTarget)newCustomMarkPosition.Value.AsT2)),
			MarkConfigId = 1,
			MarkType = EMarkType.Custom,
			MapAndDungeonInfo = new MapAndDungeonInfo
			{
				MapConfigId = OpenParamMapId
			}
		});
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("position", position);
		buffer[1] = ("info", dynamicMarkCreateInfo);
		instance.Info((ELogModule)59, (ELogAuthor)87, "[CustomMarkItem Debug]WorldMapView.CreateNewCustomMarkItem->", (ReadOnlySpan<(string, object)>)buffer);
		CustomMarkItem customMarkItem = Map?.CreateCustomMark(dynamicMarkCreateInfo);
		if (customMarkItem != null)
		{
			customMarkItem.SetIsNew(isNew: true);
			return customMarkItem;
		}
		return customMarkItem;
	}

	private void OnMarkMenuClickItem(MarkItem clickedItem)
	{
		ClickSingleMark(clickedItem);
	}

	private MarkItem? FindDarkTideHitMark(Vector2D clickedPosition, IReadOnlyList<MarkItem> inGridMapItems)
	{
		MarkItem result = null;
		double num = double.MaxValue;
		foreach (MarkItem inGridMapItem in inGridMapItems)
		{
			if ((inGridMapItem.MarkType == EMarkType.DarkTidePing || inGridMapItem.MarkType == EMarkType.DarkTideBuilding) && inGridMapItem.View != null)
			{
				var (flag, num2) = InClickRangeByUiPosition(clickedPosition, Vector2D.Create((IVector2D)(object)inGridMapItem.GetUiPosition()), singleTest: true);
				if (flag && num2 < num)
				{
					num = num2;
					result = inGridMapItem;
				}
			}
		}
		return result;
	}

	private void ClickSingleMark(MarkItem clickedItem, bool? forceShow = null)
	{
		WorldMapExtraUiPanel worldMapExtraUiPanel = WorldMapUiEntity?.WorldMapExtraUiPanelComponent.CurrentPanel;
		if (worldMapExtraUiPanel == null || worldMapExtraUiPanel.CanClickMarkToFocus(clickedItem))
		{
			WorldMapUiEntity.QuickNavigateComponent.NavigateTo(clickedItem.MarkId, clickedItem.MarkType, focal: true);
		}
	}

	private void ClickSingleMarkImp(MarkItem clickedItem, bool? forceShow = null)
	{
		if (WorldMapUiEntity.ClickedItem != null && WorldMapUiEntity.ClickedItem.MarkId == clickedItem.MarkId)
		{
			return;
		}
		WorldMapModel instance = WorldMapModel.Instance;
		if (instance.CurrentFocalMarkId != 0 && instance.CurrentFocalMarkType.HasValue)
		{
			Map?.SetMarkUnFocal(instance.CurrentFocalMarkType.Value, instance.CurrentFocalMarkId.Value);
		}
		Map?.SetMarkFocal(clickedItem.MarkType, clickedItem.MarkId);
		instance.CurrentFocalMarkType = clickedItem.MarkType;
		instance.CurrentFocalMarkId = clickedItem.MarkId;
		_ = instance.EnableDebug;
		WorldMapUiEntity? worldMapUiEntity = WorldMapUiEntity;
		if (worldMapUiEntity != null && worldMapUiEntity.WorldMapExtraUiPanelComponent.ClickSingleMark(clickedItem))
		{
			return;
		}
		bool playSequence = true;
		if (WorldMapUiEntity.SecondaryUiComponent.IsInternalSecondaryUiOpen())
		{
			if (!clickedItem.IsOutOfBound || forceShow == true)
			{
				IsCloseThenOpenSecondaryUi = true;
			}
			else
			{
				IsCloseThenOpenSecondaryUi = false;
			}
			playSequence = false;
		}
		CloseSecondaryUi(() =>
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			if (clickedItem.IsOutOfBound)
			{
				WorldMapUiEntity.MoveComponent.SetMapPosition(clickedItem, bUseTween: true, EClampType.ClampToSafeArea, null, null, sendEvent: true, disableDrag: true);
				if (forceShow != true)
				{
					return;
				}
			}
			if (SequenceMarkItem != null && !SequenceMarkItem.IsDestroy)
			{
				UniTaskExtensions.ContinueWith<UUIItem>(SequenceMarkItem.GetRootItemAsync(), (Action<UUIItem>)((UUIItem rootItem) =>
				{
					if (rootItem != null)
					{
						GetItemLevelSequenceItem(rootItem).StopSequenceByKey("Dianji");
					}
				}));
			}
			SequenceMarkItem = clickedItem;
			WorldMapUiEntity.ClickedItem = clickedItem;
			WorldMapUiEntity.ClickedItem?.SetSelected(value: true);
			WorldMapUiEntity.UpdateSingleMarkItem(clickedItem, forceViewUpdate: true);
			if (WorldMapUiEntity?.ClickedItem != null && WorldMapUiEntity.ClickedItem.IsMultiMap())
			{
				int multiMapId = WorldMapUiEntity.ClickedItem.GetMultiMapId();
				Nullable subMapConfigById = MapConfig.Instance.GetSubMapConfigById(multiMapId);
				if (subMapConfigById.HasValue)
				{
					MultiMap value = subMapConfigById.Value;
					int num;
					if (value.AreaLength <= 0 || WorldMapUiEntity.Map == null)
					{
						num = WorldMapUiEntity.Map.GetWorldMapCenterAreaId();
					}
					else
					{
						value = subMapConfigById.Value;
						num = value.Area(0);
					}
					int areaId = num;
					value = subMapConfigById.Value;
					int groupId = value.GroupId;
					value = subMapConfigById.Value;
					int floor = value.Floor;
					WorldMapUiEntity.MultiFloorComponent.SelectMultiMapFloor(areaId, groupId, floor);
				}
			}
			else
			{
				WorldMapUiEntity.MultiFloorComponent.DeSelectMultiMapFloor();
			}
			ShowPanel(clickedItem);
		}, playSequence);
	}

	private LevelSequencePlayer GetItemLevelSequenceItem(UUIItem item)
	{
		ClickItemLevelSequenceMap.TryGetValue(item, out LevelSequencePlayer value);
		LevelSequencePlayer levelSequencePlayer = value;
		if (levelSequencePlayer == null)
		{
			levelSequencePlayer = new LevelSequencePlayer(item);
			ClickItemLevelSequenceMap[item] = levelSequencePlayer;
		}
		return levelSequencePlayer;
	}

	[AsyncStateMachine(typeof(_003COnCloseSecondaryUiByClickOtherMarkCall_003Ed__124))]
	private UniTask OnCloseSecondaryUiByClickOtherMarkCall(List<MarkItem> clickedItems, Vector2D clickedPosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COnCloseSecondaryUiByClickOtherMarkCall_003Ed__124 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.clickedItems = clickedItems;
		obj.clickedPosition = clickedPosition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCloseSecondaryUiByClickOtherMarkCall_003Ed__124>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClickMarks(List<MarkItem> clickedItems, Vector2D clickedPosition)
	{
		if (!WorldMapUiEntity.WorldMapExtraUiPanelComponent.ClickMarks(clickedItems, clickedPosition))
		{
			if (WorldMapUiEntity.SecondaryUiComponent.IsSecondaryUiOpening)
			{
				IsCloseThenOpenSecondaryUi = true;
			}
			CloseSecondaryUi(() =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				OnCloseSecondaryUiByClickOtherMarkCall(clickedItems, clickedPosition);
				AudioSystem.Instance.PostEvent("play_ui_ia_spl_map_click_com");
			});
			if (WorldMapModel.Instance.CurrentFocalMarkId != 0 && WorldMapModel.Instance.CurrentFocalMarkType.HasValue)
			{
				Map?.SetMarkUnFocal(WorldMapModel.Instance.CurrentFocalMarkType.Value, WorldMapModel.Instance.CurrentFocalMarkId.Value);
			}
			WorldMapController.Instance.ClearFocalMarkItem();
		}
	}

	private void OnCreateMarkItem(DynamicMarkCreateInfo info)
	{
		MarkItem markItem = Map?.GetMarkItem(info.MarkType, info.MarkId.Value);
		if (markItem != null && markItem.MarkType == EMarkType.Custom)
		{
			markItem.IsIgnoreScaleShow = true;
		}
	}

	private void OnAddMarkItem(MarkItem markItem)
	{
		if (!markItem.IsInConsistentDistrict())
		{
			WorldMapUiEntity?.UpdateSingleMarkItem(markItem);
		}
	}

	private void OnRemoveMarkItem(EMarkType markType, int markId)
	{
		MarkItem markItem = Map?.GetMarkItem(markType, markId);
		if (markItem != null)
		{
			WorldMapUiEntity?.UpdateSingleMarkItem(markItem, forceViewUpdate: true);
		}
		WorldMapUiEntity? worldMapUiEntity = WorldMapUiEntity;
		if (worldMapUiEntity != null && worldMapUiEntity.ClickedItem?.MarkType == markType)
		{
			MarkItem? clickedItem = WorldMapUiEntity.ClickedItem;
			if (clickedItem != null && clickedItem.MarkId == markId)
			{
				WorldMapUiEntity.ClickedItem.IsIgnoreScaleShow = false;
				WorldMapUiEntity.ClickedItem = null;
			}
		}
	}

	private void OnWorldMapTrackMarkItem(EMarkType markType, int markId)
	{
		WorldMapUiEntity?.QuickNavigateComponent.NavigateTo(markId, markType, focal: true);
	}

	private void OnNavigateFocalMarkItem(int markId, EMarkType markType, bool focal, bool focusTween, bool? needTempShow = null)
	{
		NavigateToMarkInternal(markId, markType, focal, focusTween, needTempShow, null);
	}

	private void NavigateToMarkInternal(int markId, EMarkType markType, bool focal, bool focusTween, bool? needTempShow, int? areaIdOverride)
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		if (needTempShow == true && Map?.GetMarkItem(markType, markId) == null)
		{
			MapModel.Instance.CreateTempMapMark(markId);
		}
		MarkItem markItem = Map?.GetMarkItem(markType, markId);
		if (markItem == null)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("地图标记类型:", markType);
			buffer[1] = ("地图标记Id", markId);
			MapLogger.Warn((ELogAuthor)87, "聚焦了不存在的标记", buffer);
			return;
		}
		WorldMapModel instance = WorldMapModel.Instance;
		int areaId = markItem.GetWorldMapAreaId();
		if (areaIdOverride.HasValue && areaIdOverride.GetValueOrDefault() > 0 && WorldMapModel.GetAreaScaleTier(areaIdOverride.Value).HasValue)
		{
			areaId = areaIdOverride.Value;
		}
		EWorldMapScaleTier? areaScaleTier = WorldMapModel.GetAreaScaleTier(areaId);
		bool flag = instance.CurrentWorldMapConfigId == 912 && areaScaleTier == EWorldMapScaleTier.Other && !instance.IsAreaInDisplay(instance.CurrentWorldMapConfigId, areaId);
		if (areaScaleTier.HasValue && ((areaScaleTier != instance.ScaleTier) | flag))
		{
			NavigateAcrossTierAsync(areaScaleTier.Value, areaId, markItem, markId, focal);
			return;
		}
		WorldMapUiEntity?.MoveComponent.PushMap(markItem, focusTween);
		if (focal && markItem.MarkType != EMarkType.AreaMark)
		{
			FocalMarkItem(markItem.MarkType, markId);
		}
	}

	[AsyncStateMachine(typeof(_003CNavigateAcrossTierAsync_003Ed__132))]
	private UniTask NavigateAcrossTierAsync(EWorldMapScaleTier tier, int areaId, MarkItem markItem, int markId, bool focal)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CNavigateAcrossTierAsync_003Ed__132 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tier = tier;
		obj.areaId = areaId;
		obj.markItem = markItem;
		obj.markId = markId;
		obj.focal = focal;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNavigateAcrossTierAsync_003Ed__132>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnChangeWorldMap(WorldMapChangeMapParams changeMapParams)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ChangeMapAsyncAfterFocalMark(changeMapParams);
	}

	private void EventToggleShowCustomMark(bool isShow)
	{
		WorldMapUiEntity?.UpdateMarkItems();
	}

	private void EventToggleShowCompletedPlayMark(bool isShow)
	{
		WorldMapUiEntity?.UpdateMarkItems();
	}

	private void EventNavigateMarkAndShowRange(NavigateMarkShowRange navigate)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		WorldMapChangeMapDiffParams worldMapChangeMapDiffParams = WorldMapUiEntity?.QuickNavigateComponent.GetNavigateMarkIsNeedChangeMap(navigate.MarkId, navigate.MarkType);
		if (worldMapChangeMapDiffParams != null && (worldMapChangeMapDiffParams.MapId.HasValue || worldMapChangeMapDiffParams.Gravity.HasValue))
		{
			ChangeMapAsyncAfterFocalMarkAndShowRange(worldMapChangeMapDiffParams.MapId.Value, navigate, worldMapChangeMapDiffParams.Gravity ?? EMapGravityDirection.Down);
			return;
		}
		OnNavigateFocalMarkItem(navigate.MarkId, navigate.MarkType, focal: false, navigate.FocusTween ?? true);
		ShowRangeByMarkItem(navigate);
	}

	private void EventOpenExploreAreaDetailViewFromMap(int areaId, EExploreType? exploreType = null)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (UiManager.Instance.IsViewShow(EUiViewName.MapExploreDetailView))
		{
			return;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.MapExploreDetailView))
		{
			UniTaskExtensions.ContinueWith<bool>(UiManager.Instance.CloseViewAsync(EUiViewName.MapExploreDetailView), (Action<bool>)((bool _) =>
			{
				OpenMapExploreAreaDetailView(areaId, exploreType);
			}));
		}
		else
		{
			OpenMapExploreAreaDetailView(areaId, exploreType);
		}
	}

	private void OnWorldMapActivityListDataUpdate()
	{
		WorldMapPeriodicActivityItem.Refresh(InEightMap());
	}

	public void OpenMapExploreAreaDetailView(int areaId, EExploreType? exploreType = null)
	{
		UiManager.Instance.OpenView(EUiViewName.MapExploreDetailView, new MapExploreDetailViewParams
		{
			AreaId = areaId,
			ExploreType = exploreType
		}, (bool success, int viewId) =>
		{
			if (success)
			{
				UiModel.Instance.NormalStack.Peek().AddChildViewById(viewId);
			}
		});
	}

	[AsyncStateMachine(typeof(_003CChangeMapAsyncAfterFocalMarkAndShowRange_003Ed__140))]
	private UniTask ChangeMapAsyncAfterFocalMarkAndShowRange(int mapId, NavigateMarkShowRange navigate, EMapGravityDirection? gravity = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeMapAsyncAfterFocalMarkAndShowRange_003Ed__140 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mapId = mapId;
		obj.navigate = navigate;
		obj.gravity = gravity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeMapAsyncAfterFocalMarkAndShowRange_003Ed__140>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowRangeByMarkItem_003Ed__141))]
	private UniTask ShowRangeByMarkItem(NavigateMarkShowRange navigate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowRangeByMarkItem_003Ed__141 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.navigate = navigate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowRangeByMarkItem_003Ed__141>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FocalMarkItem(EMarkType markType, int markId)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		MarkItem markItem = Map?.GetMarkItem(markType, markId);
		if (markItem == null)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("地图标记类型:", markType);
			buffer[1] = ("地图标记Id", markId);
			MapLogger.Error((ELogAuthor)87, "申请了不存在的地图标记", buffer);
			return;
		}
		if (markItem.GetIsStrictConfigMark())
		{
			ConfigMarkItem configMarkItem = markItem as ConfigMarkItem;
			MapMark value;
			if (!configMarkItem.IsFogUnlock)
			{
				value = configMarkItem.MarkConfig.Value;
				int fogHide = value.FogHide;
				Nullable mapFogConfig = WorldMapConfig.Instance.GetMapFogConfig(fogHide);
				int conditionId;
				if (!mapFogConfig.HasValue)
				{
					conditionId = 0;
				}
				else
				{
					MapFog valueOrDefault = mapFogConfig.GetValueOrDefault();
					conditionId = valueOrDefault.UnlockCondition;
				}
				ShowUnlockCondition(conditionId);
				return;
			}
			if (!configMarkItem.IsConditionShouldShow && !markItem.IsTempMapMark)
			{
				if (configMarkItem.MarkType != EMarkType.CommonGamePlay && configMarkItem.MarkType != EMarkType.LevelPlayReport)
				{
					value = configMarkItem.MarkConfig.Value;
					ShowUnlockCondition(value.ShowCondition);
					return;
				}
				if (!configMarkItem.IsConditionShouldShowWithoutServerState && !markItem.IsTempMapMark)
				{
					value = configMarkItem.MarkConfig.Value;
					ShowUnlockCondition(value.ShowCondition);
					return;
				}
			}
		}
		markItem.IsCanShowView = true;
		markItem.IsIgnoreScaleShow = true;
		if (markItem.GetInteractiveFlag())
		{
			ClickSingleMarkImp(markItem, true);
		}
	}

	private void ShowUnlockCondition(int conditionId)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (conditionId <= 0)
		{
			GenericPromptController.Instance.ShowPromptByCode("MapAreaIsLock");
			return;
		}
		Nullable conditionGroup = WorldMapConfig.Instance.GetConditionGroup(conditionId);
		object obj;
		if (!conditionGroup.HasValue)
		{
			obj = null;
		}
		else
		{
			ConditionGroup valueOrDefault = conditionGroup.GetValueOrDefault();
			obj = valueOrDefault.HintText;
		}
		string text = (string)obj;
		if (text != null && !StringUtils.IsEmpty(text))
		{
			string localText = MapConfig.Instance.GetLocalText(text);
			GenericPromptController.Instance.ShowPromptByCode("UnlockCondition", localText);
		}
		else
		{
			GenericPromptController.Instance.ShowPromptByCode("MapAreaIsLock");
		}
	}

	private void OnZoomOut(float _)
	{
		AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
		IncreaseMapScale(0.1f, EMapScaleSetType.ZoomButton);
	}

	private void OnZoomIn(float _)
	{
		AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
		IncreaseMapScale(-0.1f, EMapScaleSetType.ZoomButton);
	}

	private void OnCloseBtnClick()
	{
		UiManager.Instance.ResetToBattleView();
	}

	private void OnBoxSwitchBtnClick()
	{
		WorldMapModel instance = WorldMapModel.Instance;
		if (instance.HasOutBoxTier && !WorldMapUiEntity.SecondaryUiComponent.IsSecondaryUiOpening && WorldMapUiEntity.WorldMapExtraUiPanelComponent.IsEnableMapScale)
		{
			EWorldMapScaleTier tier = ((instance.ScaleTier == EWorldMapScaleTier.Box) ? EWorldMapScaleTier.OutBox : EWorldMapScaleTier.Box);
			WorldMapUiEntity.ScaleComponent.SetScaleTier(tier, EMapScaleSetType.Other);
		}
	}

	private void IncreaseMapScale(float delta, EMapScaleSetType type)
	{
		if (!WorldMapUiEntity.IsBoxTransitioning)
		{
			if (type == EMapScaleSetType.Gamepad && WorldMapUiEntity.InteractComponent.IsJoystickZoom)
			{
				WorldMapUiEntity.MoveComponent.KillTweening();
			}
			if (!WorldMapUiEntity.SecondaryUiComponent.IsSecondaryUiOpening && WorldMapUiEntity.WorldMapExtraUiPanelComponent.IsEnableMapScale)
			{
				WorldMapUiEntity.ScaleComponent.AddMapScale(delta, type);
			}
		}
	}

	private void InputControllerChange(EInputControllerType eInputControllerType, EInputControllerType inputControllerType)
	{
		SetCursorActive(!WorldMapUiEntity.SecondaryUiComponent.IsSecondaryUiOpening && WorldMapUiEntity.WorldMapExtraUiPanelComponent.IsEnableMapCursorButton);
	}

	private void OnJoystickCheck()
	{
		if (Info.Instance.IsInGamepad())
		{
			if (ClickedItems.Count == 0)
			{
				ClickEmpty(ClickedPosition);
			}
			else if (ClickedItems.Count == 1)
			{
				ClickSingleMark(ClickedItems[0]);
			}
			else if (ClickedItems.Count > 1)
			{
				ClickMarks(ClickedItems, ClickedPosition);
			}
		}
	}

	private void OnWorldMapFocusPlayer()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		WorldMapUiEntity? worldMapUiEntity = WorldMapUiEntity;
		if (worldMapUiEntity != null && worldMapUiEntity.IsInPlayerMap)
		{
			WorldMapUiEntity? worldMapUiEntity2 = WorldMapUiEntity;
			if (worldMapUiEntity2 != null && worldMapUiEntity2.IsInPlayerGravity)
			{
				MapFocusPlayer();
				return;
			}
		}
		ChangeMapAfterFocusPlayer();
	}

	private void MapFocusPlayer()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		ResetFocusInteract();
		int currentAreaId = AreaModel.Instance.GetCurrentAreaId();
		WorldMapUiEntity worldMapUiEntity = WorldMapUiEntity;
		if (worldMapUiEntity != null && WorldMapModel.IsBoxMapId(worldMapUiEntity.MapId) && !WorldMapModel.Instance.IsAreaInDisplay(worldMapUiEntity.MapId, currentAreaId))
		{
			FocusPlayerAcrossTierAsync(currentAreaId);
		}
		else
		{
			FocusPlayerInCurrentTier(currentAreaId);
		}
	}

	[AsyncStateMachine(typeof(_003CFocusPlayerAcrossTierAsync_003Ed__153))]
	private UniTask FocusPlayerAcrossTierAsync(int areaId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFocusPlayerAcrossTierAsync_003Ed__153 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.areaId = areaId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFocusPlayerAcrossTierAsync_003Ed__153>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FocusPlayerInCurrentTier(int areaId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable subMapConfigByAreaId = MapConfig.Instance.GetSubMapConfigByAreaId(areaId);
		if (subMapConfigByAreaId.HasValue)
		{
			MultiMap value = subMapConfigByAreaId.Value;
			int groupId = value.GroupId;
			value = subMapConfigByAreaId.Value;
			int floor = value.Floor;
			WorldMapUiEntity.MultiFloorComponent.SelectMultiMapFloor(areaId, groupId, floor);
		}
		WorldMapUiEntity?.MoveComponent.FocusPlayer(WorldMapUiEntity.PlayerComponent.PlayerUiPosition, bUseTween: true, EClampType.ClampToSafeArea);
	}

	private void OnWorldMapShowTrackList()
	{
		List<ITrackMenuItemData> dataList = GetAllTrackMenuItemData();
		if (dataList.Count <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Tracking_List_Empty_Text");
			return;
		}
		if (WorldMapUiEntity.SecondaryUiComponent.IsSecondaryUiOpening)
		{
			IsCloseThenOpenSecondaryUi = true;
		}
		CloseSecondaryUi(() =>
		{
			WorldMapUiEntity?.SecondaryUiComponent.ShowTrackMenu(GetItem(25), dataList);
		});
	}

	private List<ITrackMenuItemData> GetAllTrackMenuItemData()
	{
		List<MarkItem> list = Map?.GetTrackMenuMarkList();
		List<ITrackMenuItemData> list2 = new List<ITrackMenuItemData>();
		WorldMapUiEntity? worldMapUiEntity = WorldMapUiEntity;
		if (worldMapUiEntity != null && worldMapUiEntity.IsInPlayerMap)
		{
			list2.Add(new TrackMenuItemData
			{
				IsPlayerSelf = true,
				Icon = UiResourceConfig.Instance.GetResourcePath("SP_WorldMapPlayer1"),
				Title = FunctionModel.Instance.GetPlayerName()
			});
		}
		foreach (MarkItem item in list)
		{
			list2.Add(new TrackMenuItemData
			{
				Icon = item.IconPath,
				StateIcon = item.GetStateIconPath(),
				MarkItem = item
			});
		}
		return list2;
	}

	private void OnTrackMenuClickItem(ITrackMenuItemData data)
	{
		CloseSecondaryUi(() =>
		{
			ResetFocusInteract();
			if (data.IsPlayerSelf)
			{
				MapFocusPlayer();
			}
			else if (data.MarkItem != null)
			{
				WorldMapUiEntity?.QuickNavigateComponent.NavigateTo(data.MarkItem.MarkId, data.MarkItem.MarkType);
			}
		});
	}

	private void UpdateAreaProgress()
	{
		ExploreInfoItem.UpdateAreaProgress();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = null;
		string text = configParams[0];
		if (text == "BarItem")
		{
			return RegionalTerminalBar?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		if (text == "DiceGameNpcList")
		{
			WorldMapExtraUiPanel currentExtraUiPanel = GetCurrentExtraUiPanel();
			if (currentExtraUiPanel == null || currentExtraUiPanel.PanelName != EWorldMapExtraUiPanelName.DiceGameMap)
			{
				return null;
			}
			return currentExtraUiPanel.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		if (configParams[0] == "PanelIndex")
		{
			int panelIndex = int.Parse(configParams[1]);
			val = WorldMapUiEntity?.SecondaryUiComponent.GetSecondaryPanelGuideFocusUiItem((ESecondaryPanel)panelIndex);
			goto IL_02a0;
		}
		int result2;
		if (text == "RedNameMonster")
		{
			if (configParams.Length < 2 || !int.TryParse(configParams[1], out var result))
			{
				Log.Instance.Error((ELogModule)52, (ELogAuthor)121, "聚焦引导的额外参数配置有误, RedNameMonster 后必须填写整数怪物 ID", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			WorldMapExtraUiPanel? currentExtraUiPanel2 = GetCurrentExtraUiPanel();
			if (currentExtraUiPanel2 == null || currentExtraUiPanel2.PanelName != EWorldMapExtraUiPanelName.RedNameMonsterMap)
			{
				return null;
			}
			Nullable val2 = RedNameMonsterConfig.Instance.TryGetRedNameMonsterConfig(result);
			if (val2.HasValue)
			{
				RedNameMonster value = val2.Value;
				if (value.MarkId != 0)
				{
					value = val2.Value;
					result2 = value.MarkId;
					goto IL_0170;
				}
			}
			Log.Instance.Error((ELogModule)52, (ELogAuthor)121, "聚焦引导的额外参数配置有误, 找不到红名怪物对应的地图标记", new ReadOnlySpan<(string, object)>(("monsterId", (object)result)));
			return null;
		}
		if (!int.TryParse(configParams[0], out result2))
		{
			return null;
		}
		goto IL_0170;
		IL_0170:
		Nullable configMark = MapConfig.Instance.GetConfigMark(result2);
		int? num;
		if (!configMark.HasValue)
		{
			num = null;
		}
		else
		{
			MapMark valueOrDefault = configMark.GetValueOrDefault();
			num = valueOrDefault.ObjectType;
		}
		int? num2 = num;
		if (!num2.HasValue)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "聚焦引导的额外参数配置有误, 找不到地图标记", new ReadOnlySpan<(string, object)>(("markId", (object)result2)));
			return null;
		}
		MarkItem markItem = Map?.GetMarkItem((EMarkType)num2.Value, result2);
		WorldMapUiEntity?.MoveComponent.SetMapPosition(markItem, bUseTween: true, EClampType.ClampToSafeArea, null, null, sendEvent: true, disableDrag: true);
		val = markItem?.View?.GetIconItem();
		if (val == null)
		{
			return null;
		}
		AActor owner = ((UActorComponent)val).GetOwner();
		TSubclassOf<UActorComponent> val3 = TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass());
		FTransform val4 = new FTransform();
		UActorComponent val5 = owner.AddComponentByClass(val3, false, ref val4, false, default(FName));
		((UUIButtonComponent)((val5 is UUIButtonComponent) ? val5 : null)).OnClickCallBack.Bind((Action)(() =>
		{
			ClickSingleMark(markItem);
		}));
		goto IL_02a0;
		IL_02a0:
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	private void CheckAndCleanInvalidCustomMarks()
	{
		if (LocalStorage.GetPlayer(ELocalStoragePlayerKey.HasCleanInvalidCustomMark, defaultValue: false))
		{
			return;
		}
		Dictionary<int, MarkItem> dictionary = Map?.GetMarkItemsByType(EMarkType.Custom, withCrossMap: false);
		if (dictionary != null)
		{
			List<int> list = new List<int>();
			foreach (MarkItem value in dictionary.Values)
			{
				if (!Map.InValidMapTile(value.WorldPosition))
				{
					list.Add(value.MarkId);
				}
			}
			if (list.Count > 0)
			{
				MapController.Instance.RequestRemoveMapMarks(EMarkType.Custom, list);
			}
		}
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.HasCleanInvalidCustomMark, value: true);
	}

	private void OnChangeMapBtnClick()
	{
		ResetFocusInteract();
		CloseSecondaryUi(() =>
		{
			WorldMapUiEntity?.MultiFloorComponent.DeSelectMultiMapFloor();
			WorldMapUiEntity?.SecondaryUiComponent.ShowQuickNavigate(GetItem(25), Map?.GetNavigateMarkList());
		});
	}

	private void OnMarkToggleBtnClick()
	{
		CloseSecondaryUi(() =>
		{
			WorldMapUiEntity?.SecondaryUiComponent.ShowMapMarkTogglePanel(GetItem(25));
		});
	}

	public void ResetFocusInteract()
	{
		WorldMapUiEntity?.InteractComponent.SetJoystickFocus(value: false);
		ClickedItems = new List<MarkItem>();
	}

	private void OnChangeGravityBtnClick()
	{
		WorldMapUiEntity? worldMapUiEntity = WorldMapUiEntity;
		if (worldMapUiEntity != null && worldMapUiEntity.WorldMapAlterMapComponent.CanChangeMapGravity)
		{
			ResetFocusInteract();
			CloseSecondaryUi(() =>
			{
				WorldMapUiEntity.MultiFloorComponent.DeSelectMultiMapFloor();
				WorldMapUiEntity.WorldMapAlterMapComponent.ChangeMapGravity();
				UpdateGravityBtn();
			});
		}
	}

	private void UpdateGravityBtn()
	{
		bool canChangeMapGravity = WorldMapUiEntity.WorldMapAlterMapComponent.CanChangeMapGravity;
		WorldMapChangeGravityButtonItem.SetUiActive(canChangeMapGravity);
		if (canChangeMapGravity)
		{
			bool flag = WorldMapModel.Instance.WorldMapGravity == EMapGravityDirection.Down;
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(flag ? "SP_BtnOverviewBDown" : "SP_BtnOverviewB");
			WorldMapChangeGravityButtonItem.SetSprite(resourcePath);
		}
		EventSystem.Instance.Emit(EEventName.OnUpdateGravityBtn, canChangeMapGravity);
	}

	private void OnWeatherSwitchBtnClick()
	{
		ResetFocusInteract();
		CloseSecondaryUi(() =>
		{
			WorldMapUiEntity?.SecondaryUiComponent.ShowAberrantWeatherPanel(GetItem(25));
		});
	}

	private void OnAberrantWeatherInfoUpdated()
	{
		RefreshWeatherSwitchBtn();
	}

	private void RefreshWeatherSwitchBtn()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (AberrantWeatherButtonItem == null)
		{
			return;
		}
		RefreshWeatherSwitchBtnVisible();
		AberrantWeatherModel instance = AberrantWeatherModel.Instance;
		if (instance.CurrentSeasonId.HasValue)
		{
			Nullable seasonConfig = AberrantWeatherConfig.Instance.GetSeasonConfig(instance.CurrentSeasonId.Value);
			if (seasonConfig.HasValue)
			{
				SeasonWeather valueOrDefault = seasonConfig.GetValueOrDefault();
				AberrantWeatherButtonItem.SetLockState(!AberrantWeatherController.IsLocalSeasonAuthority() || (instance != null && instance.IsAuthority && instance.IsSeasonLocked));
				AberrantWeatherButtonItem.SetWeatherIcon(UiResourceConfig.Instance.GetResourcePath(valueOrDefault.SmallIcon));
				AberrantWeatherButtonItem.SetProgressColor(valueOrDefault.ProgressBarColor);
				RefreshWeatherSwitchBtnProgress();
			}
		}
	}

	private void RefreshWeatherSwitchBtnProgress()
	{
		if (AberrantWeatherButtonItem == null)
		{
			return;
		}
		AberrantWeatherModel instance = AberrantWeatherModel.Instance;
		if (instance != null && instance.IsAuthority && !instance.IsSeasonLocked)
		{
			SeasonCycleInfo? seasonCycleInfo = instance.GetSeasonCycleInfo();
			if (seasonCycleInfo.HasValue)
			{
				SeasonCycleInfo valueOrDefault = seasonCycleInfo.GetValueOrDefault();
				if (valueOrDefault.NextSeasonId.HasValue && valueOrDefault.SeasonId == instance.CurrentSeasonId)
				{
					AberrantWeatherButtonItem.SetProgress((float)valueOrDefault.Progress);
					return;
				}
			}
		}
		AberrantWeatherButtonItem.SetProgress(0f);
	}

	private void RefreshWeatherSwitchBtnVisible()
	{
		if (AberrantWeatherButtonItem == null)
		{
			return;
		}
		float mapScale = WorldMapModel.Instance.MapScale;
		int? currentSeasonId = AberrantWeatherModel.Instance.CurrentSeasonId;
		if (ShowMode == EWorldMapShowMode.Default)
		{
			WorldMapUiEntity? worldMapUiEntity = WorldMapUiEntity;
			if (worldMapUiEntity != null && worldMapUiEntity.Map?.MapId == 8 && !(mapScale <= 0f) && currentSeasonId.HasValue && AberrantWeatherConfig.Instance.GetSeasonConfig(currentSeasonId.Value).HasValue)
			{
				Vector2D mapUiPosition = WorldMapUiEntity.MoveComponent.MapUiPosition;
				Vector val = Vector.Create((0.0 - mapUiPosition.X) / (double)mapScale, (0.0 - mapUiPosition.Y) / (double)mapScale, 0.0);
				MapUtil.UiPosition2WorldPosition(val, val);
				AberrantWeatherButtonItem.SetUiActive(AberrantWeatherConfig.Instance.IsWorldPositionInAberrantWeatherRange(val.X, val.Y));
				return;
			}
		}
		AberrantWeatherButtonItem.SetUiActive(visibility: false);
	}

	private void OnMapOpenFogChange(int fogId)
	{
		UpdateCustomizedThumbnail();
	}

	private void UpdateCustomizedThumbnail()
	{
		bool flag = MapModel.Instance.GetAllUnlockedAreas()?.GetValueOrDefault(ConfigCommonParamById.GetIntConfig("UnderseaOverviewUnlockAreaId").Value) ?? false;
		GetItem(22).SetUIActive(WorldMapModel.Instance.IsNeedCustomizedThumbnail(Map.MapId) & flag);
	}

	private void OnInputKeyEvent(string keyName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
	}

	private void DebugDrawPosNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = (DebugDrawPosNotify)msg;
	}

	[Conditional("DEBUG")]
	private void HandleDebugCopy()
	{
	}

	private void OpenExtraUi(EWorldMapExtraUiPanelName panelName, object? param = null)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		WorldMapUiEntity? worldMapUiEntity = WorldMapUiEntity;
		if (worldMapUiEntity == null || !worldMapUiEntity.WorldMapExtraUiPanelComponent.IsExtraUiViewOpened)
		{
			IsCloseThenOpenSecondaryUi = true;
			CloseSecondaryUi(null, playSequence: false);
			IsCloseThenOpenSecondaryUi = false;
			ResetFocusInteract();
			CursorButton.SetSelected(isSet: false);
			WorldMapUiEntity?.MoveComponent.KillTweening();
			ExploreInfoItem.SetMapNotesState(bIsShow: false);
			HudSequencer.StopCurrentSequence();
			HudSequencer.PlayLevelSequenceByName("Hide");
		}
		WorldMapUiEntity?.WorldMapExtraUiPanelComponent.OpenUi(panelName, GetItem(25), param);
		WorldMapUiEntity? worldMapUiEntity2 = WorldMapUiEntity;
		if (worldMapUiEntity2 != null && worldMapUiEntity2.WorldMapExtraUiPanelComponent.IsMapCursorHidden)
		{
			IsCursorHiddenByExtraUi = true;
			CursorButton.SetCursorActive(value: false);
		}
	}

	private void OnExtraUiViewOpened(WorldMapExtraUiPanel panel)
	{
		AddChild(panel);
	}

	public WorldMapExtraUiPanel? GetCurrentExtraUiPanel()
	{
		return WorldMapUiEntity?.WorldMapExtraUiPanelComponent.CurrentPanel;
	}

	private void OnExtraUiViewClosed()
	{
		WorldMapUiEntity? worldMapUiEntity = WorldMapUiEntity;
		if (worldMapUiEntity == null || !worldMapUiEntity.WorldMapExtraUiPanelComponent.IsExtraUiViewOpened)
		{
			ExploreInfoItem.SetMapNotesState(bIsShow: true);
			HudSequencer.StopCurrentSequence();
			GetItem(14).SetUIActive(true);
			EventSystem.Instance.Emit(EEventName.WorldMapPanelHudVisibleChanged, p1: true);
			HudSequencer.PlayLevelSequenceByName("Show");
		}
		if (IsCursorHiddenByExtraUi)
		{
			WorldMapUiEntity? worldMapUiEntity2 = WorldMapUiEntity;
			if (worldMapUiEntity2 == null || !worldMapUiEntity2.WorldMapExtraUiPanelComponent.IsMapCursorHidden)
			{
				IsCursorHiddenByExtraUi = false;
				WorldMapUiEntity? worldMapUiEntity3 = WorldMapUiEntity;
				SetCursorActive((worldMapUiEntity3 == null || !worldMapUiEntity3.SecondaryUiComponent.IsSecondaryUiOpening) && (WorldMapUiEntity?.WorldMapExtraUiPanelComponent.IsEnableMapCursorButton ?? true));
			}
		}
	}

	private void EventOpenExtraUiFromMap(EWorldMapExtraUiPanelName panelName, object? param = null)
	{
		OpenExtraUi(panelName, param);
	}

	private void EventCloseAllExtraUiFromMap()
	{
		WorldMapUiEntity?.WorldMapExtraUiPanelComponent.CloseAllUi();
	}

	public void SetMapCursorSelected(bool selected)
	{
		CursorButton.SetSelected(selected);
	}

	private void SetWorldMapCursorButtonVisible(bool visible)
	{
		SetCursorActive(visible);
	}

	private void SetCursorActive(bool active)
	{
		bool flag = WorldMapUiEntity?.WorldMapExtraUiPanelComponent.IsMapCursorHidden ?? false;
		CursorButton.SetCursorActive(active && !flag);
	}

	[AsyncStateMachine(typeof(_003C_003COnCloseSecondaryUiByClickOtherMarkCall_003Eg__getMarkTupleFunc_007C124_1_003Ed))]
	[CompilerGenerated]
	internal static UniTask<(MarkItem, UUIItem)> _003COnCloseSecondaryUiByClickOtherMarkCall_003Eg__getMarkTupleFunc_007C124_1(MarkItem markItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003C_003COnCloseSecondaryUiByClickOtherMarkCall_003Eg__getMarkTupleFunc_007C124_1_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(MarkItem, UUIItem)>.Create();
		obj.markItem = markItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003COnCloseSecondaryUiByClickOtherMarkCall_003Eg__getMarkTupleFunc_007C124_1_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
