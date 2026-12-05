using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ResonanceChainView : UiTabViewBase
{
	private enum EResonanceChainViewCom
	{
		ResonanceItem1,
		ResonanceItem2,
		ResonanceItem3,
		ResonanceItem4,
		ResonanceItem5,
		ResonanceItem6
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitChainItemAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ResonanceChainBaseItem> _003C_003Et__builder;

		public ResonanceChainView _003C_003E4__this;

		public int index;

		private ResonanceChainBaseItem _003CchainItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResonanceChainView resonanceChainView = _003C_003E4__this;
			ResonanceChainBaseItem result;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					_003CchainItem_003E5__2 = new ResonanceChainBaseItem();
					UUIItem val = resonanceChainView.ItemParentList[index];
					resonanceChainView.ShowingItemList[index] = _003CchainItem_003E5__2;
					UniTask val2 = _003CchainItem_003E5__2.CreateByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitChainItemAsync_003Ed__29>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				_003CchainItem_003E5__2.BindToggleCallBack(resonanceChainView.OnToggleCallBack);
				result = _003CchainItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CchainItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CchainItem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ResonanceChainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResonanceChainView resonanceChainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0111;
				}
				resonanceChainView.RoleViewAgent = resonanceChainView.ExtraParams as RoleViewAgent;
				if (resonanceChainView.RoleViewAgent != null)
				{
					resonanceChainView.InitData();
					resonanceChainView.ResetStates();
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 6; i++)
					{
						list.Add(UniTask<ResonanceChainBaseItem>.op_Implicit(resonanceChainView.InitChainItemAsync(i)));
					}
					resonanceChainView.InfoItem = new ResonanceChainInfoItem();
					list.Add(resonanceChainView.InfoItem.CreateByResourceIdAsync("UIItem_ResonanceChainInfo", resonanceChainView.RootItem));
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0111;
				}
				Log.Instance.Error((ELogModule)63, (ELogAuthor)59, "RoleViewAgent为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"ResonanceChainView")));
				goto end_IL_000e;
				IL_0111:
				val.GetResult();
				resonanceChainView.CreateSceneEffect();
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

	private const int RESONANCE_ITEM_COUNT = 6;

	private RoleViewAgent? RoleViewAgent;

	private ResonanceChainBaseItem[]? ShowingItemList;

	private UUIItem[]? ItemParentList;

	private ResonanceChainInfoItem? InfoItem;

	private LevelSequencePlayer? SequencePlayer;

	private int CurSelectId = -1;

	private int? SceneEffectHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitData()
	{
		ItemParentList = new UUIItem[6];
		ShowingItemList = new ResonanceChainBaseItem[6];
		int num = 0;
		for (int i = 0; i < 6; i++)
		{
			ItemParentList[i] = GetItem(num + i);
		}
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		SequencePlayer.BindSequenceStartEvent(OnSequenceStart);
	}

	private void CreateSceneEffect()
	{
		Nullable transform = RenderModuleController.Instance.GetKuroCurrentUiSceneTransform();
		string effectPath = EffectUtil.GetEffectPath("DA_Fx_Group_UIScene_SystemNew_Line");
		SceneEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, in transform, effectPath, "[ResonanceChainView.CreateSceneEffect]", null, EEffectType.UiScene3D);
	}

	private void SetEffectHidden(bool bHidden)
	{
		if (SceneEffectHandle.HasValue)
		{
			EffectSystem.Instance.SetEffectHidden(SceneEffectHandle.Value, bHidden, "[ResonanceChainView.SetEffectHidden]");
		}
	}

	private void DestroySceneEffect()
	{
		if (SceneEffectHandle.HasValue)
		{
			EffectSystem.Instance.StopEffectById(SceneEffectHandle.Value, "[ResonanceChainView.DestroySceneEffect]", immediately: true);
			SceneEffectHandle = null;
		}
	}

	private void ResetStates()
	{
		CurSelectId = -1;
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpdateRoleResonanceDetailView, (Action)OnResonanceUnlockSuccess);
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, OnRoleChange);
		EventSystem.Instance.Add(EEventName.OnRoleInternalViewQuit, (Action)OnRoleInternalViewQuit);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateRoleResonanceDetailView, (Action)OnResonanceUnlockSuccess);
		EventSystem.Instance.Remove(EEventName.RoleSystemChangeRole, (Delegate)new Action<int>(OnRoleChange));
		EventSystem.Instance.Remove(EEventName.OnRoleInternalViewQuit, (Action)OnRoleInternalViewQuit);
	}

	private void OnSequenceStart(string sequenceName)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (sequenceName == "CamLef" || sequenceName == "CamRig")
		{
			TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
			SequencePlayer.SetActorTag(sequenceName, RoleDefine.UI_SCENE_ROLE_TAG, (AActor)(object)roleSystemRoleActor);
			SequencePlayer.SetRelativeTransform(sequenceName, RenderModuleController.Instance.GetKuroCurrentUiSceneTransform().Value);
		}
	}

	private void OnResonanceUnlockSuccess()
	{
		RefreshInfoItem();
		int num = RoleViewAgent.GetCurRoleResonanceGroupIndex() - 1;
		ResonanceChainBaseItem resonanceChainBaseItem = ShowingItemList[num];
		if (resonanceChainBaseItem == null)
		{
			return;
		}
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		resonanceChainBaseItem.Update(curSelectRoleId, resonanceChainBaseItem.GetResonanceId(), isActivate: true);
		resonanceChainBaseItem.SetUiActive(visibility: true);
		ShowingItemList[num] = resonanceChainBaseItem;
		resonanceChainBaseItem.PlayActivateSequence();
		int num2 = num + 1;
		if (num2 < ShowingItemList.Length)
		{
			ShowingItemList[num2].RefreshRedDot();
			return;
		}
		ResonanceChainBaseItem[] showingItemList = ShowingItemList;
		for (int i = 0; i < showingItemList.Length; i++)
		{
			showingItemList[i].RefreshMaxActivateItem(isAllActive: true);
		}
	}

	private void OnRoleChange(int roleId)
	{
		PlayMontageStart();
		SequencePlayer.PlayOrReplaySequenceByName("Start");
		Refresh();
		ShowItems();
	}

	private void OnRoleInternalViewQuit()
	{
		HideInfoItem();
		SequencePlayer.PlayOrReplaySequenceByName("CamLef");
		CancelToggleSelect();
	}

	protected override void OnBeforeShow()
	{
		PlayMontageStart();
		Refresh();
		ShowItems();
		SetEffectHidden(bHidden: false);
		EventSystem.Instance.Emit(EEventName.FinishGuideStepByEvent, "ResonanceChainGuide");
	}

	protected override void OnBeforeHide()
	{
		SetEffectHidden(bHidden: true);
	}

	public void ShowItems()
	{
		ResonanceChainBaseItem[] showingItemList = ShowingItemList;
		for (int i = 0; i < showingItemList.Length; i++)
		{
			showingItemList[i].ShowItem();
		}
	}

	private void EnterRoleInternalView()
	{
		ShowInfoItem();
		SequencePlayer.StopSequenceByKey("CamRig");
		SequencePlayer.PlayLevelSequenceByName("CamRig");
		EventSystem.Instance.Emit(EEventName.OnRoleInternalViewEnter);
	}

	protected void PlayMontageStart()
	{
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Resonance);
	}

	private void ShowInfoItem()
	{
		InfoItem?.SetUiActive(visibility: true);
		InfoItem.ShowItem();
	}

	private void HideInfoItem()
	{
		InfoItem?.SetUiActive(visibility: false);
		InfoItem.HideItem();
	}

	[AsyncStateMachine(typeof(_003CInitChainItemAsync_003Ed__29))]
	private UniTask<ResonanceChainBaseItem> InitChainItemAsync(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitChainItemAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ResonanceChainBaseItem>.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitChainItemAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ResonanceChainBaseItem? GetItemByResonanceId(int resonanceId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleResonanceById = RoleResonanceConfig.Instance.GetRoleResonanceById(resonanceId);
		if (roleResonanceById.HasValue)
		{
			ResonantChain value = roleResonanceById.Value;
			int num = value.GroupIndex - 1;
			switch (num)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
				return ShowingItemList[num];
			}
		}
		return null;
	}

	private void Refresh()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		int curRoleResonanceGroupIndex = RoleViewAgent.GetCurRoleResonanceGroupIndex();
		List<ResonantChain> curRoleResonanceConfigList = RoleViewAgent.GetCurRoleResonanceConfigList();
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		ResonanceChainBaseItem[] showingItemList = ShowingItemList;
		for (int i = 0; i < showingItemList.Length; i++)
		{
			showingItemList[i]?.SetUiActive(visibility: false);
		}
		if (curRoleResonanceConfigList == null || curRoleResonanceConfigList.Count <= 0)
		{
			return;
		}
		foreach (ResonantChain item in curRoleResonanceConfigList)
		{
			ResonantChain current = item;
			int groupIndex = current.GroupIndex;
			int num = groupIndex - 1;
			ResonanceChainBaseItem resonanceChainBaseItem = ShowingItemList[num];
			if (num < 6)
			{
				resonanceChainBaseItem.SetUiActive(visibility: true);
				resonanceChainBaseItem.Update(curSelectRoleId, current.Id, groupIndex <= curRoleResonanceGroupIndex);
				ShowingItemList[num] = resonanceChainBaseItem;
				resonanceChainBaseItem.RefreshMaxActivateItem(curRoleResonanceGroupIndex == curRoleResonanceConfigList.Count);
			}
		}
	}

	private void OnToggleCallBack(int resonanceId)
	{
		int curSelectId = CurSelectId;
		ResonanceChainBaseItem resonanceChainBaseItem = null;
		if (curSelectId >= 0)
		{
			resonanceChainBaseItem = GetItemByResonanceId(curSelectId);
		}
		ResonanceChainBaseItem resonanceChainBaseItem2 = null;
		if (resonanceId >= 0)
		{
			CurSelectId = resonanceId;
			resonanceChainBaseItem2 = GetItemByResonanceId(resonanceId);
		}
		resonanceChainBaseItem?.SetSelectState(isSelect: false);
		resonanceChainBaseItem?.RefreshToggleState();
		resonanceChainBaseItem2?.SetSelectState(isSelect: true);
		resonanceChainBaseItem2?.RefreshToggleState(force: true);
		if (RoleViewAgent.RoleViewState == ERoleViewState.External)
		{
			EnterRoleInternalView();
		}
		RefreshInfoItem();
	}

	private void CancelToggleSelect()
	{
		int curSelectId = CurSelectId;
		ResonanceChainBaseItem resonanceChainBaseItem = null;
		if (curSelectId >= 0)
		{
			resonanceChainBaseItem = GetItemByResonanceId(curSelectId);
		}
		CurSelectId = -1;
		resonanceChainBaseItem?.SetSelectState(isSelect: false);
		resonanceChainBaseItem?.RefreshToggleState(force: true);
	}

	private void RefreshInfoItem()
	{
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		InfoItem.Update(curSelectRoleData.GetDataId(), CurSelectId, curSelectRoleData.IsTrialRole());
	}

	protected override void OnBeforeDestroy()
	{
		DestroySceneEffect();
		ShowingItemList = null;
		ItemParentList = null;
		SequencePlayer = null;
		ResetStates();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)16, "共鸣链聚焦引导extraParam字段配置错误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		UUIItem val = FindGuideUiItem(configParams[0]);
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)50, (ELogAuthor)16, "共鸣链聚焦引导extraParam字段配置错误, 找不到对应的共鸣链界面UI节点", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	private UUIItem? FindGuideUiItem(string param)
	{
		UUIItem result = null;
		if (int.TryParse(param, out var result2) && result2 > 0)
		{
			result = ShowingItemList[--result2]?.GetUiItemForGuide();
		}
		else if (param == "btn")
		{
			result = InfoItem?.GetUiItemForGuide();
		}
		return result;
	}
}
