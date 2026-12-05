using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerLoadingTeamRoleItem : GridProxyAbstract<int>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshRoleSkinAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerLoadingTeamRoleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerLoadingTeamRoleItem wheelTowerLoadingTeamRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				}
				RoleDataBase roleDataBase = wheelTowerLoadingTeamRoleItem.RoleDataBase;
				if (roleDataBase != null)
				{
					RoleInfo roleConfig = roleDataBase.GetRoleConfig();
					int roleSkinId = roleDataBase.GetRoleSkinId();
					string path;
					if (!wheelTowerLoadingTeamRoleItem.IsTemplateRole && roleSkinId > 0)
					{
						Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId);
						object obj;
						if (!roleSkinConfig.HasValue)
						{
							obj = null;
						}
						else
						{
							RoleSkin valueOrDefault = roleSkinConfig.GetValueOrDefault();
							obj = valueOrDefault.FormationRoleCard;
						}
						if (obj == null)
						{
							obj = roleConfig.FormationRoleCard;
						}
						path = (string)obj;
					}
					else
					{
						path = roleConfig.FormationRoleCard;
					}
					UniTask val2 = wheelTowerLoadingTeamRoleItem.SetTextureAsync(path, wheelTowerLoadingTeamRoleItem.GetTexture(0));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleSkinAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00e2;
				}
				goto end_IL_000e;
				IL_00e2:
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

	private RoleDataBase? RoleDataBase;

	private bool IsTemplateRole;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		int id = WheelTowerModel.Instance.TryGetRealRoleId(roleId);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(id);
		if (roleDataById == null)
		{
			return;
		}
		bool flag = WheelTowerModel.Instance.IsTemplateRole(roleId);
		RoleDataBase = roleDataById;
		IsTemplateRole = flag;
		int num2;
		if (flag)
		{
			Nullable trialRoleConfig = TrialRoleConfig.Instance.GetTrialRoleConfig(roleId);
			int num;
			if (!trialRoleConfig.HasValue)
			{
				num = 90;
			}
			else
			{
				TrialRoleInfo valueOrDefault = trialRoleConfig.GetValueOrDefault();
				num = valueOrDefault.Level;
			}
			num2 = num;
		}
		else
		{
			num2 = roleDataById.GetLevelData().GetLevel();
		}
		RoleInfo roleConfig = roleDataById.GetRoleConfig();
		Nullable elementConfig = CommonConfig.Instance.GetElementConfig(roleConfig.ElementId);
		if (elementConfig.HasValue)
		{
			ElementInfo value = elementConfig.Value;
			SetTextureShowUntilLoaded(value.Icon5, GetTexture(2));
		}
		int value2 = gridIndex + 1;
		string resourceId = $"T_WheelTowerLoadingTeamNum{value2}";
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureShowUntilLoaded(resourcePath, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "Text_LevelShow_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num2));
		LguiUtil.Instance.SetLocalTextNew(GetText(4), roleConfig.Name);
		int roleSkillBranchIndexInGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInGamePlay(roleId, ESkillBranchCacheType.WheeTowerLoading);
		FVector val = new FVector(0f, (float)((roleSkillBranchIndexInGamePlay != 0) ? 180 : 0), 0f);
		FRotator val2 = FRotator.MakeFromEuler(ref val);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIRelativeRotation(ref val2);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(roleSkillBranchIndexInGamePlay > -1);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleSkinAsync_003Ed__4))]
	public UniTask RefreshRoleSkinAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleSkinAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleSkinAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
