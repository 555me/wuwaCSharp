using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AbyssDangoItem : GridProxyAbstract<AbyssDangoItemData>
{
	private enum EComponent
	{
		QualityItem,
		AvatarTexture,
		BelongTexture,
		AddCountItem,
		LevelText,
		LockItem,
		SelectToggle,
		LikeItem,
		RedDot
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshQualitySpriteAsync_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0136: Unknown result type (might be due to invalid IL or missing references)
				//IL_013b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0143: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
				//IL_0101: Unknown result type (might be due to invalid IL or missing references)
				//IL_0106: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Expected Obj, but got Unknown
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_011b: Unknown result type (might be due to invalid IL or missing references)
				//IL_011d: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Unknown result type (might be due to invalid IL or missing references)
				//IL_008e: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass13_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						if (num != 1)
						{
							UniTask val;
							if (obj._003C_003E4__this.DangoCircleQualityItem == null)
							{
								obj._003C_003E4__this.DangoCircleQualityItem = new AbyssDangoCircleQualityItem();
								obj._003C_003E4__this.QualityItemPromise = new CustomPromise();
								val = obj._003C_003E4__this.DangoCircleQualityItem.CreateByActorAsync(((UActorComponent)obj._003C_003E4__this.GetItem(0)).GetOwner());
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshQualitySpriteAsync_003Eb__0_003Ed>(ref val2, ref this);
									return;
								}
								goto IL_00c3;
							}
							val = obj._003C_003E4__this.QualityItemPromise.Promise;
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshQualitySpriteAsync_003Eb__0_003Ed>(ref val2, ref this);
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
						goto IL_0159;
					}
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c3;
					IL_00c3:
					val2.GetResult();
					obj._003C_003E4__this.QualityItemPromise.SetResult();
					obj._003C_003E4__this.DangoCircleQualityItem.SetActive(visibility: true);
					goto IL_0159;
					IL_0159:
					Dictionary<int, int> equipPluginMap = DangoAbyssModel.Instance.GetDangoAbyssRoleData(obj.data.DangoId).GetEquipPluginMap();
					DangoCircleQualityData data = new DangoCircleQualityData
					{
						PluginIdMap = equipPluginMap
					};
					obj._003C_003E4__this.DangoCircleQualityItem.RefreshData(data);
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

		public AbyssDangoItem _003C_003E4__this;

		public AbyssDangoItemData data;

		[AsyncStateMachine(typeof(_003C_003CRefreshQualitySpriteAsync_003Eb__0_003Ed))]
		internal UniTask _003CRefreshQualitySpriteAsync_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshQualitySpriteAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshQualitySpriteAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private void MoveNext()
		{
			try
			{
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

	private AbyssDangoItemData CurrentData = new AbyssDangoItemData();

	private AbyssDangoCircleQualityItem? DangoCircleQualityItem;

	private CustomPromise? QualityItemPromise;

	private bool RedDotBindState;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action<EToggleState>(OnSelectToggleClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSelectToggleClick(EToggleState toggleState)
	{
		CurrentData.OnSelectCallBack(CurrentData);
	}

	protected override void OnBeforeDestroy()
	{
		if (RedDotBindState)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotDangoFormationRole, GetItem(8));
		}
	}

	public override void Refresh(AbyssDangoItemData data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		RefreshBelongTexture(data);
		RefreshLevelText(data);
		RefreshAvatarTexture(data);
		RefreshQualitySprite(data);
		RefreshToggleState(data);
		RefreshLockItem(data);
		RefreshLikeItem(data);
		if (data.PlayerId == PlayerInfoModel.Instance.GetId())
		{
			RedDotController.Instance.BindRedDot(ERedDotName.RedDotDangoFormationRole, GetItem(8), null, data.DangoId);
			RedDotBindState = true;
		}
	}

	private void RefreshLikeItem(AbyssDangoItemData data)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		Nullable dungeonConfig = BattleTeamModel.Instance.Context.GetDungeonConfig();
		DangoAbyssActivityData currentOpenAbyssActivityData = DangoAbyssModel.Instance.GetCurrentOpenAbyssActivityData();
		if (!dungeonConfig.HasValue || currentOpenAbyssActivityData == null)
		{
			return;
		}
		AbyssChallengeData[] abyssChallengeDataList = currentOpenAbyssActivityData.GetAbyssChallengeDataList();
		for (int i = 0; i < abyssChallengeDataList.Length; i++)
		{
			Nullable config = abyssChallengeDataList[i].GetConfig();
			int? num;
			AbyssInst val;
			if (!config.HasValue)
			{
				num = null;
			}
			else
			{
				val = config.GetValueOrDefault();
				num = val.InstId;
			}
			int? num2 = num;
			InstanceDungeon value = dungeonConfig.Value;
			if (num2 == value.Id)
			{
				val = config.Value;
				bool uIActive = Array.IndexOf(val.RecommendLittleRole(), data.DangoId) >= 0;
				UUIItem? item = GetItem(7);
				if (item != null)
				{
					item.SetUIActive(uIActive);
				}
				return;
			}
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void RefreshToggleState(AbyssDangoItemData data)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(data.SelectState ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(6);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	private void RefreshQualitySprite(AbyssDangoItemData data)
	{
		RefreshQualitySpriteAsync(data);
	}

	private void RefreshQualitySpriteAsync(AbyssDangoItemData data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.data = data;
		UiAsyncTask task = new UiAsyncTask("RefreshQualitySpriteAsync", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass13_0._003C_003CRefreshQualitySpriteAsync_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass13_0._003C_003CRefreshQualitySpriteAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass13_0._003C_003CRefreshQualitySpriteAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	private void RefreshAvatarTexture(AbyssDangoItemData data)
	{
		string formationIcon = DangoAbyssModel.Instance.GetDangoAbyssRoleData(data.DangoId).GetFormationIcon();
		SetTextureByPath(formationIcon, GetTexture(1));
	}

	private void RefreshLevelText(AbyssDangoItemData data)
	{
		AbyssDangoRoleData dangoAbyssRoleData = DangoAbyssModel.Instance.GetDangoAbyssRoleData(data.DangoId);
		int level = dangoAbyssRoleData.GetLevel();
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "AbyssDango_LV", new _003C_003Ez__ReadOnlySingleElementList<object>(level.ToString()));
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!dangoAbyssRoleData.GetIfLock());
		}
	}

	private void RefreshBelongTexture(AbyssDangoItemData data)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		int playerId = data.PlayerId;
		if ((playerId == 0 || DangoAbyssModel.Instance.CheckIsSelf(playerId)) && data.RoleId != 0)
		{
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(data.RoleId);
			RoleInfo value = roleConfig.Value;
			SetRoleIcon(value.RoleHeadIconCircle, GetTexture(2), data.RoleId);
		}
		else
		{
			UUITexture? texture2 = GetTexture(2);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
		}
	}

	private void RefreshLockItem(AbyssDangoItemData data)
	{
		bool ifLock = DangoAbyssModel.Instance.GetDangoAbyssRoleData(data.DangoId).GetIfLock();
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(ifLock);
		}
	}
}
