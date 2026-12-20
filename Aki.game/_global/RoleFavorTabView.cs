using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleLangCustomModel;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.RoleUi.RoleFavor;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleFavorTabView : UiTabViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleFavorTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleFavorTabView roleFavorTabView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					roleFavorTabView.RoleLangItem = new RoleLangCustomItem();
					val2 = roleFavorTabView.RoleLangItem.CreateThenShowByActorAsync(((UActorComponent)roleFavorTabView.GetItem(11)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0096;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010f;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_010f:
					val.GetResult();
					val2 = RoleController.Instance.SendRoleFavorListRequestAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					break;
					IL_0096:
					val.GetResult();
					roleFavorTabView.RoleLangItem.OnSetPlayerVoice = roleFavorTabView.OnSetPlayerVoice;
					val2 = RoleLangCustomModel.Instance.RequestServerVoiceData();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_010f;
				}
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

	private RoleViewAgent? RoleViewAgent;

	private RoleLangCustomItem? RoleLangItem;

	private int? PlayAudioHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickExperienceButton)),
			(4, new Action(OnClickVoiceButton)),
			(5, new Action(OnClickActionButton)),
			(6, new Action(OnClickPreciousItemButton))
		};
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.UpdateRoleFavorData, OnUpdateRoleFavorData);
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, OnRoleSystemChangeRole);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateRoleFavorData, (Delegate)new Action<int>(OnUpdateRoleFavorData));
		EventSystem.Instance.Remove(EEventName.RoleSystemChangeRole, (Delegate)new Action<int>(OnRoleSystemChangeRole));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RoleViewAgent = ExtraParams as RoleViewAgent;
		if (RoleViewAgent == null)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)59, "RoleViewAgent为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"RoleFavorTabView")));
		}
	}

	protected override void OnBeforeShow()
	{
		PlayMontageStart();
		RefreshRedDot();
		UAnimInstance animInstance = GetAnimInstance();
		if (animInstance != null)
		{
			animInstance.Montage_Stop(0f, (UAnimMontage)null);
		}
		Refresh();
	}

	protected override void OnHideUiTabViewBase(bool fromToggle)
	{
		if (PlayAudioHandle.HasValue)
		{
			AudioSystem.Instance.ExecuteAction(PlayAudioHandle.Value, (EAudioActionType)0, (Nullable)null);
			PlayAudioHandle = null;
		}
		RoleLangItem?.OnTabViewHide();
	}

	private void OnUpdateRoleFavorData(int _)
	{
		Refresh();
	}

	private void OnRoleSystemChangeRole(int _)
	{
		Refresh();
	}

	private void Refresh()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(curSelectRoleId);
		if (roleDataById == null)
		{
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(curSelectRoleId);
		if (!roleConfig.HasValue)
		{
			return;
		}
		RoleConfig instance = RoleConfig.Instance;
		RoleInfo value = roleConfig.Value;
		string roleName = instance.GetRoleName(value.Name);
		UUIText text = GetText(1);
		UUIText text2 = GetText(2);
		UUIText text3 = GetText(0);
		value = roleConfig.Value;
		bool flag = value.PartyId != 9;
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(flag);
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
		UUIButtonComponent? button2 = GetButton(3);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(flag);
		}
		if (flag)
		{
			if (text3 != null)
			{
				text3.SetText(roleName, true);
			}
		}
		else if (text3 != null)
		{
			text3.SetText(roleDataById.GetName(), true);
		}
		RoleFavorData favorData = roleDataById.GetFavorData();
		int favorLevel = favorData.GetFavorLevel();
		LguiUtil.Instance.SetLocalText(text, "FavorLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(favorLevel));
		Nullable favorLevelConfig = RoleFavorConfig.Instance.GetFavorLevelConfig(favorLevel);
		int favorExp = favorData.GetFavorExp();
		FavorLevel value2;
		if (favorLevelConfig.HasValue)
		{
			LguiUtil instance2 = LguiUtil.Instance;
			object[] array = new object[2] { favorExp, null };
			value2 = favorLevelConfig.Value;
			array[1] = value2.LevelUpExp;
			instance2.SetLocalText(text2, "RoleExp", new _003C_003Ez__ReadOnlyArray<object>(array));
		}
		else
		{
			Nullable favorLevelConfig2 = RoleFavorConfig.Instance.GetFavorLevelConfig(favorLevel - 1);
			if (favorLevelConfig2.HasValue)
			{
				value2 = favorLevelConfig2.Value;
				int levelUpExp = value2.LevelUpExp;
				LguiUtil.Instance.SetLocalText(text2, "RoleExp", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { levelUpExp, levelUpExp }));
			}
		}
		RefreshRedDot();
		bool? boolConfig = ConfigCommonParamById.GetBoolConfig("NeedShowRoleLangCustom");
		if (boolConfig.HasValue && boolConfig.Value)
		{
			RoleLangItem.Refresh(curSelectRoleId);
		}
		else
		{
			RoleLangItem.SetUiActive(visibility: false);
		}
	}

	private void RefreshRedDot()
	{
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		if (curSelectRoleData != null)
		{
			RoleFavorData favorData = curSelectRoleData.GetFavorData();
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(favorData.IsFavorItemCanUnlock(EFavorContentType.ExperienceStory));
			}
			UUIItem? item2 = GetItem(8);
			if (item2 != null)
			{
				item2.SetUIActive(favorData.IsFavorItemCanUnlock(EFavorContentType.Voice));
			}
			UUIItem? item3 = GetItem(9);
			if (item3 != null)
			{
				item3.SetUIActive(favorData.IsFavorItemCanUnlock(EFavorContentType.Action));
			}
			UUIItem? item4 = GetItem(10);
			if (item4 != null)
			{
				item4.SetUIActive(favorData.IsFavorItemCanUnlock(EFavorContentType.PreciousItem));
			}
		}
	}

	protected void PlayMontageStart()
	{
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Favor);
	}

	private USkeletalMeshComponent? GetRoleActorMesh()
	{
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		if (roleSystemRoleActor == null)
		{
			return null;
		}
		USkeletalMeshComponent val = (roleSystemRoleActor.Model?.CheckGetComponent<UiModelActorComponent>())?.MainMeshComponent;
		if (val == null)
		{
			return null;
		}
		return val;
	}

	private UAnimInstance? GetAnimInstance()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent roleActorMesh = GetRoleActorMesh();
		if (roleActorMesh == null)
		{
			return null;
		}
		UAnimInstance animInstance = roleActorMesh.GetAnimInstance();
		if (animInstance == null)
		{
			return null;
		}
		return animInstance.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE);
	}

	protected void OnClickExperienceButton()
	{
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		if (!RoleFavorConfig.Instance.GetFavorRoleInfoConfig(curSelectRoleId).HasValue)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "该角色的好感度配置FavorRoleInfo找不到!!!", new ReadOnlySpan<(string, object)>(("角色Id", (object)curSelectRoleId)));
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.RoleFavorInfoView, new RoleFavorInfoViewParams
		{
			RoleId = curSelectRoleId,
			FavorTabType = EFavorTabType.Experience
		});
	}

	protected void OnClickVoiceButton()
	{
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		EFavorVoiceType type = EFavorVoiceType.FavorNatureVoice;
		IReadOnlyList<FavorWord> favorWordConfig = RoleFavorConfig.Instance.GetFavorWordConfig(curSelectRoleId, (int)type);
		if (favorWordConfig == null || favorWordConfig.Count == 0)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "该角色的好感度配置FavorWord找不到!!!", new ReadOnlySpan<(string, object)>(("角色Id", (object)curSelectRoleId)));
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.RoleFavorInfoView, new RoleFavorInfoViewParams
		{
			RoleId = curSelectRoleId,
			FavorTabType = EFavorTabType.Voice
		});
	}

	protected void OnClickActionButton()
	{
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		EFavorActionType type = EFavorActionType.IdleAction;
		IReadOnlyList<Motion> roleMotionByType = MotionConfig.Instance.GetRoleMotionByType(curSelectRoleId, (int)type);
		if (roleMotionByType == null || roleMotionByType.Count == 0)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "该角色的好感度配置Motion找不到!!!", new ReadOnlySpan<(string, object)>(("角色Id", (object)curSelectRoleId)));
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.RoleFavorInfoView, new RoleFavorInfoViewParams
		{
			RoleId = curSelectRoleId,
			FavorTabType = EFavorTabType.Action
		});
	}

	protected void OnClickPreciousItemButton()
	{
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		IReadOnlyList<FavorGoods> favorGoodsConfig = RoleFavorConfig.Instance.GetFavorGoodsConfig(curSelectRoleId);
		if (favorGoodsConfig == null || favorGoodsConfig.Count == 0)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "该角色的好感度配置FavorGoods找不到!!!", new ReadOnlySpan<(string, object)>(("角色Id", (object)curSelectRoleId)));
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.RoleFavorInfoView, new RoleFavorInfoViewParams
		{
			RoleId = curSelectRoleId,
			FavorTabType = EFavorTabType.PreciousItem
		});
	}

	private void OnSetPlayerVoice()
	{
		if (PlayAudioHandle.HasValue)
		{
			AudioSystem.Instance.ExecuteAction(PlayAudioHandle.Value, (EAudioActionType)0, (Nullable)null);
		}
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		PlayAudioHandle = RoleLangCustomModel.Instance.PlayVoiceOnSetVoice(curSelectRoleId);
	}
}
