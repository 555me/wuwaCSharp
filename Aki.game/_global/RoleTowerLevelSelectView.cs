using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Encircle;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerLevelSelectView : UiViewBase
{
	private static class EChildType
	{
		public const int UiItemCaption = 0;

		public const int SpineRolePix = 1;

		public const int ItemScroll = 2;

		public const int UiItemRoleCard = 3;

		public const int TxtRoleName = 4;

		public const int PnlPassing = 5;

		public const int PnlUnlockContent = 6;

		public const int PnlLockState = 7;

		public const int TxtLockState = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerLevelSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerLevelSelectView CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals10.Caption = new PopupCaptionItem(CS_0024_003C_003E8__locals10.GetItem(0));
					CS_0024_003C_003E8__locals10.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals10.CloseMe();
					});
					RoleTowerModel.Instance.AddHomeBtnLeaveDungeonCallback(CS_0024_003C_003E8__locals10.UiBehaviourHomeBtn);
					CS_0024_003C_003E8__locals10.UnlockPanel = new RoleTowerLevelUnlockPanel();
					UniTask val = CS_0024_003C_003E8__locals10.UnlockPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(6)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals10.UnlockPanel.SetGroupId(CS_0024_003C_003E8__locals10.OpenParam?.GroupId ?? 0);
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

	private PopupCaptionItem? Caption;

	private LoopScrollView<RoleTowerRoleCardItem, RoleTowerRoleCardData>? RoleList;

	private RoleTowerLevelUnlockPanel? UnlockPanel;

	private bool SelectInited;

	private int LastSelectLevel;

	private int RolePixRefreshToken;

	private int RolePixRoleId;

	private const long HourSec = 3600L;

	private new RoleTowerLevelSelectViewParams? OpenParam => base.OpenParam as RoleTowerLevelSelectViewParams;

	public RoleTowerLevelSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(USpineSkeletonAnimationComponent)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText))
		};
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
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		RoleList = new LoopScrollView<RoleTowerRoleCardItem, RoleTowerRoleCardData>(GetLoopScrollViewComponent(2), (AUIBaseActor)((UActorComponent)GetItem(3)).GetOwner(), () => new RoleTowerRoleCardItem());
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoleTowerLevelSelectUpdate, (Delegate)new Action<int>(OnLevelSelectChanged));
		EventSystem.Instance.Add(EEventName.RoleTowerInfoUpdate, (Action)OnInfoUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleTowerLevelSelectUpdate, (Delegate)new Action<int>(OnLevelSelectChanged));
		EventSystem.Instance.Remove(EEventName.RoleTowerInfoUpdate, (Action)OnInfoUpdate);
	}

	protected override void OnBeforeShow()
	{
		InitSelectLevel();
		SelectInited = false;
		RefreshRoleList();
		RefreshRightPanel();
	}

	private static List<RoleTowerLevel> GetSortedLevelList(int groupId)
	{
		List<RoleTowerLevel> list = new List<RoleTowerLevel>(RoleTowerModel.Instance.GetLevelCfgListByGroup(groupId));
		list.Sort((RoleTowerLevel a, RoleTowerLevel b) =>
		{
			bool flag = RoleTowerModel.Instance.GetLevelState(a.Id)?.IsUnlock ?? false;
			bool num = RoleTowerModel.Instance.GetLevelState(b.Id)?.IsUnlock ?? false;
			int num2 = ((!flag) ? 1 : 0);
			int num3 = ((!num) ? 1 : 0);
			if (num2 != num3)
			{
				return num2 - num3;
			}
			return (a.SortId != b.SortId) ? (b.SortId - a.SortId) : (b.Id - a.Id);
		});
		return list;
	}

	private void InitSelectLevel()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		List<RoleTowerLevel> sortedLevelList = GetSortedLevelList(OpenParam?.GroupId ?? 0);
		if (sortedLevelList.Count > 0)
		{
			RoleTowerModel instance = RoleTowerModel.Instance;
			RoleTowerLevel val = sortedLevelList[0];
			instance.CurSelectLevel = val.Id;
		}
	}

	private void RefreshRoleList()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		List<RoleTowerLevel> sortedLevelList = GetSortedLevelList(OpenParam?.GroupId ?? 0);
		int curSelectLevel = RoleTowerModel.Instance.CurSelectLevel;
		List<RoleTowerRoleCardData> dataList = new List<RoleTowerRoleCardData>();
		int selectIndex = 0;
		for (int i = 0; i < sortedLevelList.Count; i++)
		{
			List<RoleTowerRoleCardData> list = dataList;
			RoleTowerRoleCardData roleTowerRoleCardData = new RoleTowerRoleCardData();
			RoleTowerLevel val = sortedLevelList[i];
			roleTowerRoleCardData.LevelId = val.Id;
			list.Add(roleTowerRoleCardData);
			val = sortedLevelList[i];
			if (val.Id == curSelectLevel)
			{
				selectIndex = i;
			}
		}
		RoleList?.RefreshByData(dataList, keepContentPosition: false, () =>
		{
			if (dataList.Count > 0)
			{
				RoleList?.SelectGridProxy(selectIndex);
			}
		});
	}

	private void OnLevelSelectChanged(int levelId)
	{
		RefreshRightPanel();
		if (SelectInited && levelId != LastSelectLevel)
		{
			PlaySequence("Switch");
		}
		SelectInited = true;
		LastSelectLevel = levelId;
	}

	private void OnInfoUpdate()
	{
		RefreshRoleList();
		RefreshRightPanel();
	}

	private void RefreshRightPanel()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		int curSelectLevel = RoleTowerModel.Instance.CurSelectLevel;
		Nullable levelCfg = RoleTowerModel.Instance.GetLevelCfg(curSelectLevel);
		if (levelCfg.HasValue)
		{
			RoleTowerLevelData levelState = RoleTowerModel.Instance.GetLevelState(curSelectLevel);
			bool flag = levelState?.IsUnlock ?? false;
			bool uIActive = levelState?.IsAllPass ?? false;
			RefreshRolePixAndName(levelCfg.Value);
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
			UUIItem? item2 = GetItem(6);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			UnlockPanel?.Refresh(curSelectLevel, flag);
			UUIItem? item3 = GetItem(7);
			if (item3 != null)
			{
				item3.SetUIActive(!flag);
			}
			if (!flag)
			{
				RefreshLockState(levelState);
			}
		}
	}

	private void RefreshRolePixAndName(RoleTowerLevel levelCfg)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		int mainRoleId = levelCfg.MainRoleId;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(mainRoleId);
		if (!roleConfig.HasValue)
		{
			Log.Instance.Info((ELogModule)4, (ELogAuthor)5, "RoleTower.LevelSelect 角色配置缺失", new ReadOnlySpan<(string, object)>(("roleId", (object)mainRoleId)));
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		RoleInfo value = roleConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
		value = roleConfig.Value;
		RefreshRolePix(mainRoleId, value.SkinId);
	}

	private void RefreshRolePix(int roleId, int originSkinId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		USpineSkeletonAnimationComponent spine = GetSpine(1);
		USpineSkeletonAnimationComponent val = spine;
		object obj;
		if (val == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)val).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		UUIItem roleItem = (UUIItem)((obj is UUIItem) ? obj : null);
		if (spine == null || roleItem == null || roleId == RolePixRoleId)
		{
			return;
		}
		RolePixRoleId = roleId;
		int refreshToken = ++RolePixRefreshToken;
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(originSkinId);
		if (roleSkinConfig.HasValue)
		{
			RoleSkin value = roleSkinConfig.Value;
			if (!string.IsNullOrEmpty(value.FormationSpineAtlas))
			{
				value = roleSkinConfig.Value;
				if (!string.IsNullOrEmpty(value.FormationSpineSkeletonData))
				{
					value = roleSkinConfig.Value;
					float[] param = value.GetSpineParamArray();
					roleItem.SetUIActive(false);
					value = roleSkinConfig.Value;
					string formationSpineAtlas = value.FormationSpineAtlas;
					value = roleSkinConfig.Value;
					UniTaskExtensions.ContinueWith(SetSpineAssetByPath(formationSpineAtlas, value.FormationSpineSkeletonData, spine), (Action)(() =>
					{
						//IL_0063: Unknown result type (might be due to invalid IL or missing references)
						if (refreshToken == RolePixRefreshToken)
						{
							if (param.Length >= 3)
							{
								roleItem.SetAnchorOffsetX(param[0]);
								roleItem.SetAnchorOffsetY(param[1]);
								roleItem.SetUIItemScale(new FVector(param[2], param[2], param[2]));
							}
							roleItem.SetUIActive(true);
							spine.SetAnimation(0, ESpineAnimation.Idle.ToEnumString(), true);
						}
					}));
					return;
				}
			}
		}
		roleItem.SetUIActive(false);
	}

	private void RefreshLockState(RoleTowerLevelData? state)
	{
		UUIText text = GetText(8);
		if (text != null)
		{
			long num = state?.UnlockTime ?? 0;
			if (num <= 0)
			{
				((UUIItem)text).SetUIActive(false);
				return;
			}
			long num2 = num - (long)TimeUtil.Instance.GetServerTime();
			long num3 = ((num2 <= 0) ? 0 : ((num2 + 3600 - 1) / 3600));
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text, "RoleTowerLevelLockDes", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				num3 / 24,
				num3 % 24
			}));
		}
	}
}
