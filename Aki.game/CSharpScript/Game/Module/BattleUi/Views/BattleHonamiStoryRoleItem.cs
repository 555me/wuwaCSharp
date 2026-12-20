using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleHonamiStoryRoleItem : UiPanelBase
{
	private enum EComponentType
	{
		RoleTexture,
		SuitItemA,
		SuitItemB,
		SuitItemC,
		EmptySprite,
		SuitPanel,
		LevelUpSprite,
		BuffEffect
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateSuitItem_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleHonamiStoryRoleItem _003C_003E4__this;

		public EComponentType suitType;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleHonamiStoryRoleItem battleHonamiStoryRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					BattleHonamiStoryRoleSuitItem battleHonamiStoryRoleSuitItem = new BattleHonamiStoryRoleSuitItem();
					battleHonamiStoryRoleItem.SuitItems.Add(battleHonamiStoryRoleSuitItem);
					UniTask val = battleHonamiStoryRoleSuitItem.CreateThenShowByActorAsync(((UActorComponent)battleHonamiStoryRoleItem.GetItem((int)suitType)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSuitItem_003Ed__8>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleHonamiStoryRoleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleHonamiStoryRoleItem battleHonamiStoryRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					EComponentType[] array = new EComponentType[3]
					{
						EComponentType.SuitItemA,
						EComponentType.SuitItemB,
						EComponentType.SuitItemC
					};
					List<UniTask> list = new List<UniTask>();
					EComponentType[] array2 = array;
					foreach (EComponentType suitType in array2)
					{
						list.Add(battleHonamiStoryRoleItem.CreateSuitItem(suitType));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
	private struct _003COnHideAsyncImplementImplement_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleHonamiStoryRoleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleHonamiStoryRoleItem battleHonamiStoryRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (battleHonamiStoryRoleItem.SequencePlayer == null)
					{
						goto IL_009f;
					}
					battleHonamiStoryRoleItem.SequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
					UniTask val = battleHonamiStoryRoleItem.SequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__11>(ref val2, ref this);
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
				goto IL_009f;
				IL_009f:
				if (battleHonamiStoryRoleItem.BuffEffectTimerHandle != null)
				{
					battleHonamiStoryRoleItem.BuffEffectTimerHandle.Remove();
					battleHonamiStoryRoleItem.BuffEffectTimerHandle = null;
					((UUIItem)battleHonamiStoryRoleItem.GetUiNiagara(7)).SetUIActive(false);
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

	private readonly List<BattleHonamiStoryRoleSuitItem> SuitItems = new List<BattleHonamiStoryRoleSuitItem>();

	private UiSequencePlayer? SequencePlayer;

	private TimerHandle? HideTimerHandle;

	private TimerHandle? BuffEffectTimerHandle;

	private Action? OnAfterHideCallback;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateSuitItem_003Ed__8))]
	private UniTask CreateSuitItem(EComponentType suitType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSuitItem_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.suitType = suitType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSuitItem_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		((UUIItem)GetUiNiagara(7)).SetUIActive(false);
	}

	protected override void OnBeforeShow()
	{
		SequencePlayer?.PlaySequencePurely("Start");
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplementImplement_003Ed__11))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterHide()
	{
		OnAfterHideCallback?.Invoke();
	}

	protected override void OnBeforeDestroy()
	{
		OnAfterHideCallback = null;
		SequencePlayer?.Clear();
		SequencePlayer = null;
		TimerHandle? hideTimerHandle = HideTimerHandle;
		if (hideTimerHandle != null)
		{
			hideTimerHandle.Remove();
		}
		HideTimerHandle = null;
	}

	public void RegisterOnAfterHide(Action onAfterHide)
	{
		OnAfterHideCallback = onAfterHide;
	}

	public void ShowRoleItem(HonamiStoryRoleItemData data, int duration)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		int roleId = data.RoleId;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (!roleConfig.HasValue)
		{
			Log.Instance.Warn((ELogModule)287, (ELogAuthor)49, "拾取提示角色配置不存在", new ReadOnlySpan<(string, object)>(("RoleId", (object)roleId)));
			OnAfterHideCallback?.Invoke();
			return;
		}
		RoleInfo value = roleConfig.Value;
		SetActive(visibility: true);
		UUITexture texture = GetTexture(0);
		((UUIItem)texture).SetUIActive(false);
		RoleSkinData roleSkinDataByRoleId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(roleId);
		string roleHeadIconLarge;
		if (roleSkinDataByRoleId == null)
		{
			roleHeadIconLarge = value.RoleHeadIconLarge;
		}
		else
		{
			RoleSkin roleSkinConfig = roleSkinDataByRoleId.GetRoleSkinConfig();
			roleHeadIconLarge = roleSkinConfig.RoleHeadIconLarge;
		}
		string path = roleHeadIconLarge;
		SetRoleIconByRoleIdOrSkinId(path, texture, roleId, value.SkinId, (bool _) =>
		{
			UUITexture? texture2 = GetTexture(0);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(true);
			}
		});
		if (data.BuffActive)
		{
			((UUIItem)GetUiNiagara(7)).SetUIActive(true);
			BuffEffectTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				BuffEffectTimerHandle = null;
				((UUIItem)GetUiNiagara(7)).SetUIActive(false);
			}), 1000f, (Stat)null, (string)null, true, 1f);
		}
		List<int> suitIdList = data.SuitIdList;
		List<HonamiStoryWeaponSuitActiveData> suitDataList = data.SuitDataList;
		bool flag = suitIdList == null || suitDataList == null;
		((UUIItem)GetSprite(4)).SetUIActive(flag);
		GetItem(5).SetUIActive(!flag);
		if (flag)
		{
			StartAutoHide(duration);
			return;
		}
		int itemSubType = data.ItemSubType;
		int count = SuitItems.Count;
		int num = Math.Min(suitIdList.Count, count);
		BattleHonamiStoryRoleSuitItem battleHonamiStoryRoleSuitItem = null;
		for (int num2 = 0; num2 < num; num2++)
		{
			int suitId = suitIdList[num2];
			HonamiStoryWeaponSuitActiveData honamiStoryWeaponSuitActiveData = suitDataList[num2];
			int weaponPluginType = HonamiStoryModel.Instance.GetWeaponSuitData(suitId).WeaponPluginType;
			BattleHonamiStoryRoleSuitItem battleHonamiStoryRoleSuitItem2 = SuitItems[num2];
			battleHonamiStoryRoleSuitItem2.Refresh(honamiStoryWeaponSuitActiveData, weaponPluginType);
			battleHonamiStoryRoleSuitItem2.SetUiActive(visibility: true);
			if (honamiStoryWeaponSuitActiveData.IsActive && itemSubType == weaponPluginType)
			{
				battleHonamiStoryRoleSuitItem = battleHonamiStoryRoleSuitItem2;
			}
		}
		battleHonamiStoryRoleSuitItem?.PlayBurst();
		for (int num3 = num; num3 < count; num3++)
		{
			SuitItems[num3].SetUiActive(visibility: false);
		}
		StartAutoHide(duration);
	}

	private void StartAutoHide(int duration)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		HideTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			HideTimerHandle = null;
			if (!IsHideOrHiding)
			{
				SetActive(visibility: false);
			}
		}), (float)duration, (Stat)null, (string)null, true, 1f);
	}

	public void HideRoleItem()
	{
		TimerHandle? hideTimerHandle = HideTimerHandle;
		if (hideTimerHandle != null)
		{
			hideTimerHandle.Remove();
		}
		HideTimerHandle = null;
		if (!IsHideOrHiding)
		{
			SetActive(visibility: false);
		}
	}
}
