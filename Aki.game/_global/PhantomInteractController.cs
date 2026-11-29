using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class PhantomInteractController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateEquippedPhantom_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomInteractModel instance = PhantomInteractModel.Instance;
					PhantomInteractionEquipRequest val = PhantomInteractionEquipRequest.Create();
					for (int i = 0; i < instance.InteractInfoData.EquippedVisionData.Count; i++)
					{
						PhantomInteractItemData phantomInteractItemData = instance.InteractInfoData.EquippedVisionData[i];
						val.EquipedMonsterIds.Add(phantomInteractItemData.MonsterId);
					}
					val2 = Net.Instance.CallAsync((ERequestMessageId)22676, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CUpdateEquippedPhantom_003Ed__7>(ref val2, ref this);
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
	private struct _003CUpdateEquippedPhantomSkin_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int monsterId;

		public int skinId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					PhantomInteractionSkinChangeRequest val = PhantomInteractionSkinChangeRequest.Create();
					SkinChangeInfo val2 = SkinChangeInfo.Create();
					val2.MonsterId = monsterId;
					val2.SkinId = skinId;
					val.SkinChangeInfos.Add(val2);
					val3 = Net.Instance.CallAsync((ERequestMessageId)25654, (IMessage)(object)val, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CUpdateEquippedPhantomSkin_003Ed__8>(ref val3, ref this);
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

	private static PhantomInteractController? _Instance;

	public static PhantomInteractController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24854, (Action<IMessage, CallbackStatus>)OnPhantomInteractionUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)28279, (Action<IMessage, CallbackStatus>)OnPhantomInteractionInfoUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24854);
		Net.Instance.UnRegister((ENotifyMessageId)28279);
	}

	private void OnPhantomInteractionUnlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomInteractionUnlockNotify proto = (PhantomInteractionUnlockNotify)msg;
		PhantomInteractModel.Instance.InteractInfoData.LoadFromProto(proto);
	}

	private void OnPhantomInteractionInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomInteractionInfoUpdateNotify val = (PhantomInteractionInfoUpdateNotify)msg;
		bool flag = PhantomInteractModel.Instance.InteractInfoData.UpdateFromProto(val);
		UnlockIllustratedPhantom unlockIllustratedPhantom = val.UnlockIllustratedPhantom;
		if (flag && unlockIllustratedPhantom != null && unlockIllustratedPhantom.IsSpecial)
		{
			PhantomInteractModel.Instance.SetPhantomInteractUnlockRedDot(unlockIllustratedPhantom.MonsterId, value: true);
		}
	}

	public void OpenPhantomVisionSummonView(int entityId, int skillId)
	{
		PhantomInteractModel instance = PhantomInteractModel.Instance;
		instance.InitEditViewModel(0);
		instance.CacheOpenSkillInfo(entityId, skillId);
		UiManager.Instance.OpenView(EUiViewName.PhantomInteractSummonView, instance.InteractInfoData);
	}

	public void OpenPhantomVisionEditView(int index = 0, bool fromSummonView = false)
	{
		PhantomInteractModel instance = PhantomInteractModel.Instance;
		instance.InitEditViewModel(index);
		PhantomInteractEditViewParam phantomInteractEditViewParam = new PhantomInteractEditViewParam();
		phantomInteractEditViewParam.InfoData = instance.InteractInfoData;
		phantomInteractEditViewParam.OpenSlotIndex = index;
		phantomInteractEditViewParam.FromSummonView = fromSummonView;
		UiManager.Instance.OpenView(EUiViewName.PhantomInteractEditView, phantomInteractEditViewParam);
	}

	public void BeginVisionSkill(int monsterId)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		PhantomInteractModel instance = PhantomInteractModel.Instance;
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity != null)
		{
			CharacterSkillComponent component = ((Entity)worldEntity).GetComponent<CharacterSkillComponent>();
			CharacterSkillCdComponent component2 = ((Entity)worldEntity).GetComponent<CharacterSkillCdComponent>();
			if (component != null && component2 != null)
			{
				ISkillParam skillParam = PhantomUtil.BeforeVisionSkillExecute((Entity)(object)worldEntity, monsterId);
				instance.SetSummonMonsterId(monsterId);
				component.BeginSkillAsync(210008, skillParam);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CUpdateEquippedPhantom_003Ed__7))]
	public UniTask UpdateEquippedPhantom()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateEquippedPhantom_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateEquippedPhantom_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateEquippedPhantomSkin_003Ed__8))]
	public UniTask UpdateEquippedPhantomSkin(int monsterId, int skinId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateEquippedPhantomSkin_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.monsterId = monsterId;
		obj.skinId = skinId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateEquippedPhantomSkin_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static PhantomInteractController GetOrCreateInstance()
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
		_Instance = new PhantomInteractController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhantomInteractController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
