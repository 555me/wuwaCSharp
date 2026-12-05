using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlPnlBackpack : UiPanelBase, IDangoBrawlBagDropZoneExtra, IDangoBrawlItemZone
{
	private enum EComponents
	{
		PnlWeightRed,
		PnlWeightBlue,
		TxtWeight,
		ContentBag,
		ContentBagItem,
		ContentGrid,
		ItemGrid,
		PnlCombine,
		ContentCombine,
		TemplateCombine,
		ContentCombineLine,
		TemplateCombineLine,
		PnlUniqueWeapon,
		TxtUniqueWeapon,
		SprUniqueWeapon,
		ItemDetailTips,
		BtnWeightDetail,
		WeightDetailTips,
		BtnUniqueWeaponDetail,
		UniqueWeaponDetailTips,
		SprSlotBg
	}

	[Flags]
	private enum ESlotBgColorReason
	{
		None = 0,
		Dragging = 1,
		Sticky = 2,
		LayerMode = 4
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddItemPanel_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackItemData itemData;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				if (num != 1)
				{
					EDangoBrawlTemplateType myTemplateType = itemData.MyTemplateType;
					UniTask val2;
					if (myTemplateType == EDangoBrawlTemplateType.Bag || myTemplateType != EDangoBrawlTemplateType.Item)
					{
						val2 = dangoBrawlPnlBackpack.CreateBagPanel(itemData);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddItemPanel_003Ed__52>(ref val, ref this);
							return;
						}
						goto IL_0089;
					}
					val2 = dangoBrawlPnlBackpack.CreateBagItemPanel(itemData);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddItemPanel_003Ed__52>(ref val, ref this);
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
				goto end_IL_000e;
				IL_0089:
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
	private struct _003CCreateBagAndBagItemPanels_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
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
				DangoBrawlBackpackData bagpackData = dangoBrawlPnlBackpack.ActData.BagpackData;
				if (bagpackData != null)
				{
					UUIItem? bagTemplate = dangoBrawlPnlBackpack.BagTemplate;
					if (bagTemplate != null)
					{
						bagTemplate.SetUIActive(false);
					}
					UUIItem? bagItemTemplate = dangoBrawlPnlBackpack.BagItemTemplate;
					if (bagItemTemplate != null)
					{
						bagItemTemplate.SetUIActive(false);
					}
					List<UniTask> list = new List<UniTask>();
					List<DangoBrawlBackpackItemData>.Enumerator enumerator = bagpackData.GetItemList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DangoBrawlBackpackItemData current = enumerator.Current;
							list.Add(dangoBrawlPnlBackpack.AddItemPanel(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll(list.ToArray());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBagAndBagItemPanels_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_00f2;
				}
				goto end_IL_000e;
				IL_00f2:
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
	private struct _003CCreateBagItemPanel_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		public DangoBrawlBackpackItemData itemData;

		private DangoBrawlPnlBagItemView _003Cpanel_003E5__2;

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
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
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
				UUIItem bagItemTemplate = dangoBrawlPnlBackpack.BagItemTemplate;
				UUIItem item = dangoBrawlPnlBackpack.GetItem(4);
				if (bagItemTemplate != null && item != null)
				{
					UUIItem val2 = LguiUtil.Instance.CopyItem(bagItemTemplate, (USceneComponent?)(object)item);
					val2.SetUIActive(true);
					_003Cpanel_003E5__2 = new DangoBrawlPnlBagItemView();
					_003Cpanel_003E5__2.SetSourceKind(EDragSourceKind.Bag);
					_003Cpanel_003E5__2.BindData(dangoBrawlPnlBackpack.ActData, itemData, dangoBrawlPnlBackpack.GridSize);
					dangoBrawlPnlBackpack.BagItemPanels.Add(_003Cpanel_003E5__2);
					UniTask val3 = _003Cpanel_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBagItemPanel_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_00f2;
				}
				goto end_IL_000e;
				IL_00f2:
				val.GetResult();
				dangoBrawlPnlBackpack.ViewRegistry?.Register(itemData.MyUid, _003Cpanel_003E5__2);
				dangoBrawlPnlBackpack.ViewRegistry?.ConsumePendingProxy(itemData.MyUid)?.Destroy();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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
	private struct _003CCreateBagPanel_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		public DangoBrawlBackpackItemData itemData;

		private DangoBrawlPnlBagView _003Cpanel_003E5__2;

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
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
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
				UUIItem bagTemplate = dangoBrawlPnlBackpack.BagTemplate;
				UUIItem item = dangoBrawlPnlBackpack.GetItem(3);
				if (bagTemplate != null && item != null)
				{
					UUIItem val2 = LguiUtil.Instance.CopyItem(bagTemplate, (USceneComponent?)(object)item);
					val2.SetUIActive(true);
					_003Cpanel_003E5__2 = new DangoBrawlPnlBagView();
					_003Cpanel_003E5__2.SetSourceKind(EDragSourceKind.Bag);
					_003Cpanel_003E5__2.BindData(dangoBrawlPnlBackpack.ActData, itemData, dangoBrawlPnlBackpack.GridSize);
					dangoBrawlPnlBackpack.BagPanels.Add(_003Cpanel_003E5__2);
					UniTask val3 = _003Cpanel_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBagPanel_003Ed__50>(ref val, ref this);
						return;
					}
					goto IL_00f2;
				}
				goto end_IL_000e;
				IL_00f2:
				val.GetResult();
				dangoBrawlPnlBackpack.ViewRegistry?.Register(itemData.MyUid, _003Cpanel_003E5__2);
				dangoBrawlPnlBackpack.ViewRegistry?.ConsumePendingProxy(itemData.MyUid)?.Destroy();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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
	private struct _003CCreateGridPanels_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018b;
				}
				DangoBrawlBackpackData bagpackData = dangoBrawlPnlBackpack.ActData.BagpackData;
				if (bagpackData != null)
				{
					PanelPos[][] panelPosDoublyList = bagpackData.GetPanelPosDoublyList();
					UUIItem item = dangoBrawlPnlBackpack.GetItem(6);
					UUIItem item2 = dangoBrawlPnlBackpack.GetItem(5);
					item.SetUIActive(false);
					int gridSize = dangoBrawlPnlBackpack.GridSize;
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < panelPosDoublyList.Length; i++)
					{
						for (int j = 0; j < panelPosDoublyList[i].Length; j++)
						{
							UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
							val2.SetUIActive(true);
							val2.SetUIRelativeLocation(new FVector((float)(j * gridSize), (float)(-i * gridSize), 0f));
							DangoBrawlPnlBackpackGrid panel = new DangoBrawlPnlBackpackGrid();
							PanelPos panelPos = panelPosDoublyList[i][j];
							dangoBrawlPnlBackpack.GridPanels[panelPos] = panel;
							list.Add(UniTaskExtensions.ContinueWith(panel.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()), (Action)(() =>
							{
								panel.BindData(panelPos);
							})));
						}
					}
					UniTask val3 = UniTask.WhenAll(list.ToArray());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGridPanels_003Ed__48>(ref val, ref this);
						return;
					}
					goto IL_018b;
				}
				goto end_IL_000e;
				IL_018b:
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
	private struct _003CCreateSmallTips_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlPnlBackpack.WeightDetailTips = new DangoBrawlSmallTips();
					dangoBrawlPnlBackpack.UniqueWeaponDetailTips = new DangoBrawlSmallTips();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dangoBrawlPnlBackpack.WeightDetailTips.CreateByActorAsync(((UActorComponent)dangoBrawlPnlBackpack.GetItem(17)).GetOwner()),
						dangoBrawlPnlBackpack.UniqueWeaponDetailTips.CreateByActorAsync(((UActorComponent)dangoBrawlPnlBackpack.GetItem(19)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSmallTips_003Ed__56>(ref val2, ref this);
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
				dangoBrawlPnlBackpack.WeightDetailTips.SetUiActive(visibility: false);
				dangoBrawlPnlBackpack.UniqueWeaponDetailTips.SetUiActive(visibility: false);
				DangoBrawlSmallTips? weightDetailTips = dangoBrawlPnlBackpack.WeightDetailTips;
				UUIButtonComponent? button = dangoBrawlPnlBackpack.GetButton(16);
				weightDetailTips.SetKeepOpenItem((button != null) ? ((ULGUIBehaviour)button).GetRootComponent() : null);
				DangoBrawlSmallTips? uniqueWeaponDetailTips = dangoBrawlPnlBackpack.UniqueWeaponDetailTips;
				UUIButtonComponent? button2 = dangoBrawlPnlBackpack.GetButton(18);
				uniqueWeaponDetailTips.SetKeepOpenItem((button2 != null) ? ((ULGUIBehaviour)button2).GetRootComponent() : null);
				dangoBrawlPnlBackpack.WeightDetailTips.OnTipsClosed = dangoBrawlPnlBackpack.OnWeightTipsClosed;
				dangoBrawlPnlBackpack.UniqueWeaponDetailTips.OnTipsClosed = dangoBrawlPnlBackpack.OnUniqueWeaponTipsClosed;
				dangoBrawlPnlBackpack.WeightDetailTips.Refresh("DangoBrawlGeneral_1020", "DangoBrawlGeneral_1021");
				dangoBrawlPnlBackpack.UniqueWeaponDetailTips.Refresh("DangoBrawlGeneral_1022", "DangoBrawlGeneral_1023");
				UUIButtonComponent? button3 = dangoBrawlPnlBackpack.GetButton(16);
				if (button3 != null)
				{
					button3.OnPointEnterCallBack.Bind((Action)dangoBrawlPnlBackpack.OnWeightTipsPointEnter);
				}
				if (button3 != null)
				{
					button3.OnPointExitCallBack.Bind((Action)dangoBrawlPnlBackpack.OnWeightTipsPointExit);
				}
				UUIButtonComponent? button4 = dangoBrawlPnlBackpack.GetButton(18);
				if (button4 != null)
				{
					button4.OnPointEnterCallBack.Bind((Action)dangoBrawlPnlBackpack.OnUniqueWeaponTipsPointEnter);
				}
				if (button4 != null)
				{
					button4.OnPointExitCallBack.Bind((Action)dangoBrawlPnlBackpack.OnUniqueWeaponTipsPointExit);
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
	private struct _003CFlushRefreshCombineListAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d4;
					}
					YieldAwaitable val2 = UniTask.Yield();
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFlushRefreshCombineListAsync_003Ed__78>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				dangoBrawlPnlBackpack.CombineListRefreshScheduled = false;
				UniTask val4 = dangoBrawlPnlBackpack.RefreshCombineList();
				val = val4.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFlushRefreshCombineListAsync_003Ed__78>(ref val, ref this);
					return;
				}
				goto IL_00d4;
				IL_00d4:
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
	private struct _003CFlushStarActiveAsync_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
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
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e7;
				}
				YieldAwaitable val2;
				if (!dangoBrawlPnlBackpack.StarActiveFlushScheduled)
				{
					dangoBrawlPnlBackpack.StarActiveFlushScheduled = true;
					val2 = UniTask.Yield();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFlushStarActiveAsync_003Ed__84>(ref val, ref this);
						return;
					}
					goto IL_0086;
				}
				goto end_IL_000e;
				IL_00e7:
				val.GetResult();
				dangoBrawlPnlBackpack.StarActiveFlushScheduled = false;
				if (dangoBrawlPnlBackpack.PendingStarActiveUids.Count != 0)
				{
					HashSet<int> hashSet = new HashSet<int>(dangoBrawlPnlBackpack.PendingStarActiveUids);
					dangoBrawlPnlBackpack.PendingStarActiveUids.Clear();
					List<StarMatch> list = dangoBrawlPnlBackpack.ActData.BagpackData?.CollectStarMatches();
					if (list != null)
					{
						List<StarMatch>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								StarMatch current = enumerator.Current;
								if (hashSet.Contains(current.OwnerUid))
								{
									(dangoBrawlPnlBackpack.FindItemPanel(current.OwnerUid) as DangoBrawlPnlBagItemView)?.PlayStarActiveSeq(current.StarIndex);
								}
								else if (hashSet.Contains(current.SatisfierUid))
								{
									(dangoBrawlPnlBackpack.FindItemPanel(current.OwnerUid) as DangoBrawlPnlBagItemView)?.PlayItemActiveSeq();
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
					}
				}
				goto end_IL_000e;
				IL_0086:
				val.GetResult();
				val2 = UniTask.Yield();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFlushStarActiveAsync_003Ed__84>(ref val, ref this);
					return;
				}
				goto IL_00e7;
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
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c6;
				}
				if (dangoBrawlPnlBackpack.OpenParam is ActivityDangoBrawlData actData)
				{
					dangoBrawlPnlBackpack.ActData = actData;
					dangoBrawlPnlBackpack.CreateCombineEnsureLineHost();
					UniTask val2 = UniTask.WhenAll(new UniTask[4]
					{
						dangoBrawlPnlBackpack.CreateGridPanels(),
						dangoBrawlPnlBackpack.CreateBagAndBagItemPanels(),
						dangoBrawlPnlBackpack.CreateSmallTips(),
						dangoBrawlPnlBackpack.RefreshCombineList()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00c6;
				}
				goto end_IL_000e;
				IL_00c6:
				val.GetResult();
				dangoBrawlPnlBackpack.RefreshWeight();
				dangoBrawlPnlBackpack.RefreshUniqueWeapon();
				EventSystem.Instance.Add(EEventName.OnDangoBrawlSelectionChanged, (Action)dangoBrawlPnlBackpack.OnSelectionChanged);
				EventSystem.Instance.Add(EEventName.OnDangoBrawlShopSold, (Delegate)new Action<int>(dangoBrawlPnlBackpack.OnShopSold));
				EventSystem.Instance.Add(EEventName.OnDangoBrawlShopComposed, (Delegate)new Action<int, int, int, bool, int[], EDragSourceKind[]>(dangoBrawlPnlBackpack.OnDangoBrawlShopComposed));
				EventSystem.Instance.Add(EEventName.OnDangoBrawlBagOperated, (Delegate)new Action<EBagOpKind, int>(dangoBrawlPnlBackpack.OnBagOperated));
				EventSystem.Instance.Add(EEventName.OnDangoBrawlBackpackModified, (Delegate)new Action<EDangoBrawlModifyType, int>(dangoBrawlPnlBackpack.OnDangoBrawlBackpackModified));
				EventSystem.Instance.Add(EEventName.OnDangoBrawlBenchModified, (Delegate)new Action<EDangoBrawlModifyType, int>(dangoBrawlPnlBackpack.OnDangoBrawlBenchModified));
				EventSystem.Instance.Add(EEventName.OnDangoBrawlCostChanged, (Action)dangoBrawlPnlBackpack.OnCostChanged);
				EventSystem.Instance.Add(EEventName.OnDangoBrawlFighterAttrChanged, (Action)dangoBrawlPnlBackpack.OnCostChanged);
				EventSystem.Instance.Add(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(dangoBrawlPnlBackpack.OnInteractionStateChanged));
				EventSystem.Instance.Add(EEventName.OnDangoBrawlBagUpdated, (Action)dangoBrawlPnlBackpack.OnBagUpdated);
				EventSystem.Instance.Add(EEventName.OnDangoBrawlDragBegin, (Delegate)new Action<EDragSourceKind, int>(dangoBrawlPnlBackpack.OnDragBegin));
				EventSystem.Instance.Add(EEventName.OnDangoBrawlDragEndAnyWay, (Action)dangoBrawlPnlBackpack.OnDragEndAnyWay);
				EventSystem.Instance.Add(EEventName.OnDangoBrawlLayerModeChanged, (Delegate)new Action<bool>(dangoBrawlPnlBackpack.OnLayerModeChanged));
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
	private struct _003CPlayComposeFxAsync_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		public int mainUid;

		public EDragSourceKind[] sourceKinds;

		public int[] sourceUids;

		public int uid;

		public bool toBench;

		private DangoBrawlPnlBagItemView _003CmainPanel_003E5__2;

		private bool _003Cplayed_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
			try
			{
				UniTask val;
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						_003CmainPanel_003E5__2 = dangoBrawlPnlBackpack.FindItemPanel(mainUid) as DangoBrawlPnlBagItemView;
						_003Cplayed_003E5__3 = _003CmainPanel_003E5__2 != null;
						if (!_003Cplayed_003E5__3)
						{
							Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[PlayComposeFxAsync] 跳过合成飞行动效：mainUid={mainUid} mainPanel={_003CmainPanel_003E5__2 != null}", default(ReadOnlySpan<(string, object)>));
						}
						if (_003Cplayed_003E5__3)
						{
							FVector combineFxAbsPos = _003CmainPanel_003E5__2.GetCombineFxAbsPos();
							List<UniTask> list = new List<UniTask>();
							for (int i = 0; i < sourceUids.Length; i++)
							{
								if (((i >= sourceKinds.Length) ? EDragSourceKind.Bag : sourceKinds[i]) == EDragSourceKind.Bag && sourceUids[i] != mainUid && dangoBrawlPnlBackpack.FindItemPanel(sourceUids[i]) is DangoBrawlPnlBagItemView dangoBrawlPnlBagItemView)
								{
									list.Add(dangoBrawlPnlBagItemView.PlayCombineSubAsync(combineFxAbsPos));
								}
							}
							if (list.Count > 0)
							{
								val = UniTask.WhenAll((IEnumerable<UniTask>)list);
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayComposeFxAsync_003Ed__73>(ref val2, ref this);
									return;
								}
								goto IL_019a;
							}
						}
						goto IL_01a1;
					}
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0241;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_019a;
				IL_01a1:
				val = UniTask.WhenAll(new UniTask[2]
				{
					dangoBrawlPnlBackpack.PlayMainAndRemoveSourcesAsync(_003Cplayed_003E5__3 ? _003CmainPanel_003E5__2 : null, sourceUids, sourceKinds),
					dangoBrawlPnlBackpack.SpawnNewAndPlayFinishAsync(uid, toBench)
				});
				val2 = val.GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayComposeFxAsync_003Ed__73>(ref val2, ref this);
					return;
				}
				goto IL_0241;
				IL_019a:
				val2.GetResult();
				goto IL_01a1;
				IL_0241:
				val2.GetResult();
				dangoBrawlPnlBackpack.RefreshUniqueWeapon();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmainPanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmainPanel_003E5__2 = null;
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
	private struct _003CPlayMainAndRemoveSourcesAsync_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBagItemView mainItem;

		public EDragSourceKind[] sourceKinds;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		public int[] sourceUids;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (mainItem == null)
					{
						goto IL_007c;
					}
					UniTask val = mainItem.PlayCombineMainAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayMainAndRemoveSourcesAsync_003Ed__74>(ref val2, ref this);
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
				goto IL_007c;
				IL_007c:
				for (int i = 0; i < sourceUids.Length; i++)
				{
					if (((i >= sourceKinds.Length) ? EDragSourceKind.Bag : sourceKinds[i]) == EDragSourceKind.Bag)
					{
						dangoBrawlPnlBackpack.RemoveItemPanel(sourceUids[i]);
					}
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
	private struct _003CRebuildBagViewAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Dictionary<int, DangoBrawlBackpackItemData> newDataMap;

		public HashSet<int> oldUids;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					Dictionary<int, DangoBrawlBackpackItemData>.Enumerator enumerator = newDataMap.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, DangoBrawlBackpackItemData> current = enumerator.Current;
							if (!oldUids.Contains(current.Key))
							{
								DangoBrawlBackpackItemData value = current.Value;
								list.Add(dangoBrawlPnlBackpack.AddItemPanel(value));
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
					if (list.Count <= 0)
					{
						goto IL_00e6;
					}
					UniTask val = UniTask.WhenAll(list.ToArray());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRebuildBagViewAsync_003Ed__42>(ref val2, ref this);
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
				goto IL_00e6;
				IL_00e6:
				dangoBrawlPnlBackpack.RequestRefreshCombineList();
				dangoBrawlPnlBackpack.RefreshWeight();
				dangoBrawlPnlBackpack.RefreshUniqueWeapon();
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
	private struct _003CRefreshCombineList_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBackpack CS_0024_003C_003E8__locals8 = _003C_003E4__this;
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
				List<DangoBrawlCombineItem>.Enumerator enumerator = CS_0024_003C_003E8__locals8.CombineItemPanels.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.Destroy();
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				CS_0024_003C_003E8__locals8.CombineItemPanels.Clear();
				UUIItem item = CS_0024_003C_003E8__locals8.GetItem(9);
				UUIItem item2 = CS_0024_003C_003E8__locals8.GetItem(8);
				if (item != null && item2 != null)
				{
					item.SetUIActive(false);
					DangoBrawlCombineRowData[] combineDataListAll = DangoBrawlCombineUtil.GetCombineDataListAll(CS_0024_003C_003E8__locals8.ActData, new EDragSourceKind[2]
					{
						EDragSourceKind.Bag,
						EDragSourceKind.Bench
					});
					combineDataListAll = Array.FindAll(combineDataListAll, (DangoBrawlCombineRowData d) => !DangoBrawlCombineUtil.IsBlockedByUniqueWeapon(CS_0024_003C_003E8__locals8.ActData, d));
					if (combineDataListAll.Length != 0)
					{
						List<UniTask> list = new List<UniTask>();
						DangoBrawlCombineRowData[] array = combineDataListAll;
						foreach (DangoBrawlCombineRowData dangoBrawlCombineRowData in array)
						{
							UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
							val2.SetUIActive(true);
							DangoBrawlCombineItem combinePanel = new DangoBrawlCombineItem();
							CS_0024_003C_003E8__locals8.CombineItemPanels.Add(combinePanel);
							DangoBrawlCombineRowData capturedData = dangoBrawlCombineRowData;
							list.Add(UniTaskExtensions.ContinueWith(combinePanel.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner(), CS_0024_003C_003E8__locals8.ActData), (Action)(() =>
							{
								combinePanel.Refresh(capturedData);
							})));
						}
						UniTask val3 = UniTask.WhenAll(list.ToArray());
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCombineList_003Ed__79>(ref val, ref this);
							return;
						}
						goto IL_01ba;
					}
				}
				goto end_IL_000e;
				IL_01ba:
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
	private struct _003CSpawnNewAndPlayFinishAsync_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool toBench;

		public DangoBrawlPnlBackpack _003C_003E4__this;

		public int uid;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBackpack dangoBrawlPnlBackpack = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				}
				UniTask val2;
				if (!toBench)
				{
					DangoBrawlBackpackItemData dangoBrawlBackpackItemData = dangoBrawlPnlBackpack.ActData.BagpackData?.GetItem(uid);
					if (dangoBrawlBackpackItemData != null)
					{
						val2 = dangoBrawlPnlBackpack.AddItemPanel(dangoBrawlBackpackItemData);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSpawnNewAndPlayFinishAsync_003Ed__75>(ref val, ref this);
							return;
						}
						goto IL_00a7;
					}
				}
				goto end_IL_000e;
				IL_011b:
				val.GetResult();
				goto end_IL_000e;
				IL_00a7:
				val.GetResult();
				if (dangoBrawlPnlBackpack.FindItemPanel(uid) is DangoBrawlPnlBagItemView dangoBrawlPnlBagItemView)
				{
					val2 = dangoBrawlPnlBagItemView.PlayCombineFinishAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSpawnNewAndPlayFinishAsync_003Ed__75>(ref val, ref this);
						return;
					}
					goto IL_011b;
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

	public ActivityDangoBrawlData ActData;

	private readonly List<DangoBrawlPnlBagView> BagPanels = new List<DangoBrawlPnlBagView>();

	private readonly List<DangoBrawlPnlBagItemView> BagItemPanels = new List<DangoBrawlPnlBagItemView>();

	private readonly List<DangoBrawlCombineItem> CombineItemPanels = new List<DangoBrawlCombineItem>();

	private readonly Dictionary<PanelPos, DangoBrawlPnlBackpackGrid> GridPanels = new Dictionary<PanelPos, DangoBrawlPnlBackpackGrid>();

	private readonly List<DangoBrawlPnlBackpackGrid> HighlightedGrids = new List<DangoBrawlPnlBackpackGrid>();

	private int GridSize;

	private float ItemTipsOffsetY;

	private ESlotBgColorReason SlotBgColorMaskReason;

	private DangoBrawlItemTipsBase? ItemTips;

	private DangoBrawlSmallTips? WeightDetailTips;

	private DangoBrawlSmallTips? UniqueWeaponDetailTips;

	private bool WeightTipsLocked;

	private bool UniqueWeaponTipsLocked;

	private TimerHandle? WeightTipsHoverHideTimer;

	private TimerHandle? UniqueWeaponTipsHoverHideTimer;

	private DangoBrawlCombineEnsureLineHost? CombineEnsureLineHost;

	private UUIItem? BagTemplate;

	private UUIItem? BagItemTemplate;

	private bool CombineListRefreshScheduled;

	private readonly HashSet<int> PendingStarActiveUids = new HashSet<int>();

	private bool StarActiveFlushScheduled;

	private DangoBrawlTouchController? Touch => DangoBrawlModel.Instance.GetTouchController();

	private DangoBrawlItemViewRegistry? ViewRegistry => DangoBrawlModel.Instance.GetViewRegistry();

	public UUIItem? HitItem => GetItem(5);

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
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
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (16, new Action(OnClickWeightDetail));
		num++;
		span2[num] = (18, new Action(OnClickUniqueWeaponDetail));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__26))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlSelectionChanged, (Action)OnSelectionChanged);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopSold, (Delegate)new Action<int>(OnShopSold));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopComposed, (Delegate)new Action<int, int, int, bool, int[], EDragSourceKind[]>(OnDangoBrawlShopComposed));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBagOperated, (Delegate)new Action<EBagOpKind, int>(OnBagOperated));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBackpackModified, (Delegate)new Action<EDangoBrawlModifyType, int>(OnDangoBrawlBackpackModified));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBenchModified, (Delegate)new Action<EDangoBrawlModifyType, int>(OnDangoBrawlBenchModified));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlCostChanged, (Action)OnCostChanged);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlFighterAttrChanged, (Action)OnCostChanged);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(OnInteractionStateChanged));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBagUpdated, (Action)OnBagUpdated);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlDragBegin, (Delegate)new Action<EDragSourceKind, int>(OnDragBegin));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlDragEndAnyWay, (Action)OnDragEndAnyWay);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlLayerModeChanged, (Delegate)new Action<bool>(OnLayerModeChanged));
		ClearHighlight();
		ClearCombineList();
		ClearCombineEnsureLineHost();
		ClearSmallTipsHover();
	}

	public void SetBagTemplate(UUIItem? template)
	{
		BagTemplate = template;
	}

	public void SetBagItemTemplate(UUIItem? template)
	{
		BagItemTemplate = template;
	}

	public void SetItemTips(DangoBrawlItemTipsBase? tips)
	{
		ItemTips = tips;
	}

	public void SetOffsetY(float offsetY)
	{
		ItemTipsOffsetY = offsetY;
	}

	public void SetGridSize(int size)
	{
		GridSize = size;
	}

	public void SetCombineActive(bool active)
	{
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(active);
		}
	}

	public void SetDragOtherVisualState(bool enable, IReadOnlySet<int>? excludeUids = null)
	{
		foreach (DangoBrawlPnlBagView bagPanel in BagPanels)
		{
			if (excludeUids == null || !excludeUids.Contains(bagPanel.MyUid))
			{
				bagPanel.SetDragOtherVisualState(enable);
			}
		}
		foreach (DangoBrawlPnlBagItemView bagItemPanel in BagItemPanels)
		{
			if (excludeUids == null || !excludeUids.Contains(bagItemPanel.MyUid))
			{
				bagItemPanel.SetDragOtherVisualState(enable);
			}
		}
	}

	private void RefreshWeight()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		int num = DangoBrawlModel.Instance.GetDataController()?.GetDisplayCost() ?? 0;
		int num2 = ActData.FightersServerData.GetSelfFighter()?.Cost ?? 0;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{num}/{num2}", true);
		}
		bool flag = num > num2;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			((UUIItem)text2).SetColor(FColor.FromHex(flag ? "ee4d4d" : "ffffff"));
		}
	}

	private void RefreshUniqueWeapon()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		int id = ActData.FightersServerData.GetSelfFighter()?.RoleConfigId ?? 0;
		Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(id);
		int num;
		if (!roleConfigById.HasValue)
		{
			num = 0;
		}
		else
		{
			DangoBrawlRole valueOrDefault = roleConfigById.GetValueOrDefault();
			num = (valueOrDefault.NoSpeItemLimit ? 1 : 0);
		}
		bool flag = (byte)num != 0;
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIText? text = GetText(13);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!flag);
		}
		if (flag)
		{
			return;
		}
		int num2 = 0;
		List<DangoBrawlBackpackItemData> list = ActData.BagpackData?.GetItemList();
		DangoBrawlItem valueOrDefault2;
		if (list != null)
		{
			foreach (DangoBrawlBackpackItemData item2 in list)
			{
				Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(item2.MyConfigId);
				if (itemConfigById.HasValue)
				{
					valueOrDefault2 = itemConfigById.GetValueOrDefault();
					if (valueOrDefault2.IsSpeItem)
					{
						num2++;
					}
				}
			}
		}
		List<DangoBrawlBenchItemData> list2 = ActData.BenchData?.GetItemList();
		if (list2 != null)
		{
			foreach (DangoBrawlBenchItemData item3 in list2)
			{
				Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(item3.MyConfigId);
				if (itemConfigById.HasValue)
				{
					valueOrDefault2 = itemConfigById.GetValueOrDefault();
					if (valueOrDefault2.IsSpeItem)
					{
						num2++;
					}
				}
			}
		}
		UUIText text2 = GetText(13);
		if (text2 != null)
		{
			text2.SetText($"{num2}/1", true);
		}
		if (text2 != null)
		{
			bool flag2 = num2 >= 1;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(flag2, ref val);
		}
	}

	public void RefreshItemTips(int selectedUid, EDangoBrawlTipsOperationMode operationMode)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (selectedUid != -1 && ItemTips != null)
		{
			DangoBrawlViewItemBase dangoBrawlViewItemBase = FindItemPanel(selectedUid);
			if (dangoBrawlViewItemBase != null)
			{
				DangoBrawlItemTipsData data = new DangoBrawlItemTipsData
				{
					ItemId = dangoBrawlViewItemBase.MyConfigId,
					ItemUid = selectedUid,
					From = EDangoBrawlItemTipsFrom.Bag,
					GridItem = dangoBrawlViewItemBase.GetRootItem(),
					GridSize = GridSize,
					ChangeY = ItemTipsOffsetY,
					ShowCombine = true,
					OperationMode = operationMode
				};
				UniTaskExtensions.Forget(ItemTips.RefreshAndShow(data));
			}
		}
	}

	private void ReparentBackToContent(DangoBrawlViewItemBase panel)
	{
		UUIItem rootItem = panel.GetRootItem();
		if (rootItem != null && ((UnrealObject)rootItem).IsValid())
		{
			bool flag = panel.MyType == EDangoBrawlTemplateType.Bag;
			UUIItem item = GetItem(flag ? 3 : 4);
			if (item != null && ((UnrealObject)item).IsValid() && rootItem.GetParentAsUIItem() != item)
			{
				DangoBrawlUtil.ReparentMoveKeepWorld(rootItem, item);
			}
		}
	}

	private DangoBrawlViewItemBase? FindItemPanel(int uid)
	{
		foreach (DangoBrawlPnlBagView bagPanel in BagPanels)
		{
			if (bagPanel.MyUid == uid)
			{
				return bagPanel;
			}
		}
		foreach (DangoBrawlPnlBagItemView bagItemPanel in BagItemPanels)
		{
			if (bagItemPanel.MyUid == uid)
			{
				return bagItemPanel;
			}
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CRebuildBagViewAsync_003Ed__42))]
	private UniTask RebuildBagViewAsync(Dictionary<int, DangoBrawlBackpackItemData> newDataMap, HashSet<int> oldUids)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRebuildBagViewAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.newDataMap = newDataMap;
		obj.oldUids = oldUids;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebuildBagViewAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int GetSelectedBagUid()
	{
		DangoBrawlSelection dangoBrawlSelection = DangoBrawlModel.Instance?.GetTouchController()?.GetContext().GetSelection();
		if (dangoBrawlSelection == null || dangoBrawlSelection.Source != EDragSourceKind.Bag)
		{
			return -1;
		}
		return dangoBrawlSelection.Id;
	}

	public UUIItem? GetFirstCombineItemRootItem()
	{
		if (CombineItemPanels.Count <= 0)
		{
			return null;
		}
		return CombineItemPanels[0].GetRootItem();
	}

	public UUIItem? GetCombineItemRootItem(int index)
	{
		if (index < 0 || index >= CombineItemPanels.Count)
		{
			return null;
		}
		return CombineItemPanels[index].GetRootItem();
	}

	public UUIItem? GetBagRootItem(int index)
	{
		if (index < 0)
		{
			return null;
		}
		List<DangoBrawlPnlBagView> list = new List<DangoBrawlPnlBagView>(BagPanels);
		list.Sort((DangoBrawlPnlBagView a, DangoBrawlPnlBagView b) =>
		{
			PanelPos panelPos = (a.MyItemData as DangoBrawlBackpackItemData)?.MyLeftTopPos ?? default(PanelPos);
			PanelPos panelPos2 = (b.MyItemData as DangoBrawlBackpackItemData)?.MyLeftTopPos ?? default(PanelPos);
			return (panelPos.RowIndex != panelPos2.RowIndex) ? (panelPos.RowIndex - panelPos2.RowIndex) : (panelPos.ColIndex - panelPos2.ColIndex);
		});
		if (index >= list.Count)
		{
			return null;
		}
		return list[index].GetRootItem();
	}

	public UUIItem? GetFirstWeaponWeightRootItem()
	{
		foreach (DangoBrawlPnlBagItemView bagItemPanel in BagItemPanels)
		{
			DangoBrawlItemBase? myItemData = bagItemPanel.MyItemData;
			if (myItemData != null && myItemData.MyType == EDangoBrawlItemType.Weapon)
			{
				return bagItemPanel.GetWeightRootItem();
			}
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CCreateGridPanels_003Ed__48))]
	private UniTask CreateGridPanels()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGridPanels_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGridPanels_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBagAndBagItemPanels_003Ed__49))]
	private UniTask CreateBagAndBagItemPanels()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBagAndBagItemPanels_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBagAndBagItemPanels_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBagPanel_003Ed__50))]
	private UniTask CreateBagPanel(DangoBrawlBackpackItemData itemData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBagPanel_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBagPanel_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBagItemPanel_003Ed__51))]
	private UniTask CreateBagItemPanel(DangoBrawlBackpackItemData itemData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBagItemPanel_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBagItemPanel_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAddItemPanel_003Ed__52))]
	private UniTask AddItemPanel(DangoBrawlBackpackItemData itemData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAddItemPanel_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddItemPanel_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RemoveItemPanel(int uid)
	{
		if (RemoveFromList(BagPanels, uid) || RemoveFromList(BagItemPanels, uid))
		{
			ViewRegistry?.Unregister(uid);
		}
	}

	public void CollectPanelUids(List<int> result)
	{
		foreach (DangoBrawlPnlBagView bagPanel in BagPanels)
		{
			result.Add(bagPanel.MyUid);
		}
		foreach (DangoBrawlPnlBagItemView bagItemPanel in BagItemPanels)
		{
			result.Add(bagItemPanel.MyUid);
		}
	}

	private bool RemoveFromList<T>(List<T> list, int uid) where T : DangoBrawlViewItemBase
	{
		int num = list.FindIndex((T p) => p.MyUid == uid);
		if (num < 0)
		{
			return false;
		}
		list[num].Destroy();
		list.RemoveAt(num);
		DangoBrawlModel.Instance?.GetTouchController()?.GetContext().ClearSelectionIfMatch(EDragSourceKind.Bag, uid);
		return true;
	}

	[AsyncStateMachine(typeof(_003CCreateSmallTips_003Ed__56))]
	private UniTask CreateSmallTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSmallTips_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSmallTips_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearSmallTipsHover()
	{
		CancelWeightTipsHoverHideTimer();
		CancelUniqueWeaponTipsHoverHideTimer();
		WeightTipsLocked = false;
		UniqueWeaponTipsLocked = false;
		UUIButtonComponent? button = GetButton(16);
		if (button != null)
		{
			((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
		}
		if (button != null)
		{
			((FScriptDelegate)button.OnPointExitCallBack).Unbind();
		}
		UUIButtonComponent? button2 = GetButton(18);
		if (button2 != null)
		{
			((FScriptDelegate)button2.OnPointEnterCallBack).Unbind();
		}
		if (button2 != null)
		{
			((FScriptDelegate)button2.OnPointExitCallBack).Unbind();
		}
		if (WeightDetailTips != null)
		{
			WeightDetailTips.OnTipsClosed = null;
		}
		if (UniqueWeaponDetailTips != null)
		{
			UniqueWeaponDetailTips.OnTipsClosed = null;
		}
	}

	private static bool CanHoverSmallTips()
	{
		return !Info.Instance.IsMobileInputModel();
	}

	private void OnWeightTipsPointEnter()
	{
		if (CanHoverSmallTips() && !WeightTipsLocked)
		{
			CancelWeightTipsHoverHideTimer();
			CloseUniqueWeaponSmallTips();
			WeightDetailTips?.Show(locked: false);
		}
	}

	private void OnWeightTipsPointExit()
	{
		if (CanHoverSmallTips() && !WeightTipsLocked)
		{
			ScheduleWeightTipsHoverHide();
		}
	}

	private void OnUniqueWeaponTipsPointEnter()
	{
		if (CanHoverSmallTips() && !UniqueWeaponTipsLocked)
		{
			CancelUniqueWeaponTipsHoverHideTimer();
			CloseWeightSmallTips();
			UniqueWeaponDetailTips?.Show(locked: false);
		}
	}

	private void OnUniqueWeaponTipsPointExit()
	{
		if (CanHoverSmallTips() && !UniqueWeaponTipsLocked)
		{
			ScheduleUniqueWeaponTipsHoverHide();
		}
	}

	private void ScheduleWeightTipsHoverHide()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		CancelWeightTipsHoverHideTimer();
		WeightTipsHoverHideTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			WeightTipsHoverHideTimer = null;
			if (!WeightTipsLocked)
			{
				WeightDetailTips?.Hide();
			}
		}), 50f, (Stat)null, (string)null, true, 1f);
	}

	private void ScheduleUniqueWeaponTipsHoverHide()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		CancelUniqueWeaponTipsHoverHideTimer();
		UniqueWeaponTipsHoverHideTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			UniqueWeaponTipsHoverHideTimer = null;
			if (!UniqueWeaponTipsLocked)
			{
				UniqueWeaponDetailTips?.Hide();
			}
		}), 50f, (Stat)null, (string)null, true, 1f);
	}

	private void CancelWeightTipsHoverHideTimer()
	{
		TimerHandle? weightTipsHoverHideTimer = WeightTipsHoverHideTimer;
		if (weightTipsHoverHideTimer != null)
		{
			weightTipsHoverHideTimer.Remove();
		}
		WeightTipsHoverHideTimer = null;
	}

	private void CancelUniqueWeaponTipsHoverHideTimer()
	{
		TimerHandle? uniqueWeaponTipsHoverHideTimer = UniqueWeaponTipsHoverHideTimer;
		if (uniqueWeaponTipsHoverHideTimer != null)
		{
			uniqueWeaponTipsHoverHideTimer.Remove();
		}
		UniqueWeaponTipsHoverHideTimer = null;
	}

	private void CloseWeightSmallTips()
	{
		CancelWeightTipsHoverHideTimer();
		WeightTipsLocked = false;
		DangoBrawlSmallTips? weightDetailTips = WeightDetailTips;
		if (weightDetailTips != null && weightDetailTips.GetActive())
		{
			WeightDetailTips.Hide();
		}
	}

	private void CloseUniqueWeaponSmallTips()
	{
		CancelUniqueWeaponTipsHoverHideTimer();
		UniqueWeaponTipsLocked = false;
		DangoBrawlSmallTips? uniqueWeaponDetailTips = UniqueWeaponDetailTips;
		if (uniqueWeaponDetailTips != null && uniqueWeaponDetailTips.GetActive())
		{
			UniqueWeaponDetailTips.Hide();
		}
	}

	private void OnWeightTipsClosed()
	{
		WeightTipsLocked = false;
		CancelWeightTipsHoverHideTimer();
	}

	private void OnUniqueWeaponTipsClosed()
	{
		UniqueWeaponTipsLocked = false;
		CancelUniqueWeaponTipsHoverHideTimer();
	}

	private void CreateCombineEnsureLineHost()
	{
		CombineEnsureLineHost = new DangoBrawlCombineEnsureLineHost(ActData, GetItem(11), GetItem(10), GetItem(5), GridSize);
	}

	private void ClearCombineEnsureLineHost()
	{
		CombineEnsureLineHost?.Destroy();
		CombineEnsureLineHost = null;
	}

	[AsyncStateMachine(typeof(_003CPlayComposeFxAsync_003Ed__73))]
	private UniTask PlayComposeFxAsync(int uid, bool toBench, int mainUid, int[] sourceUids, EDragSourceKind[] sourceKinds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayComposeFxAsync_003Ed__73 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uid = uid;
		obj.toBench = toBench;
		obj.mainUid = mainUid;
		obj.sourceUids = sourceUids;
		obj.sourceKinds = sourceKinds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayComposeFxAsync_003Ed__73>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayMainAndRemoveSourcesAsync_003Ed__74))]
	private UniTask PlayMainAndRemoveSourcesAsync(DangoBrawlPnlBagItemView? mainItem, int[] sourceUids, EDragSourceKind[] sourceKinds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMainAndRemoveSourcesAsync_003Ed__74 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mainItem = mainItem;
		obj.sourceUids = sourceUids;
		obj.sourceKinds = sourceKinds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMainAndRemoveSourcesAsync_003Ed__74>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSpawnNewAndPlayFinishAsync_003Ed__75))]
	private UniTask SpawnNewAndPlayFinishAsync(int uid, bool toBench)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSpawnNewAndPlayFinishAsync_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uid = uid;
		obj.toBench = toBench;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSpawnNewAndPlayFinishAsync_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RequestRefreshCombineList()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!CombineListRefreshScheduled)
		{
			CombineListRefreshScheduled = true;
			UniTaskExtensions.Forget(FlushRefreshCombineListAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CFlushRefreshCombineListAsync_003Ed__78))]
	private UniTask FlushRefreshCombineListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFlushRefreshCombineListAsync_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFlushRefreshCombineListAsync_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshCombineList_003Ed__79))]
	private UniTask RefreshCombineList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCombineList_003Ed__79 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCombineList_003Ed__79>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearCombineList()
	{
		foreach (DangoBrawlCombineItem combineItemPanel in CombineItemPanels)
		{
			combineItemPanel.Destroy();
		}
		CombineItemPanels.Clear();
	}

	private void MarkStarActive(int uid)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (uid > 0)
		{
			PendingStarActiveUids.Add(uid);
			UniTaskExtensions.Forget(FlushStarActiveAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CFlushStarActiveAsync_003Ed__84))]
	private UniTask FlushStarActiveAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFlushStarActiveAsync_003Ed__84 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFlushStarActiveAsync_003Ed__84>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCostChanged()
	{
		RefreshWeight();
	}

	private void OnClickWeightDetail()
	{
		CancelWeightTipsHoverHideTimer();
		if (WeightTipsLocked)
		{
			CloseWeightSmallTips();
			return;
		}
		CloseUniqueWeaponSmallTips();
		WeightTipsLocked = true;
		WeightDetailTips?.Show(locked: true);
	}

	private void OnClickUniqueWeaponDetail()
	{
		CancelUniqueWeaponTipsHoverHideTimer();
		if (UniqueWeaponTipsLocked)
		{
			CloseUniqueWeaponSmallTips();
			return;
		}
		CloseWeightSmallTips();
		UniqueWeaponTipsLocked = true;
		UniqueWeaponDetailTips?.Show(locked: true);
	}

	private void OnInteractionStateChanged(EInteractionState state)
	{
		if (state == EInteractionState.Sticky)
		{
			SlotBgColorMaskReason |= ESlotBgColorReason.Sticky;
		}
		else
		{
			SlotBgColorMaskReason &= ~ESlotBgColorReason.Sticky;
		}
		RefreshSlotBgColor();
	}

	private void OnDragBegin(EDragSourceKind source, int configId)
	{
		if (DangoBrawlConfig.Instance.GetItemConfigTypeById(configId) == EDangoBrawlItemType.Bag)
		{
			SlotBgColorMaskReason |= ESlotBgColorReason.Dragging;
		}
		RefreshSlotBgColor();
	}

	private void OnDragEndAnyWay()
	{
		SlotBgColorMaskReason &= ~ESlotBgColorReason.Dragging;
		RefreshSlotBgColor();
	}

	private void OnLayerModeChanged(bool isLayerMode)
	{
		if (isLayerMode)
		{
			SlotBgColorMaskReason |= ESlotBgColorReason.LayerMode;
		}
		else
		{
			SlotBgColorMaskReason &= ~ESlotBgColorReason.LayerMode;
		}
		RefreshSlotBgColor();
	}

	private void RefreshSlotBgColor()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(20);
		if (sprite != null)
		{
			bool flag = SlotBgColorMaskReason != ESlotBgColorReason.None;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag, ref val);
		}
	}

	private void OnSelectionChanged()
	{
		int selectedBagUid = GetSelectedBagUid();
		foreach (DangoBrawlPnlBagView bagPanel in BagPanels)
		{
			bagPanel.SetSelectedVisualState(bagPanel.MyUid == selectedBagUid);
		}
		foreach (DangoBrawlPnlBagItemView bagItemPanel in BagItemPanels)
		{
			bagItemPanel.SetSelectedVisualState(bagItemPanel.MyUid == selectedBagUid);
		}
	}

	private void OnShopSold(int uid)
	{
		RemoveItemPanel(uid);
		RefreshUniqueWeapon();
	}

	private void OnDangoBrawlShopComposed(int mainUid, int uid, int configId, bool toBench, int[] sourceUids, EDragSourceKind[] sourceKinds)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PlayComposeFxAsync(uid, toBench, mainUid, sourceUids, sourceKinds));
	}

	private void OnBagOperated(EBagOpKind kind, int uid)
	{
		if (kind == EBagOpKind.BagToBag)
		{
			DangoBrawlViewItemBase dangoBrawlViewItemBase = FindItemPanel(uid);
			if (dangoBrawlViewItemBase != null)
			{
				ReparentBackToContent(dangoBrawlViewItemBase);
				dangoBrawlViewItemBase.RefreshView();
			}
			else
			{
				FallbackAddItemPanel(uid);
			}
		}
		RefreshUniqueWeapon();
		MarkStarActive(uid);
	}

	private void OnBagUpdated()
	{
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, DangoBrawlBackpackItemData> dictionary = new Dictionary<int, DangoBrawlBackpackItemData>();
		if (ActData.BagpackData != null)
		{
			foreach (DangoBrawlBackpackItemData item in ActData.BagpackData.GetItemList())
			{
				dictionary.Add(item.MyUid, item);
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (DangoBrawlPnlBagView bagPanel in BagPanels)
		{
			hashSet.Add(bagPanel.MyUid);
		}
		foreach (DangoBrawlPnlBagItemView bagItemPanel in BagItemPanels)
		{
			hashSet.Add(bagItemPanel.MyUid);
		}
		foreach (int item2 in hashSet)
		{
			if (!dictionary.ContainsKey(item2))
			{
				RemoveItemPanel(item2);
			}
		}
		foreach (KeyValuePair<int, DangoBrawlBackpackItemData> item3 in dictionary)
		{
			if (!hashSet.Contains(item3.Key))
			{
				continue;
			}
			DangoBrawlViewItemBase dangoBrawlViewItemBase = FindItemPanel(item3.Key);
			if (dangoBrawlViewItemBase != null)
			{
				bool num = !(dangoBrawlViewItemBase.MyItemData is DangoBrawlBackpackItemData dangoBrawlBackpackItemData) || dangoBrawlBackpackItemData.MyLeftTopPos.RowIndex != item3.Value.MyLeftTopPos.RowIndex || dangoBrawlBackpackItemData.MyLeftTopPos.ColIndex != item3.Value.MyLeftTopPos.ColIndex || dangoBrawlBackpackItemData.MyRotation != item3.Value.MyRotation || dangoBrawlBackpackItemData.MyConfigId != item3.Value.MyConfigId;
				dangoBrawlViewItemBase.BindData(ActData, item3.Value, GridSize);
				if (num)
				{
					dangoBrawlViewItemBase.RefreshView();
				}
			}
		}
		UniTaskExtensions.Forget(RebuildBagViewAsync(dictionary, hashSet));
	}

	private void OnDangoBrawlBackpackModified(EDangoBrawlModifyType type, int uid)
	{
		if (type == EDangoBrawlModifyType.Add || type == EDangoBrawlModifyType.Modify)
		{
			MarkStarActive(uid);
		}
		if (type != EDangoBrawlModifyType.Modify)
		{
			RequestRefreshCombineList();
			RefreshBagItemGuideLines();
		}
	}

	private void OnDangoBrawlBenchModified(EDangoBrawlModifyType type, int uid)
	{
		if (type != EDangoBrawlModifyType.Modify)
		{
			RequestRefreshCombineList();
			RefreshBagItemGuideLines();
		}
	}

	private void RefreshBagItemGuideLines()
	{
		foreach (DangoBrawlPnlBagItemView bagItemPanel in BagItemPanels)
		{
			bagItemPanel.RebuildCombineGuideLinesIfShowing();
		}
	}

	public UUIItem? GetGridContainer()
	{
		return GetItem(5);
	}

	public void HighlightGrids(PanelPos[] positions, EDangoBrawlGridState state)
	{
		EDangoBrawlGridState[] array = new EDangoBrawlGridState[positions.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = state;
		}
		HighlightGrids(positions, array);
	}

	public void HighlightGrids(PanelPos[] positions, EDangoBrawlGridState[] states)
	{
		List<DangoBrawlPnlBackpackGrid> list = new List<DangoBrawlPnlBackpackGrid>();
		List<EDangoBrawlGridState> list2 = new List<EDangoBrawlGridState>();
		PanelPos[][] array = ActData.BagpackData?.GetPanelPosDoublyList();
		for (int i = 0; i < positions.Length; i++)
		{
			PanelPos panelPos = positions[i];
			if (array == null || panelPos.RowIndex < 0 || panelPos.RowIndex >= array.Length)
			{
				continue;
			}
			PanelPos[] array2 = array[panelPos.RowIndex];
			if (panelPos.ColIndex >= 0 && panelPos.ColIndex < array2.Length)
			{
				PanelPos key = array2[panelPos.ColIndex];
				if (GridPanels.TryGetValue(key, out DangoBrawlPnlBackpackGrid value))
				{
					list.Add(value);
					list2.Add((i < states.Length) ? states[i] : EDangoBrawlGridState.Default);
				}
			}
		}
		foreach (DangoBrawlPnlBackpackGrid highlightedGrid in HighlightedGrids)
		{
			if (!list.Contains(highlightedGrid))
			{
				highlightedGrid.SetGridState(EDangoBrawlGridState.Default);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			list[j].SetGridState(list2[j]);
		}
		HighlightedGrids.Clear();
		HighlightedGrids.AddRange(list);
	}

	public void ClearHighlight()
	{
		foreach (DangoBrawlPnlBackpackGrid highlightedGrid in HighlightedGrids)
		{
			highlightedGrid.SetGridState(EDangoBrawlGridState.Default);
		}
		HighlightedGrids.Clear();
	}

	public DangoBrawlViewItemBase? DetachPanel(int uid)
	{
		DangoBrawlViewItemBase dangoBrawlViewItemBase = null;
		int num = BagPanels.FindIndex((DangoBrawlPnlBagView p) => p.MyUid == uid);
		int num2 = BagItemPanels.FindIndex((DangoBrawlPnlBagItemView p) => p.MyUid == uid);
		if (num >= 0)
		{
			dangoBrawlViewItemBase = BagPanels[num];
			BagPanels.RemoveAt(num);
		}
		else if (num2 >= 0)
		{
			dangoBrawlViewItemBase = BagItemPanels[num2];
			BagItemPanels.RemoveAt(num2);
		}
		if (dangoBrawlViewItemBase == null)
		{
			return null;
		}
		ViewRegistry?.Unregister(uid);
		Touch?.GetContext().ClearSelectionIfMatch(EDragSourceKind.Bag, uid);
		return dangoBrawlViewItemBase;
	}

	public void AcceptPanel(DangoBrawlViewItemBase panel, DangoBrawlItemBase itemData, bool playEnterSeq = true)
	{
		if (!(itemData is DangoBrawlBackpackItemData dangoBrawlBackpackItemData))
		{
			return;
		}
		UUIItem item = GetItem((dangoBrawlBackpackItemData.MyTemplateType == EDangoBrawlTemplateType.Bag) ? 3 : 4);
		if (item == null)
		{
			return;
		}
		panel.Migrate(item, EDragSourceKind.Bag, dangoBrawlBackpackItemData, GridSize);
		if (!(panel is DangoBrawlPnlBagView item2))
		{
			if (panel is DangoBrawlPnlBagItemView item3)
			{
				BagItemPanels.Add(item3);
			}
		}
		else
		{
			BagPanels.Add(item2);
		}
		ViewRegistry?.Register(dangoBrawlBackpackItemData.MyUid, panel);
		if (panel is ICombineLineOwner owner)
		{
			ViewRegistry?.RegisterLineOwner(dangoBrawlBackpackItemData.MyUid, owner);
		}
	}

	public bool TryRefreshPanel(int uid)
	{
		DangoBrawlViewItemBase dangoBrawlViewItemBase = FindItemPanel(uid);
		if (dangoBrawlViewItemBase == null)
		{
			return false;
		}
		ReparentBackToContent(dangoBrawlViewItemBase);
		dangoBrawlViewItemBase.RefreshView();
		return true;
	}

	public void FallbackAddItemPanel(int uid, bool playEnterSeq = true)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = ActData.BagpackData?.GetItem(uid);
		if (dangoBrawlBackpackItemData != null)
		{
			UniTaskExtensions.Forget(AddItemPanel(dangoBrawlBackpackItemData));
		}
	}
}
