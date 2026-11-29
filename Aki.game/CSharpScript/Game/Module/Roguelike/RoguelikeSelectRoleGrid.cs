using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSelectRoleGrid : UiPanelBase, IDynamicScrollItem<RoguelikeSelectRoleData>
{
	private class ERoguelikeSelectRoleGridDefine
	{
		public const int TxtTitle = 0;

		public const int ItemContainer = 1;

		public const int RoleItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeSelectRoleGrid _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeSelectRoleGrid roguelikeSelectRoleGrid = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roguelikeSelectRoleGrid.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__9>(ref val2, ref this);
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
	private struct _003CRefreshData_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeSelectRoleGrid _003C_003E4__this;

		private int _003Ci_003E5__2;

		private RogueRoleSelectionItemGrid _003Citem_003E5__3;

		private RoleDataBase _003Cdata_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeSelectRoleGrid roguelikeSelectRoleGrid = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Ci_003E5__2 = 0;
					goto IL_01ea;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00f1;
				IL_01c1:
				roguelikeSelectRoleGrid.RoleItemList[_003Ci_003E5__2].SetActive(visibility: true);
				_003Ci_003E5__2++;
				goto IL_01ea;
				IL_00f1:
				val.GetResult();
				roguelikeSelectRoleGrid._003CRefreshData_003Eg__UpdateFunc_007C12_0(_003Citem_003E5__3, _003Cdata_003E5__4);
				if (!_003Cdata_003E5__4.IsTrialRole() && CurSelectRoleItem == null)
				{
					CurSelectRoleItem = _003Citem_003E5__3;
					CurSelectRoleId = _003Cdata_003E5__4.GetDataId();
					_003Citem_003E5__3.SetSelected(bSelected: true);
					RoguelikeModel.Instance.EditFormationRoleList = new List<int> { _003Cdata_003E5__4.GetRoleId() };
				}
				else
				{
					_003Citem_003E5__3.SetSelected(bSelected: false);
				}
				_003Citem_003E5__3 = null;
				_003Cdata_003E5__4 = null;
				goto IL_01c1;
				IL_01ea:
				if (_003Ci_003E5__2 < roguelikeSelectRoleGrid.Data.RoleIdList.Count)
				{
					if (roguelikeSelectRoleGrid.RoleItemList.Count <= _003Ci_003E5__2)
					{
						UUIItem val2 = LguiUtil.Instance.CopyItem(roguelikeSelectRoleGrid.GetItem(2), (USceneComponent?)(object)roguelikeSelectRoleGrid.GetItem(1));
						_003Citem_003E5__3 = new RogueRoleSelectionItemGrid();
						_003Cdata_003E5__4 = roguelikeSelectRoleGrid.Data?.RoleIdList[_003Ci_003E5__2];
						roguelikeSelectRoleGrid.RoleItemList.Add(_003Citem_003E5__3);
						UniTask val3 = _003Citem_003E5__3.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner());
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshData_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_00f1;
					}
					RogueRoleSelectionItemGrid item = roguelikeSelectRoleGrid.RoleItemList[_003Ci_003E5__2];
					RoleDataBase data = roguelikeSelectRoleGrid.Data?.RoleIdList[_003Ci_003E5__2];
					roguelikeSelectRoleGrid._003CRefreshData_003Eg__UpdateFunc_007C12_0(item, data);
					goto IL_01c1;
				}
				for (int i = roguelikeSelectRoleGrid.Data.RoleIdList.Count; i < roguelikeSelectRoleGrid.RoleItemList.Count; i++)
				{
					roguelikeSelectRoleGrid.RoleItemList[i].SetActive(visibility: false);
				}
				roguelikeSelectRoleGrid.GetItem(2).SetUIActive(false);
				switch (roguelikeSelectRoleGrid.Data.Type)
				{
				case ERoguelikeSelectRoleType.Open:
					LguiUtil.Instance.SetLocalTextNew(roguelikeSelectRoleGrid.GetText(0), "Rogue_juesexuanze_02");
					break;
				case ERoguelikeSelectRoleType.Trail:
					LguiUtil.Instance.SetLocalTextNew(roguelikeSelectRoleGrid.GetText(0), "Rogue_juesexuanze_01");
					break;
				case ERoguelikeSelectRoleType.UnOpen:
					LguiUtil.Instance.SetLocalTextNew(roguelikeSelectRoleGrid.GetText(0), "Rogue_juesexuanze_03");
					break;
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

	public List<RogueRoleSelectionItemGrid> RoleItemList = new List<RogueRoleSelectionItemGrid>();

	[StaticVariableRuleIgnore]
	public static RogueRoleSelectionItemGrid CurSelectRoleItem;

	[StaticVariableRuleIgnore]
	public static int CurSelectRoleId;

	public RoguelikeSelectRoleData Data;

	private Action<RoleDataBase, int> SelectRoleCallBack;

	public RoguelikeSelectRoleGrid(RoguelikeSelectRoleData data)
	{
		Data = data;
	}

	public void BindSelectRoleCallBack(Action<RoleDataBase, int> selectCallback)
	{
		SelectRoleCallBack = selectCallback;
	}

	public AUIBaseActor GetUsingItem(RoguelikeSelectRoleData data)
	{
		AActor owner = ((UActorComponent)GetRootItem()).GetOwner();
		return (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
	}

	public void Update(RoguelikeSelectRoleData data, int index)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UniTaskExtensions.AsTask(RefreshData());
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__9))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CRefreshData_003Ed__12))]
	public UniTask RefreshData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshData_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshData_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SelectRole(MediumItemGridExtendCallback callbackParameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)callbackParameter.State == 0)
		{
			RoleDataBase roleDataBase = callbackParameter.Data as RoleDataBase;
			if (roleDataBase.IsTrialRole())
			{
				RoguelikeModel.Instance.EditFormationRoleList = new List<int> { roleDataBase.GetDataId() };
			}
			else
			{
				RoguelikeModel.Instance.EditFormationRoleList = new List<int> { roleDataBase.GetRoleId() };
			}
			if (CurSelectRoleItem != null)
			{
				CurSelectRoleItem.SetSelected(bSelected: false);
			}
			CurSelectRoleItem = callbackParameter.MediumItemGrid as RogueRoleSelectionItemGrid;
			CurSelectRoleId = roleDataBase.GetDataId();
			RoleController.Instance.OnSelectedRoleChangeByConfig(roleDataBase.GetDataId(), roleDataBase.GetRoleSkinId());
			if (SelectRoleCallBack != null)
			{
				SelectRoleCallBack(roleDataBase, (int)Data.Type);
			}
		}
	}

	public void ClearItem()
	{
		Destroy();
	}

	[CompilerGenerated]
	private void _003CRefreshData_003Eg__UpdateFunc_007C12_0(RogueRoleSelectionItemGrid item, RoleDataBase data)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (Data.LimitRoleList.Count > 0 && !Data.LimitRoleList.Contains(data.GetRoleId())) || data.GetLevelData().GetLevel() == 0;
		bool flag2 = RoleModel.Instance.GetRoleInstanceById(data.GetDataId()) != null;
		bool flag3 = Data.LimitRoleList.Contains(data.GetDataId());
		bool flag4 = ((flag2 ? WeaponModel.Instance.GetWeaponDataByRoleDataId(data.GetDataId()).GetLevel() : 0) < Data.AddWeaponLevel && !data.IsTrialRole()) & flag2 & flag3;
		bool flag5 = (data.GetLevelData().GetLevel() < Data.AddRoleLevel && !data.IsTrialRole()) & flag2 & flag3;
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
		{
			Data = data,
			ItemConfigId = data.GetRoleId(),
			SkinId = data.GetRoleSkinId(),
			BottomTextId = (((flag5 | flag4) && !flag && !data.IsTrialRole()) ? "" : ((data.GetLevelData().GetLevel() != 0) ? "Text_LevelShow_Text" : "Text_Role_Not_Have")),
			BottomTextParameter = new object[1] { data.GetLevelData().GetLevel() }
		};
		RoleInfo roleConfig = data.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.IsTrialRoleVisible = data.IsTrialRole();
		characterMediumItemGrid.IsNewVisible = false;
		characterMediumItemGrid.IsDisable = flag;
		characterMediumItemGrid.IsRecommendVisible = Data.RecommendedRoleList.Contains(data.GetRoleId());
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		item.Apply(parameters);
		item.BindOnExtendToggleClicked(SelectRole);
		item.SetSelected(CurSelectRoleId == data.GetDataId());
		item?.SetAddLevelComponent(Data.AddRoleLevel, Data.MaxLevel, flag5 | flag4);
	}
}
