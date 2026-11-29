using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomInteractListItem : UiPanelBase
{
	private enum EComponent
	{
		TogItem,
		TexIcon,
		ItemTagRight,
		ItemTagLeft,
		ItemSpriteEmptyAdd,
		ItemFXSelected
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomInteractListItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomInteractListItem CS_0024_003C_003E8__locals26 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = CS_0024_003C_003E8__locals26.GetItem(2);
					CS_0024_003C_003E8__locals26.SlotIndexPanel = new PhantomInteractListItemSlotIndexPanel();
					UniTask item2 = CS_0024_003C_003E8__locals26.SlotIndexPanel.CreateByResourceIdAsync("UiItem_ItemBSortNumA", item);
					list.Add(item2);
					UUIItem item3 = CS_0024_003C_003E8__locals26.GetItem(3);
					CS_0024_003C_003E8__locals26.SkillTagPanel = new PhantomInteractListItemSkillTagPanel();
					UniTask item4 = CS_0024_003C_003E8__locals26.SkillTagPanel.CreateByResourceIdAsync("UiItem_VisionTag", item3);
					UUIExtendToggle extendToggle = CS_0024_003C_003E8__locals26.GetExtendToggle(0);
					if (extendToggle != null)
					{
						extendToggle.OnHover.Add((Action)(() =>
						{
							if (CS_0024_003C_003E8__locals26.OnHoverCb != null && CS_0024_003C_003E8__locals26.ItemData != null)
							{
								CS_0024_003C_003E8__locals26.OnHoverCb(CS_0024_003C_003E8__locals26.ItemData, arg2: true);
							}
						}));
						extendToggle.OnUnHover.Add((Action)(() =>
						{
							if (CS_0024_003C_003E8__locals26.OnHoverCb != null && CS_0024_003C_003E8__locals26.ItemData != null)
							{
								CS_0024_003C_003E8__locals26.OnHoverCb(CS_0024_003C_003E8__locals26.ItemData, arg2: false);
							}
						}));
						extendToggle.OnPointDownCallBack.Bind((Action<EToggleState>)((EToggleState _) =>
						{
							if (CS_0024_003C_003E8__locals26.OnPointerDownCb != null && CS_0024_003C_003E8__locals26.ItemData != null)
							{
								CS_0024_003C_003E8__locals26.OnPointerDownCb(CS_0024_003C_003E8__locals26.ItemData);
							}
						}));
						extendToggle.OnPointUpCallBack.Bind((Action<EToggleState>)((EToggleState _) =>
						{
							if (CS_0024_003C_003E8__locals26.OnPointerUpCb != null && CS_0024_003C_003E8__locals26.ItemData != null)
							{
								CS_0024_003C_003E8__locals26.OnPointerUpCb(CS_0024_003C_003E8__locals26.ItemData);
							}
						}));
					}
					list.Add(item4);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals26.SkillTagPanel?.SetUiActive(visibility: true);
				CS_0024_003C_003E8__locals26.SeqPlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals26.RootItem);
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
	private struct _003CRefresh_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IPhantomInteractItemData itemData;

		public bool needAnim;

		public PhantomInteractListItem _003C_003E4__this;

		public bool showIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomInteractListItem phantomInteractListItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a9;
				}
				if (itemData != null)
				{
					if (needAnim && phantomInteractListItem.CurrentMonsterId != itemData.MonsterId && itemData.MonsterId != 0)
					{
						phantomInteractListItem.SeqPlayer?.PlayLevelSequenceByName("Cease");
					}
					phantomInteractListItem.CurrentMonsterId = itemData.MonsterId;
					phantomInteractListItem.ItemData = itemData;
					PhantomInteractEditViewModel editViewModel = PhantomInteractModel.Instance.EditViewModel;
					IPhantomInteractGridViewModel phantomInteractGridViewModel = null;
					if (editViewModel.GridViewModelMap.TryGetValue(itemData.MonsterId, out PhantomInteractEditGridViewModel value))
					{
						phantomInteractGridViewModel = value;
					}
					EMediumItemGridPhantomSpecialSkill specialSkill = EMediumItemGridPhantomSpecialSkill.Hide;
					if (phantomInteractGridViewModel != null && phantomInteractGridViewModel.IsSpecial)
					{
						specialSkill = (phantomInteractGridViewModel.IsInArea ? EMediumItemGridPhantomSpecialSkill.ShowAvailable : EMediumItemGridPhantomSpecialSkill.ShowUnavailable);
					}
					phantomInteractListItem.SkillTagPanel?.Refresh(specialSkill);
					if (itemData.MonsterId == 0)
					{
						((UUIItem)phantomInteractListItem.GetTexture(1)).SetUIActive(false);
						phantomInteractListItem.GetItem(4).SetUIActive(true);
						goto IL_01bd;
					}
					phantomInteractListItem.GetItem(4).SetUIActive(false);
					UUITexture texture = phantomInteractListItem.GetTexture(1);
					_ = phantomInteractGridViewModel?.IconPath;
					UniTask val2 = phantomInteractListItem.SetTextureAsync(phantomInteractGridViewModel.IconPath, texture);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_01a9;
				}
				goto end_IL_000e;
				IL_01bd:
				phantomInteractListItem.SlotIndexPanel?.SetUiActive(showIndex);
				if (showIndex)
				{
					phantomInteractListItem.SlotIndexPanel?.SetIndex(itemData.ItemIndex + 1);
				}
				goto end_IL_000e;
				IL_01a9:
				val.GetResult();
				((UUIItem)phantomInteractListItem.GetTexture(1)).SetUIActive(true);
				goto IL_01bd;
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

	private PhantomInteractListItemSlotIndexPanel? SlotIndexPanel;

	private IPhantomInteractItemData? ItemData;

	private PhantomInteractListItemSkillTagPanel? SkillTagPanel;

	private int? CurrentMonsterId;

	private LevelSequencePlayer? SeqPlayer;

	public Action<IPhantomInteractItemData>? OnClickCb;

	public Action<IPhantomInteractItemData, bool>? OnHoverCb;

	public Action<IPhantomInteractItemData>? OnPointerDownCb;

	public Action<IPhantomInteractItemData>? OnPointerUpCb;

	public Action<PhantomInteractListItem, IPhantomInteractItemData, bool>? OnToggleStateChangeCb;

	public int ItemIndex => ItemData?.ItemIndex ?? (-1);

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleStateChange)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	public void DisableToggle()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)2, false, false, false);
		}
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__17))]
	public UniTask Refresh(IPhantomInteractItemData itemData, bool showIndex, bool needAnim = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj.showIndex = showIndex;
		obj.needAnim = needAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetSelected(bool isSelected)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)state == 1;
		if (OnToggleStateChangeCb != null && ItemData != null)
		{
			OnToggleStateChangeCb(this, ItemData, flag);
		}
		if (flag && OnClickCb != null && ItemData != null)
		{
			OnClickCb(ItemData);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.Clear();
		SeqPlayer = null;
	}
}
