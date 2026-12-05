using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

public class CalabashSkinController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestCalabashSkinTakeOn_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int skinId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					CalabashSkinTakeOnRequest val = CalabashSkinTakeOnRequest.Create();
					val.SkinId = skinId;
					Net.Instance.Call((ERequestMessageId)27489, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Expected Obj, but got Unknown
						//IL_0018: Unknown result type (might be due to invalid IL or missing references)
						//IL_0025: Unknown result type (might be due to invalid IL or missing references)
						CalabashSkinTakeOnResponse val3 = (CalabashSkinTakeOnResponse)msg;
						if (val3 == null)
						{
							customPromise.SetResult(false);
						}
						else if ((int)val3.ErrorCode != 0)
						{
							ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 28468);
							customPromise.SetResult(false);
						}
						else
						{
							CalabashSkinModel.Instance.NotifyCurrentEquippedSkinId(val3.SkinId);
							customPromise.SetResult(true);
						}
					}), 0);
					val2 = customPromise.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestCalabashSkinTakeOn_003Ed__6>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private static CalabashSkinController? _Instance;

	public static CalabashSkinController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
	}

	private void OnDataDone()
	{
		Instance.RequestLoadCalabashSkinInfo();
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)18523, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			CalabashSkinUpdateNotify val = (CalabashSkinUpdateNotify)msg;
			int[] array = new int[val.SkinIds.Count];
			val.SkinIds.CopyTo(array, 0);
			CalabashSkinModel.Instance.NotifyAddUnlockSkinData(array);
			int[] array2 = new int[val.SkinIds.Count];
			val.SkinIds.CopyTo(array2, 0);
			InventoryController.Instance.AddCalabashSkinItemData(array2);
		}));
		Net.Instance.Register((ENotifyMessageId)22784, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			CalabashSkinTakeOnNotify val = (CalabashSkinTakeOnNotify)msg;
			CalabashSkinModel.Instance.NotifyCurrentEquippedSkinId(val.SkinId);
		}));
		Net.Instance.Register((ENotifyMessageId)25793, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			EntityCalabashSkinChangeNotify val = (EntityCalabashSkinChangeNotify)msg;
			long num = MathUtils.Instance.LongToNumber(val.EntityId);
			CalabashSkinComponentPb calabashSkinComponent = val.CalabashSkinComponent;
			int num2 = ((calabashSkinComponent != null) ? calabashSkinComponent.CalabashSkinId : 0);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CalabashSkinComponentPb calabashSkinComponent2 = val.CalabashSkinComponent;
			reference = ("CalabashSkinId", (calabashSkinComponent2 != null) ? new int?(calabashSkinComponent2.CalabashSkinId) : ((int?)null));
			buffer[1] = ("ServerEntityId", num);
			instance.Info((ELogModule)294, (ELogAuthor)10, "服务器下发葫芦皮肤", (ReadOnlySpan<(string, object)>)buffer);
			EntityHandle? entity = CreatureModel.Instance.GetEntity(num);
			CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity.Entity).GetComponent<CreatureDataComponent>() : null);
			if (creatureDataComponent != null && ((EntityComponent)creatureDataComponent).Valid)
			{
				creatureDataComponent.HuluSkinId = num2;
			}
			CharacterWeaponComponent characterWeaponComponent = ((entity != null) ? ((Entity)entity.Entity).GetComponent<CharacterWeaponComponent>() : null);
			if (characterWeaponComponent != null && ((EntityComponent)characterWeaponComponent).Valid)
			{
				characterWeaponComponent.OnEntityHuluSkinChangeNotify(num2);
			}
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)18523);
		Net.Instance.UnRegister((ENotifyMessageId)22784);
		Net.Instance.UnRegister((ENotifyMessageId)25793);
	}

	private void RequestLoadCalabashSkinInfo()
	{
		LoadCalabashSkinInfoRequest val = LoadCalabashSkinInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)20817, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			LoadCalabashSkinInfoResponse val2 = (LoadCalabashSkinInfoResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18646);
				}
				else
				{
					int[] array = new int[val2.SkinItemIds.Count];
					val2.SkinItemIds.CopyTo(array, 0);
					CalabashSkinModel.Instance.NotifyCalabashSkinData(val2.EquipSkinId, array);
					int[] array2 = new int[val2.SkinItemIds.Count];
					val2.SkinItemIds.CopyTo(array2, 0);
					InventoryController.Instance.InitCalabashSkinItemData(array2);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestCalabashSkinTakeOn_003Ed__6))]
	public UniTask<bool> RequestCalabashSkinTakeOn(int skinId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestCalabashSkinTakeOn_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.skinId = skinId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestCalabashSkinTakeOn_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SelectedCalabashSkinChange(int skinId, int roleId, UiModelBase? calabashModel, string caseName = "TerminalCase")
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (calabashModel == null)
		{
			return;
		}
		UiHuluSkinDataComponent dataComponent = calabashModel.CheckGetComponent<UiHuluSkinDataComponent>();
		dataComponent.SetSkinId(roleId, skinId);
		int modelId = dataComponent.ModelId;
		UiModelActorComponent actorComponent = calabashModel.CheckGetComponent<UiModelActorComponent>();
		actorComponent?.SetTransformByTag(caseName);
		CalabashTransform transformData = SkinConfig.Instance.GetCalabashTransformById(dataComponent.TransformId);
		Action loadFinishCallBack = () =>
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Expected Obj, but got Unknown
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			UiModelUtil.Instance.SetVisible(calabashModel, visible: true);
			Vector value = transformData.Location.Value;
			double num = value.X;
			value = transformData.Location.Value;
			double num2 = value.Y;
			value = transformData.Location.Value;
			Vector val = Vector.Create(num, num2, (double)value.Z);
			value = transformData.Rotation.Value;
			float y = value.Y;
			value = transformData.Rotation.Value;
			float z = value.Z;
			value = transformData.Rotation.Value;
			Rotator val2 = Rotator.Create(y, z, value.X);
			value = transformData.Size.Value;
			double num3 = value.X;
			value = transformData.Size.Value;
			double num4 = value.Y;
			value = transformData.Size.Value;
			Vector val3 = Vector.Create(num3, num4, (double)value.Z);
			Transform val4 = Transform.Create((IQuat)(object)val2.Quaternion((Quat)null), (IVector)(object)val, (IVector)(object)val3);
			FHitResult val5 = new FHitResult();
			UiModelActorComponent uiModelActorComponent = actorComponent;
			if (uiModelActorComponent != null)
			{
				USkeletalMeshComponent? mainMeshComponent = uiModelActorComponent.MainMeshComponent;
				if (mainMeshComponent != null)
				{
					FTransformDouble val6 = val4.ToUeTransform();
					((USceneComponent)mainMeshComponent).D_K2_SetRelativeTransform(ref val6, false, ref val5, false);
				}
			}
			UiModelUtil.Instance.SetRenderingMaterial(calabashModel, "CalabashSwitchController");
			UiModelUtil.Instance.PlayEffectAtRootComponentByPath(calabashModel, dataComponent.EffectPath);
			UiModelRotateComponent? uiModelRotateComponent = calabashModel.CheckGetComponent<UiModelRotateComponent>();
			uiModelRotateComponent.SetRotateParam(transformData.RotateTime, ERotateAxis.Roll, isPlus: false);
			uiModelRotateComponent.StartRotate();
			value = transformData.AxisRotate.Value;
			float x = value.X;
			value = transformData.AxisRotate.Value;
			float y2 = value.Y;
			value = transformData.AxisRotate.Value;
			val2.Set(x, y2, value.Z);
			UiModelActorComponent uiModelActorComponent2 = actorComponent;
			if (uiModelActorComponent2 != null)
			{
				AActor? actor = uiModelActorComponent2.Actor;
				if (actor != null)
				{
					actor.K2_SetActorRotation(val2.ToUeRotator(), false);
				}
			}
		};
		calabashModel.CheckGetComponent<UiModelLoadComponent>()?.LoadModelByModelId(modelId, waitMeshStreaming: true, loadFinishCallBack);
	}

	public static CalabashSkinController GetOrCreateInstance()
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
		_Instance = new CalabashSkinController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CalabashSkinController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
