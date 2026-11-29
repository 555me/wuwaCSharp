using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographZoneRangeItem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnsureCreatedAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UUIItem rootItem;

		public UUIItem markContainer;

		public GeographZoneRangeItem _003C_003E4__this;

		private int _003Cversion_003E5__2;

		private MarkBlueRangeImageComponent _003Ccomponent_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographZoneRangeItem geographZoneRangeItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				}
				UUIItem val2 = rootItem;
				if (val2 == null || !((UnrealObject)val2).IsValid())
				{
					goto IL_0042;
				}
				UUIItem val3 = markContainer;
				if (val3 == null || !((UnrealObject)val3).IsValid())
				{
					goto IL_0042;
				}
				UUIItem val4 = geographZoneRangeItem.RangeComponent?.GetRootItem();
				if (val4 == null || !((UnrealObject)val4).IsValid() || val4.GetParentAsUIItem() != rootItem)
				{
					geographZoneRangeItem.Destroy();
					_003Cversion_003E5__2 = ++geographZoneRangeItem.CreateVersion;
					_003Ccomponent_003E5__3 = new MarkBlueRangeImageComponent();
					UniTask val5 = _003Ccomponent_003E5__3.CreateByResourceIdAsync("UiItem_ProbeArea", rootItem);
					val = val5.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureCreatedAsync_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_0113;
				}
				result = true;
				goto end_IL_000e;
				IL_0042:
				result = false;
				goto end_IL_000e;
				IL_0113:
				val.GetResult();
				if (_003Cversion_003E5__2 != geographZoneRangeItem.CreateVersion)
				{
					goto IL_0144;
				}
				UUIItem? val6 = _003Ccomponent_003E5__3.GetRootItem();
				if (val6 == null || !((UnrealObject)val6).IsValid())
				{
					goto IL_0144;
				}
				_003Ccomponent_003E5__3.GetRootItem().SetHierarchyIndex(markContainer.GetHierarchyIndex());
				_003Ccomponent_003E5__3.SetUiActive(visibility: false);
				geographZoneRangeItem.RangeComponent = _003Ccomponent_003E5__3;
				result = true;
				goto end_IL_000e;
				IL_0144:
				_003Ccomponent_003E5__3.Destroy();
				result = false;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccomponent_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccomponent_003E5__3 = null;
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

	private MarkBlueRangeImageComponent? RangeComponent;

	private int CreateVersion;

	[AsyncStateMachine(typeof(_003CEnsureCreatedAsync_003Ed__2))]
	public UniTask<bool> EnsureCreatedAsync(UUIItem? rootItem, UUIItem? markContainer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureCreatedAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.rootItem = rootItem;
		obj.markContainer = markContainer;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureCreatedAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetCircle(FVector2D centerMapUi, float radiusMapUi)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		MarkBlueRangeImageComponent? rangeComponent = RangeComponent;
		if (rangeComponent == null)
		{
			return;
		}
		UUIItem? rootItem = rangeComponent.GetRootItem();
		if (((rootItem != null) ? new bool?(((UnrealObject)rootItem).IsValid()) : ((bool?)null)) == true && !(radiusMapUi <= 0f))
		{
			float num = radiusMapUi * 2f;
			RangeComponent.GetRootItem().SetAnchorOffset(centerMapUi);
			UUIItem? rangeArea = RangeComponent.RangeArea;
			if (rangeArea != null)
			{
				rangeArea.SetWidth(num);
			}
			UUIItem? rangeArea2 = RangeComponent.RangeArea;
			if (rangeArea2 != null)
			{
				rangeArea2.SetHeight(num);
			}
			UUITexture? rangeImage = RangeComponent.RangeImage;
			if (rangeImage != null)
			{
				((UUIItem)rangeImage).SetWidth(num);
			}
			UUITexture? rangeImage2 = RangeComponent.RangeImage;
			if (rangeImage2 != null)
			{
				((UUIItem)rangeImage2).SetHeight(num);
			}
		}
	}

	public void SetVisible(bool visible)
	{
		MarkBlueRangeImageComponent? rangeComponent = RangeComponent;
		if (rangeComponent != null)
		{
			UUIItem? rootItem = rangeComponent.GetRootItem();
			if (((rootItem != null) ? new bool?(((UnrealObject)rootItem).IsValid()) : ((bool?)null)) == true)
			{
				RangeComponent.SetUiActive(visible);
			}
		}
	}

	public void Destroy()
	{
		CreateVersion++;
		if (RangeComponent != null)
		{
			RangeComponent.Destroy();
			RangeComponent = null;
		}
	}
}
