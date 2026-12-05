using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Encircle;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Kurotato.View.Components;
using CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.RoleSelect;

public class KurotatoRoleSelectPanel : UiPanelBase
{
	private enum EComponent
	{
		LoopScrollRole,
		ItemRole,
		SpineRole,
		TextRoleName,
		TextRoleDesc,
		LayoutWeapon,
		ItemWeapon,
		ItemGotoBtn,
		ItemContinueBtn,
		ItemLockPanel,
		BtnArchive,
		ItemRecordPanel,
		TextWaveNum,
		TextureWaveLevel,
		ItemBtnPanel,
		TextLevelName,
		ItemLimitRolePanel,
		ItemRestartBtn,
		TextKillNum,
		TextWaveTitle,
		TextKillTitle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoRoleSelectPanel _003C_003E4__this;

		private KurotatoLevel _003ClevelConfig_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoRoleSelectPanel CS_0024_003C_003E8__locals35 = _003C_003E4__this;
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
						goto IL_0287;
					}
					CS_0024_003C_003E8__locals35.KurotatoActivityData = KurotatoActivityController.Instance.GetActivityData();
					KurotatoLevelSelectViewData kurotatoLevelSelectViewData = (KurotatoLevelSelectViewData)CS_0024_003C_003E8__locals35.OpenParam;
					CS_0024_003C_003E8__locals35.LevelId = kurotatoLevelSelectViewData.LevelId;
					UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals35.GetLoopScrollViewComponent(0);
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals35.GetItem(1)).GetOwner();
					CS_0024_003C_003E8__locals35.RoleLoopScrollView = new LoopScrollView<KurotatoRoleGridItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals35.CreateRoleItem);
					CS_0024_003C_003E8__locals35.WeaponLayout = new GenericLayout<CSharpScript.Game.Module.Kurotato.View.Components.KurotatoWeaponSmallItemGrid, IKurotatoSmallItemGridData>(CS_0024_003C_003E8__locals35.GetLayoutBase(5), CS_0024_003C_003E8__locals35.CreateWeapon);
					CS_0024_003C_003E8__locals35.GotoBtn = new ButtonItem(CS_0024_003C_003E8__locals35.GetItem(7));
					CS_0024_003C_003E8__locals35.GotoBtn.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals35.OnGotoBtnClick();
					});
					CS_0024_003C_003E8__locals35.ContinueBtn = new ButtonItem(CS_0024_003C_003E8__locals35.GetItem(8));
					CS_0024_003C_003E8__locals35.ContinueBtn.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals35.OnContinueBtnClick();
					});
					CS_0024_003C_003E8__locals35.RestartBtn = new ButtonItem(CS_0024_003C_003E8__locals35.GetItem(17));
					CS_0024_003C_003E8__locals35.RestartBtn.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals35.OnRestartBtnClick();
					});
					List<UniTask> list = new List<UniTask>();
					_003ClevelConfig_003E5__2 = KurotatoConfig.Instance.GetLevelConfig(CS_0024_003C_003E8__locals35.LevelId).Value;
					CS_0024_003C_003E8__locals35.RoleIdList = CS_0024_003C_003E8__locals35.KurotatoActivityData.GetKurotatoRoleListInLevel(new List<int>(_003ClevelConfig_003E5__2.CharactersIter()), new List<int>(_003ClevelConfig_003E5__2.RecommendCharactersIter()));
					list.Add(CS_0024_003C_003E8__locals35.RoleLoopScrollView.RefreshByDataAsync(CS_0024_003C_003E8__locals35.RoleIdList, keepContentPosition: true));
					CS_0024_003C_003E8__locals35.LockPanel = new FunctionalPanelConditionLock();
					CS_0024_003C_003E8__locals35.LockPanel.ButtonCallBack = CS_0024_003C_003E8__locals35.OnLockBtnClick;
					list.Add(CS_0024_003C_003E8__locals35.LockPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals35.GetItem(9)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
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
				val2 = CS_0024_003C_003E8__locals35.OnRoleToggleClickCallback(CS_0024_003C_003E8__locals35.RoleIdList[0]);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_0287;
				IL_0287:
				val.GetResult();
				LguiUtil.Instance.SetLocalTextNew(CS_0024_003C_003E8__locals35.GetText(15), _003ClevelConfig_003E5__2.Name);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClevelConfig_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClevelConfig_003E5__2 = default;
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
	private struct _003COnRoleToggleClickCallback_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int roleId;

		public KurotatoRoleSelectPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoRoleSelectPanel kurotatoRoleSelectPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int roleId = this.roleId;
					kurotatoRoleSelectPanel.RoleId = roleId;
					int gridIndex = kurotatoRoleSelectPanel.RoleIdList.FindIndex((int id) => id == roleId);
					kurotatoRoleSelectPanel.RoleLoopScrollView?.SelectGridProxy(gridIndex);
					UniTask val = kurotatoRoleSelectPanel.RefreshView();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnRoleToggleClickCallback_003Ed__24>(ref val2, ref this);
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
	private struct _003CRefreshView_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoRoleSelectPanel _003C_003E4__this;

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
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected Obj, but got Unknown
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoRoleSelectPanel kurotatoRoleSelectPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CkurotatoRoleData_003E5__2 = kurotatoRoleSelectPanel.KurotatoActivityData.GetKurotatoRoleData(kurotatoRoleSelectPanel.RoleId);
					_003CroleSpine_003E5__3 = kurotatoRoleSelectPanel.GetSpine(2);
					_003CroleItem_003E5__4 = (UUIItem)((UActorComponent)_003CroleSpine_003E5__3).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(_003CkurotatoRoleData_003E5__2.RealRoleSkinId).Value;
					string formationSpineAtlas = value.FormationSpineAtlas;
					string formationSpineSkeletonData = value.FormationSpineSkeletonData;
					_003Cparam_003E5__5 = new List<float>(value.SpineParamIter());
					UniTask val = kurotatoRoleSelectPanel.SetSpineAssetByPath(formationSpineAtlas, formationSpineSkeletonData, _003CroleSpine_003E5__3);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshView_003Ed__20>(ref val2, ref this);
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
				LguiUtil.Instance.SetLocalTextNew(kurotatoRoleSelectPanel.GetText(3), _003CkurotatoRoleData_003E5__2.Name);
				LguiUtil.Instance.SetLocalTextNew(kurotatoRoleSelectPanel.GetText(4), _003CkurotatoRoleData_003E5__2.Desc, _003CkurotatoRoleData_003E5__2.DescParam);
				IReadOnlyList<int> initWeaponIds = kurotatoRoleSelectPanel.GetInitWeaponIds(_003CkurotatoRoleData_003E5__2);
				IReadOnlyList<int> initItemIds = kurotatoRoleSelectPanel.GetInitItemIds(_003CkurotatoRoleData_003E5__2);
				List<IKurotatoSmallItemGridData> list = new List<IKurotatoSmallItemGridData>();
				IEnumerator<int> enumerator = initWeaponIds.GetEnumerator();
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
						enumerator?.Dispose();
					}
				}
				List<IKurotatoSmallItemGridData> list2 = new List<IKurotatoSmallItemGridData>();
				enumerator = initItemIds.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						int current2 = enumerator.Current;
						list2.Add(new KurotatoSmallItemGridData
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
						enumerator?.Dispose();
					}
				}
				List<IKurotatoSmallItemGridData> list3 = new List<IKurotatoSmallItemGridData>();
				list3.AddRange(list);
				list3.AddRange(list2);
				while (list3.Count < 4)
				{
					list3.Add(new KurotatoSmallItemGridData
					{
						Type = EKurotatoCardType.Weapon,
						Id = 0,
						IncId = 0,
						Count = 0
					});
				}
				kurotatoRoleSelectPanel.WeaponLayout?.RefreshByData(list3);
				KurotatoLevel value2 = KurotatoConfig.Instance.GetLevelConfig(kurotatoRoleSelectPanel.LevelId).Value;
				bool flag = value2.LevelGroup == 3;
				bool hasArchived = _003CkurotatoRoleData_003E5__2.HasArchived;
				bool flag2 = flag & hasArchived;
				kurotatoRoleSelectPanel.GotoBtn?.SetLocalTextNew("Kurotato_Role_Selected_Goto");
				kurotatoRoleSelectPanel.GotoBtn?.SetUiActive(!flag2);
				kurotatoRoleSelectPanel.RestartBtn?.SetLocalTextNew("Kurotato_Role_Selected_Restart");
				kurotatoRoleSelectPanel.RestartBtn?.SetUiActive(flag2);
				UUIButtonComponent? button = kurotatoRoleSelectPanel.GetButton(10);
				if (button != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(flag2);
					}
				}
				kurotatoRoleSelectPanel.ContinueBtn?.SetUiActive(flag2);
				List<int> list4 = new List<int>(value2.CharactersIter());
				bool flag3 = list4.Count == 0 || list4.Contains(kurotatoRoleSelectPanel.RoleId);
				bool uIActive = list4.Count > 0 && list4.Contains(kurotatoRoleSelectPanel.RoleId);
				UUIItem? item = kurotatoRoleSelectPanel.GetItem(16);
				if (item != null)
				{
					item.SetUIActive(uIActive);
				}
				kurotatoRoleSelectPanel.GotoBtn?.SetEnableClick(_003CkurotatoRoleData_003E5__2.IsUnLock & flag3);
				kurotatoRoleSelectPanel.LockPanel?.SetUiActive(!_003CkurotatoRoleData_003E5__2.IsUnLock || !flag3);
				kurotatoRoleSelectPanel.LockPanel?.SetButtonVisible(!_003CkurotatoRoleData_003E5__2.IsUnLock & flag3);
				if (!flag3)
				{
					kurotatoRoleSelectPanel.LockPanel?.SetTextByTextId("Kurotato_Role_Selected_LimitRole");
				}
				else if (!_003CkurotatoRoleData_003E5__2.IsUnLock)
				{
					string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(_003CkurotatoRoleData_003E5__2.ConditionId);
					kurotatoRoleSelectPanel.LockPanel?.SetTextByTextId(conditionGroupHintText);
				}
				kurotatoRoleSelectPanel.RefreshRecordPanel();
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

	private int RoleId;

	private int LevelId;

	private List<int> RoleIdList = new List<int>();

	private LoopScrollView<KurotatoRoleGridItem, int>? RoleLoopScrollView;

	private GenericLayout<CSharpScript.Game.Module.Kurotato.View.Components.KurotatoWeaponSmallItemGrid, IKurotatoSmallItemGridData>? WeaponLayout;

	private ButtonItem? GotoBtn;

	private ButtonItem? ContinueBtn;

	private ButtonItem? RestartBtn;

	private FunctionalPanelConditionLock? LockPanel;

	private LevelSequencePlayer SeqPlayer;

	public Action? OnCloseView;

	protected override void OnRegisterComponent()
	{
		int num = 21;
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
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, new Action(OnArchiveBtnClick));
		BtnBindInfo = list2;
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
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeShow()
	{
		SeqPlayer.PlayOrReplaySequenceByName("Start");
	}

	protected override void OnBeforeHide()
	{
		SeqPlayer.StopPlayingSequence(needEvent: false, toLastFrame: false);
	}

	protected override void OnAfterShow()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		KurotatoLevel value = KurotatoConfig.Instance.GetLevelConfig(LevelId).Value;
		bool flag = value.LevelGroup == 3;
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, flag ? "KurotatoRoleSelectEndless" : "KurotatoRoleSelectTeach");
	}

	[AsyncStateMachine(typeof(_003CRefreshView_003Ed__20))]
	private UniTask RefreshView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshView_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshView_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRecordPanel()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		KurotatoRoleData kurotatoRoleData = KurotatoActivityData.GetKurotatoRoleData(RoleId);
		KurotatoLevel value = KurotatoConfig.Instance.GetLevelConfig(LevelId).Value;
		bool flag = value.LevelGroup == 3 && kurotatoRoleData.HasHistory;
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (!flag)
		{
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(19), "PrefabTextItem_2694577864_Text");
		LguiUtil.Instance.SetLocalTextNew(GetText(20), "Kurotato_Settle_TotalKills");
		UUIText? text = GetText(12);
		if (text != null)
		{
			text.SetText(kurotatoRoleData.HistoryWave.ToString(), true);
		}
		UUIText? text2 = GetText(18);
		if (text2 != null)
		{
			text2.SetText(kurotatoRoleData.HistoryKillNum.ToString(), true);
		}
		foreach (KurotatoWaveLevel waveLevelConfig in KurotatoConfig.Instance.GetWaveLevelConfigList())
		{
			KurotatoWaveLevel current = waveLevelConfig;
			List<int> list = new List<int>(current.WaveRangeIter());
			if (list.Count >= 2 && list[0] <= kurotatoRoleData.HistoryWave && kurotatoRoleData.HistoryWave <= list[1])
			{
				SetTextureByPath(current.Icon, GetTexture(13));
				break;
			}
		}
	}

	private IReadOnlyList<int> GetInitWeaponIds(KurotatoRoleData kurotatoRoleData)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelCharacterByRoleIdAndLevelId = KurotatoConfig.Instance.GetLevelCharacterByRoleIdAndLevelId(RoleId, LevelId);
		if (!levelCharacterByRoleIdAndLevelId.HasValue)
		{
			return kurotatoRoleData.InitWeaponIds;
		}
		KurotatoLevelCharacter value = levelCharacterByRoleIdAndLevelId.Value;
		return new List<int>(value.InitWeaponIdsIter());
	}

	private IReadOnlyList<int> GetInitItemIds(KurotatoRoleData kurotatoRoleData)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelCharacterByRoleIdAndLevelId = KurotatoConfig.Instance.GetLevelCharacterByRoleIdAndLevelId(RoleId, LevelId);
		if (!levelCharacterByRoleIdAndLevelId.HasValue)
		{
			return kurotatoRoleData.InitItemIds;
		}
		List<int> list = new List<int>();
		KurotatoLevelCharacter value = levelCharacterByRoleIdAndLevelId.Value;
		foreach (int item in value.InitItemIdsIter())
		{
			Nullable itemConfigByItemId = KurotatoConfig.Instance.GetItemConfigByItemId(item);
			if (itemConfigByItemId.HasValue)
			{
				KurotatoItem valueOrDefault = itemConfigByItemId.GetValueOrDefault();
				if (valueOrDefault.Type == 2)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003COnRoleToggleClickCallback_003Ed__24))]
	private UniTask OnRoleToggleClickCallback(int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnRoleToggleClickCallback_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnRoleToggleClickCallback_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private KurotatoRoleGridItem CreateRoleItem()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		KurotatoRoleGridItem kurotatoRoleGridItem = new KurotatoRoleGridItem();
		KurotatoLevel value = KurotatoConfig.Instance.GetLevelConfig(LevelId).Value;
		kurotatoRoleGridItem.LimitRoleList = new List<int>(value.CharactersIter());
		kurotatoRoleGridItem.RecommendRoleList = new List<int>(value.RecommendCharactersIter());
		kurotatoRoleGridItem.IsEndlessLevel = value.LevelGroup == 3;
		kurotatoRoleGridItem.SetToggleClickCallback((int roleId) =>
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			SeqPlayer.PlayOrReplaySequenceByName("Switch");
			UniTaskExtensions.Forget(OnRoleToggleClickCallback(roleId));
		});
		return kurotatoRoleGridItem;
	}

	private void OnWeaponToggleClickCallback(IKurotatoSmallItemGridData data)
	{
		KurotatoRoleData kurotatoRoleData = KurotatoActivityData.GetKurotatoRoleData(RoleId);
		IReadOnlyList<int> initWeaponIds = GetInitWeaponIds(kurotatoRoleData);
		IReadOnlyList<int> initItemIds = GetInitItemIds(kurotatoRoleData);
		List<KurotatoCardTip> list = new List<KurotatoCardTip>();
		foreach (int item in initWeaponIds)
		{
			list.Add(new KurotatoCardTip
			{
				CardType = EKurotatoCardType.Weapon,
				SelectId = item,
				IsConfigId = true
			});
		}
		List<KurotatoCardTip> list2 = new List<KurotatoCardTip>();
		foreach (int item2 in initItemIds)
		{
			list2.Add(new KurotatoCardTip
			{
				CardType = EKurotatoCardType.Item,
				SelectId = item2,
				IsConfigId = true
			});
		}
		List<KurotatoCardTip> list3 = new List<KurotatoCardTip>();
		list3.AddRange(list);
		list3.AddRange(list2);
		List<int> list4 = new List<int>();
		list4.AddRange(initWeaponIds);
		list4.AddRange(initItemIds);
		UiManager.Instance.OpenView(EUiViewName.KurotatoPopupWeaponDetailView, new KurotatoPopupItemDetailOpenParam
		{
			Index = list4.FindIndex((int id) => id == data.Id),
			CardData = list3,
			IsOutSide = true
		});
	}

	private CSharpScript.Game.Module.Kurotato.View.Components.KurotatoWeaponSmallItemGrid CreateWeapon()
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

	private void OnArchiveBtnClick()
	{
		KurotatoRoleData kurotatoRoleData = KurotatoActivityData.GetKurotatoRoleData(RoleId);
		if (kurotatoRoleData.ArchivedData == null)
		{
			Log.Instance.Error((ELogModule)350, (ELogAuthor)72, "点击存档按钮时角色无存档数据", new ReadOnlySpan<(string, object)>(("roleId", (object)RoleId)));
			return;
		}
		KurotatoSaveViewOpenParam kurotatoSaveViewOpenParam = new KurotatoSaveViewOpenParam();
		int num = 1;
		List<KurotatoInstInfo> list = new List<KurotatoInstInfo>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<KurotatoInstInfo> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = kurotatoRoleData.ArchivedData;
		kurotatoSaveViewOpenParam.InstInfos = list;
		kurotatoSaveViewOpenParam.DefaultIndex = 0;
		KurotatoSaveViewOpenParam param = kurotatoSaveViewOpenParam;
		UiManager.Instance.OpenView(EUiViewName.KurotatoTabMainView, param);
	}

	private void OnGotoBtnClick()
	{
		KurotatoController.Instance.RequestEnterInst(LevelId, RoleId, isContinue: false);
	}

	private void OnContinueBtnClick()
	{
		KurotatoController.Instance.RequestEnterInst(LevelId, RoleId, isContinue: true);
	}

	private void OnRestartBtnClick()
	{
		KurotatoController.Instance.RequestEnterInst(LevelId, RoleId, isContinue: false);
	}

	private void OnLockBtnClick()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		int conditionId = KurotatoActivityData.GetKurotatoRoleData(RoleId).ConditionId;
		int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(conditionId);
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		int[] array = groupConditionIds;
		for (int i = 0; i < array.Length; i++)
		{
			int conditionId2 = array[i];
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId2);
			int accessType = -1;
			Condition value = conditionConfig.Value;
			if (value.AccessId > 0)
			{
				GetWayConfig instance = GetWayConfig.Instance;
				value = conditionConfig.Value;
				AccessPath value2 = instance.GetConfigById(value.AccessId).Value;
				accessType = value2.SkipName;
			}
			ActivityConditionData activityConditionData = new ActivityConditionData
			{
				ConditionId = conditionId2
			};
			value = conditionConfig.Value;
			activityConditionData.ConditionTextId = value.Description;
			activityConditionData.IsFinished = LevelGeneralController.Instance.CheckCondition(conditionId2.ToString(), null, false);
			value = conditionConfig.Value;
			activityConditionData.AccessId = value.AccessId;
			activityConditionData.AccessType = accessType;
			list.Add(activityConditionData);
		}
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, new ConditionGroupData(conditionId, list));
	}
}
