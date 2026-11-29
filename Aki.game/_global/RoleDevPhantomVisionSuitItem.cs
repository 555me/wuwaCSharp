using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleDevPhantomVisionSuitItem : GridProxyAbstract<RoleDevPhantomVisionSuitItemData>
{
	private enum EComponent
	{
		TxtName,
		PanelDetailLayout,
		ItemBase,
		BtnConfirm,
		IconSprite,
		IconTexture
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitButtonConfirm_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevPhantomVisionSuitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevPhantomVisionSuitItem roleDevPhantomVisionSuitItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevPhantomVisionSuitItem.ButtonConfirm = new ButtonItem();
					UniTask val = roleDevPhantomVisionSuitItem.ButtonConfirm.CreateThenShowByActorAsync(((UActorComponent)roleDevPhantomVisionSuitItem.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtonConfirm_003Ed__7>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevPhantomVisionSuitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevPhantomVisionSuitItem roleDevPhantomVisionSuitItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevPhantomVisionSuitItem.InitDetailVerticalLayout();
					UniTask val = roleDevPhantomVisionSuitItem.InitButtonConfirm();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private GenericLayout<RoleDevPhantomVisionSuitDisplayItem, IRoleDevPhantomSuitDisplayItemData>? DetailVerticalLayout;

	private RoleDevPhantomVisionSuitItemData? Data;

	private ButtonItem? ButtonConfirm;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUITexture))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitDetailVerticalLayout()
	{
		DetailVerticalLayout = new GenericLayout<RoleDevPhantomVisionSuitDisplayItem, IRoleDevPhantomSuitDisplayItemData>((UUILayoutBase)(object)GetHorizontalLayout(1), () => new RoleDevPhantomVisionSuitDisplayItem());
	}

	[AsyncStateMachine(typeof(_003CInitButtonConfirm_003Ed__7))]
	private UniTask InitButtonConfirm()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButtonConfirm_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButtonConfirm_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(RoleDevPhantomVisionSuitItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		ButtonConfirm.SetFunction(OnClickConfirm);
		ButtonConfirm.SetLocalTextNew(Data.ButtonName);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Name);
		if (data.ItemType == EVisionSuitItemType.Dungeon)
		{
			((UUIItem)GetSprite(4)).SetUIActive(false);
			((UUIItem)GetTexture(5)).SetUIActive(true);
			SetTextureByPath(data.TypeIcon, GetTexture(5));
		}
		else if (data.ItemType == EVisionSuitItemType.Phantom)
		{
			((UUIItem)GetSprite(4)).SetUIActive(true);
			((UUIItem)GetTexture(5)).SetUIActive(false);
		}
		RefreshDisplayContent(data);
	}

	private void RefreshDisplayContent(RoleDevPhantomVisionSuitItemData data)
	{
		List<IRoleDevPhantomSuitDisplayItemData> list = new List<IRoleDevPhantomSuitDisplayItemData>();
		if (data.MonsterDataList != null && data.MonsterDataList.Count > 0)
		{
			foreach (IPhantomMonsterItemData monsterData in data.MonsterDataList)
			{
				list.Add(new RoleDevPhantomSuitDisplayItemData
				{
					MonsterData = monsterData
				});
			}
		}
		if (data.RewardDataList != null && data.RewardDataList.Count > 0)
		{
			foreach (IDropRewardItemData rewardData in data.RewardDataList)
			{
				list.Add(new RoleDevPhantomSuitDisplayItemData
				{
					RewardData = rewardData
				});
			}
		}
		DetailVerticalLayout?.RefreshByData(list);
	}

	private void OnClickConfirm(int _)
	{
		if (Data != null)
		{
			if (Data.DungeonId > 0)
			{
				HandleDungeonJump(Data.DungeonId);
				RoleDevController.Instance.LogRoleDevSubPageClick(Data.RoleId, ERoleDevMainPage.Phantom, ERoleDevSubPageButton.NoSoundZoneGo);
			}
			else if (Data.FetterGroupId > 0)
			{
				RoleDevController.Instance.LogRoleDevSubPageClick(Data.RoleId, ERoleDevMainPage.Phantom, ERoleDevSubPageButton.Cost4Go);
				HandleOpenFettersView(Data.FetterGroupId, Data.RoleId, Data.RecommendGroupIds);
			}
		}
	}

	private void HandleDungeonJump(int dungeonId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return;
		}
		SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(dungeonId);
		if (silentAreaDetectData != null)
		{
			AdventureGuideController instance = AdventureGuideController.Instance;
			SilentAreaDetection conf = silentAreaDetectData.Conf;
			if (instance.IsMarkUnlock(conf.MarkId))
			{
				AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
				AdventureGuideController instance2 = AdventureGuideController.Instance;
				conf = silentAreaDetectData.Conf;
				instance2.RequestForDetection((DetectionType)2, conf.LevelPlayList(), dungeonId);
			}
		}
	}

	private void HandleOpenFettersView(int fetterGroupId, int roleId, List<int> recommendGroupIds)
	{
		bool flag = RoleModel.Instance.IsRoleOwned(roleId);
		UiManager.Instance.OpenView(EUiViewName.PhantomBattleFettersView, new object[4] { fetterGroupId, roleId, flag, recommendGroupIds });
	}
}
