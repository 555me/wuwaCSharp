using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.Protocol.Summon;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class VisionEquipGroupController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestAddVisionEquipGroup_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public int roleId;

		public string name;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ErrorCode errorCode;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					AddPhantomEquipGroupRequest val = AddPhantomEquipGroupRequest.Create();
					val.RoleId = roleId;
					val.Name = name;
					val2 = Net.Instance.CallAsync((ERequestMessageId)18869, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestAddVisionEquipGroup_003Ed__7>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AddPhantomEquipGroupResponse val3 = (AddPhantomEquipGroupResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 17340);
					errorCode = val3.ErrorCode;
				}
				else
				{
					VisionEquipGroupModel.Instance.RefreshVisionEquipGroupData((IReadOnlyList<PhantomEquipGroupInfo>)val3.PhantomEquipGroupInfos);
					int count = VisionEquipGroupModel.Instance.GetVisionEquipGroupList().Count;
					int phantomEquipGroupCountMax = PhantomBattleConfig.Instance.GetPhantomEquipGroupCountMax();
					ScrollingTipsController.Instance.ShowTipsByTextId("VisionAssembleHasSave", count, phantomEquipGroupCountMax);
					EventSystem.Instance.Emit(EEventName.OnVisionGroupDataAdd);
					errorCode = val3.ErrorCode;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(errorCode);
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
	private struct _003CRequestChangeVisionGroupName_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public int index;

		public string name;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ErrorCode errorCode;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ChangePhantomEquipGroupNameRequest val = ChangePhantomEquipGroupNameRequest.Create();
					val.Index = index;
					val.Name = name;
					val2 = Net.Instance.CallAsync((ERequestMessageId)18907, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestChangeVisionGroupName_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ChangePhantomEquipGroupNameResponse val3 = (ChangePhantomEquipGroupNameResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 24824);
					errorCode = val3.ErrorCode;
				}
				else
				{
					VisionEquipGroupModel.Instance.RefreshVisionEquipGroupData((IReadOnlyList<PhantomEquipGroupInfo>)val3.PhantomEquipGroupInfos);
					EventSystem.Instance.Emit(EEventName.OnVisionGroupDataChangeName);
					errorCode = val3.ErrorCode;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(errorCode);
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
	private struct _003CRequestVisionEquipGroupInfo_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomEquipGroupInfosRequest val = PhantomEquipGroupInfosRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)25068, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestVisionEquipGroupInfo_003Ed__6>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomEquipGroupInfosResponse val3 = (PhantomEquipGroupInfosResponse)val2.GetResult();
				VisionEquipGroupModel.Instance.RefreshVisionEquipGroupData((IReadOnlyList<PhantomEquipGroupInfo>)val3.PhantomEquipGroupInfos);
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

	private static VisionEquipGroupController? _Instance;

	public static VisionEquipGroupController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)16384, (Action<IMessage, CallbackStatus>)OnPhantomEquipGroupInfoNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)16384);
	}

	private void OnPhantomEquipGroupInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomEquipGroupInfoNotify val = (PhantomEquipGroupInfoNotify)msg;
		List<string> list = new List<string>();
		foreach (PhantomEquipGroupInfo phantomEquipGroupInfo in val.PhantomEquipGroupInfos)
		{
			string value = ((phantomEquipGroupInfo.IncId != null) ? string.Join("|", (IEnumerable<int>)phantomEquipGroupInfo.IncId) : "");
			list.Add($"{list.Count}:{value}");
		}
		VisionEquipGroupModel.Instance.RefreshVisionEquipGroupData((IReadOnlyList<PhantomEquipGroupInfo>)val.PhantomEquipGroupInfos);
	}

	private void OnDataDone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RequestVisionEquipGroupInfo();
	}

	[AsyncStateMachine(typeof(_003CRequestVisionEquipGroupInfo_003Ed__6))]
	public UniTask RequestVisionEquipGroupInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestVisionEquipGroupInfo_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestVisionEquipGroupInfo_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestAddVisionEquipGroup_003Ed__7))]
	public UniTask<ErrorCode> RequestAddVisionEquipGroup(int roleId, string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestAddVisionEquipGroup_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.roleId = roleId;
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestAddVisionEquipGroup_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestDeleteVisionEquipGroup(int index)
	{
		DeletePhantomEquipGroupRequest val = DeletePhantomEquipGroupRequest.Create();
		val.Index = index;
		Net.Instance.Call((ERequestMessageId)28863, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			DeletePhantomEquipGroupResponse val2 = (DeletePhantomEquipGroupResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16721);
			}
			else
			{
				VisionEquipGroupModel.Instance.RefreshVisionEquipGroupData((IReadOnlyList<PhantomEquipGroupInfo>)val2.PhantomEquipGroupInfos);
				EventSystem.Instance.Emit(EEventName.OnVisionGroupDataDelete);
			}
		}), 0);
	}

	public void RequestPutVisionGroupToTop(int index)
	{
		if (index == 0)
		{
			EventSystem.Instance.Emit(EEventName.OnVisionGroupDataToTop);
			return;
		}
		TopPhantomEquipGroupRequest val = TopPhantomEquipGroupRequest.Create();
		val.Index = index;
		Net.Instance.Call((ERequestMessageId)19922, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			TopPhantomEquipGroupResponse val2 = (TopPhantomEquipGroupResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24824);
			}
			else
			{
				VisionEquipGroupModel.Instance.RefreshVisionEquipGroupData((IReadOnlyList<PhantomEquipGroupInfo>)val2.PhantomEquipGroupInfos);
				EventSystem.Instance.Emit(EEventName.OnVisionGroupDataToTop);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestChangeVisionGroupName_003Ed__10))]
	public UniTask<ErrorCode> RequestChangeVisionGroupName(int index, string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestChangeVisionGroupName_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.index = index;
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestChangeVisionGroupName_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestApplyVisionGroup(int index, int roleId)
	{
		if (((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["幻象.Common.技能中"]))
		{
			GenericPromptController.Instance.ShowPromptByCode("VisionSkilling");
			return;
		}
		if (PhantomUtil.IsInVisionSkill())
		{
			GenericPromptController.Instance.ShowPromptByCode("VisionSkilling");
			return;
		}
		bool flag = false;
		EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(EntitySystem.Instance.Get(SceneTeamModel.Instance.GetCurrentEntity.Id), (ESummonType)1);
		if (summonedEntity != null && ((Entity)summonedEntity.Entity).Active)
		{
			flag = true;
		}
		if (flag)
		{
			GenericPromptController.Instance.ShowPromptByCode("VisionSkilling");
		}
		else
		{
			if (RoleController.Instance.CheckCharacterInBattleTagAndShowTips(useIgnoreList: true))
			{
				return;
			}
			UsePhantomEquipGroupRequest val = UsePhantomEquipGroupRequest.Create();
			val.Index = index;
			val.RoleId = roleId;
			Net.Instance.Call((ERequestMessageId)23641, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				UsePhantomEquipGroupResponse val2 = (UsePhantomEquipGroupResponse)msg;
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19113);
				}
				else
				{
					RepeatedField<RolePhantomEquipInfo> equipInfoList = val2.EquipInfoList;
					InventoryController.Instance.ApplyPhantomStackSplitAndMerge((IReadOnlyList<PhantomStackSplitInfo>?)val2.StackSplitInfos, (IReadOnlyList<PhantomStackMergeInfo>?)val2.StackMergeInfos, "UseEquipGroup");
					foreach (RolePhantomEquipInfo item in equipInfoList)
					{
						PhantomBattleModel.Instance.UpdateRoleEquipmentData(item);
						PhantomBattleModel.Instance.UpdateFetterList(item.RoleId);
					}
					ScrollingTipsController.Instance.ShowTipsByTextId("VisionAssembleHasUseTips");
					EventSystem.Instance.Emit(EEventName.PhantomEquip);
				}
			}), 0);
		}
	}

	public static VisionEquipGroupController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new VisionEquipGroupController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VisionEquipGroupController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
