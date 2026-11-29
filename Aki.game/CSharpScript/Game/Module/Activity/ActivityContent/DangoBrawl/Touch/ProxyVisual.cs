using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

public class ProxyVisual : IDragVisual
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateProxyVisualAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ProxyVisual> _003C_003Et__builder;

		public int uid;

		public int configId;

		public UUIItem template;

		public UUIItem container;

		public EDangoBrawlTemplateType type;

		public ActivityDangoBrawlData data;

		private UUIItem _003CitemUi_003E5__2;

		private DangoBrawlViewItemBase _003Cpanel_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ProxyVisual result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					DangoBrawlBackpackItemData itemData = new DangoBrawlBackpackItemData(DangoBrawlBackPackItemServerData.MakeData(uid, configId, new PanelPos(0, 0), EDangoBrawlRotate.Direction0));
					_003CitemUi_003E5__2 = LguiUtil.Instance.CopyItem(template, (USceneComponent?)(object)container);
					_003CitemUi_003E5__2.SetUIActive(true);
					_003Cpanel_003E5__3 = ((type == EDangoBrawlTemplateType.Bag) ? ((DangoBrawlViewItemBase)new DangoBrawlPnlBagView()) : ((DangoBrawlViewItemBase)new DangoBrawlPnlBagItemView()));
					_003Cpanel_003E5__3.SetSourceKind(EDragSourceKind.Shop);
					_003Cpanel_003E5__3.SetFloatingVisualState(val: true);
					_003Cpanel_003E5__3.BindData(data, itemData, 136);
					UniTask val = _003Cpanel_003E5__3.CreateThenShowByActorAsync(((UActorComponent)_003CitemUi_003E5__2).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateProxyVisualAsync_003Ed__25>(ref val2, ref this);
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
				ProxyVisual proxyVisual = new ProxyVisual(_003CitemUi_003E5__2, container, type)
				{
					InnerPanel = _003Cpanel_003E5__3
				};
				_003Cpanel_003E5__3.OnDragSourceBegin();
				result = proxyVisual;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemUi_003E5__2 = null;
				_003Cpanel_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemUi_003E5__2 = null;
			_003Cpanel_003E5__3 = null;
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

	protected readonly UUIItem RootItem;

	protected readonly UUIItem Parent;

	protected DangoBrawlViewItemBase? InnerPanel;

	public int SourceUid => InnerPanel?.MyUid ?? 0;

	public int ConfigId => InnerPanel?.MyConfigId ?? 0;

	public EDragSourceKind Source => EDragSourceKind.Shop;

	public EDangoBrawlTemplateType TemplateType { get; }

	public EDangoBrawlRotate Rotate { get; set; }

	public IDangoBrawlDraggableView DraggableItem => InnerPanel;

	public DragPayloadFollower[] Followers => Array.Empty<DragPayloadFollower>();

	public FVector2D DragAnchorOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	private ProxyVisual(UUIItem rootItem, UUIItem parent, EDangoBrawlTemplateType templateType)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		DragAnchorOffset = new FVector2D(0f, 0f);
		base._002Ector();
		RootItem = rootItem;
		Parent = parent;
		TemplateType = templateType;
	}

	[AsyncStateMachine(typeof(_003CCreateProxyVisualAsync_003Ed__25))]
	public static UniTask<ProxyVisual?> CreateProxyVisualAsync(ActivityDangoBrawlData data, UUIItem template, UUIItem container, int uid, int configId, EDangoBrawlTemplateType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateProxyVisualAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ProxyVisual>.Create();
		obj.data = data;
		obj.template = template;
		obj.container = container;
		obj.uid = uid;
		obj.configId = configId;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateProxyVisualAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public FVector2D GetLguiTopLeft()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)RootItem).IsValid())
		{
			return new FVector2D(0f, 0f);
		}
		return DangoBrawlUtil.GetItemTopLeft(RootItem) ?? new FVector2D(0f, 0f);
	}

	public void MoveTo(FVector2D pointerLguiPos)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (((UnrealObject)RootItem).IsValid() && ((UnrealObject)Parent).IsValid())
		{
			FVector lGUISpaceAbsolutePosition = Parent.GetLGUISpaceAbsolutePosition();
			FVector2D pivot = RootItem.GetPivot();
			float width = RootItem.GetWidth();
			float height = RootItem.GetHeight();
			FVector2D val = DangoBrawlUtil.PointerToItemCenter(pointerLguiPos, DragAnchorOffset);
			float num = val.X + (pivot.X - 0.5f) * width;
			float num2 = val.Y + (pivot.Y - 0.5f) * height;
			RootItem.SetUIRelativeLocation(new FVector(num - lGUISpaceAbsolutePosition.X, num2 - lGUISpaceAbsolutePosition.Y, 0f));
			DraggableItem.OnMoving();
		}
	}

	public void Destroy()
	{
		InnerPanel?.Destroy();
		InnerPanel = null;
	}

	public DangoBrawlViewItemBase DetachInnerPanel()
	{
		DangoBrawlViewItemBase? innerPanel = InnerPanel;
		InnerPanel = null;
		return innerPanel;
	}
}
