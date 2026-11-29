using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlPnlBagView : DangoBrawlViewItemBase
{
	private enum EComponents
	{
		PnlMobileSwitch = 9,
		SprIconMask03,
		SprIconMask02,
		ItemBenchDropFx
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBagView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBagView dangoBrawlPnlBagView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((DangoBrawlViewItemBase)dangoBrawlPnlBagView).OnBeforeStartAsync();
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
				dangoBrawlPnlBagView.InitFxScale();
				EventSystem.Instance.Add(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(dangoBrawlPnlBagView.OnInteractionStateChanged));
				EventSystem.Instance.Add(EEventName.OnDangoBrawlItemHoveredChange, (Delegate)new Action<int, EDragSourceKind>(dangoBrawlPnlBagView.OnItemHoveredChange));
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

	private DangoBrawlBackpackItemData? BagItemData => ItemData as DangoBrawlBackpackItemData;

	private DangoBrawlBenchItemData? BenchItemData => ItemData as DangoBrawlBenchItemData;

	private UUITexture? SprIconMask02 => GetTexture(11);

	private UUITexture? SprIconMask03 => GetTexture(10);

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((10, typeof(UUITexture)));
		ComponentRegisterInfos.Add((11, typeof(UUITexture)));
		ComponentRegisterInfos.Add((9, typeof(UUIItem)));
		ComponentRegisterInfos.Add((12, typeof(UUIItem)));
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

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlItemHoveredChange, (Delegate)new Action<int, EDragSourceKind>(OnItemHoveredChange));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(OnInteractionStateChanged));
	}

	protected override EDangoBrawlRotate GetBoundRotate()
	{
		if (BagItemData != null)
		{
			return BagItemData.MyRotation;
		}
		return BenchItemData?.MyRotation ?? EDangoBrawlRotate.Direction0;
	}

	public override void RefreshView()
	{
		base.RefreshView();
		EDangoBrawlRotate boundRotate = GetBoundRotate();
		RefreshRotation(boundRotate);
		if (ShouldLayoutInGrid())
		{
			RefreshBagPosition();
		}
		RefreshMobileTips();
	}

	protected override void CollectIconTextures(List<UUITexture> textures)
	{
		base.CollectIconTextures(textures);
		if (SprIconMask02 != null)
		{
			textures.Add(SprIconMask02);
		}
		if (SprIconMask03 != null)
		{
			textures.Add(SprIconMask03);
		}
	}

	protected override void RefreshRotation(EDangoBrawlRotate val)
	{
		RefreshPosFromRotate(val);
	}

	private void InitFxScale()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		(int RowSize, int ColSize) boundSize = DangoBrawlUtil.GetBoundSize(DangoBrawlUtil.RotatePanelPosList(ItemData.MyConfigId, GetBoundRotate()));
		int item = boundSize.RowSize;
		int item2 = boundSize.ColSize;
		FVector relativeScale3D = new FVector((float)item2 * 0.5f, (float)item * 0.5f, 1f);
		UUIItem? item3 = GetItem(12);
		if (item3 != null)
		{
			((USceneComponent)item3).SetRelativeScale3D(relativeScale3D);
		}
	}

	private void RefreshBagPosition()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (BagItemData != null && RootItem != null && ((UnrealObject)RootItem).IsValid())
		{
			PanelPos myLeftTopPos = BagItemData.MyLeftTopPos;
			RootItem.SetUIRelativeLocation(new FVector((float)(myLeftTopPos.ColIndex * GridSize), (float)(-myLeftTopPos.RowIndex * GridSize), 0f));
		}
	}

	private void RefreshMobileTips()
	{
		EInputPlatform? eInputPlatform = Touch?.GetInputPlatform();
		UUIItem? item = GetItem(9);
		if (item == null)
		{
			return;
		}
		int uIActive;
		if (eInputPlatform == EInputPlatform.Mobile)
		{
			InteractionStateMachine? fsm = Fsm;
			if (fsm != null && fsm.CheckIsInState(Uid, EInteractionState.Holding))
			{
				uIActive = ((Operations?.CanExecute(EDangoBrawlOptionType.Confim) ?? false) ? 1 : 0);
				goto IL_0077;
			}
		}
		uIActive = 0;
		goto IL_0077;
		IL_0077:
		item.SetUIActive((byte)uIActive != 0);
	}

	protected override void PlayLayerModeSequence(bool isIn)
	{
	}

	protected override void OnPointerEnter(EToggleState _)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (Touch?.GetInputPlatform() != EInputPlatform.Mobile && !DangoBrawlViewManager.TryBlockHoverEffect())
		{
			base.OnPointerEnter(_);
		}
	}

	protected override void OnPointerExit(EToggleState _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.OnPointerExit(_);
	}

	public override void OnDragSourceBegin()
	{
		base.OnDragSourceBegin();
		RefreshMobileTips();
	}

	public override void OnDragSourceEnd()
	{
		base.OnDragSourceEnd();
		RefreshMobileTips();
	}

	private void OnInteractionStateChanged(EInteractionState state)
	{
		RefreshMobileTips();
	}

	private void OnItemHoveredChange(int uid, EDragSourceKind source)
	{
		RefreshMobileTips();
	}
}
