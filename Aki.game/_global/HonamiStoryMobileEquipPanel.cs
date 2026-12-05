using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryMobileEquipPanel : HonamiStoryBackpackPanelBase
{
	private enum EDefine
	{
		LevelItem,
		PanelEquipList,
		HonamiStoryRoleItem,
		SpriteMask,
		SpriteState,
		BtnMask,
		ReplaceItem,
		BtnSell,
		BtnSort,
		PanelBottom,
		PanelBg,
		PanelTipsLayout,
		Niagara,
		Content,
		SvList,
		Viewport,
		ValueItem,
		EquipBg
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileEquipPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileEquipPanel honamiStoryMobileEquipPanel = _003C_003E4__this;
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
						goto IL_020f;
					}
					honamiStoryMobileEquipPanel.BackpackData = HonamiStoryModel.Instance.GetPlayerBackpackData();
					List<UniTask> list = new List<UniTask> { honamiStoryMobileEquipPanel.InitRoleEquipItemList() };
					honamiStoryMobileEquipPanel.TeamDataItem = new HonamiStoryBackpackLevelItem(isInDungeon: true);
					list.Add(honamiStoryMobileEquipPanel.TeamDataItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryMobileEquipPanel.GetItem(0)).GetOwner()));
					honamiStoryMobileEquipPanel.InsteadValueItem = new HonamiStoryBackpackInsteadItem();
					list.Add(honamiStoryMobileEquipPanel.InsteadValueItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryMobileEquipPanel.GetItem(6)).GetOwner()));
					honamiStoryMobileEquipPanel.CurrentValueItem = new HonamiStoryBackpackValueCountItem();
					list.Add(honamiStoryMobileEquipPanel.CurrentValueItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryMobileEquipPanel.GetItem(16)).GetOwner()));
					honamiStoryMobileEquipPanel.ButtonLeft = new ButtonItem();
					honamiStoryMobileEquipPanel.ButtonLeft.SetFunction(honamiStoryMobileEquipPanel.OnClickLeft);
					list.Add(honamiStoryMobileEquipPanel.ButtonLeft.CreateThenShowByActorAsync(((UActorComponent)honamiStoryMobileEquipPanel.GetItem(7)).GetOwner()));
					honamiStoryMobileEquipPanel.ButtonRight = new ButtonItem();
					honamiStoryMobileEquipPanel.ButtonRight.SetFunction(honamiStoryMobileEquipPanel.OnClickRight);
					list.Add(honamiStoryMobileEquipPanel.ButtonRight.CreateThenShowByActorAsync(((UActorComponent)honamiStoryMobileEquipPanel.GetItem(8)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__34>(ref val, ref this);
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
				honamiStoryMobileEquipPanel.ButtonLeft.SetLocalTextNew("HonamiStory_QuickEquippedAll");
				honamiStoryMobileEquipPanel.RefreshBottomPanel();
				val2 = honamiStoryMobileEquipPanel.InitBackpackPanel();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__34>(ref val, ref this);
					return;
				}
				goto IL_020f;
				IL_020f:
				val.GetResult();
				honamiStoryMobileEquipPanel.InsteadValueItem.SetVisible(isVisible: false);
				honamiStoryMobileEquipPanel.CurrentValueItem.SetVisible(honamiStoryMobileEquipPanel.ActivityOpen);
				if (honamiStoryMobileEquipPanel.IsShow)
				{
					honamiStoryMobileEquipPanel.ScrollAfterInit();
				}
				honamiStoryMobileEquipPanel.RefreshSelfPanel();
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
	private struct _003CInitBackpackPanel_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileEquipPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileEquipPanel CS_0024_003C_003E8__locals33 = _003C_003E4__this;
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
						goto IL_020a;
					}
					CS_0024_003C_003E8__locals33.BackpackPanel = new HonamiStoryMobileBagInfoPanel();
					CS_0024_003C_003E8__locals33.BackpackPanel.OnEnterGridCb = (HonamiStoryItemGridItem? _1, EHonamiStoryBackpackType _2) =>
					{
						CS_0024_003C_003E8__locals33.OnEnterItem(_1);
					};
					CS_0024_003C_003E8__locals33.BackpackPanel.OnExitGridCb = CS_0024_003C_003E8__locals33.OnExitItem;
					CS_0024_003C_003E8__locals33.BackpackPanel.OnDownGridCb = CS_0024_003C_003E8__locals33.OnExitItem;
					CS_0024_003C_003E8__locals33.BackpackPanel.OnClickedGridCb = CS_0024_003C_003E8__locals33.OnClickedGridCb;
					CS_0024_003C_003E8__locals33.InteractController.RegisterPanel(CS_0024_003C_003E8__locals33.BackpackPanel);
					HonamiStoryModel.Instance.GetBackpackLogic().RegisterPanel(CS_0024_003C_003E8__locals33.BackpackPanel);
					CS_0024_003C_003E8__locals33.BackpackPanel.RegisterDragController(CS_0024_003C_003E8__locals33.InteractController);
					CS_0024_003C_003E8__locals33.BackpackPanel.ScrollView = CS_0024_003C_003E8__locals33.ScrollView;
					CS_0024_003C_003E8__locals33.BackpackPanel.ContentItem = CS_0024_003C_003E8__locals33.ContentItem;
					CS_0024_003C_003E8__locals33.BackpackPanel.ViewportItem = CS_0024_003C_003E8__locals33.ViewportItem;
					CS_0024_003C_003E8__locals33.BackpackPanel.ViewportHeight = CS_0024_003C_003E8__locals33.ViewportHeight;
					CS_0024_003C_003E8__locals33.BackpackPanel.MoveUpItem = CS_0024_003C_003E8__locals33.MoveUpItem;
					CS_0024_003C_003E8__locals33.BackpackPanel.MoveDownItem = CS_0024_003C_003E8__locals33.MoveDownItem;
					CS_0024_003C_003E8__locals33.BackpackPanel.EquipCount = CS_0024_003C_003E8__locals33.RoleEquipItemList.Count;
					CS_0024_003C_003E8__locals33.BackpackPanel.CurrentValueItem = CS_0024_003C_003E8__locals33.CurrentValueItem;
					val2 = CS_0024_003C_003E8__locals33.BackpackPanel.CreateThenShowByResourceIdAsync("PnlBackpackEquipGridList", CS_0024_003C_003E8__locals33.GetItem(13));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBackpackPanel_003Ed__37>(ref val, ref this);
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
				val2 = CS_0024_003C_003E8__locals33.BackpackPanel.Init();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBackpackPanel_003Ed__37>(ref val, ref this);
					return;
				}
				goto IL_020a;
				IL_020a:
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
	private struct _003CInitRoleEquipItem_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryRoleEquipData equipData;

		public HonamiStoryMobileEquipPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileEquipPanel honamiStoryMobileEquipPanel = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					HonamiStoryRoleEquipItem honamiStoryRoleEquipItem = new HonamiStoryRoleEquipItem(equipData)
					{
						OnEnterGridCb = honamiStoryMobileEquipPanel.OnEnterItem,
						OnExitGridCb = honamiStoryMobileEquipPanel.OnExitItem,
						OnDownGridCb = honamiStoryMobileEquipPanel.OnDownItem,
						OnClickedGridCb = honamiStoryMobileEquipPanel.OnClickItem,
						OnMoreClickedCb = null
					};
					honamiStoryMobileEquipPanel.RoleEquipItemList.Add(honamiStoryRoleEquipItem);
					honamiStoryRoleEquipItem.RegisterPanel(honamiStoryMobileEquipPanel);
					UUIItem val = LguiUtil.Instance.CopyItem(honamiStoryMobileEquipPanel.GetItem(2), (USceneComponent?)(object)honamiStoryMobileEquipPanel.GetItem(1));
					UniTask val2 = honamiStoryRoleEquipItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleEquipItem_003Ed__36>(ref val3, ref this);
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
	private struct _003CInitRoleEquipItemList_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileEquipPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileEquipPanel honamiStoryMobileEquipPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d7;
				}
				honamiStoryMobileEquipPanel.GetItem(2).SetUIActive(false);
				List<HonamiStoryRoleEquipData> roleEquipDataList = honamiStoryMobileEquipPanel.BackpackData.GetRoleEquipDataList();
				if (roleEquipDataList.Count != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<HonamiStoryRoleEquipData>.Enumerator enumerator = roleEquipDataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							HonamiStoryRoleEquipData current = enumerator.Current;
							list.Add(honamiStoryMobileEquipPanel.InitRoleEquipItem(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleEquipItemList_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_00d7;
				}
				goto end_IL_000e;
				IL_00d7:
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
	private struct _003CRefreshEquipItem_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileEquipPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileEquipPanel honamiStoryMobileEquipPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = honamiStoryMobileEquipPanel.RefreshRoleEquipItemList();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshEquipItem_003Ed__55>(ref val2, ref this);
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
	private struct _003CRefreshRoleEquipItemList_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileEquipPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileEquipPanel honamiStoryMobileEquipPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<HonamiStoryRoleEquipData> roleEquipDataList = honamiStoryMobileEquipPanel.BackpackData.GetRoleEquipDataList();
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < roleEquipDataList.Count; i++)
					{
						list.Add(honamiStoryMobileEquipPanel.RoleEquipItemList[i].RefreshUiAsync(roleEquipDataList[i]));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleEquipItemList_003Ed__56>(ref val2, ref this);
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool ActivityOpen;

	private double LastClickTime;

	private UUIScrollViewWithScrollbarComponent ScrollView;

	protected UUIItem ViewportItem;

	protected float ViewportHeight;

	public UUIItem ContentItem;

	protected HonamiStoryBackpackLevelItem? TeamDataItem;

	private HonamiStoryPlayerBackpackData BackpackData;

	private readonly List<HonamiStoryRoleEquipItem> RoleEquipItemList = new List<HonamiStoryRoleEquipItem>();

	private HonamiStoryEquipGridItem? HoverItem;

	private HonamiStoryInteractOperateAgent? HoverAgent;

	protected HonamiStoryBackpackInsteadItem? InsteadValueItem;

	protected HonamiStoryBackpackValueCountItem? CurrentValueItem;

	private ButtonItem? ButtonLeft;

	private ButtonItem? ButtonRight;

	private bool CurIsEquipPanel = true;

	private HonamiStoryMobileBagInfoPanel? BackpackPanel;

	public UUIExtendToggle ToggleA;

	public UUIExtendToggle ToggleB;

	public UUIItem MoveUpItem;

	public UUIItem MoveDownItem;

	private bool IsScrollUp;

	private int ScrollSpeed = 10;

	private float CurrentScrollValue;

	private float ScrollThreshold;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUINiagara)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIScrollViewWithScrollbarComponent)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		ScrollSpeed = HonamiStoryConfig.Instance.GetScrollingSpeed();
		ScrollView = GetScrollViewWithScrollbar(14);
		ViewportItem = GetItem(15);
		ContentItem = GetItem(13);
		ViewportHeight = ViewportItem.GetHeight();
		ActivityOpen = HonamiStoryModel.Instance.GetActivityData(needErrorLog: false)?.GetPreGuideQuestFinishState() ?? false;
	}

	protected override void OnBeforeShow()
	{
		RefreshNeedQuickAll();
		AddEventListener();
	}

	protected override void OnAfterShow()
	{
		if (RoleEquipItemList.Count > 0)
		{
			ScrollAfterInit();
		}
	}

	private void AddEventListener()
	{
		((UUIScrollViewComponent)ScrollView).OnScrollValueChange.Bind((Action<FVector2D>)OnScrollValueChange);
		EventSystem.Instance.Add<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, OnHonamiStoryBackpackUpdate);
		EventSystem.Instance.Add<int, int>(EEventName.OnHonamiStoryPowerLevelUpdate, OnPowerLevelChange);
		EventSystem.Instance.Add(EEventName.OnHonamiStorySortSuccess, (Action)OnSortSuccess);
	}

	protected override void OnBeforeHide()
	{
		RemoveEventListener();
	}

	private void RemoveEventListener()
	{
		((FScriptDelegate)((UUIScrollViewComponent)ScrollView).OnScrollValueChange).Unbind();
		EventSystem.Instance.Remove<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, OnHonamiStoryBackpackUpdate);
		EventSystem.Instance.Remove<int, int>(EEventName.OnHonamiStoryPowerLevelUpdate, OnPowerLevelChange);
		EventSystem.Instance.Remove(EEventName.OnHonamiStorySortSuccess, (Action)OnSortSuccess);
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__34))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleEquipItemList_003Ed__35))]
	private UniTask InitRoleEquipItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleEquipItemList_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleEquipItemList_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleEquipItem_003Ed__36))]
	private UniTask InitRoleEquipItem(HonamiStoryRoleEquipData equipData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleEquipItem_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.equipData = equipData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleEquipItem_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBackpackPanel_003Ed__37))]
	private UniTask InitBackpackPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBackpackPanel_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBackpackPanel_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool OnDragBegin(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		RefreshMask(item);
		RefreshScrollMoveState(null);
		return base.OnDragBegin(eventData, item);
	}

	public override bool OnDrag(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		RefreshMask(item);
		return base.OnDrag(eventData, item);
	}

	public override void OnDragEnd(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		RefreshMask(null);
		RefreshScrollMoveState(null);
		base.OnDragEnd(eventData, item);
	}

	public override void OnHover(ULGUIPointerEventData eventData, HonamiStoryInteractOperateAgent operateAgent)
	{
		HonamiStoryEquipGridItem equipItemByEventData = GetEquipItemByEventData(eventData);
		RefreshScrollMoveState(eventData);
		if (HoverItem != equipItemByEventData)
		{
			HoverItem = equipItemByEventData;
			HoverAgent = operateAgent;
			RefreshHoverInfo(equipItemByEventData, operateAgent);
			OnCheckAttrItem(equipItemByEventData, operateAgent);
		}
	}

	public override void OnHoverEnd()
	{
		HoverItem = null;
		HoverAgent = null;
		RefreshScrollMoveState(null);
		RefreshHoverInfo(null, null);
		OnCheckAttrItem(null, null);
	}

	public override int GetBackpackType()
	{
		return (int)BackpackData.GetBackpackType();
	}

	public override bool CheckDragItemInViewport(ULGUIPointerEventData eventData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		FVector offsetVector = HonamiStoryUtil.GetOffsetVector(eventData.GetWorldPointInPlane());
		FVector uIWorldPosition = GetRootItem().GetUIWorldPosition();
		float num = uIWorldPosition.X - GetRootItem().GetWidth() / 2f;
		float num2 = num + GetRootItem().GetWidth();
		float num3 = uIWorldPosition.Z - GetRootItem().GetHeight() / 2f;
		float num4 = num3 + GetRootItem().GetHeight();
		if (offsetVector.X < num || offsetVector.X > num2 || offsetVector.Z < num3 || offsetVector.Z > num4)
		{
			return false;
		}
		return true;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInSameBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase itemData)
	{
		HonamiStoryEquipGridItem equipItemByEventData = GetEquipItemByEventData(eventData);
		if (equipItemByEventData == null || equipItemByEventData.GetData() == itemData)
		{
			return null;
		}
		if (!CheckCanEquipItem(equipItemByEventData, itemData))
		{
			return null;
		}
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = BackpackData.BackpackId;
		HonamiStoryBagUpdateInfo honamiStoryItemSwapInfo = HonamiStoryUtil.GetHonamiStoryItemSwapInfo(itemData, equipItemByEventData.GetPosition());
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemSwapInfo);
		HonamiStoryItemDataBase data = equipItemByEventData.GetData();
		if (data != null)
		{
			HonamiStoryBagUpdateInfo honamiStoryItemSwapInfo2 = HonamiStoryUtil.GetHonamiStoryItemSwapInfo(data, itemData.GetPosition());
			val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemSwapInfo2);
		}
		return val;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInSendBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateData, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		if (operateData == null)
		{
			return null;
		}
		if (exchangeItemSet.Count > 1)
		{
			return null;
		}
		HonamiStoryItemDataBase honamiStoryItemDataBase = null;
		using (HashSet<HonamiStoryItemDataBase>.Enumerator enumerator = exchangeItemSet.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				honamiStoryItemDataBase = enumerator.Current;
			}
		}
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = BackpackData.BackpackId;
		HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(operateData);
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
		if (honamiStoryItemDataBase != null)
		{
			HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(honamiStoryItemDataBase, operateData.GetPosition());
			val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
		}
		return val;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInReceiveBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateData, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		if (operateData == null)
		{
			return null;
		}
		HonamiStoryEquipGridItem equipItemByEventData = GetEquipItemByEventData(eventData);
		if (equipItemByEventData == null)
		{
			return null;
		}
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = BackpackData.BackpackId;
		HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(operateData, equipItemByEventData.GetPosition());
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
		foreach (HonamiStoryItemDataBase item in exchangeItemSet)
		{
			if (item != null)
			{
				HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(item);
				val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
			}
		}
		return val;
	}

	public override HashSet<HonamiStoryItemDataBase>? GetExchangeItemSet(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateItemData)
	{
		HonamiStoryEquipGridItem equipItemByEventData = GetEquipItemByEventData(eventData);
		if (equipItemByEventData == null)
		{
			return null;
		}
		if (!CheckCanEquipItem(equipItemByEventData, operateItemData))
		{
			return null;
		}
		HashSet<HonamiStoryItemDataBase> hashSet = new HashSet<HonamiStoryItemDataBase>();
		HonamiStoryItemDataBase data = equipItemByEventData.GetData();
		if (data == null)
		{
			return hashSet;
		}
		hashSet.Add(data);
		return hashSet;
	}

	public override void OnBackpackLogicStateChange(EHonamiStoryBackpackLogicState state)
	{
		switch (state)
		{
		case EHonamiStoryBackpackLogicState.Normal:
			SetPanelAlpha(state);
			RefreshBottomPanel();
			{
				foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
				{
					roleEquipItem.RefreshState(state);
				}
				break;
			}
		case EHonamiStoryBackpackLogicState.Tips:
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
		{
			foreach (HonamiStoryRoleEquipItem roleEquipItem2 in RoleEquipItemList)
			{
				roleEquipItem2.RefreshState(state);
			}
			break;
		}
		case EHonamiStoryBackpackLogicState.Dragging:
		case EHonamiStoryBackpackLogicState.DraggingPlugins:
			SetPanelAlpha(state);
			RefreshBottomPanel();
			{
				foreach (HonamiStoryRoleEquipItem roleEquipItem3 in RoleEquipItemList)
				{
					roleEquipItem3.RefreshState(state);
				}
				break;
			}
		case EHonamiStoryBackpackLogicState.Instead:
			SetPanelAlpha(state);
			RefreshBottomPanel();
			{
				foreach (HonamiStoryRoleEquipItem roleEquipItem4 in RoleEquipItemList)
				{
					roleEquipItem4.RefreshState(state);
				}
				break;
			}
		}
	}

	public override List<HonamiStoryGridItemBase> GetUpdateContextEffectGridItems(HonamiStoryBagUpdateContext updateContext)
	{
		List<HonamiStoryGridItemBase> list = new List<HonamiStoryGridItemBase>();
		foreach (HonamiStoryBagUpdateInfo item in updateContext.HonamiStoryBagUpdateInfo)
		{
			HonamiStoryItemDataBase itemData = HonamiStoryModel.Instance.GetItemData(item.ItemIncrId);
			if (itemData != null && (item.Type == 0 || item.Type == 1))
			{
				int position = itemData.GetPosition();
				HonamiStoryEquipGridItem equipGridItemByPosition = GetEquipGridItemByPosition(position);
				if (equipGridItemByPosition != null)
				{
					list.Add(equipGridItemByPosition);
				}
			}
		}
		return list;
	}

	private HonamiStoryEquipGridItem? GetEquipGridItemByPosition(int position)
	{
		foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
		{
			foreach (HonamiStoryEquipGridItem pluginItem in roleEquipItem.GetPluginItemList())
			{
				if (pluginItem.GetPosition() == position)
				{
					return pluginItem;
				}
			}
		}
		return null;
	}

	protected void RefreshSelfPanel()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		float height = GetItem(2).GetHeight();
		UActorComponent componentByClass = ((UActorComponent)GetItem(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIVerticalLayout.StaticClass()));
		float spacing = ((UUIVerticalLayout)((componentByClass is UUIVerticalLayout) ? componentByClass : null)).GetSpacing();
		int count = RoleEquipItemList.Count;
		float num = (float)count * height + Math.Max(0f, spacing * (float)(count - 1));
		float num2 = Math.Abs(GetItem(11).GetAnchorOffsetY());
		float num3 = num + num2 * 2f;
		HonamiStoryBackpackData backPackData = HonamiStoryModel.Instance.GetBackPackData(2);
		int num4 = backPackData.GetCellHeight() * backPackData.GetHeightCount(false);
		float height2 = Math.Min(RootItem.GetHeight(), num3 + (float)num4);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetHeight(height2);
		}
	}

	protected void ScrollAfterInit()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			float height = GetItem(11).GetHeight();
			float height2 = ContentItem.GetHeight();
			float height3 = ViewportItem.GetHeight();
			ScrollThreshold = height / (height2 - height3);
			HonamiStoryRoleEquipItem honamiStoryRoleEquipItem = RoleEquipItemList[RoleEquipItemList.Count - 1];
			FVector2D val = new FVector2D();
			ScrollView.ScrollToTop(ref val, honamiStoryRoleEquipItem.GetRootItem(), true);
		}), (Stat)null, (string)null);
	}

	private void RefreshMask(HonamiStoryGridItemBase? item)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			((UUIItem)GetSprite(3)).SetUIActive(false);
			return;
		}
		UUISprite? sprite = GetSprite(3);
		((UUIItem)sprite).SetUIActive(true);
		((UUIItem)sprite).SetWidth(item.GetRootItem().GetWidth());
		((UUIItem)sprite).SetHeight(item.GetRootItem().GetHeight());
		FVector val = ((USceneComponent)item.GetRootItem()).K2_GetComponentLocation();
		((UUIItem)sprite).SetUIWorldLocation(ref val);
	}

	[AsyncStateMachine(typeof(_003CRefreshEquipItem_003Ed__55))]
	public UniTask RefreshEquipItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshEquipItem_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshEquipItem_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleEquipItemList_003Ed__56))]
	private UniTask RefreshRoleEquipItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleEquipItemList_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleEquipItemList_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private HonamiStoryEquipGridItem? GetEquipItemByEventData(ULGUIPointerEventData eventData)
	{
		foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
		{
			if (HonamiStoryUtil.CheckEventDataInItemViewport(eventData, roleEquipItem.GetRootItem(), needOffset: true))
			{
				return roleEquipItem.GetEquipItemByEventData(eventData);
			}
		}
		return null;
	}

	private bool CheckCanEquipItem(HonamiStoryEquipGridItem equipItem, HonamiStoryItemDataBase itemData)
	{
		if (itemData.GetItemType() == EHonamiStoryItemType.Plugin)
		{
			return equipItem.GetIsUnlock();
		}
		return false;
	}

	private void RefreshHoverInfo(HonamiStoryEquipGridItem? item, HonamiStoryInteractOperateAgent operateAgent)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(4);
		if (item == null)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		HonamiStoryItemDataBase operateData = operateAgent.OperateData;
		if (operateData == item.GetData() || operateData == null)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		bool flag = CheckCanEquipItem(item, operateData);
		((UUIItem)sprite).SetUIActive(true);
		((UUIItem)sprite).SetWidth(item.GetRootItem().GetWidth());
		((UUIItem)sprite).SetHeight(item.GetRootItem().GetHeight());
		FVector val = ((USceneComponent)item.GetRootItem()).K2_GetComponentLocation();
		((UUIItem)sprite).SetUIWorldLocation(ref val);
		bool flag2 = flag;
		Nullable val2 = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag2, ref val2);
	}

	protected void SetPanelAlpha(EHonamiStoryBackpackLogicState state)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = state == EHonamiStoryBackpackLogicState.Normal;
		bool flag2 = state == EHonamiStoryBackpackLogicState.Dragging || state == EHonamiStoryBackpackLogicState.DraggingPlugins;
		TeamDataItem?.SetIsEnable(flag | flag2);
		foreach (HonamiStoryRoleEquipItem roleEquipItem in RoleEquipItemList)
		{
			roleEquipItem.SetEnableState(state);
		}
		((ULGUIBehaviour)ToggleA).RootUIComp.Get().SetAlpha((!flag2) ? 1f : 0.4f);
		((ULGUIBehaviour)ToggleB).RootUIComp.Get().SetAlpha((!flag2) ? 1f : 0.4f);
		UUISprite? sprite = GetSprite(17);
		if (sprite != null)
		{
			((UUIItem)sprite).SetAlpha((flag | flag2) ? 1f : 0.4f);
		}
	}

	protected void RefreshBottomPanel()
	{
		EHonamiStoryBackpackLogicState backpackLogicState = HonamiStoryModel.Instance.GetBackpackLogicState();
		bool flag = backpackLogicState == EHonamiStoryBackpackLogicState.Instead;
		bool flag2 = backpackLogicState == EHonamiStoryBackpackLogicState.Dragging || backpackLogicState == EHonamiStoryBackpackLogicState.DraggingPlugins;
		InsteadValueItem?.SetVisible(flag);
		CurrentValueItem?.SetVisible(!flag && ActivityOpen && !CurIsEquipPanel);
		if (!flag)
		{
			string textId = (CurIsEquipPanel ? "HonamiStory_QuickUnloadAll" : "HonamiStory_BackpackSort");
			ButtonRight?.SetLocalTextNew(textId);
		}
		ButtonRight?.SetUiActive(!flag);
		ButtonLeft?.SetUiActive(CurIsEquipPanel && !flag);
		ButtonRight?.SetEnableClick(!flag2);
		ButtonLeft?.SetEnableClick(!flag2);
		float alpha = ((!flag2) ? 1f : 0.4f);
		ButtonItem? buttonRight = ButtonRight;
		if (buttonRight != null)
		{
			buttonRight.GetRootItem().SetAlpha(alpha);
		}
		ButtonItem? buttonLeft = ButtonLeft;
		if (buttonLeft != null)
		{
			buttonLeft.GetRootItem().SetAlpha(alpha);
		}
	}

	protected void RefreshScrollMoveState(ULGUIPointerEventData? eventData)
	{
		if (eventData == null)
		{
			MoveUpItem.SetUIActive(false);
			MoveDownItem.SetUIActive(false);
			return;
		}
		float stretchTop = ContentItem.GetStretchTop();
		bool flag = HonamiStoryUtil.CheckEventDataInItemViewport(eventData, MoveUpItem, needOffset: true) && stretchTop < 0f;
		float stretchBottom = ContentItem.GetStretchBottom();
		bool flag2 = HonamiStoryUtil.CheckEventDataInItemViewport(eventData, MoveDownItem, needOffset: true) && stretchBottom < 0f;
		MoveUpItem.SetUIActive(flag);
		MoveDownItem.SetUIActive(flag2);
		if (flag | flag2)
		{
			float scrollSpeedMulti = GetScrollSpeedMulti(flag, eventData);
			IsScrollUp = flag;
			OnHoveringUpDownPanel(scrollSpeedMulti);
		}
	}

	private void OnHoveringUpDownPanel(float multi)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		FTransform relativeTransform = ((USceneComponent)ContentItem).GetRelativeTransform();
		FVector location = relativeTransform.GetLocation();
		float num = (float)(IsScrollUp ? (-ScrollSpeed) : ScrollSpeed) * multi;
		((UUIScrollViewComponent)ScrollView).SetScrollValue(new FVector2D(0f, Math.Max(0f, location.Y + num)));
		float stretchTop = ContentItem.GetStretchTop();
		float stretchBottom = ContentItem.GetStretchBottom();
		if (IsScrollUp && stretchTop >= 0f)
		{
			MoveUpItem.SetUIActive(false);
		}
		else if (!IsScrollUp && stretchBottom >= 0f)
		{
			MoveDownItem.SetUIActive(false);
		}
	}

	private float GetScrollSpeedMulti(bool isUp, ULGUIPointerEventData eventData)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = (isUp ? MoveUpItem : MoveDownItem);
		FVector offsetVector = HonamiStoryUtil.GetOffsetVector(eventData.GetWorldPointInPlane());
		FVector uIWorldPosition = val.GetUIWorldPosition();
		if (isUp)
		{
			return (!(offsetVector.Z > uIWorldPosition.Z)) ? 1 : 2;
		}
		return (offsetVector.Z > uIWorldPosition.Z) ? 1 : 2;
	}

	private void ToggleUpdateWhenScrollValueChange(Nullable inVector)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (inVector.HasValue)
		{
			float height = GetItem(11).GetHeight();
			float height2 = ContentItem.GetHeight();
			float height3 = ViewportItem.GetHeight();
			ScrollThreshold = height / (height2 - height3);
			CurrentScrollValue = inVector.Value.Y;
			EToggleState val = (EToggleState)((CurrentScrollValue <= ScrollThreshold) ? 1 : 0);
			EToggleState val2 = (EToggleState)(!(CurrentScrollValue <= ScrollThreshold));
			CurIsEquipPanel = CurrentScrollValue <= ScrollThreshold;
			RefreshBottomPanel();
			ToggleA.SetToggleState(val, false, false, false);
			ToggleB.SetToggleState(val2, false, false, false);
		}
	}

	public void RefreshNeedQuickAll()
	{
		if (GetUiNiagara(12) == null)
		{
			return;
		}
		bool flag = ((UUIItem)GetUiNiagara(12)).IsUIActiveSelf();
		bool flag2 = HonamiStoryModel.Instance.QuickAllCheck();
		if (flag2 != flag)
		{
			if (flag2)
			{
				LevelSequencePlayer.PlayLevelSequenceByName("Tips_Rect");
				return;
			}
			LevelSequencePlayer.StopSequenceByKey("Tips_Rect");
			((UUIItem)GetUiNiagara(12)).SetUIActive(false);
		}
		else if (!flag2)
		{
			LevelSequencePlayer.StopSequenceByKey("Tips_Rect");
			((UUIItem)GetUiNiagara(12)).SetUIActive(false);
		}
	}

	public void OnClickedEquipToggle()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)((CurrentScrollValue <= ScrollThreshold) ? 1 : 0);
		ToggleA.SetToggleState(val, false, false, false);
		FVector2D val2 = new FVector2D();
		ScrollView.ScrollToTop(ref val2, GetItem(11), true);
	}

	public void OnClickedBackpackToggle()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(!(CurrentScrollValue <= ScrollThreshold));
		ToggleB.SetToggleState(val, false, false, false);
		FVector2D val2 = new FVector2D();
		ScrollView.ScrollToTop(ref val2, BackpackPanel.GetRootItem(), true);
	}

	private void OnPowerLevelChange(int oldValue, int newValue)
	{
		RefreshNeedQuickAll();
		TeamDataItem.RefreshPowerLevel(oldValue != newValue, oldValue < newValue, oldValue, newValue);
	}

	private void OnSortSuccess()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((UUIScrollViewComponent)ScrollView).StopMovement();
		FVector2D val = new FVector2D();
		ScrollView.ScrollToTop(ref val, BackpackPanel.GetRootItem(), true);
	}

	private void OnHonamiStoryBackpackUpdate(HonamiStoryBagUpdateContext updateContext)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (updateContext.BackPackConfigId != BackpackData.BackpackId)
		{
			return;
		}
		UniTaskExtensions.ContinueWith(RefreshEquipItem(), (Action)(() =>
		{
			foreach (HonamiStoryGridItemBase updateContextEffectGridItem in GetUpdateContextEffectGridItems(updateContext))
			{
				updateContextEffectGridItem.PlayPosChangeSweepAnimation();
			}
		}));
	}

	private void OnScrollValueChange(FVector2D inVector)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		ToggleUpdateWhenScrollValueChange(inVector);
		HonamiStoryModel.Instance.GetInteractController().RefreshSelectedUiItem();
		BackpackPanel.UpdateViewportItems();
		if (HoverItem != null)
		{
			RefreshHoverInfo(HoverItem, HoverAgent);
		}
	}

	private void OnClickLeft(int _)
	{
		double now = Time.Instance.Now;
		if (!(now - LastClickTime < 300.0))
		{
			LastClickTime = now;
			HonamiStoryBackpackLogicController backpackLogic = HonamiStoryModel.Instance.GetBackpackLogic();
			switch (backpackLogic.GetLogicState())
			{
			case EHonamiStoryBackpackLogicState.Normal:
				HonamiStoryModel.Instance.ApplyQuickAll();
				break;
			case EHonamiStoryBackpackLogicState.Tips:
			case EHonamiStoryBackpackLogicState.TipsWithPlugins:
				backpackLogic?.CloseTips();
				break;
			}
		}
	}

	private void OnClickRight(int _)
	{
		double now = Time.Instance.Now;
		if (now - LastClickTime < 300.0)
		{
			return;
		}
		LastClickTime = now;
		HonamiStoryBackpackLogicController backpackLogic = HonamiStoryModel.Instance.GetBackpackLogic();
		switch (backpackLogic.GetLogicState())
		{
		case EHonamiStoryBackpackLogicState.Normal:
			if (CurIsEquipPanel)
			{
				HonamiStoryModel.Instance.QuickUnloadAllSlot();
			}
			else
			{
				HonamiStoryModel.Instance.SortBackpack();
			}
			break;
		case EHonamiStoryBackpackLogicState.Tips:
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
			backpackLogic?.CloseTips();
			break;
		}
	}
}
