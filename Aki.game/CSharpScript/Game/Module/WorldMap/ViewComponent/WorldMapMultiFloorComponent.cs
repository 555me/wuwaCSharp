using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Base;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Ui.WorldMap.View.Component;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.ViewComponent;

public class WorldMapMultiFloorComponent : MapComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetMultiMapMenuActive_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public WorldMapMultiFloorComponent _003C_003E4__this;

		public bool active;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapMultiFloorComponent worldMapMultiFloorComponent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0138;
				}
				if (worldMapMultiFloorComponent.MultiMapMenuVisible != active)
				{
					worldMapMultiFloorComponent.MultiMapMenuVisible = active;
					UniTask val2;
					if (worldMapMultiFloorComponent.MultiMapMenuVisible)
					{
						UUIItem? multiMapFloorContainer = worldMapMultiFloorComponent.MultiMapFloorContainer;
						if (multiMapFloorContainer != null)
						{
							multiMapFloorContainer.SetUIActive(true);
						}
						if (worldMapMultiFloorComponent.WorldMapViewPlaySequenceFunction != null)
						{
							val2 = worldMapMultiFloorComponent.WorldMapViewPlaySequenceFunction("LevelShow", blockClick: false);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetMultiMapMenuActive_003Ed__23>(ref val, ref this);
								return;
							}
							goto IL_00c7;
						}
					}
					else if (worldMapMultiFloorComponent.WorldMapViewPlaySequenceFunction != null)
					{
						val2 = worldMapMultiFloorComponent.WorldMapViewPlaySequenceFunction("LevelHide", blockClick: false);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetMultiMapMenuActive_003Ed__23>(ref val, ref this);
							return;
						}
						goto IL_0138;
					}
					goto IL_013f;
				}
				result = true;
				goto end_IL_000e;
				IL_013f:
				UUIItem? multiMapFloorContainer2 = worldMapMultiFloorComponent.MultiMapFloorContainer;
				if (multiMapFloorContainer2 != null)
				{
					multiMapFloorContainer2.SetUIActive(worldMapMultiFloorComponent.MultiMapMenuVisible);
				}
				result = true;
				goto end_IL_000e;
				IL_00c7:
				val.GetResult();
				goto IL_013f;
				IL_0138:
				val.GetResult();
				goto IL_013f;
				end_IL_000e:;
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

	public GenericLayout<WorldMapSubMapItem, MultiMap>? MultiMapFloorLayout;

	private int? SelectedMultiMapGroupIdInner;

	private int? SelectedMultiMapFloorIdInner;

	public UUIItem? MultiMapFloorContainer;

	public TWorldMapPlaySequenceFunction? WorldMapViewPlaySequenceFunction;

	private bool MultiMapMenuVisible;

	public override EMapComponent ComponentType => EMapComponent.WorldMapMultiFloor;

	public int? SelectedMultiMapGroupId => SelectedMultiMapGroupIdInner;

	public int? SelectedMultiMapFloorId => SelectedMultiMapFloorIdInner;

	private WorldMapUiEntity? WorldMapUiComponent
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

	public WorldMapMultiFloorComponent(OneOf<MapComponent, MapComponentContainer, MapEntity> parent)
		: base(parent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override void OnEnable()
	{
		EventSystem.Instance.Add<int>(EEventName.WorldMapSubMapChanged, OnWorldMapSubMapChanged);
		EventSystem.Instance.Add(EEventName.MultiMapUnlockChanged, (Action)OnMultiMapUnlockChanged);
	}

	protected override void OnDisable()
	{
		EventSystem.Instance.Remove(EEventName.WorldMapSubMapChanged, (Delegate)new Action<int>(OnWorldMapSubMapChanged));
		EventSystem.Instance.Remove(EEventName.MultiMapUnlockChanged, (Action)OnMultiMapUnlockChanged);
	}

	public void Reset()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		SelectedMultiMapGroupIdInner = null;
		SelectedMultiMapFloorIdInner = null;
		WorldMapModel.Instance.WorldMapCurrentMultiMapId = null;
		UniTaskExtensions.Forget<bool>(SetMultiMapMenuActive(active: false));
	}

	public void InitMultiMap()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		MultiMapMenuVisible = false;
		UUIItem? multiMapFloorContainer = MultiMapFloorContainer;
		if (multiMapFloorContainer != null)
		{
			multiMapFloorContainer.SetUIActive(false);
		}
		if (WorldMapModel.Instance.IsMultiMapVisible)
		{
			int currentAreaId = AreaModel.Instance.GetCurrentAreaId();
			Nullable subMapConfigByAreaId = MapConfig.Instance.GetSubMapConfigByAreaId(currentAreaId);
			if (subMapConfigByAreaId.HasValue)
			{
				MultiMap value = subMapConfigByAreaId.Value;
				int groupId = value.GroupId;
				value = subMapConfigByAreaId.Value;
				int floor = value.Floor;
				SelectMultiMapFloor(currentAreaId, groupId, floor, playSubMapTween: false);
			}
		}
	}

	public void UpdateMultiMap()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldMapModel.Instance.IsMultiMapVisible)
		{
			if (SelectedMultiMapGroupId.HasValue || SelectedMultiMapFloorId.HasValue)
			{
				DeSelectMultiMapFloor();
			}
			return;
		}
		Vector worldMapCenterPosition = WorldMapUiComponent.Map.GetWorldMapCenterPosition();
		int areaId = 0;
		MarkItem? clickedItem = WorldMapUiComponent.ClickedItem;
		if (clickedItem != null && clickedItem.IsMultiMap())
		{
			int multiMapId = WorldMapUiComponent.ClickedItem.GetMultiMapId();
			Nullable subMapConfigById = MapConfig.Instance.GetSubMapConfigById(multiMapId);
			if (subMapConfigById.HasValue)
			{
				MultiMap value = subMapConfigById.Value;
				if (value.AreaLength > 0)
				{
					value = subMapConfigById.Value;
					areaId = value.Area(0);
				}
				else
				{
					areaId = 0;
				}
			}
		}
		else if (worldMapCenterPosition != null)
		{
			areaId = WorldMapUiComponent.Map.GetMultiMapAreaIdByPosition(worldMapCenterPosition);
		}
		int num = ((worldMapCenterPosition != null) ? WorldMapUiComponent.Map.GetSubMapGroupByPosition(worldMapCenterPosition) : 0);
		if (SelectedMultiMapGroupId.GetValueOrDefault() != num)
		{
			int? selectedMultiMapFloorId = SelectedMultiMapFloorId;
			if ((!selectedMultiMapFloorId.HasValue || selectedMultiMapFloorId.GetValueOrDefault() == 0) ? true : false)
			{
				if (num == 0)
				{
					SelectMultiMapFloor(areaId);
				}
				else
				{
					SelectMultiMapFloor(areaId, num, 0);
				}
			}
		}
		if (worldMapCenterPosition != null)
		{
			WorldMapUiComponent.Map.UpdateCurrentAreaMapGroupId(worldMapCenterPosition);
		}
	}

	private int GetWorldMapFocusMultiMapAreaId()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		MarkItem? clickedItem = WorldMapUiComponent.ClickedItem;
		if (clickedItem != null && clickedItem.IsMultiMap())
		{
			int multiMapId = WorldMapUiComponent.ClickedItem.GetMultiMapId();
			Nullable subMapConfigById = MapConfig.Instance.GetSubMapConfigById(multiMapId);
			if (subMapConfigById.HasValue)
			{
				MultiMap value = subMapConfigById.Value;
				if (value.AreaLength > 0)
				{
					value = subMapConfigById.Value;
					return value.Area(0);
				}
				return 0;
			}
		}
		Vector worldMapCenterPosition = WorldMapUiComponent.Map.GetWorldMapCenterPosition();
		if (worldMapCenterPosition == null)
		{
			return 0;
		}
		return WorldMapUiComponent.Map.GetMultiMapAreaIdByPosition(worldMapCenterPosition);
	}

	public void SelectMultiMapFloor(int areaId, int? multiMapGroupId = null, int? floor = null, bool playSubMapTween = true)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
		int areaId2 = (areaInfo.HasValue ? AreaModel.Instance.GetAreaId(areaInfo.Value, EAreaLevel.FirstLevel) : 0);
		bool multiMapMenuActive;
		if (!(multiMapMenuActive = MapModel.Instance.CheckAreasUnlocked(areaId2)) || !multiMapGroupId.HasValue || !floor.HasValue)
		{
			SelectedMultiMapGroupIdInner = null;
			SelectedMultiMapFloorIdInner = null;
			WorldMapModel.Instance.WorldMapCurrentMultiMapId = null;
			multiMapMenuActive = false;
			EventSystem.Instance.Emit(EEventName.WorldMapSelectMultiMap, 0);
			EventSystem.Instance.Emit(EEventName.WorldMapSubMapChangedFromUpdate, 0);
			ChangeMultiMapFloor(0, updateMultiMapFloor: false, playSubMapTween);
			UniTaskExtensions.Forget<bool>(SetMultiMapMenuActive(multiMapMenuActive));
			return;
		}
		List<MultiMap> subMapConfigByGroupId = MapConfig.Instance.GetSubMapConfigByGroupId(multiMapGroupId.Value);
		List<MultiMap> list = new List<MultiMap>();
		foreach (MultiMap item in subMapConfigByGroupId)
		{
			MultiMap current = item;
			if (MapModel.Instance.CheckUnlockMultiMapIds(current.Id) || current.Floor == 0)
			{
				list.Add(current);
			}
		}
		subMapConfigByGroupId = list;
		subMapConfigByGroupId.Sort((MultiMap a, MultiMap b) => b.Floor.CompareTo(a.Floor));
		if (subMapConfigByGroupId.Count == 1)
		{
			return;
		}
		int? selectedMultiMapFloorIdInner = null;
		int num = 0;
		if (floor.HasValue)
		{
			for (int num2 = 0; num2 < subMapConfigByGroupId.Count; num2++)
			{
				MultiMap val = subMapConfigByGroupId[num2];
				if (val.Floor == floor.Value)
				{
					selectedMultiMapFloorIdInner = num2;
					num = val.Id;
					break;
				}
			}
		}
		SelectedMultiMapGroupIdInner = multiMapGroupId;
		SelectedMultiMapFloorIdInner = selectedMultiMapFloorIdInner;
		if (selectedMultiMapFloorIdInner.HasValue)
		{
			WorldMapModel.Instance.WorldMapCurrentMultiMapId = num;
			EventSystem.Instance.Emit(EEventName.WorldMapSelectMultiMap, num);
			ChangeMultiMapFloor(selectedMultiMapFloorIdInner.Value, updateMultiMapFloor: false, playSubMapTween);
		}
		UniTaskExtensions.Forget<bool>(SetMultiMapMenuActive(multiMapMenuActive));
		GenericLayout<WorldMapSubMapItem, MultiMap>? multiMapFloorLayout = MultiMapFloorLayout;
		if (multiMapFloorLayout != null)
		{
			UniTaskExtensions.Forget(multiMapFloorLayout.RefreshByDataAsync(subMapConfigByGroupId));
		}
		MultiMapFloorLayout?.SelectGridProxy(selectedMultiMapFloorIdInner.GetValueOrDefault());
		EventSystem.Instance.Emit(EEventName.WorldMapSubMapChangedFromUpdate, selectedMultiMapFloorIdInner.GetValueOrDefault());
	}

	public void DeSelectMultiMapFloor(bool playSubMapTween = true)
	{
		int worldMapFocusMultiMapAreaId = GetWorldMapFocusMultiMapAreaId();
		SelectMultiMapFloor(worldMapFocusMultiMapAreaId, null, null, playSubMapTween);
	}

	[AsyncStateMachine(typeof(_003CSetMultiMapMenuActive_003Ed__23))]
	public UniTask<bool> SetMultiMapMenuActive(bool active)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetMultiMapMenuActive_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.active = active;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetMultiMapMenuActive_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnWorldMapSubMapChanged(int floor)
	{
		OnChangeMultiMapFloor(floor);
	}

	private void OnMultiMapUnlockChanged()
	{
		int? selectedMultiMapFloorIdInner = SelectedMultiMapFloorIdInner;
		if (SelectedMultiMapGroupId.HasValue && selectedMultiMapFloorIdInner.HasValue && selectedMultiMapFloorIdInner != 0)
		{
			WorldMapUiComponent.Map.ShowSubMapTile(SelectedMultiMapGroupId.Value, selectedMultiMapFloorIdInner.Value, fastTween: true);
		}
	}

	private void OnChangeMultiMapFloor(int floor, bool? playShowSubMapTween = null)
	{
		ChangeMultiMapFloor(floor, updateMultiMapFloor: true, playShowSubMapTween ?? true);
		EventSystem.Instance.Emit(EEventName.WorldMapSubMapChangedFromUpdate, floor);
	}

	private void ChangeMultiMapFloor(int floor, bool updateMultiMapFloor, bool? playShowSubMapTween = null)
	{
		if (MultiMapMenuVisible)
		{
			MultiMapFloorLayout?.DeselectCurrentGridProxy();
			MultiMapFloorLayout?.SelectGridProxy(floor);
		}
		SelectedMultiMapFloorIdInner = floor;
		if (!SelectedMultiMapGroupId.HasValue || floor == 0)
		{
			WorldMapUiComponent.Map.HideSubMapTile();
			if (updateMultiMapFloor)
			{
				UpdateMultiMap();
			}
		}
		else
		{
			WorldMapUiComponent.Map.ShowSubMapTile(SelectedMultiMapGroupId.Value, floor, !(playShowSubMapTween ?? true));
		}
	}
}
