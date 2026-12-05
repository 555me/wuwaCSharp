using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.GaCha.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.WeaponLevelMaterial;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Weapon.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class WeaponController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadCharacterRenderingFunctionLibraryAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTaskCompletionSource loadTypePromise = new UniTaskCompletionSource();
					ResourceSystem.Instance.LoadTypeAsync("BP_CharacterRenderingFunctionLibrary_C", (Action)(() =>
					{
						loadTypePromise.TrySetResult();
					}), "Ui.WeaponUi");
					UniTask task = loadTypePromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadCharacterRenderingFunctionLibraryAsync_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadWeaponLevelMaterialDataAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PD_WeaponLevelMaterialDatas_C> _003C_003Et__builder;

		public string daPath;

		private Awaiter<PD_WeaponLevelMaterialDatas_C> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PD_WeaponLevelMaterialDatas_C result;
			try
			{
				Awaiter<PD_WeaponLevelMaterialDatas_C> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<PD_WeaponLevelMaterialDatas_C>(daPath, (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PD_WeaponLevelMaterialDatas_C>, _003CLoadWeaponLevelMaterialDataAsync_003Ed__20>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartRotate_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CustomPromise weaponPromise;

		public CustomPromise scabbardPromise;

		public UiModelBase weaponModel;

		public TWeaponModelTransform transformData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2] { weaponPromise.Promise, scabbardPromise.Promise });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartRotate_003Ed__14>(ref val2, ref this);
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
				UiModelRotateComponent? uiModelRotateComponent = weaponModel.CheckGetComponent<UiModelRotateComponent>();
				float aroundTime = transformData.RotateTime();
				uiModelRotateComponent.SetRotateParam(aroundTime);
				uiModelRotateComponent.StartRotate();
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

	private static WeaponController? _Instance;

	public static WeaponController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<WeaponItem, bool, bool>(EEventName.OnAddWeaponItem, OnAddWeaponItem);
		EventSystem.Instance.Add<WeaponItem>(EEventName.OnResponseWeaponItem, OnResponseWeaponItem);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnRemoveWeaponItem, OnRemoveWeaponItem);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<WeaponItem, bool, bool>(EEventName.OnAddWeaponItem, OnAddWeaponItem);
		EventSystem.Instance.Remove<WeaponItem>(EEventName.OnResponseWeaponItem, OnResponseWeaponItem);
		EventSystem.Instance.Remove<IReadOnlyList<int>>(EEventName.OnRemoveWeaponItem, OnRemoveWeaponItem);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25950, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			EquipTakeOnNotify val = (EquipTakeOnNotify)msg;
			if (val != null)
			{
				WeaponModel.Instance.WeaponRoleLoadEquip(val.DataList);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)27672, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			EntityEquipChangeNotify val = (EntityEquipChangeNotify)msg;
			long creatureDataId = MathUtils.Instance.LongToNumber(val.EntityId);
			EntityHandle? entity = CreatureModel.Instance.GetEntity(creatureDataId);
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterWeaponComponent>() : null);
			}
			((CharacterWeaponComponent)obj)?.OnEquipWeaponForRoleNotify(val);
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25950);
		Net.Instance.UnRegister((ENotifyMessageId)27672);
	}

	private void OnAddWeaponItem(WeaponItem weaponItem, bool b, bool arg3)
	{
		WeaponModel.Instance.AddWeaponData(weaponItem);
	}

	private void OnResponseWeaponItem(WeaponItem weaponItem)
	{
		WeaponModel.Instance.AddWeaponData(weaponItem);
	}

	private void OnRemoveWeaponItem(IReadOnlyList<int> uniqueIdList)
	{
		foreach (int uniqueId in uniqueIdList)
		{
			WeaponModel.Instance.RemoveWeaponData(uniqueId);
		}
	}

	public void SendPbWeaponLevelUpRequest(int incId, ISelectedData[] consumeList)
	{
		WeaponLevelUpRequest val = WeaponLevelUpRequest.Create();
		val.IncId = incId;
		foreach (ISelectedData selectedData in consumeList)
		{
			WeaponConsumeItem val2 = WeaponConsumeItem.Create();
			val2.Count = selectedData.SelectedCount;
			val2.IncId = selectedData.IncId;
			val2.ItemId = selectedData.ItemId;
			val.ConsumeList.Add(val2);
		}
		Net.Instance.Call((ERequestMessageId)19242, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			WeaponLevelUpResponse val3 = (WeaponLevelUpResponse)msg;
			if (val3 != null)
			{
				if ((int)val3.ErrorCode == 0)
				{
					WeaponModel.Instance.WeaponLevelUpResponse(val3);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 17061);
				}
			}
		}), 0);
	}

	public void SendPbWeaponBreachRequest(int incId, Action<int> callback)
	{
		WeaponBreachRequest val = WeaponBreachRequest.Create();
		val.IncId = incId;
		Net.Instance.Call((ERequestMessageId)16833, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			WeaponBreachResponse val2 = (WeaponBreachResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					int weaponBreach = val2.WeaponBreach;
					WeaponModel.Instance.SetWeaponBreachData(incId, weaponBreach);
					callback(weaponBreach);
					UiManager.Instance.OpenView(EUiViewName.WeaponBreachSuccessView, incId);
					EventSystem.Instance.Emit(EEventName.WeaponBreakUp);
					WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(incId);
					if (weaponDataByIncId != null && weaponDataByIncId.HasRole())
					{
						EventSystem.Instance.Emit(EEventName.WeaponRoleBreakUp, weaponDataByIncId.GetRoleId());
					}
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26514);
				}
			}
		}), 0);
	}

	public void SendPbResonUpRequest(int incId, WeaponConsumeItem[] consumeList)
	{
		if (RoleController.Instance.CheckCharacterInBattleTagAndShowTips())
		{
			return;
		}
		WeaponResonUpRequest val = WeaponResonUpRequest.Create();
		val.IncId = incId;
		val.ConsumeItemList.AddRange((IEnumerable<WeaponConsumeItem>)consumeList);
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(incId);
		int lastLevel = weaponDataByIncId.GetResonanceLevel();
		Net.Instance.Call((ERequestMessageId)17476, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			WeaponResonUpResponse val2 = (WeaponResonUpResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					WeaponModel.Instance.SetWeaponResonanceData(val2.IncId, val2.ReaonLevel);
					EventSystem.Instance.Emit(EEventName.WeaponResonanceSuccess, incId, lastLevel);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21310);
				}
			}
		}), 0);
	}

	public void SendPbEquipTakeOnRequest(int roleId, EquipPos pos, int equipIncId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (RoleController.Instance.CheckCharacterInBattleTagAndShowTips(useIgnoreList: true) || roleId <= 0)
		{
			return;
		}
		EquipTakeOnRequest val = EquipTakeOnRequest.Create();
		val.Data = RoleLoadEquipData.Create();
		val.Data.RoleID = roleId;
		val.Data.Pos = pos;
		val.Data.EquipIncID = equipIncId;
		Net.Instance.Call((ERequestMessageId)21385, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			EquipTakeOnResponse val2 = (EquipTakeOnResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					WeaponModel.Instance.WeaponRoleLoadEquip(val2.DataList);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29980);
				}
			}
		}), 0);
	}

	private static void LoadWeaponModelInCurrentObserver(int[] models, int[] modelsIndex, int transformId, string weaponCase, string scabbardCase, UiModelBase weaponModel, UiModelBase scabbardModel, bool needMeshStreaming = false, int? skinId = null)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		if (weaponModel == null)
		{
			return;
		}
		if (models.Length == 0)
		{
			Log.Instance.Error((ELogModule)71, (ELogAuthor)79, "武器模型未配置 请检查", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (models.Length != modelsIndex.Length)
		{
			Log.Instance.Error((ELogModule)71, (ELogAuthor)79, "武器模型与索引配置长度不一致 请检查", default(ReadOnlySpan<(string, object)>));
		}
		CustomPromise weaponPromise = new CustomPromise();
		CustomPromise scabbardPromise = new CustomPromise();
		UiModelEffectComponent component = weaponModel.GetComponent<UiModelEffectComponent>();
		if (component != null)
		{
			component.NeedSetUiScale = true;
		}
		UiWeaponDataComponent uiWeaponDataComponent = weaponModel.CheckGetComponent<UiWeaponDataComponent>();
		TWeaponModelTransform transformData;
		if (!DataTableUtil.TryGetDataTableRowStruct<SGachaWeaponTransform>(EDataTable.GachaWeaponTransform, (skinId ?? uiWeaponDataComponent.WeaponConfigId).ToString(), out SGachaWeaponTransform? value))
		{
			Nullable weaponModelTransformData = WeaponConfig.Instance.GetWeaponModelTransformData(transformId);
			transformData = (weaponModelTransformData.HasValue ? ((TWeaponModelTransform)weaponModelTransformData.GetValueOrDefault()) : null);
		}
		else
		{
			transformData = value.Value;
		}
		UiModelActorComponent weaponActorComponent = weaponModel.CheckGetComponent<UiModelActorComponent>();
		weaponActorComponent?.SetTransformByTag(weaponCase);
		UiModelLoadComponent? uiModelLoadComponent = weaponModel.CheckGetComponent<UiModelLoadComponent>();
		int num = ((modelsIndex.Length == models.Length) ? modelsIndex[0] : 0);
		int breachLevel = (uiWeaponDataComponent?.WeaponData)?.GetBreachLevel() ?? 0;
		UiModelUtil.Instance.SetWeaponLevelMaterialBreachLevel(weaponModel, breachLevel);
		uiModelLoadComponent?.LoadModelByModelId(models[num], needMeshStreaming, () =>
		{
			WeaponLoadCallBack(weaponModel, transformData, weaponActorComponent);
			weaponPromise.SetResult();
		});
		StartRotate(weaponPromise, scabbardPromise, weaponModel, transformData);
		if (scabbardModel == null)
		{
			scabbardPromise.SetResult();
			return;
		}
		if (transformData.ShowScabbard())
		{
			if (models.Length > 1)
			{
				UiModelEffectComponent component2 = scabbardModel.GetComponent<UiModelEffectComponent>();
				if (component2 != null)
				{
					component2.NeedSetUiScale = true;
				}
				UiModelLoadComponent? uiModelLoadComponent2 = scabbardModel.CheckGetComponent<UiModelLoadComponent>();
				int num2 = ((modelsIndex.Length != models.Length) ? 1 : modelsIndex[1]);
				UiModelUtil.Instance.SetWeaponLevelMaterialBreachLevel(scabbardModel, breachLevel);
				uiModelLoadComponent2.LoadModelByModelId(models[num2], waitMeshStreaming: false, () =>
				{
					ScabbardLoadCallBack(scabbardModel, transformData, weaponCase);
					scabbardPromise.SetResult();
				});
				return;
			}
		}
		else
		{
			UiModelUtil.Instance.SetVisible(scabbardModel, visible: false);
		}
		scabbardPromise.SetResult();
	}

	private static void WeaponLoadCallBack(UiModelBase weaponModel, TWeaponModelTransform transformData, UiModelActorComponent weaponActorComponent)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		UiModelUtil.Instance.SetVisible(weaponModel, visible: true);
		Vector val = transformData.Location();
		Vector val2 = transformData.Rotation();
		Vector val3 = transformData.AxisRotate();
		float num = transformData.Size();
		Vector val4 = Vector.Create(val.X, val.Y, val.Z);
		Rotator val5 = Rotator.Create((float)val2.Y, (float)val2.Z, (float)val2.X);
		Vector val6 = Vector.Create((double)num, (double)num, (double)num);
		Transform val7 = Transform.Create((IQuat)(object)val5.Quaternion((Quat)null), (IVector)(object)val4, (IVector)(object)val6);
		FHitResult val8 = new FHitResult();
		if (weaponActorComponent != null)
		{
			USkeletalMeshComponent? mainMeshComponent = weaponActorComponent.MainMeshComponent;
			if (mainMeshComponent != null)
			{
				FTransformDouble val9 = val7.ToUeTransform();
				((USceneComponent)mainMeshComponent).D_K2_SetRelativeTransform(ref val9, false, ref val8, false);
			}
		}
		UiModelUtil.Instance.SetRenderingMaterial(weaponModel, "WeaponRootWeaponMaterialController");
		UiModelUtil.Instance.PlayEffectOnRoot(weaponModel, "WeaponRootWeaponShowHideEffect");
		val5.Set((float)val3.Y, (float)val3.Z, (float)val3.X);
		if (weaponActorComponent != null)
		{
			AActor? actor = weaponActorComponent.Actor;
			if (actor != null)
			{
				actor.K2_SetActorRotation(val5.ToUeRotator(), false);
			}
		}
	}

	private static void ScabbardLoadCallBack(UiModelBase scabbardModel, TWeaponModelTransform transformData, string weaponCase)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		UiModelUtil.Instance.SetVisible(scabbardModel, visible: true);
		UiModelActorComponent? uiModelActorComponent = scabbardModel.CheckGetComponent<UiModelActorComponent>();
		uiModelActorComponent.SetTransformByTag(weaponCase);
		Vector val = transformData.ScabbardOffset();
		Vector val2 = Vector.Create(val.X, val.Y, val.Z);
		Vector val3 = (transformData.HasScabbardValue() ? transformData.ScabbardRotationOffset() : transformData.Rotation());
		Rotator val4 = new Rotator((float)val3.Y, (float)val3.Z, (float)val3.X);
		float num = transformData.Size();
		Vector val5 = Vector.Create((double)num, (double)num, (double)num);
		Transform val6 = Transform.Create((IQuat)(object)val4.Quaternion((Quat)null), (IVector)(object)val2, (IVector)(object)val5);
		FHitResult val7 = new FHitResult();
		USkeletalMeshComponent? mainMeshComponent = uiModelActorComponent.MainMeshComponent;
		if (mainMeshComponent != null)
		{
			FTransformDouble val8 = val6.ToUeTransform();
			((USceneComponent)mainMeshComponent).D_K2_SetRelativeTransform(ref val8, false, ref val7, false);
		}
		UiModelUtil.Instance.SetRenderingMaterial(scabbardModel, "WeaponRootWeaponMaterialController");
		UiModelRotateComponent? uiModelRotateComponent = scabbardModel.CheckGetComponent<UiModelRotateComponent>();
		float aroundTime = transformData.RotateTime();
		uiModelRotateComponent.SetRotateParam(aroundTime);
		uiModelRotateComponent.StartRotate();
		Vector val9 = transformData.AxisRotate();
		val4.Set((float)val9.Y, (float)val9.Z, (float)val9.X);
		if (uiModelActorComponent != null)
		{
			AActor? actor = uiModelActorComponent.Actor;
			if (actor != null)
			{
				actor.K2_SetActorRotation(val4.ToUeRotator(), false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CStartRotate_003Ed__14))]
	private static UniTask StartRotate(CustomPromise weaponPromise, CustomPromise scabbardPromise, UiModelBase weaponModel, TWeaponModelTransform transformData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CStartRotate_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.weaponPromise = weaponPromise;
		obj.scabbardPromise = scabbardPromise;
		obj.weaponModel = weaponModel;
		obj.transformData = transformData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartRotate_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SelectedWeaponSkinChange(int incId, int skinId, SkeletalObserverHandle weaponObserver, SkeletalObserverHandle weaponScabbardObserver, bool needMeshStreaming = false)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (skinId == -1)
		{
			Nullable weaponConfig = WeaponModel.Instance.GetWeaponDataByIncId(incId).GetWeaponConfig();
			WeaponConf value = weaponConfig.Value;
			int[] models = value.Models();
			value = weaponConfig.Value;
			int[] modelsIndex = value.ModelsIndex();
			value = weaponConfig.Value;
			LoadWeaponModelInCurrentObserver(models, modelsIndex, value.TransformId, "WeaponSkinCase", "WeaponSkinCase", weaponObserver.Model, weaponScabbardObserver.Model, needMeshStreaming);
		}
		else
		{
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(skinId);
			LoadWeaponModelInCurrentObserver(weaponSkinConfig.Models(), weaponSkinConfig.ModelsIndex(), weaponSkinConfig.TransformId, "WeaponSkinCase", "WeaponSkinCase", weaponObserver.Model, weaponScabbardObserver.Model, needMeshStreaming, skinId);
		}
	}

	public void OnSelectedWeaponChange(WeaponDataBase weaponInstance, SkeletalObserverHandle weaponObserver, SkeletalObserverHandle weaponScabbardObserver, int skinId = -1, bool needMeshStreaming = false)
	{
		if (skinId == -1)
		{
			skinId = -1;
		}
		if (weaponObserver.Model != null)
		{
			UiModelBase? model = weaponObserver.Model;
			model.CheckGetComponent<UiWeaponDataComponent>()?.SetWeaponData(weaponInstance);
			model.CheckGetComponent<UiModelDataComponent>()?.SetLoadingIconFollowState(needMeshStreaming);
		}
		if (weaponScabbardObserver.Model != null)
		{
			weaponScabbardObserver.Model.CheckGetComponent<UiWeaponDataComponent>().SetWeaponData(weaponInstance);
		}
		LoadWeaponModelInCurrentObserver(weaponInstance.GetModels(skinId), weaponInstance.GetModelsIndex(skinId), weaponInstance.GetTransformId(skinId), "WeaponCase", "WeaponScabbardCase", weaponObserver.Model, weaponScabbardObserver.Model, needMeshStreaming, (skinId != -1) ? new int?(skinId) : ((int?)null));
	}

	public void PlayWeaponRenderingMaterial(string materialId, SkeletalObserverHandle weaponObserver, SkeletalObserverHandle weaponScabbardObserver = null)
	{
		UiModelUtil.Instance.SetRenderingMaterial(weaponObserver.Model, materialId);
		if (weaponScabbardObserver != null)
		{
			UiModelUtil.Instance.SetRenderingMaterial(weaponScabbardObserver.Model, materialId);
		}
	}

	public void ApplyWeaponLevelMaterial(USkinnedMeshComponent mesh, PD_WeaponLevelMaterialDatas_C data, int level = 0)
	{
		BP_CharacterRenderingFunctionLibrary_C.ApplyWeaponLevelMaterial(mesh, data, in level, (UObject?)(object)mesh);
	}

	[AsyncStateMachine(typeof(_003CLoadCharacterRenderingFunctionLibraryAsync_003Ed__19))]
	public UniTask LoadCharacterRenderingFunctionLibraryAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCharacterRenderingFunctionLibraryAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCharacterRenderingFunctionLibraryAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadWeaponLevelMaterialDataAsync_003Ed__20))]
	public UniTask<PD_WeaponLevelMaterialDatas_C> LoadWeaponLevelMaterialDataAsync(string daPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadWeaponLevelMaterialDataAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PD_WeaponLevelMaterialDatas_C>.Create();
		obj.daPath = daPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadWeaponLevelMaterialDataAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RoleFadeIn(TsUiSceneRoleActor roleActor, string curveId = "RoleFadeInCurve")
	{
		UiModelFadeComponent? uiModelFadeComponent = roleActor.Model.CheckGetComponent<UiModelFadeComponent>();
		int? intConfig = ConfigCommonParamById.GetIntConfig("RoleFadeInDuration");
		uiModelFadeComponent?.Fade(1f, 0f, intConfig.Value, curveId);
	}

	public void RoleFadeOut(TsUiSceneRoleActor roleActor, string curveId = "RoleFadeOutCurve")
	{
		UiModelFadeComponent? uiModelFadeComponent = roleActor.Model.CheckGetComponent<UiModelFadeComponent>();
		int? intConfig = ConfigCommonParamById.GetIntConfig("RoleFadeOutDuration");
		uiModelFadeComponent?.Fade(0f, 1f, intConfig.Value, curveId);
	}

	public static WeaponController GetOrCreateInstance()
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
		_Instance = new WeaponController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeaponController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
