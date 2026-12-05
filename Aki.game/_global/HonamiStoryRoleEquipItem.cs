using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryRoleEquipItem : UiPanelBase
{
	private enum EComponent
	{
		BtnHead,
		SpriteRoleEmpty,
		TexRole,
		WeaponItem,
		PluginRoot,
		BtnMore
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRolePluginItem_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<HonamiStoryEquipGridItem> _003C_003Et__builder;

		public HonamiStoryRoleEquipItem _003C_003E4__this;

		private HonamiStoryEquipGridItem _003CpluginItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryRoleEquipItem honamiStoryRoleEquipItem = _003C_003E4__this;
			HonamiStoryEquipGridItem result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CpluginItem_003E5__2 = new HonamiStoryEquipGridItem(needItem: false);
					_003CpluginItem_003E5__2.OnEnterGridCb = honamiStoryRoleEquipItem.OnEnterGrid;
					_003CpluginItem_003E5__2.OnExitGridCb = honamiStoryRoleEquipItem.OnExitGrid;
					_003CpluginItem_003E5__2.OnDownGridCb = honamiStoryRoleEquipItem.OnDownGrid;
					_003CpluginItem_003E5__2.OnClickedGridCb = honamiStoryRoleEquipItem.OnClickedGrid;
					UniTask val = _003CpluginItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_HonamiStoryGrid", honamiStoryRoleEquipItem.GetItem(4));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRolePluginItem_003Ed__24>(ref val2, ref this);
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
				result = _003CpluginItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpluginItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpluginItem_003E5__2 = null;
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
	private struct _003CInitRolePluginItem_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryRoleEquipItem _003C_003E4__this;

		public int index;

		private Awaiter<HonamiStoryEquipGridItem> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryRoleEquipItem honamiStoryRoleEquipItem = _003C_003E4__this;
			try
			{
				Awaiter<HonamiStoryEquipGridItem> val;
				if (num != 0)
				{
					val = honamiStoryRoleEquipItem.CreateRolePluginItem().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HonamiStoryEquipGridItem>, _003CInitRolePluginItem_003Ed__21>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStoryEquipGridItem result = val.GetResult();
				HonamiStoryPlayerBackpackData playerBackpackData = HonamiStoryModel.Instance.GetPlayerBackpackData();
				result.GetRootItem().SetWidth((float)playerBackpackData.GetCellWidth());
				result.GetRootItem().SetHeight((float)playerBackpackData.GetCellHeight());
				result.RegisterPanel(honamiStoryRoleEquipItem.Panel);
				result.SetPosition(honamiStoryRoleEquipItem.RoleEquipData.GetHonamiStoryPluginPosition(index));
				honamiStoryRoleEquipItem.RolePluginItemList.Add(result);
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
	private struct _003CInitRolePluginItemList_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryRoleEquipItem _003C_003E4__this;

		private List<HonamiStoryEquipItemData?> _003CpluginList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryRoleEquipItem honamiStoryRoleEquipItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CpluginList_003E5__2 = honamiStoryRoleEquipItem.RoleEquipData.GetPluginList();
					List<UniTask> list = new List<UniTask>();
					honamiStoryRoleEquipItem.RolePluginItemList.Clear();
					for (int i = 0; i < _003CpluginList_003E5__2.Count; i++)
					{
						list.Add(honamiStoryRoleEquipItem.InitRolePluginItem(i));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRolePluginItemList_003Ed__20>(ref val2, ref this);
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
				for (int j = 0; j < _003CpluginList_003E5__2.Count; j++)
				{
					honamiStoryRoleEquipItem.RolePluginItemList[j].Refresh(_003CpluginList_003E5__2[j], -1);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpluginList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpluginList_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryRoleEquipItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryRoleEquipItem honamiStoryRoleEquipItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask> { honamiStoryRoleEquipItem.InitRolePluginItemList() };
					honamiStoryRoleEquipItem.WeaponItem = new HonamiStoryWeaponToggleItem();
					honamiStoryRoleEquipItem.WeaponItem.BindWeaponToggleClick(honamiStoryRoleEquipItem.OnClickedWeaponItem);
					list.Add(honamiStoryRoleEquipItem.WeaponItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryRoleEquipItem.GetItem(3)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
	private struct _003CRefreshPluginItemList_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryRoleEquipItem _003C_003E4__this;

		private List<HonamiStoryEquipItemData?> _003CpluginList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryRoleEquipItem honamiStoryRoleEquipItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CpluginList_003E5__2 = honamiStoryRoleEquipItem.RoleEquipData.GetPluginList();
					if (honamiStoryRoleEquipItem.RolePluginItemList.Count >= _003CpluginList_003E5__2.Count)
					{
						goto IL_00d5;
					}
					List<UniTask> list = new List<UniTask>();
					for (int i = honamiStoryRoleEquipItem.RolePluginItemList.Count; i < _003CpluginList_003E5__2.Count; i++)
					{
						list.Add(honamiStoryRoleEquipItem.InitRolePluginItem(i));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPluginItemList_003Ed__23>(ref val2, ref this);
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
				goto IL_00d5;
				IL_00d5:
				for (int j = 0; j < _003CpluginList_003E5__2.Count; j++)
				{
					HonamiStoryEquipItemData data = _003CpluginList_003E5__2[j];
					honamiStoryRoleEquipItem.RolePluginItemList[j].Refresh(data, -1);
					honamiStoryRoleEquipItem.RolePluginItemList[j].Show();
				}
				if (honamiStoryRoleEquipItem.RolePluginItemList.Count > _003CpluginList_003E5__2.Count)
				{
					for (int k = _003CpluginList_003E5__2.Count; k < honamiStoryRoleEquipItem.RolePluginItemList.Count; k++)
					{
						honamiStoryRoleEquipItem.RolePluginItemList[k].Hide();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpluginList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpluginList_003E5__2 = null;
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
	private struct _003CRefreshUiAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryRoleEquipItem _003C_003E4__this;

		public HonamiStoryRoleEquipData equipData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryRoleEquipItem honamiStoryRoleEquipItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryRoleEquipItem.RoleEquipData = equipData;
					UniTask val = honamiStoryRoleEquipItem.RefreshPluginItemList();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshUiAsync_003Ed__22>(ref val2, ref this);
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
				honamiStoryRoleEquipItem.RefreshRoleItem();
				honamiStoryRoleEquipItem.RefreshWeaponItem();
				honamiStoryRoleEquipItem.RefreshBtnMoreVisible();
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

	public Action<HonamiStoryItemGridItem?>? OnEnterGridCb;

	public Action? OnExitGridCb;

	public Action? OnDownGridCb;

	public Action<HonamiStoryItemGridItem?, Vector2D, Vector2D>? OnClickedGridCb;

	public Action<HonamiStoryRoleEquipItem>? OnMoreClickedCb;

	private HonamiStoryBackpackPanelBase Panel;

	private readonly List<HonamiStoryEquipGridItem> RolePluginItemList = new List<HonamiStoryEquipGridItem>();

	private HonamiStoryWeaponToggleItem? WeaponItem;

	private bool IsRoleTipsOpen;

	private HonamiStoryRoleEquipData RoleEquipData;

	public HonamiStoryRoleEquipItem(HonamiStoryRoleEquipData roleEquipData)
	{
		RoleEquipData = roleEquipData;
	}

	public void RegisterPanel(HonamiStoryBackpackPanelBase panel)
	{
		Panel = panel;
	}

	public HonamiStoryRoleEquipData GetRoleEquipData()
	{
		return RoleEquipData;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnRoleItemClicked)),
			(5, new Action(OnClickedMore))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnHonamiStoryBackpackClickWeapon, (Action)OnAfterClickedWeaponItem);
	}

	protected override void OnBeforeShow()
	{
		RefreshRoleItem();
		RefreshWeaponItem();
		RefreshBtnMoreVisible();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryBackpackClickWeapon, (Action)OnAfterClickedWeaponItem);
	}

	private void RefreshRoleItem()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		int roleId = RoleEquipData.GetRoleId();
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(roleId <= 0);
		}
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(roleId > 0);
		}
		if (roleId <= 0)
		{
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (roleConfig.HasValue)
		{
			RoleSkinData roleSkinDataByRoleId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(roleId);
			RoleInfo value;
			string roleHeadIconLarge;
			if (roleSkinDataByRoleId == null)
			{
				value = roleConfig.Value;
				roleHeadIconLarge = value.RoleHeadIconLarge;
			}
			else
			{
				RoleSkin roleSkinConfig = roleSkinDataByRoleId.GetRoleSkinConfig();
				roleHeadIconLarge = roleSkinConfig.RoleHeadIconLarge;
			}
			string path = roleHeadIconLarge;
			UUITexture? texture2 = GetTexture(2);
			value = roleConfig.Value;
			SetRoleIconByRoleIdOrSkinId(path, texture2, roleId, value.SkinId);
		}
	}

	[AsyncStateMachine(typeof(_003CInitRolePluginItemList_003Ed__20))]
	private UniTask InitRolePluginItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRolePluginItemList_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRolePluginItemList_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRolePluginItem_003Ed__21))]
	private UniTask InitRolePluginItem(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRolePluginItem_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRolePluginItem_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshUiAsync_003Ed__22))]
	public UniTask RefreshUiAsync(HonamiStoryRoleEquipData equipData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshUiAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.equipData = equipData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshUiAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshPluginItemList_003Ed__23))]
	private UniTask RefreshPluginItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPluginItemList_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPluginItemList_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateRolePluginItem_003Ed__24))]
	private UniTask<HonamiStoryEquipGridItem> CreateRolePluginItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRolePluginItem_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<HonamiStoryEquipGridItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRolePluginItem_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public HonamiStoryEquipGridItem? GetEquipItemByEventData(ULGUIPointerEventData eventData)
	{
		foreach (HonamiStoryEquipGridItem rolePluginItem in RolePluginItemList)
		{
			if (HonamiStoryUtil.CheckEventDataInItemViewport(eventData, rolePluginItem.GetRootItem(), needOffset: true))
			{
				return rolePluginItem;
			}
		}
		return null;
	}

	public List<HonamiStoryEquipGridItem> GetPluginItemList()
	{
		return RolePluginItemList;
	}

	public void SetRoleTipOpenState(bool isOpen)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		bool btnMoreShowVisible = GetBtnMoreShowVisible();
		IsRoleTipsOpen = isOpen;
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(btnMoreShowVisible && !isOpen);
		}
	}

	private void RefreshBtnMoreVisible()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		bool btnMoreShowVisible = GetBtnMoreShowVisible();
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(btnMoreShowVisible && !IsRoleTipsOpen);
		}
	}

	private bool GetBtnMoreShowVisible()
	{
		if (!HonamiStoryModel.Instance.GetBackpackLogic().IsBackpackView() && HonamiStoryUtil.IsMobileView())
		{
			return false;
		}
		bool flag = RoleEquipData.GetWeaponId() <= 0;
		bool flag2 = RoleEquipData.GetEquipItemDataList().Count == 0;
		return !(flag & flag2);
	}

	private void OnEnterGrid(HonamiStoryItemGridItem? item)
	{
		OnEnterGridCb?.Invoke(item);
	}

	private void OnExitGrid()
	{
		OnExitGridCb?.Invoke();
	}

	private void OnDownGrid()
	{
		OnDownGridCb?.Invoke();
	}

	private void OnClickedGrid(HonamiStoryItemGridItem? item, Vector2D loc, Vector2D size)
	{
		OnClickedGridCb?.Invoke(item, loc, size);
	}

	public void SetEnableState(EHonamiStoryBackpackLogicState state)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		bool flag = state == EHonamiStoryBackpackLogicState.Normal;
		bool flag2 = state == EHonamiStoryBackpackLogicState.Dragging || state == EHonamiStoryBackpackLogicState.DraggingPlugins;
		float alpha = ((flag | flag2) ? 1f : 0.4f);
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetAlpha(alpha);
		}
		UUIButtonComponent? button2 = GetButton(0);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetRaycastTarget(flag);
		}
		WeaponItem?.SetIsEnable(flag);
		UUIButtonComponent? button3 = GetButton(5);
		if (button3 != null)
		{
			((ULGUIBehaviour)button3).RootUIComp.Get().SetAlpha(alpha);
		}
		UUIButtonComponent? button4 = GetButton(5);
		if (button4 != null)
		{
			((ULGUIBehaviour)button4).RootUIComp.Get().SetRaycastTarget(flag);
		}
		bool flag3 = (flag2 | flag) || state == EHonamiStoryBackpackLogicState.Instead;
		float alpha2 = (flag3 ? 1f : 0.4f);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetAlpha(alpha2);
		}
		foreach (HonamiStoryEquipGridItem rolePluginItem in RolePluginItemList)
		{
			rolePluginItem.SetIsEnable(flag3);
		}
	}

	public void RefreshState(EHonamiStoryBackpackLogicState state)
	{
		foreach (HonamiStoryEquipGridItem rolePluginItem in RolePluginItemList)
		{
			rolePluginItem.Refresh(rolePluginItem.GetData(), -1);
		}
	}

	private void OnClickedMore()
	{
		switch (HonamiStoryModel.Instance.GetBackpackLogicState())
		{
		case EHonamiStoryBackpackLogicState.Normal:
			if (OnMoreClickedCb != null)
			{
				OnMoreClickedCb(this);
			}
			break;
		case EHonamiStoryBackpackLogicState.Tips:
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
			HonamiStoryModel.Instance.GetBackpackLogic()?.CloseTips();
			break;
		}
	}

	private void OnRoleItemClicked()
	{
		bool flag = CheckChangeRoleFunctionOpen();
		bool flag2 = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		HonamiStoryModel.Instance.AddLevel = new int[2] { 90, 90 };
		if (flag2 || !flag)
		{
			HandleSpecialRoleSelected();
		}
		else
		{
			HandleNormalRoleSelected();
		}
	}

	private void ConfirmCallback(int targetRoleId)
	{
		HonamiStoryModel.Instance.AddLevel = new int[2] { -1, -1 };
		int[] allRoleIdList = HonamiStoryModel.Instance.GetAllRoleIdList();
		int roleId = RoleEquipData.GetRoleId();
		if (roleId == targetRoleId)
		{
			int num = ListExtensions.IndexOf<int>((IReadOnlyList<int>)allRoleIdList, roleId);
			if (num != -1)
			{
				allRoleIdList[num] = 0;
			}
		}
		else
		{
			HonamiStoryRoleEquipData? roleEquipDataByRoleId = HonamiStoryModel.Instance.GetRoleEquipDataByRoleId(targetRoleId);
			int num2 = ListExtensions.IndexOf<int>((IReadOnlyList<int>)allRoleIdList, targetRoleId);
			int num3 = ListExtensions.IndexOf<int>((IReadOnlyList<int>)allRoleIdList, roleId);
			if (roleEquipDataByRoleId != null)
			{
				allRoleIdList[num2] = roleId;
			}
			allRoleIdList[num3] = targetRoleId;
		}
		HonamiStoryController.Instance.RequestHonamiStoryEquipRole(allRoleIdList);
	}

	private string? GetConfirmButtonTextFunction(int roleConfigId)
	{
		if (roleConfigId == 0)
		{
			return null;
		}
		int roleId = RoleEquipData.GetRoleId();
		if (roleId == 0)
		{
			return "JoinText";
		}
		if (roleId == roleConfigId)
		{
			return "GoDownText";
		}
		return "ChangeText";
	}

	private bool IsNeedRevive(int roleConfigId)
	{
		RoleDataBase? roleDataById = RoleModel.Instance.GetRoleDataById(roleConfigId);
		if ((roleDataById == null || !roleDataById.IsTrialRole()) && FormationModel.Instance.IsRoleDead(roleConfigId))
		{
			return true;
		}
		return false;
	}

	private bool CanJoinTeam(int roleId)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CheckChangeRoleFunctionOpen();
		bool flag2 = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		if (!flag | flag2)
		{
			return false;
		}
		int roleId2 = RoleEquipData.GetRoleId();
		if (roleId == roleId2)
		{
			return true;
		}
		RoleDataBase roleDataBase = RoleModel.Instance?.GetRoleDataById(roleId);
		if (FormationModel.Instance.IsRoleDead(roleId) && (roleDataBase == null || !roleDataBase.IsTrialRole()))
		{
			return false;
		}
		for (int i = 0; i < 3; i++)
		{
			int num = HonamiStoryModel.Instance.GetRoleEquipDataByPosition(i)?.GetRoleId() ?? 0;
			RoleDataBase roleDataBase2 = RoleModel.Instance?.GetRoleDataById(num);
			TrialRoleInfo value;
			if (roleDataBase2 != null && roleDataBase2.IsTrialRole())
			{
				Nullable val = RoleConfig.Instance?.GetTrialRoleConfig(num);
				if (val.HasValue)
				{
					value = val.Value;
					if (value.ParentId == roleId)
					{
						return false;
					}
				}
			}
			if (roleDataBase == null || !roleDataBase.IsTrialRole())
			{
				continue;
			}
			Nullable val2 = RoleConfig.Instance?.GetTrialRoleConfig(roleId);
			if (val2.HasValue)
			{
				value = val2.Value;
				if (num == value.ParentId)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void OnBackCallback()
	{
		int[] allRoleIdList = HonamiStoryModel.Instance.GetAllRoleIdList();
		for (int i = 0; i < allRoleIdList.Length; i++)
		{
			RoleDataBase? roleDataBase = RoleModel.Instance?.GetRoleDataById(allRoleIdList[i]);
			if ((roleDataBase == null || !roleDataBase.IsTrialRole()) && RoleModel.Instance?.GetRoleInstanceById(allRoleIdList[i]) == null)
			{
				HonamiStoryModel.Instance.UpdateRoleByPosition(0, i);
			}
		}
		RefreshRoleItem();
		HonamiStoryModel.Instance.AddLevel = new int[2] { -1, -1 };
	}

	private bool CheckChangeRoleFunctionOpen()
	{
		return FunctionModel.Instance.IsOpen(10111);
	}

	private void HandleSpecialRoleSelected()
	{
		bool isInDungeon = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		int roleId = RoleEquipData.GetRoleId();
		int position = RoleEquipData.GetPosition();
		int[] allRoleIdList = HonamiStoryModel.Instance.GetAllRoleIdList();
		List<RoleDataBase> list = new List<RoleDataBase>();
		int[] array = allRoleIdList;
		foreach (int id in array)
		{
			RoleDataBase roleDataBase = RoleModel.Instance?.GetRoleDataById(id);
			if (roleDataBase != null)
			{
				list.Add(roleDataBase);
			}
		}
		TeamRoleSelectViewData teamRoleSelectViewData = new TeamRoleSelectViewData(EFilterSortGroupId.EditFormation, roleId, list, null, null, position + 1);
		teamRoleSelectViewData.FormationRoleList = allRoleIdList;
		teamRoleSelectViewData.IsNeedRevive = IsNeedRevive;
		teamRoleSelectViewData.BackCallBack = OnBackCallback;
		teamRoleSelectViewData.ForFunction = ETeamRoleUseFunction.HonamiStory;
		teamRoleSelectViewData.ShowLockPanel = (int num) => true;
		teamRoleSelectViewData.GetLockTextCallBack = (int num) => isInDungeon ? "HonamiStory_UnableSwitch1" : "HonamiStory_UnableSwitch2";
		RoleController.Instance.OpenTeamRoleSelectView(teamRoleSelectViewData);
		AudioSystem.Instance.PostEvent("play_ui_honamistory_roleselect_page_start");
	}

	private void HandleNormalRoleSelected()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		int roleId = RoleEquipData.GetRoleId();
		int position = RoleEquipData.GetPosition();
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData(needErrorLog: false);
		if (activityData == null)
		{
			return;
		}
		Nullable val = InstanceDungeonConfig.Instance?.GetConfig(activityData.AreaInstId);
		if (!val.HasValue)
		{
			return;
		}
		FormationConfig instance = FormationConfig.Instance;
		Nullable val2;
		InstanceDungeon value;
		if (instance == null)
		{
			val2 = null;
		}
		else
		{
			value = val.Value;
			val2 = instance.GetFightFormationConfig(value.FightFormationId);
		}
		Nullable val3 = val2;
		if (!val3.HasValue)
		{
			return;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("dungeonId", activityData.AreaInstId);
		ref(string, object) reference = ref buffer[1];
		value = val.Value;
		reference = ("formationId", value.FightFormationId);
		instance2.Info((ELogModule)284, (ELogAuthor)79, "OnRoleItemClicked 编队配置信息", (ReadOnlySpan<(string, object)>)buffer);
		FightFormation value2 = val3.Value;
		int[] array = value2.TrialRole();
		value2 = val3.Value;
		int[] array2 = value2.LimitRole();
		List<int> list = new List<int>();
		List<RoleDataBase> list2 = new List<RoleDataBase>();
		int[] array3 = array2;
		foreach (int num in array3)
		{
			RoleInstance roleInstance = RoleModel.Instance?.GetRoleInstanceById(num);
			if (roleInstance != null)
			{
				list.Add(num);
				list2.Add(roleInstance);
			}
		}
		array3 = array;
		foreach (int id in array3)
		{
			Nullable val4 = RoleConfig.Instance?.GetTrialRoleConfigByGroupId(id);
			if (!val4.HasValue)
			{
				continue;
			}
			TrialRoleInfo value3 = val4.Value;
			int parentId = value3.ParentId;
			if (!list.Contains(parentId))
			{
				RoleModel instance3 = RoleModel.Instance;
				object obj;
				if (instance3 == null)
				{
					obj = null;
				}
				else
				{
					value3 = val4.Value;
					obj = instance3.GetRoleDataById(value3.Id);
				}
				RoleDataBase roleDataBase = (RoleDataBase)obj;
				if (roleDataBase != null)
				{
					list2.Add(roleDataBase);
				}
			}
		}
		list2.Sort((RoleDataBase a, RoleDataBase b) => a.IsTrialRole() ? 1 : (-1));
		TeamRoleSelectViewData teamRoleSelectViewData = new TeamRoleSelectViewData(EFilterSortGroupId.EditFormation, roleId, list2, ConfirmCallback, null, position + 1);
		teamRoleSelectViewData.FormationRoleList = HonamiStoryModel.Instance.GetAllRoleIdList();
		teamRoleSelectViewData.IsNeedRevive = IsNeedRevive;
		teamRoleSelectViewData.GetConfirmButtonTextCallBack = GetConfirmButtonTextFunction;
		teamRoleSelectViewData.GetConfirmButtonEnableCallBack = CanJoinTeam;
		teamRoleSelectViewData.CanJoinTeam = CanJoinTeam;
		teamRoleSelectViewData.BackCallBack = OnBackCallback;
		teamRoleSelectViewData.ForFunction = ETeamRoleUseFunction.HonamiStory;
		RoleController.Instance.OpenTeamRoleSelectView(teamRoleSelectViewData);
		AudioSystem.Instance.PostEvent("play_ui_honamistory_roleselect_page_start");
	}

	private void OnClickedWeaponItem(HonamiStoryWeaponToggleItem selectedWeaponItem)
	{
		int weaponId = RoleEquipData.GetWeaponId();
		bool flag = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		if ((weaponId <= 0) & flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoWeaponEquip");
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryWeaponSelectView, RoleEquipData);
		WeaponItem?.ResetToggleState();
	}

	private void OnAfterClickedWeaponItem()
	{
		WeaponItem?.SetNewItemShow(needEmit: false);
	}

	private void RefreshWeaponItem()
	{
		int weaponId = RoleEquipData.GetWeaponId();
		HonamiStoryWeaponToggleItemData data = new HonamiStoryWeaponToggleItemData
		{
			WeaponId = weaponId,
			EquipData = RoleEquipData,
			UseWay = EHonamiStoryWeaponUseWay.Equip
		};
		WeaponItem?.Refresh(data, isSelected: false, 0);
	}

	public (UUIItem, UUIItem)? GuideFindPluginItemWithId(int id)
	{
		foreach (HonamiStoryEquipGridItem rolePluginItem in RolePluginItemList)
		{
			HonamiStoryItemDataBase data = rolePluginItem.GetData();
			if (data != null && data.GetItemId() == id)
			{
				UUIItem val = rolePluginItem.GetItemGridItem()?.GetRootItem();
				if (val == null)
				{
					return null;
				}
				return (val, val);
			}
		}
		return null;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "AddBtn")
		{
			foreach (HonamiStoryEquipGridItem rolePluginItem in RolePluginItemList)
			{
				UUIItem[] guideUiItemAndUiItemForShowEx = rolePluginItem.GetGuideUiItemAndUiItemForShowEx(configParams);
				if (guideUiItemAndUiItemForShowEx != null && guideUiItemAndUiItemForShowEx.Length != 0)
				{
					return guideUiItemAndUiItemForShowEx;
				}
			}
		}
		return null;
	}
}
