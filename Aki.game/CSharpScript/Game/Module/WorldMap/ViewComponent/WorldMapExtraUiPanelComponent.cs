using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Geograph;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Base;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant;
using CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;
using CSharpScript.Game.Module.Sheriff.View.Map;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Ui.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.ViewComponent;

public class WorldMapExtraUiPanelComponent(OneOf<MapComponent, MapComponentContainer, MapEntity> parent) : MapComponent(parent)
{
	private delegate WorldMapExtraUiPanel ExtraUiPanelCtor(EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent extraUiPanelComponent);

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenUi_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapExtraUiPanelComponent _003C_003E4__this;

		public EWorldMapExtraUiPanelName panelName;

		public object param;

		public UUIItem parent;

		private (ExtraUiPanelCtor, string) _003CpanelInfo_003E5__2;

		private WorldMapExtraUiPanel _003Cpanel_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapExtraUiPanelComponent worldMapExtraUiPanelComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ba;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0239;
				}
				WorldMapExtraUiPanel worldMapExtraUiPanel = ((worldMapExtraUiPanelComponent.ExtraUiPanelStack.Size > 0) ? worldMapExtraUiPanelComponent.ExtraUiPanelStack.Peek() : null);
				if (worldMapExtraUiPanel == null)
				{
					goto IL_008c;
				}
				if (worldMapExtraUiPanel.PanelName != panelName)
				{
					worldMapExtraUiPanel.Hide();
					goto IL_008c;
				}
				worldMapExtraUiPanelComponent.LogInfo((ELogAuthor)88, "外部二级界面无需打开，直接处理逻辑", ("panelName", (object)panelName));
				worldMapExtraUiPanel.OnHandleShowParam(param);
				goto end_IL_000e;
				IL_008c:
				Log.Instance.Info((ELogModule)59, (ELogAuthor)88, "打开地图外部二级界面", new ReadOnlySpan<(string, object)>(("panelName", (object)panelName)));
				_003CpanelInfo_003E5__2 = ExtraUiPanelInfoMap[panelName];
				_003Cpanel_003E5__3 = _003CpanelInfo_003E5__2.Item1(panelName, worldMapExtraUiPanelComponent);
				_003Cpanel_003E5__3.SetOpenParam(param);
				worldMapExtraUiPanelComponent.ExtraUiPanelStack.Push(_003Cpanel_003E5__3);
				worldMapExtraUiPanelComponent.OnBeforeOpenUiView();
				worldMapExtraUiPanelComponent.PlayBackgroundMusic(_003Cpanel_003E5__3);
				(string, string)? startSequenceInfo = _003Cpanel_003E5__3.GetStartSequenceInfo();
				UniTask val2;
				if (startSequenceInfo.HasValue)
				{
					worldMapExtraUiPanelComponent.HideAllMarkItems();
					val2 = UiSequenceOncePlayPanel.PlayAsync(startSequenceInfo.Value.Item1, parent, startSequenceInfo.Value.Item2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenUi_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_01ba;
				}
				goto IL_01c7;
				IL_01c7:
				val2 = _003Cpanel_003E5__3.CreateThenShowByResourceIdAsync(_003CpanelInfo_003E5__2.Item2, parent);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenUi_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_0239;
				IL_01ba:
				val.GetResult();
				worldMapExtraUiPanelComponent.RefreshExtraMark();
				goto IL_01c7;
				IL_0239:
				val.GetResult();
				worldMapExtraUiPanelComponent.OnOpenUiView(_003Cpanel_003E5__3);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpanelInfo_003E5__2 = default;
				_003Cpanel_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpanelInfo_003E5__2 = default;
			_003Cpanel_003E5__3 = null;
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

	private readonly Stack<WorldMapExtraUiPanel> ExtraUiPanelStack = new Stack<WorldMapExtraUiPanel>();

	public Action<WorldMapExtraUiPanel>? OnExtraUiViewOpened;

	public Action? OnExtraUiViewClosed;

	private UUISliderComponent? OriginalScaleSlider;

	private HashSet<int>? OriginalOpenFogSet;

	private bool OriginalIsCanAutoPilotTrack = true;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EWorldMapExtraUiPanelName, (ExtraUiPanelCtor, string)> ExtraUiPanelInfoMap = new Dictionary<EWorldMapExtraUiPanelName, (ExtraUiPanelCtor, string)>
	{
		[EWorldMapExtraUiPanelName.PhantomArenaMapEntrance] = ((EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent component) => new PhantomArenaMapEntrancePanel(panelName, component), "UiView_SoundRemnantArenaMap"),
		[EWorldMapExtraUiPanelName.SheriffMapPanel] = ((EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent component) => new SheriffMapPanel(panelName, component), "UiView_SkyEyesMap"),
		[EWorldMapExtraUiPanelName.RedNameMonsterMap] = ((EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent component) => new RedNameMonsterMapPanel(panelName, component), "UiView_HongmingBattleMap"),
		[EWorldMapExtraUiPanelName.Geograph] = ((EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent component) => new GeographMapEntrancePanel(panelName, component), "UiView_PhotoActivityMap"),
		[EWorldMapExtraUiPanelName.DiceGameMap] = ((EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent component) => new DiceGameMapEntrancePanel(panelName, component), "UiView_DiceMap")
	};

	public override EMapComponent ComponentType => EMapComponent.WorldMapExtraUiPanel;

	public WorldMapUiEntity? WorldMapUiComponent
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (!(Parent.AsT3 is WorldMapUiEntity result))
			{
				LogError((ELogAuthor)64, "[地图系统]->二级界面组件没有附加到容器下！", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return result;
		}
	}

	public bool IsExtraUiViewOpened => ExtraUiPanelStack.Size > 0;

	public WorldMapExtraUiPanel? CurrentPanel
	{
		get
		{
			if (ExtraUiPanelStack.Size <= 0)
			{
				return null;
			}
			return ExtraUiPanelStack.Peek();
		}
	}

	public bool IsClickOnlyCloseSecondaryUi => CurrentPanel?.GetIsClickOnlyCloseSecondaryUi() ?? false;

	public bool IsEnableMapScale => ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null)?.GetIsEnableMapScale() ?? true;

	public bool IsEnableDragInertia => ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null)?.GetIsEnableDragInertia() ?? true;

	public bool IsEnableMapCursorButton => ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null)?.GetIsEnableMapCursorButton() ?? true;

	public bool IsMapCursorHidden
	{
		get
		{
			if (ExtraUiPanelStack.Size > 0)
			{
				return ExtraUiPanelStack.Peek().GetCursorDisplayStyle() == EWorldMapCursorDisplayStyle.Hidden;
			}
			return false;
		}
	}

	public float MapDefaultScale => ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null)?.GetDefaultMapScale() ?? 0f;

	public float MapMaxScale => ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null)?.GetMaxMapScale() ?? 0f;

	public float MapMinScale => ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null)?.GetMinMapScale() ?? 0f;

	public ITileNum? TileNum
	{
		get
		{
			IEnumerable<string> enumerable = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null)?.GetTileRange();
			if (enumerable == null)
			{
				return null;
			}
			TileNum tileNum = new TileNum
			{
				MaxX = int.MinValue,
				MinX = int.MaxValue,
				MaxY = int.MinValue,
				MinY = int.MaxValue
			};
			foreach (string item in enumerable)
			{
				string[] array = item.Split('_');
				int val = int.Parse(array[0]);
				int val2 = int.Parse(array[1]);
				tileNum.MaxX = Math.Max(val, tileNum.MaxX);
				tileNum.MinX = Math.Min(val, tileNum.MinX);
				tileNum.MaxY = Math.Max(val2, tileNum.MaxY);
				tileNum.MinY = Math.Min(val2, tileNum.MinY);
			}
			return tileNum;
		}
	}

	public bool IsShowPlayerMark => ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null)?.GetIsShowPlayerMark() ?? true;

	protected override void OnAdd()
	{
		EventSystem.Instance.Add(EEventName.WorldMapAfterChangeMap, (Action)OnWorldMapAfterChangeMap);
	}

	protected override void OnRemove()
	{
		EventSystem.Instance.Remove(EEventName.WorldMapAfterChangeMap, (Action)OnWorldMapAfterChangeMap);
		CloseAllUi();
	}

	private void OnWorldMapAfterChangeMap()
	{
		RefreshDragAndScaleParam();
	}

	[AsyncStateMachine(typeof(_003COpenUi_003Ed__16))]
	public UniTask OpenUi(EWorldMapExtraUiPanelName panelName, UUIItem parent, object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COpenUi_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.panelName = panelName;
		obj.parent = parent;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenUi_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseUi(WorldMapExtraUiPanel panel)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("panelName", panel.PanelName);
		buffer[1] = ("ComponentId", panel.ComponentId);
		instance.Info((ELogModule)59, (ELogAuthor)88, "关闭地图外部二级界面", (ReadOnlySpan<(string, object)>)buffer);
		WorldMapExtraUiPanel worldMapExtraUiPanel = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		if (worldMapExtraUiPanel != null)
		{
			if (worldMapExtraUiPanel == panel)
			{
				ExtraUiPanelStack.Pop();
				OnBeforeCloseUiView();
				panel.Destroy();
			}
			else
			{
				Stack<WorldMapExtraUiPanel> val = new Stack<WorldMapExtraUiPanel>();
				bool flag = false;
				while (ExtraUiPanelStack.Size > 0)
				{
					WorldMapExtraUiPanel worldMapExtraUiPanel2 = ExtraUiPanelStack.Pop();
					if (worldMapExtraUiPanel2 == panel)
					{
						flag = true;
						break;
					}
					val.Push(worldMapExtraUiPanel2);
				}
				while (val.Size > 0)
				{
					ExtraUiPanelStack.Push(val.Pop());
				}
				if (flag)
				{
					OnBeforeCloseUiView();
					panel.Destroy();
				}
			}
			OnCloseUiView(panel);
			if (ExtraUiPanelStack.Size > 0)
			{
				ExtraUiPanelStack.Peek()?.Show();
			}
		}
		else
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("panelName", panel.PanelName);
			buffer2[1] = ("ComponentId", panel.ComponentId);
			LogError((ELogAuthor)88, "关闭地图外部二级界面失败，栈中没有元素", buffer2);
		}
	}

	public void CloseAllUi()
	{
		while (ExtraUiPanelStack.Size > 0)
		{
			CloseUi(ExtraUiPanelStack.Peek());
		}
	}

	private void OnBeforeOpenUiView()
	{
		RefreshExtraMark();
		RefreshMultiMapVisible();
		RefreshFogParam(isOpen: true);
		RefreshPlayerMark();
		RefreshDragAndScaleParam();
		RefreshMapRangeVisible();
		RefreshTrackedOutOfBoundVisible();
		RefreshTrackedMarkVisible();
		RefreshMarkDisplayStyle();
	}

	private void OnBeforeCloseUiView()
	{
		RefreshExtraMark();
	}

	private void OnOpenUiView(WorldMapExtraUiPanel panel)
	{
		OnExtraUiViewOpened?.Invoke(panel);
		RefreshSlider(isOpen: true);
		RefreshCanAutoPilotTrack(isOpen: true);
		WorldMapModel.Instance.WorldExtraUiCount++;
		EventSystem.Instance.Emit(EEventName.OnWorldMapExtraUiOpen, panel.PanelName);
		UpdateMarkItems();
	}

	private void OnCloseUiView(WorldMapExtraUiPanel panel)
	{
		OnExtraUiViewClosed?.Invoke();
		RefreshSlider(isOpen: false);
		RefreshDragAndScaleParam();
		RefreshFogParam(isOpen: false);
		RefreshPlayerMark();
		RefreshCanAutoPilotTrack(isOpen: false);
		RefreshMapRangeVisible();
		RefreshMultiMapVisible();
		RefreshTrackedOutOfBoundVisible();
		RefreshTrackedMarkVisible();
		RefreshMarkDisplayStyle();
		if (!panel.GetIsKeepBackgroundMusicOnClose())
		{
			StopBackgroundMusic();
		}
		WorldMapModel.Instance.WorldExtraUiCount--;
		EventSystem.Instance.Emit(EEventName.OnWorldMapExtraUiClose, panel.PanelName);
		UpdateMarkItems();
	}

	private void PlayBackgroundMusic(WorldMapExtraUiPanel panel)
	{
		string backgroundMusicAudioEvent = panel.GetBackgroundMusicAudioEvent();
		UiViewBase uiViewBase = WorldMapUiComponent?.OwnerView;
		if (!string.IsNullOrEmpty(backgroundMusicAudioEvent) && uiViewBase != null)
		{
			UiAudioSystem.Instance.PlayViewBgm(uiViewBase, backgroundMusicAudioEvent);
		}
	}

	private void StopBackgroundMusic()
	{
		UiViewBase uiViewBase = WorldMapUiComponent?.OwnerView;
		if (uiViewBase != null)
		{
			UiAudioSystem.Instance.StopViewBgm(uiViewBase);
		}
	}

	private void RefreshSlider(bool isOpen)
	{
		if (WorldMapUiComponent != null)
		{
			if (isOpen && ExtraUiPanelStack.Size == 1)
			{
				OriginalScaleSlider = WorldMapUiComponent.ScaleComponent.ScaleSlider;
			}
			UUISliderComponent targetSlider = GetTargetSlider();
			WorldMapUiComponent.ScaleComponent.ScaleSlider = targetSlider;
			WorldMapUiComponent?.ScaleComponent.Initialize();
		}
	}

	private UUISliderComponent? GetTargetSlider()
	{
		return ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null)?.GetScaleSlider() ?? OriginalScaleSlider;
	}

	public bool ClickEmpty(Vector2D clickedPosition)
	{
		WorldMapExtraUiPanel worldMapExtraUiPanel = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		if (worldMapExtraUiPanel == null || !worldMapExtraUiPanel.OnClickEmpty(clickedPosition))
		{
			return false;
		}
		WorldMapController.Instance.ClearFocalMarkItem();
		return true;
	}

	public bool ClickSingleMark(MarkItem clickedItem)
	{
		ClickMarkItemRet clickMarkItemRet = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null)?.OnClickMarkItem(clickedItem);
		if (clickMarkItemRet == null || !clickMarkItemRet.IsExtraUiLogic)
		{
			return false;
		}
		if (clickMarkItemRet.IsNeedSelected)
		{
			ClearClickItem();
			SetClickItem(clickedItem);
		}
		return true;
	}

	public bool ClickMarks(List<MarkItem> clickedItems, Vector2D clickedPosition)
	{
		WorldMapExtraUiPanel worldMapExtraUiPanel = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		if (worldMapExtraUiPanel == null || !worldMapExtraUiPanel.OnClickMarks(clickedItems, clickedPosition))
		{
			return false;
		}
		WorldMapController.Instance.ClearFocalMarkItem();
		return true;
	}

	public int? GetCustomClickRange()
	{
		return ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null)?.GetCustomClickRange();
	}

	public void SetClickItem(MarkItem clickedItem)
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		if (clickedItem.IsOutOfBound)
		{
			WorldMapUiComponent?.MoveComponent.SetMapPosition(clickedItem, bUseTween: true, EClampType.ClampToSafeArea, null, null, sendEvent: true, disableDrag: true);
		}
		WorldMapUiComponent.ClickedItem = clickedItem;
		WorldMapUiComponent?.ClickedItem?.SetSelected(value: true);
		WorldMapUiComponent?.UpdateSingleMarkItem(clickedItem, forceViewUpdate: true);
		WorldMapUiEntity? worldMapUiComponent = WorldMapUiComponent;
		if (worldMapUiComponent != null && worldMapUiComponent.ClickedItem?.IsMultiMap() == true)
		{
			int valueOrDefault = (WorldMapUiComponent?.ClickedItem?.GetMultiMapId()).GetValueOrDefault();
			Nullable subMapConfigById = MapConfig.Instance.GetSubMapConfigById(valueOrDefault);
			if (subMapConfigById.HasValue)
			{
				MultiMap value = subMapConfigById.Value;
				int num;
				if (value.AreaLength <= 0)
				{
					num = WorldMapUiComponent?.Map.GetWorldMapCenterAreaId() ?? 0;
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
				WorldMapUiComponent?.MultiFloorComponent.SelectMultiMapFloor(areaId, groupId, floor);
			}
		}
		else
		{
			WorldMapUiComponent?.MultiFloorComponent.DeSelectMultiMapFloor();
		}
	}

	public void ClearClickItem()
	{
		if (WorldMapUiComponent?.ClickedItem != null)
		{
			WorldMapUiComponent.ClickedItem.IsIgnoreScaleShow = false;
			WorldMapUiComponent.ClickedItem.SetSelected(value: false);
			WorldMapUiComponent.UpdateSingleMarkItem(WorldMapUiComponent.ClickedItem, forceViewUpdate: true);
			WorldMapUiComponent.ClickedItem = null;
		}
	}

	public bool OnPointerDrag(Vector2D delta)
	{
		WorldMapController.Instance.ClearFocalMarkItem();
		WorldMapExtraUiPanel obj = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		if (obj == null || !obj.OnPointerDrag(delta))
		{
			return false;
		}
		return true;
	}

	public void NotifyOwnerViewAfterShow()
	{
		CurrentPanel?.OnOwnerViewAfterShow();
	}

	public UniTask NotifyOwnerViewHideSequenceAsync()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return CurrentPanel?.OnOwnerViewHideSequenceAsync() ?? UniTask.CompletedTask;
	}

	public void RefreshScaleParam()
	{
		if (MapDefaultScale == 0f || MapMaxScale == 0f || MapMinScale == 0f)
		{
			WorldMapModel.Instance.ResetMapScale();
			WorldMapUiComponent?.ScaleComponent.Initialize();
			return;
		}
		WorldMapModel.Instance.MapScaleMax = MapMaxScale / MapDefaultScale;
		WorldMapModel.Instance.MapScaleMin = MapMinScale / MapDefaultScale;
		float mapScale = MapDefaultScale / 100f;
		WorldMapModel.Instance.MapScale = mapScale;
		WorldMapUiComponent?.ScaleComponent.Initialize();
	}

	private void RefreshDragParam()
	{
		if (TileNum == null)
		{
			WorldMapUiComponent?.Map?.ResetDraggableParams();
			MapModel.Instance?.ClearExtraUiTileRange(EMapType.WorldMap);
		}
		else
		{
			WorldMapUiComponent?.Map?.UpdateDraggableParams(TileNum);
			MapModel.Instance?.SetExtraUiTileRange(EMapType.WorldMap, TileNum);
		}
		WorldMapUiComponent?.RecalculateMapSize();
	}

	private void RefreshPlayerMark()
	{
		WorldMapUiComponent?.InitSelfPlayerMark();
	}

	public void RefreshDragAndScaleParam()
	{
		RefreshDragParam();
		RefreshScaleParam();
	}

	private void RefreshFogParam(bool isOpen)
	{
		MapTileMgr mapTileMgr = WorldMapUiComponent?.Map?.MapTileMgr;
		if (mapTileMgr == null)
		{
			return;
		}
		if (isOpen && ExtraUiPanelStack.Size == 1)
		{
			OriginalOpenFogSet = mapTileMgr.OpenFogSet;
		}
		int[] array = ((ExtraUiPanelStack.Size <= 0) ? null : ExtraUiPanelStack.Peek()?.GetUnlockFogs());
		if (array != null && OriginalOpenFogSet != null)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (int item in OriginalOpenFogSet)
			{
				if (Array.IndexOf(array, item) >= 0)
				{
					hashSet.Add(item);
				}
			}
			mapTileMgr.OpenFogSet = hashSet;
		}
		else
		{
			mapTileMgr.OpenFogSet = OriginalOpenFogSet;
		}
		mapTileMgr.UpdateOpenArea();
	}

	public void UpdateMarkItems()
	{
		WorldMapUiComponent?.UpdateMarkItems(true);
	}

	private void HideAllMarkItems()
	{
		WorldMapExtraUiPanel obj = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		if (obj?.GetExtraMarkTypes() != null)
		{
			MapModel.Instance?.InitExtraUiMarkType(EMapType.WorldMap);
		}
		if (obj?.GetExtraMarkIds() != null)
		{
			MapModel.Instance?.InitExtraUiMarkId(EMapType.WorldMap);
		}
		UpdateMarkItems();
	}

	public void RefreshExtraMark()
	{
		MapModel.Instance?.ClearExtraUiMarkType(EMapType.WorldMap);
		WorldMapExtraUiPanel worldMapExtraUiPanel = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		EMarkType[] array = worldMapExtraUiPanel?.GetExtraMarkTypes();
		if (array != null)
		{
			EMarkType[] array2 = array;
			foreach (EMarkType markType in array2)
			{
				MapModel.Instance?.AddExtraUiMarkType(EMapType.WorldMap, markType);
				Dictionary<int, MarkItem> dictionary = WorldMapUiComponent?.Map?.GetMarkItemsByType(markType);
				if (dictionary == null)
				{
					continue;
				}
				foreach (KeyValuePair<int, MarkItem> item in dictionary)
				{
					item.Deconstruct(out var _, out var value);
					value.NeedPlayStartSequence = true;
				}
			}
		}
		MapModel.Instance?.ClearExtraUiMarkId(EMapType.WorldMap);
		int[] array3 = worldMapExtraUiPanel?.GetExtraMarkIds();
		if (array3 != null)
		{
			int[] array4 = array3;
			foreach (int markId in array4)
			{
				MapModel.Instance?.AddExtraUiMarkId(EMapType.WorldMap, markId);
			}
		}
	}

	private void RefreshCanAutoPilotTrack(bool isOpen)
	{
		if (isOpen && ExtraUiPanelStack.Size == 1)
		{
			OriginalIsCanAutoPilotTrack = WorldMapModel.Instance.IsCanAutoPilotTrack;
		}
		WorldMapExtraUiPanel worldMapExtraUiPanel = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		if (worldMapExtraUiPanel == null)
		{
			WorldMapModel.Instance.IsCanAutoPilotTrack = OriginalIsCanAutoPilotTrack;
		}
		else
		{
			WorldMapModel.Instance.IsCanAutoPilotTrack = worldMapExtraUiPanel.GetIsCanAutoPilotTrack();
		}
	}

	private void RefreshTrackedOutOfBoundVisible()
	{
		WorldMapExtraUiPanel obj = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		WorldMapModel.Instance.CanShowTrackedOutOfBound = obj?.CanShowTrackedOutOfBound() ?? true;
	}

	private void RefreshTrackedMarkVisible()
	{
		WorldMapExtraUiPanel obj = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		WorldMapModel.Instance.CanShowTrackedMark = obj?.CanShowTrackedMark() ?? true;
	}

	public void RefreshMarkDisplayStyle()
	{
		EWorldMapMarkDisplayStyle eWorldMapMarkDisplayStyle = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null)?.GetMarkDisplayStyle() ?? EWorldMapMarkDisplayStyle.Normal;
		WorldMapModel instance = WorldMapModel.Instance;
		if (instance.MarkDisplayStyle == eWorldMapMarkDisplayStyle)
		{
			return;
		}
		instance.MarkDisplayStyle = eWorldMapMarkDisplayStyle;
		Dictionary<EMarkType, Dictionary<int, MarkItem>> dictionary = WorldMapUiComponent?.Map?.GetAllMarkItems();
		if (dictionary == null)
		{
			return;
		}
		foreach (Dictionary<int, MarkItem> value in dictionary.Values)
		{
			foreach (MarkItem value2 in value.Values)
			{
				value2.View?.RefreshDisplayStyle();
			}
		}
	}

	private void RefreshMapRangeVisible()
	{
		WorldMapExtraUiPanel obj = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		WorldMapModel.Instance.IsMapRangeVisible = obj?.GetIsMapRangeVisible() ?? true;
		WorldMapUiComponent?.Map?.MapRangePanel?.CheckExploreMarkRangeInfo();
	}

	private void RefreshMultiMapVisible()
	{
		WorldMapExtraUiPanel obj = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		WorldMapModel.Instance.IsMultiMapVisible = obj?.GetIsMultiMapVisible() ?? true;
		WorldMapUiComponent?.MultiFloorComponent.UpdateMultiMap();
	}

	public bool HideTopPanel()
	{
		WorldMapExtraUiPanel worldMapExtraUiPanel = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		if (worldMapExtraUiPanel != null)
		{
			worldMapExtraUiPanel.Hide();
			return true;
		}
		return false;
	}

	public bool ShowTopPanel()
	{
		WorldMapExtraUiPanel worldMapExtraUiPanel = ((ExtraUiPanelStack.Size > 0) ? ExtraUiPanelStack.Peek() : null);
		if (worldMapExtraUiPanel != null)
		{
			worldMapExtraUiPanel.Show();
			return true;
		}
		return false;
	}
}
