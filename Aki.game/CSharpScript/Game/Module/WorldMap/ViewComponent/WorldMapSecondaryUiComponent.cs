using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.Base;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.WorldMap.SubViews.MapMarkToggle;
using CSharpScript.Game.Module.WorldMap.SubViews.TrackMenu;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.ViewComponent;

public class WorldMapSecondaryUiComponent(OneOf<MapComponent, MapComponentContainer, MapEntity> parent) : MapComponent(parent)
{
	public static class EPropertyType
	{
		public const int ExtraSecondaryUiOpen = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenUi_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapSecondaryUiComponent _003C_003E4__this;

		public ESecondaryPanel type;

		public UUIItem parent;

		public object[] parameters;

		private WorldMapSecondaryUi _003Cobj_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapSecondaryUiComponent worldMapSecondaryUiComponent = _003C_003E4__this;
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
						goto IL_0185;
					}
					_003Cobj_003E5__2 = null;
					if (worldMapSecondaryUiComponent.SecondaryPanels.TryGetValue(type, out WorldMapSecondaryUi value))
					{
						_003Cobj_003E5__2 = value;
					}
					if (_003Cobj_003E5__2 != null)
					{
						_003Cobj_003E5__2.MarkForOpen();
						goto IL_0115;
					}
					Func<UiPanelBase> func = WorldMapSecondaryPanelCtorMap.Map[type];
					_003Cobj_003E5__2 = (WorldMapSecondaryUi)func();
					worldMapSecondaryUiComponent.SecondaryPanels[type] = _003Cobj_003E5__2;
					_003Cobj_003E5__2.MarkForOpen();
					val2 = _003Cobj_003E5__2.CreateByResourceIdAsync(_003Cobj_003E5__2.GetResourceId(), parent);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenUi_003Ed__22>(ref val, ref this);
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
				goto IL_0115;
				IL_0185:
				val.GetResult();
				goto end_IL_000e;
				IL_0115:
				BaseMap map = worldMapSecondaryUiComponent.WorldMapUiComponent.Map;
				val2 = _003Cobj_003E5__2.ShowPanel(map, parameters);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenUi_003Ed__22>(ref val, ref this);
					return;
				}
				goto IL_0185;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cobj_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cobj_003E5__2 = null;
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

	private readonly OrderedDictionary<ESecondaryPanel, WorldMapSecondaryUi> SecondaryPanels = new OrderedDictionary<ESecondaryPanel, WorldMapSecondaryUi>();

	public override EMapComponent ComponentType => EMapComponent.WorldMapSecondaryUi;

	public bool ExtraSecondaryUiOpen
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			return PropertyMap.TryGet(OneOf<int, string>.op_Implicit(0), OneOf<Vector2D, bool, int, string, float>.op_Implicit(false)).AsT2;
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			PropertyMap.Set(OneOf<int, string>.op_Implicit(0), OneOf<Vector2D, bool, int, string, float>.op_Implicit(value));
		}
	}

	public bool IsSecondaryUiOpening
	{
		get
		{
			if (!ExtraSecondaryUiOpen)
			{
				return IsInternalSecondaryUiOpen();
			}
			return true;
		}
	}

	private WorldMapUiEntity? WorldMapUiComponent
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (!(Parent.AsT3 is WorldMapUiEntity result))
			{
				LogError((ELogAuthor)87, "[地图系统]->二级界面组件没有附加到容器下！", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return result;
		}
	}

	public bool IsInternalSecondaryUiOpen()
	{
		foreach (WorldMapSecondaryUi value in SecondaryPanels.Values)
		{
			if (!value.IsUiCloseComplete)
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnRemove()
	{
		SecondaryPanels.Clear();
	}

	public void ShowPanel(MarkItem clickedItem, UUIItem parent, int customPanelMode = 1)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ESecondaryPanel secondaryUiType = clickedItem.GetSecondaryUiType();
		OpenUi(secondaryUiType, parent, clickedItem, customPanelMode);
	}

	public void ShowMarkMenu(UUIItem parent, List<MarkItem> markItems)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		OpenUi(ESecondaryPanel.MarkMenuPanel, parent, markItems);
	}

	public void ShowTrackMenu(UUIItem parent, List<ITrackMenuItemData> markItems)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		OpenUi(ESecondaryPanel.TrackMenuPanel, parent, markItems);
	}

	public void ShowWorldMapNotePanel(UUIItem parent, List<IMapNoteParams> mapNoteParamList)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		OpenUi(ESecondaryPanel.WorldMapNotePanel, parent, mapNoteParamList);
	}

	public void ShowMapMarkTogglePanel(UUIItem parent, List<IMapMarkToggleItemData>? markToggleDataList = null, List<IMapMarkProgressItemData>? markProgressDataList = null)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		OpenUi(ESecondaryPanel.MapMarkTogglePanel, parent, markToggleDataList, markProgressDataList);
	}

	public void ShowMapPeriodicActivityPanel(UUIItem parent)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		OpenUi(ESecondaryPanel.ActivityListPanel, parent);
	}

	public void ShowAberrantWeatherPanel(UUIItem parent)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		OpenUi(ESecondaryPanel.AberrantWeatherPanel, parent);
	}

	public void ShowQuickNavigate(UUIItem parent, List<MarkItem> navigateMarkItems)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OpenUi(ESecondaryPanel.QuickNavigatePanel, parent, navigateMarkItems));
	}

	[AsyncStateMachine(typeof(_003COpenUi_003Ed__22))]
	public UniTask OpenUi(ESecondaryPanel type, UUIItem parent, params object[] parameters)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COpenUi_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj.parent = parent;
		obj.parameters = parameters;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenUi_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseUi(Action callback, bool playSequence = true)
	{
		foreach (WorldMapSecondaryUi value in SecondaryPanels.Values)
		{
			UUIItem rootItem = value.GetRootItem();
			if (value.IsUiOpen && rootItem != null)
			{
				value.CloseWithCallBack(callback, playSequence);
				break;
			}
		}
	}

	public UUIItem? GetSecondaryPanelGuideFocusUiItem(ESecondaryPanel panelIndex)
	{
		if (SecondaryPanels.TryGetValue(panelIndex, out WorldMapSecondaryUi value))
		{
			return value.GetGuideFocusUiItem();
		}
		return null;
	}

	public void AllSecondaryPanelsUpdateMap()
	{
		BaseMap map = WorldMapUiComponent.Map;
		foreach (WorldMapSecondaryUi value in SecondaryPanels.Values)
		{
			value.UpdateMap(map);
		}
	}

	public bool CheckSecondaryUiIsOpen(ESecondaryPanel type)
	{
		if (SecondaryPanels.TryGetValue(type, out WorldMapSecondaryUi value))
		{
			return value.IsUiOpen;
		}
		return false;
	}
}
