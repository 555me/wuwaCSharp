using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballRoleSelectView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponent
	{
		CaptionItem,
		RoleLoopScrollView,
		RoleTemplateItem,
		RoleSpineItem,
		NameText,
		BdItem,
		LevelText,
		BdBgTexture,
		BackButton,
		FilterSortItem
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshRole_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass21_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass21_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshRoleByRoleDataAsync(obj.roleItemData);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshRole_003Eb__0_003Ed>(ref val2, ref this);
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

		public PinballRoleSelectView _003C_003E4__this;

		public IPinballRoleSelectGridItemData roleItemData;

		[AsyncStateMachine(typeof(_003C_003CRefreshRole_003Eb__0_003Ed))]
		internal UniTask _003CRefreshRole_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshRole_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshRole_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleSelectView CS_0024_003C_003E8__locals26 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals26.OpenData = CS_0024_003C_003E8__locals26.OpenParam as IPinballRoleSelectViewOpenData;
					UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals26.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(2)).GetOwner();
					CS_0024_003C_003E8__locals26.RoleScrollView = new LoopScrollView<PinballRoleSelectGridItem, IPinballRoleSelectGridItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals26.CreateRoleSelectGridItem, isAsync: true);
					CS_0024_003C_003E8__locals26.FilterSortEntrance = new FilterSortEntrance<IPinballRoleSelectGridItemData>(CS_0024_003C_003E8__locals26.GetItem(9), (List<IPinballRoleSelectGridItemData> list, bool isOutSideChange, EFilterSortType operationType) =>
					{
						CS_0024_003C_003E8__locals26.UpdateRoleList(list, isOutSideChange, operationType);
					});
					CS_0024_003C_003E8__locals26.RoleSpineItem = new PinballRoleSpineItem();
					CS_0024_003C_003E8__locals26.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals26.BdItem = new PinballRoleBdItem();
					CS_0024_003C_003E8__locals26.BuildAllRoleDataList();
					CS_0024_003C_003E8__locals26.FilterSortEntrance.UpdateData(EFilterSortGroupId.PinballRoleSelect, CS_0024_003C_003E8__locals26.AllGridDataList);
					CS_0024_003C_003E8__locals26.SetSelectedRoleDataByRoleId(CS_0024_003C_003E8__locals26.OpenData.SelectedRoleId);
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						CS_0024_003C_003E8__locals26.RoleSpineItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals26.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals26.BdItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(5)).GetOwner()),
						CS_0024_003C_003E8__locals26.RoleScrollView.RefreshByDataAsync(CS_0024_003C_003E8__locals26.CurShowGridDataList),
						CS_0024_003C_003E8__locals26.RefreshRoleAsync()
					});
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
	private struct _003CRefreshRoleAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleSelectView pinballRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				if (pinballRoleSelectView.SelectedIndex >= 0 && pinballRoleSelectView.SelectedIndex < pinballRoleSelectView.CurShowGridDataList.Count)
				{
					IPinballRoleSelectGridItemData gridData = pinballRoleSelectView.CurShowGridDataList[pinballRoleSelectView.SelectedIndex];
					UniTask val2 = pinballRoleSelectView.RefreshRoleByRoleDataAsync(gridData);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_009a;
				}
				goto end_IL_000e;
				IL_009a:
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
	private struct _003CRefreshRoleByRoleDataAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IPinballRoleSelectGridItemData gridData;

		public PinballRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleSelectView pinballRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019b;
				}
				PinballRoleDataBase roleData = gridData.RoleData;
				Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(roleData.GetId());
				if (pinballRoleConfigById.HasValue)
				{
					string roleNameByPinballRoleConfig = PinballModel.Instance.GetRoleNameByPinballRoleConfig(pinballRoleConfigById.Value);
					LguiUtil.Instance.SetLocalTextNew(pinballRoleSelectView.GetText(4), roleNameByPinballRoleConfig);
					bool flag = roleData.IsLocked();
					UUIText text = pinballRoleSelectView.GetText(6);
					if (!flag)
					{
						LguiUtil.Instance.SetLocalTextNew(text, "Pinball_Character_List_01", new _003C_003Ez__ReadOnlySingleElementList<object>(roleData.GetLevel()));
					}
					else
					{
						LguiUtil.Instance.SetLocalTextNew(text, "Pinball_Character_List_02");
					}
					PinballRoleBdItem? bdItem = pinballRoleSelectView.BdItem;
					PinballRoleConfig value;
					if (bdItem != null)
					{
						value = pinballRoleConfigById.Value;
						bdItem.RefreshByBdId(value.Bd);
					}
					PinballConfig instance = PinballConfig.Instance;
					value = pinballRoleConfigById.Value;
					Nullable pinballBdConfigById = instance.GetPinballBdConfigById(value.Bd);
					UniTask[] array = new UniTask[2]
					{
						pinballRoleSelectView.RoleSpineItem?.RefreshRoleAsync(roleData.GetId()) ?? UniTask.CompletedTask,
						default
					};
					PinballBdConfig value2 = pinballBdConfigById.Value;
					array[1] = pinballRoleSelectView.SetTextureAsync(value2.BigIcon, pinballRoleSelectView.GetTexture(7));
					UniTask val2 = UniTask.WhenAll(array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleByRoleDataAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_019b;
				}
				goto end_IL_000e;
				IL_019b:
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

	protected IPinballRoleSelectViewOpenData? OpenData;

	protected List<IPinballRoleSelectGridItemData> AllGridDataList = new List<IPinballRoleSelectGridItemData>();

	protected List<IPinballRoleSelectGridItemData> CurShowGridDataList = new List<IPinballRoleSelectGridItemData>();

	protected int SelectedIndex;

	protected int SelectedRoleId;

	protected IPinballRoleSelectGridItemData? SelectedRoleData;

	protected PopupCaptionItem? CaptionItem;

	protected LoopScrollView<PinballRoleSelectGridItem, IPinballRoleSelectGridItemData>? RoleScrollView;

	protected PinballRoleSpineItem? RoleSpineItem;

	protected PinballRoleBdItem? BdItem;

	protected FilterSortEntrance<IPinballRoleSelectGridItemData>? FilterSortEntrance;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnBackButtonClick));
		BtnBindInfo = list2;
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

	protected override void OnBeforeShow()
	{
		RoleScrollView.ResetGridController();
	}

	protected void BuildAllRoleDataList()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (OpenData == null)
		{
			return;
		}
		AllGridDataList.Clear();
		PinballModel instance = PinballModel.Instance;
		foreach (PinballRoleDataBase roleData in OpenData.RoleDataList)
		{
			PinballRoleConfig config = roleData.GetConfig();
			TableTextArgNew bottomText = (roleData.IsLocked() ? new TableTextArgNew(instance.GetRoleNameByPinballRoleConfig(config)) : new TableTextArgNew("Pinball_Character_List_01", roleData.GetLevel()));
			PinballItemDataRole itemData = new PinballItemDataRole
			{
				Type = EPinballItemType.Role,
				Id = roleData.GetId(),
				BdId = config.Bd,
				IsLocked = roleData.IsLocked(),
				IsUnavailable = roleData.IsLocked(),
				BottomText = bottomText
			};
			List<int> list = new List<int>();
			int pinballClassLength = config.PinballClassLength;
			for (int i = 0; i < pinballClassLength; i++)
			{
				list.Add(config.PinballClass(i));
			}
			int[] formationRoleIds = OpenData.FormationRoleIds;
			int formationIndex = ((formationRoleIds != null) ? ListExtensions.IndexOf<int>((IReadOnlyList<int>)formationRoleIds, roleData.GetId()) : (-1));
			PinballRoleSelectGridItemData item = new PinballRoleSelectGridItemData
			{
				RoleData = roleData,
				ItemData = itemData,
				ClassIdList = list,
				IsSelected = false,
				FormationIndex = formationIndex
			};
			AllGridDataList.Add(item);
		}
	}

	public bool SetSelectedRoleDataByRoleId(int roleId)
	{
		int num = CurShowGridDataList.FindIndex((IPinballRoleSelectGridItemData role) => role.RoleData.GetId() == roleId);
		if (num < 0)
		{
			return false;
		}
		return SetSelectedRoleDataByIndex(num);
	}

	public bool SetSelectedRoleDataByIndex(int index)
	{
		if (index < 0 || index >= CurShowGridDataList.Count)
		{
			return false;
		}
		if (CurShowGridDataList[index].IsSelected)
		{
			return false;
		}
		if (SelectedRoleData != null)
		{
			SelectedRoleData.IsSelected = false;
		}
		SelectedIndex = index;
		SelectedRoleData = CurShowGridDataList[index];
		SelectedRoleId = SelectedRoleData.RoleData.GetId();
		CurShowGridDataList[index].IsSelected = true;
		return true;
	}

	public void SelectRoleByIndex(int index)
	{
		int selectedIndex = SelectedIndex;
		if (SetSelectedRoleDataByIndex(index))
		{
			if (selectedIndex >= 0 && selectedIndex < CurShowGridDataList.Count)
			{
				RoleScrollView.UnsafeGetGridProxy(selectedIndex)?.RefreshSelectedState(bJumpToLastFrame: false);
			}
			RefreshRole();
			UiViewSequence?.PlayOrReplaySequenceByName("Switch");
		}
	}

	public void SelectRoleByRoleId(int roleId)
	{
		int num = CurShowGridDataList.FindIndex((IPinballRoleSelectGridItemData role) => role.RoleData.GetId() == roleId);
		if (num >= 0)
		{
			SelectRoleByIndex(num);
		}
	}

	public void RefreshRole()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass21_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass21_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		if (SelectedIndex >= 0 && SelectedIndex < CurShowGridDataList.Count)
		{
			CS_0024_003C_003E8__locals3.roleItemData = CurShowGridDataList[SelectedIndex];
			UiAsyncTask task = new UiAsyncTask("RefreshRole", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass21_0._003C_003CRefreshRole_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass21_0._003C_003CRefreshRole_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass21_0._003C_003CRefreshRole_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			UniTaskExtensions.Forget(RunAsyncTask(task));
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleAsync_003Ed__22))]
	public UniTask RefreshRoleAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleByRoleDataAsync_003Ed__23))]
	public UniTask RefreshRoleByRoleDataAsync(IPinballRoleSelectGridItemData gridData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleByRoleDataAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gridData = gridData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleByRoleDataAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateRoleList(List<IPinballRoleSelectGridItemData> list, bool isOutSideChange, EFilterSortType operationType)
	{
		CurShowGridDataList = list;
		SelectedIndex = CurShowGridDataList.FindIndex((IPinballRoleSelectGridItemData role) => role.RoleData.GetId() == SelectedRoleId);
		if (!isOutSideChange)
		{
			RoleScrollView.RefreshByData(CurShowGridDataList, keepContentPosition: false, null, playGridAnim: true);
		}
	}

	private PinballRoleSelectGridItem CreateRoleSelectGridItem()
	{
		PinballRoleSelectGridItem pinballRoleSelectGridItem = new PinballRoleSelectGridItem();
		pinballRoleSelectGridItem.BindOnStateChangeCallback(OnGridStateChange);
		return pinballRoleSelectGridItem;
	}

	private void OnGridStateChange(IPinballItemToggleCallback callbackParameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)callbackParameter.State == 1)
		{
			PinballRoleSelectGridItem pinballRoleSelectGridItem = callbackParameter.View as PinballRoleSelectGridItem;
			SelectRoleByIndex(pinballRoleSelectGridItem.GridIndex);
		}
	}

	private void OnBackButtonClick()
	{
		OpenData?.OnSelectConfirm(SelectedRoleId);
		CloseMe();
	}
}
