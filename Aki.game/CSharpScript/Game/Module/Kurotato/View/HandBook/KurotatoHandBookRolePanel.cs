using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Encircle;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Kurotato.View.Components;
using CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;
using CSharpScript.Game.Module.Kurotato.View.RoleSelect;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.HandBook;

public class KurotatoHandBookRolePanel : UiPanelBase
{
	private enum EComponent
	{
		LoopScrollRole = 0,
		ItemRole = 1,
		SpineRole = 2,
		TextRoleName = 3,
		TextRoleDesc = 4,
		LayoutWeapon = 5,
		ItemWeapon = 6,
		ItemGotoBtn = 7,
		ItemContinueBtn = 8,
		ItemLockPanel = 9,
		BtnArchive = 10,
		ItemRecordPanel = 11,
		TextKillNum = 12,
		TextureWaveLevel = 13,
		ItemBtnPanel = 14,
		TextWave = 18
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoHandBookRolePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoHandBookRolePanel kurotatoHandBookRolePanel = _003C_003E4__this;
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
						goto IL_0268;
					}
					kurotatoHandBookRolePanel.KurotatoActivityData = KurotatoActivityController.Instance.GetActivityData();
					KurotatoHandBookTabViewData kurotatoHandBookTabViewData = kurotatoHandBookRolePanel.OpenParam as KurotatoHandBookTabViewData;
					kurotatoHandBookRolePanel.LevelSelectViewData = kurotatoHandBookTabViewData?.LevelSelectViewData;
					kurotatoHandBookRolePanel.OnCloseView = kurotatoHandBookTabViewData?.OnCloseView;
					UUILoopScrollViewComponent? loopScrollViewComponent = kurotatoHandBookRolePanel.GetLoopScrollViewComponent(0);
					AActor owner = ((UActorComponent)kurotatoHandBookRolePanel.GetItem(1)).GetOwner();
					kurotatoHandBookRolePanel.RoleLoopScrollView = new LoopScrollView<KurotatoRoleGridItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), kurotatoHandBookRolePanel.CreateRoleItem);
					kurotatoHandBookRolePanel.WeaponLayout = new GenericLayout<CSharpScript.Game.Module.Kurotato.View.Components.KurotatoWeaponSmallItemGrid, IKurotatoSmallItemGridData>(kurotatoHandBookRolePanel.GetLayoutBase(5), kurotatoHandBookRolePanel.CreateItem);
					List<UniTask> list = new List<UniTask>();
					kurotatoHandBookRolePanel.RoleIdList = new List<int>();
					List<KurotatoRoleData>.Enumerator enumerator = kurotatoHandBookRolePanel.KurotatoActivityData.GetKurotatoRoleList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KurotatoRoleData current = enumerator.Current;
							kurotatoHandBookRolePanel.RoleIdList.Add(current.Id);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					list.Add(kurotatoHandBookRolePanel.RoleLoopScrollView.RefreshByDataAsync(kurotatoHandBookRolePanel.RoleIdList, keepContentPosition: true));
					kurotatoHandBookRolePanel.LockPanel = new FunctionalPanelConditionLock();
					kurotatoHandBookRolePanel.LockPanel.ButtonCallBack = kurotatoHandBookRolePanel.OnLockBtnClick;
					list.Add(kurotatoHandBookRolePanel.LockPanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoHandBookRolePanel.GetItem(9)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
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
				kurotatoHandBookRolePanel.RoleId = kurotatoHandBookRolePanel.LevelSelectViewData?.RoleId ?? kurotatoHandBookRolePanel.RoleIdList[0];
				val2 = kurotatoHandBookRolePanel.OnRoleToggleClickCallback(kurotatoHandBookRolePanel.RoleId);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_0268;
				IL_0268:
				val.GetResult();
				UUIItem? item = kurotatoHandBookRolePanel.GetItem(14);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUIButtonComponent? button = kurotatoHandBookRolePanel.GetButton(10);
				if (button != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(false);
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
	private struct _003COnRoleToggleClickCallback_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int roleId;

		public KurotatoHandBookRolePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoHandBookRolePanel kurotatoHandBookRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int roleId = this.roleId;
					kurotatoHandBookRolePanel.RoleId = roleId;
					int gridIndex = kurotatoHandBookRolePanel.RoleIdList.FindIndex((int id) => id == roleId);
					kurotatoHandBookRolePanel.RoleLoopScrollView?.SelectGridProxy(gridIndex);
					kurotatoHandBookRolePanel.LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
					UniTask val = kurotatoHandBookRolePanel.RefreshView();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnRoleToggleClickCallback_003Ed__17>(ref val2, ref this);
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
	private struct _003COpenConditionViewAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoHandBookRolePanel _003C_003E4__this;

		private int _003CconditionGroupId_003E5__2;

		private int[] _003CconditionIdList_003E5__3;

		private Awaiter<HashSet<int>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoHandBookRolePanel kurotatoHandBookRolePanel = _003C_003E4__this;
			try
			{
				Awaiter<HashSet<int>> val;
				if (num != 0)
				{
					KurotatoRoleData kurotatoRoleData = kurotatoHandBookRolePanel.KurotatoActivityData.GetKurotatoRoleData(kurotatoHandBookRolePanel.RoleId);
					_003CconditionGroupId_003E5__2 = kurotatoRoleData.ConditionId;
					_003CconditionIdList_003E5__3 = ConditionConfig.Instance.GetGroupConditionIds(_003CconditionGroupId_003E5__2);
					val = KurotatoController.Instance.RequestKurotatoConditionGroupState(_003CconditionGroupId_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HashSet<int>>, _003COpenConditionViewAsync_003Ed__23>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HashSet<int> result = val.GetResult();
				List<IActivityConditionData> list = new List<IActivityConditionData>();
				int[] array = _003CconditionIdList_003E5__3;
				foreach (int num2 in array)
				{
					Condition value = ConditionConfig.Instance.GetConditionConfig(num2).Value;
					int accessType = -1;
					if (value.AccessId > 0)
					{
						AccessPath value2 = GetWayConfig.Instance.GetConfigById(value.AccessId).Value;
						accessType = value2.SkipName;
					}
					list.Add(new ActivityConditionData
					{
						ConditionId = num2,
						ConditionTextId = value.Description,
						IsFinished = result.Contains(num2),
						AccessId = value.AccessId,
						AccessType = accessType
					});
				}
				UiManager.Instance.OpenView(EUiViewName.CommonConditionView, new ConditionGroupData(_003CconditionGroupId_003E5__2, list));
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CconditionIdList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CconditionIdList_003E5__3 = null;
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
	private struct _003CRefreshView_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoHandBookRolePanel _003C_003E4__this;

		private KurotatoRoleData _003CkurotatoRoleData_003E5__2;

		private USpineSkeletonAnimationComponent _003CroleSpine_003E5__3;

		private UUIItem _003CroleItem_003E5__4;

		private List<float> _003Cparam_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoHandBookRolePanel kurotatoHandBookRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CkurotatoRoleData_003E5__2 = kurotatoHandBookRolePanel.KurotatoActivityData.GetKurotatoRoleData(kurotatoHandBookRolePanel.RoleId);
					_003CroleSpine_003E5__3 = kurotatoHandBookRolePanel.GetSpine(2);
					UActorComponent componentByClass = ((UActorComponent)_003CroleSpine_003E5__3).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					_003CroleItem_003E5__4 = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
					RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(_003CkurotatoRoleData_003E5__2.RealRoleSkinId).Value;
					string formationSpineAtlas = value.FormationSpineAtlas;
					string formationSpineSkeletonData = value.FormationSpineSkeletonData;
					_003Cparam_003E5__5 = new List<float>(value.SpineParamIter());
					UniTask val = kurotatoHandBookRolePanel.SetSpineAssetByPath(formationSpineAtlas, formationSpineSkeletonData, _003CroleSpine_003E5__3);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshView_003Ed__15>(ref val2, ref this);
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
				_003CroleSpine_003E5__3.SetAnimation(0, ESpineAnimation.Idle.ToEnumString(), true);
				_003CroleItem_003E5__4.SetAnchorOffsetX(_003Cparam_003E5__5[0]);
				_003CroleItem_003E5__4.SetAnchorOffsetY(_003Cparam_003E5__5[1]);
				_003CroleItem_003E5__4.SetUIItemScale(new FVector(_003Cparam_003E5__5[2], _003Cparam_003E5__5[2], _003Cparam_003E5__5[2]));
				LguiUtil.Instance.SetLocalTextNew(kurotatoHandBookRolePanel.GetText(3), _003CkurotatoRoleData_003E5__2.Name);
				LguiUtil.Instance.SetLocalTextNew(kurotatoHandBookRolePanel.GetText(4), _003CkurotatoRoleData_003E5__2.Desc, _003CkurotatoRoleData_003E5__2.DescParam);
				List<int> initWeaponIds = _003CkurotatoRoleData_003E5__2.InitWeaponIds;
				List<int> initItemIds = _003CkurotatoRoleData_003E5__2.InitItemIds;
				List<IKurotatoSmallItemGridData> list = new List<IKurotatoSmallItemGridData>(Math.Max(initWeaponIds.Count + initItemIds.Count, 4));
				List<int>.Enumerator enumerator = initWeaponIds.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						int current = enumerator.Current;
						list.Add(new KurotatoSmallItemGridData
						{
							Type = EKurotatoCardType.Weapon,
							Id = current,
							IncId = 0,
							Count = 0
						});
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				enumerator = initItemIds.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						int current2 = enumerator.Current;
						list.Add(new KurotatoSmallItemGridData
						{
							Type = EKurotatoCardType.Item,
							Id = current2,
							IncId = 0,
							Count = 0
						});
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				while (list.Count < 4)
				{
					list.Add(new KurotatoSmallItemGridData
					{
						Type = EKurotatoCardType.Weapon,
						Id = 0,
						IncId = 0,
						Count = 0
					});
				}
				kurotatoHandBookRolePanel.WeaponLayout?.RefreshByData(list);
				kurotatoHandBookRolePanel.LockPanel?.SetUiActive(!_003CkurotatoRoleData_003E5__2.IsUnLock);
				kurotatoHandBookRolePanel.LockPanel?.SetButtonVisible(!_003CkurotatoRoleData_003E5__2.IsUnLock);
				if (!_003CkurotatoRoleData_003E5__2.IsUnLock)
				{
					string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(_003CkurotatoRoleData_003E5__2.ConditionId);
					kurotatoHandBookRolePanel.LockPanel?.SetTextByTextId(conditionGroupHintText);
				}
				kurotatoHandBookRolePanel.RefreshRecordInfo();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CkurotatoRoleData_003E5__2 = null;
				_003CroleSpine_003E5__3 = null;
				_003CroleItem_003E5__4 = null;
				_003Cparam_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CkurotatoRoleData_003E5__2 = null;
			_003CroleSpine_003E5__3 = null;
			_003CroleItem_003E5__4 = null;
			_003Cparam_003E5__5 = null;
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

	private const int INIT_WEAPON_MAX_NUM = 4;

	private KurotatoActivityData KurotatoActivityData;

	private KurotatoLevelSelectViewData? LevelSelectViewData;

	private int RoleId;

	private List<int> RoleIdList = new List<int>();

	private LoopScrollView<KurotatoRoleGridItem, int>? RoleLoopScrollView;

	private GenericLayout<CSharpScript.Game.Module.Kurotato.View.Components.KurotatoWeaponSmallItemGrid, IKurotatoSmallItemGridData>? WeaponLayout;

	private FunctionalPanelConditionLock? LockPanel;

	public Action? OnCloseView;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUILayoutBase));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
	}

	[AsyncStateMachine(typeof(_003CRefreshView_003Ed__15))]
	private UniTask RefreshView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshView_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshView_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRecordInfo()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		KurotatoRoleData kurotatoRoleData = KurotatoActivityData.GetKurotatoRoleData(RoleId);
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(kurotatoRoleData.HasHistory);
		}
		if (!kurotatoRoleData.HasHistory)
		{
			return;
		}
		UUIText? text = GetText(18);
		if (text != null)
		{
			text.SetText(kurotatoRoleData.HistoryWave.ToString(), true);
		}
		UUIText? text2 = GetText(12);
		if (text2 != null)
		{
			text2.SetText(kurotatoRoleData.HistoryKillNum.ToString(), true);
		}
		foreach (KurotatoWaveLevel waveLevelConfig in KurotatoConfig.Instance.GetWaveLevelConfigList())
		{
			KurotatoWaveLevel current = waveLevelConfig;
			List<int> list = new List<int>(current.WaveRangeIter());
			if (list[0] <= kurotatoRoleData.HistoryWave && kurotatoRoleData.HistoryWave <= list[1])
			{
				SetTextureByPath(current.Icon, GetTexture(13));
				break;
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnRoleToggleClickCallback_003Ed__17))]
	private UniTask OnRoleToggleClickCallback(int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnRoleToggleClickCallback_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnRoleToggleClickCallback_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshRoleList()
	{
		RoleLoopScrollView?.RefreshAllGridProxies();
	}

	private KurotatoRoleGridItem CreateRoleItem()
	{
		KurotatoRoleGridItem kurotatoRoleGridItem = new KurotatoRoleGridItem();
		kurotatoRoleGridItem.IsHandBookContext = true;
		kurotatoRoleGridItem.SetToggleClickCallback((int roleId) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(OnRoleToggleClickCallback(roleId));
		});
		return kurotatoRoleGridItem;
	}

	private void OnWeaponToggleClickCallback(IKurotatoSmallItemGridData data)
	{
		KurotatoRoleData kurotatoRoleData = KurotatoActivityData.GetKurotatoRoleData(RoleId);
		List<KurotatoCardTip> list = new List<KurotatoCardTip>();
		List<int> initWeaponIds = kurotatoRoleData.InitWeaponIds;
		for (int i = 0; i < initWeaponIds.Count; i++)
		{
			list.Add(new KurotatoCardTip
			{
				CardType = EKurotatoCardType.Weapon,
				SelectId = initWeaponIds[i],
				IsConfigId = true
			});
		}
		List<int> initItemIds = kurotatoRoleData.InitItemIds;
		for (int j = 0; j < initItemIds.Count; j++)
		{
			list.Add(new KurotatoCardTip
			{
				CardType = EKurotatoCardType.Item,
				SelectId = initItemIds[j],
				IsConfigId = true
			});
		}
		List<int> list2 = new List<int>();
		list2.AddRange(kurotatoRoleData.InitWeaponIds);
		list2.AddRange(kurotatoRoleData.InitItemIds);
		UiManager.Instance.OpenView(EUiViewName.KurotatoPopupWeaponDetailView, new KurotatoPopupItemDetailOpenParam
		{
			Index = list2.FindIndex((int id) => id == data.Id),
			CardData = list,
			IsOutSide = true
		});
	}

	private CSharpScript.Game.Module.Kurotato.View.Components.KurotatoWeaponSmallItemGrid CreateItem()
	{
		CSharpScript.Game.Module.Kurotato.View.Components.KurotatoWeaponSmallItemGrid item = new CSharpScript.Game.Module.Kurotato.View.Components.KurotatoWeaponSmallItemGrid();
		item.BindCallback((IKurotatoSmallItemGridData data, EToggleState state, int gridIndex) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			if ((int)state == 1)
			{
				if (data.Id != 0)
				{
					OnWeaponToggleClickCallback(data);
				}
				item.GetItemGridExtendToggle().SetToggleState((EToggleState)0, false, false, false);
			}
		});
		return item;
	}

	private void OnLockBtnClick()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OpenConditionViewAsync());
	}

	[AsyncStateMachine(typeof(_003COpenConditionViewAsync_003Ed__23))]
	private UniTask OpenConditionViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenConditionViewAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenConditionViewAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
