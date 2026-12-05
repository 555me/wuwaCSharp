using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.Protocol.CombatMessage;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Core.Extensions;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[TickController(0)]
public class CharacterController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTestMessage_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CharacterController _003C_003E4__this;

		private FArrayBuffer _003Cb_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CharacterController characterController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0103;
				}
				DateTime now = DateTime.Now;
				if ((double)(now.Ticks - characterController.LastDate.Value.Ticks) / 10000000.0 / 60.0 >= 3.0)
				{
					characterController.LastDate = now;
					_003Cb_003E5__2 = UFuncOpenBlueprintFunctionLibrary.GetEBuffer();
					if (_003Cb_003E5__2.Length != 0)
					{
						CombatMessagePostInfoRequest val2 = CombatMessagePostInfoRequest.Create();
						val2.PostId = ByteString.CopyFrom(ArrayBufferExtension.ToByteArray(_003Cb_003E5__2));
						val = Net.Instance.CallAsync((ERequestMessageId)17769, (IMessage)(object)val2, 0).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CTestMessage_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_0103;
					}
				}
				goto end_IL_000e;
				IL_0103:
				CombatMessagePostInfoResponse val3 = (CombatMessagePostInfoResponse)val.GetResult();
				UFuncOpenBlueprintFunctionLibrary.FreeArrayBuffer(_003Cb_003E5__2);
				UFuncOpenBlueprintFunctionLibrary.SetIsCheckEncrypt((((int)val3 != 0) ? val3.PostInfo : null) ?? "");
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

	private (EntityHandle, Func<bool>, Func<bool>)? StartItem;

	private DateTime? LastDate;

	private static CharacterController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static CharacterController Instance => _Instance;

	protected override bool OnInit()
	{
		LastDate = DateTime.Now;
		return true;
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsQueueEmpty())
		{
			ConsumeQueue();
		}
		if (Net.Instance.IsFinishLogin())
		{
			TestMessage();
		}
	}

	[AsyncStateMachine(typeof(_003CTestMessage_003Ed__6))]
	private UniTask TestMessage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTestMessage_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTestMessage_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool IsQueueEmpty()
	{
		return IsEmpty();
	}

	private void ConsumeQueue()
	{
		AwakeEntity();
	}

	public bool InitData<T>(EntityHandle handle, T entity, IEntityArgs? args = null) where T : Entity
	{
		if (!EntitySystem.Instance.InitData((Entity)(object)entity, args))
		{
			CharacterModel.Instance.ClearHandle(handle);
			return false;
		}
		return true;
	}

	public bool Respawn<T>(EntityHandle handle, T entity, int priority = 0, IEntityArgs? args = null) where T : Entity
	{
		if (!EntitySystem.Instance.Respawn((Entity)(object)entity, true, priority, args))
		{
			CharacterModel.Instance.ClearHandle(handle);
			return false;
		}
		return true;
	}

	public void AddEntityToAwakeQueue(EntityHandle handle, Action<bool> callback)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (CreatureModel.Instance.EnableEntityLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityId", handle.Id);
			buffer[1] = ("CreatureDataId", handle.CreatureDataId);
			buffer[2] = ("PbDataId", handle.PbDataId);
			buffer[3] = ("Priority", handle.Priority);
			instance.Info((ELogModule)9, (ELogAuthor)3, "[实体生命周期:创建实体] 进入唤醒队列", (ReadOnlySpan<(string, object)>)buffer);
		}
		bool initSuccess = false;
		CharacterModel.Instance.PushAwakeHandler(handle, initHandle, startHandle);
		bool initHandle()
		{
			if (!InitEntity(handle))
			{
				callback(obj: false);
				return false;
			}
			initSuccess = true;
			return true;
		}
		bool startHandle()
		{
			if (!initSuccess)
			{
				return false;
			}
			if (!StartEntity(handle))
			{
				callback(obj: false);
				return false;
			}
			callback(obj: true);
			return true;
		}
	}

	public bool InitEntity(EntityHandle handle)
	{
		if (!handle.Valid)
		{
			return false;
		}
		Entity entity = (Entity)(object)handle.Entity;
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component.GetRemoveState())
		{
			return false;
		}
		if (!EntitySystem.Instance.Init(entity))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", handle.CreatureDataId);
			buffer[1] = ("EntityId", handle.Id);
			buffer[2] = ("PbDataId", component.GetPbDataId());
			instance.Error((ELogModule)9, (ELogAuthor)3, "[实体生命周期:创建实体] 实体执行Init失败，创建实体失败。", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.Emit(EEventName.CreateEntityFail, handle.CreatureDataId);
			return false;
		}
		if (CreatureModel.Instance.EnableEntityLog)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("CreatureDataId", handle.CreatureDataId);
			buffer2[1] = ("EntityId", handle.Id);
			buffer2[2] = ("PbDataId", component.GetPbDataId());
			instance2.Info((ELogModule)9, (ELogAuthor)3, "[实体生命周期:创建实体] 实体执行Init成功", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return true;
	}

	public bool StartEntity(EntityHandle handle)
	{
		if (!handle.Valid)
		{
			return false;
		}
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		if (component.GetRemoveState())
		{
			return false;
		}
		Entity entity = (Entity)(object)handle.Entity;
		if (!EntitySystem.Instance.Start(entity))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", handle.CreatureDataId);
			buffer[1] = ("EntityId", handle.Id);
			buffer[2] = ("PbDataId", component.GetPbDataId());
			instance.Error((ELogModule)9, (ELogAuthor)3, "[实体生命周期:创建实体] 实体执行Start失败，创建实体失败。", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.Emit(EEventName.CreateEntityFail, handle.CreatureDataId);
			return false;
		}
		if (CreatureModel.Instance.EnableEntityLog)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("CreatureDataId", handle.CreatureDataId);
			buffer2[1] = ("EntityId", handle.Id);
			buffer2[2] = ("PbDataId", component.GetPbDataId());
			instance2.Info((ELogModule)9, (ELogAuthor)3, "[实体生命周期:创建实体] 实体执行Start成功", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return true;
	}

	public void ActivateEntity(EntityHandle handle)
	{
		if (handle.Valid)
		{
			Entity entity = (Entity)(object)handle.Entity;
			EntitySystem.Instance.Activate(entity);
			entity.SetTimeDilation(Time.Instance.TimeDilation);
		}
	}

	public bool Destroy(EntityHandle? handle)
	{
		if (handle == null || !handle.Valid)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("Id", handle?.Id);
			instance.Error((ELogModule)29, (ELogAuthor)1, "Destroy的entity无效，可能的原因有:1、创建失败 2、实体重复销毁", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		CharacterModel.Instance.ClearHandle(handle);
		WorldEntity entity = handle.Entity;
		handle.Entity = null;
		CharacterModel.Instance.EntityPool.RemoveExternal(entity);
		return EntitySystem.Instance.Destroy((Entity)(object)entity);
	}

	public bool DestroyToLru(EntityHandle? handle)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		if (handle == null || !handle.Valid)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("Id", handle?.Id);
			instance.Error((ELogModule)29, (ELogAuthor)3, "Destroy的entity无效，可能的原因有:1、创建失败 2、实体重复销毁", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		Entity entity = (Entity)(object)handle.Entity;
		if (!handle.IsInit)
		{
			return Destroy(handle);
		}
		CharacterModel.Instance.ClearHandle(handle);
		WorldEntity worldEntity = handle.Entity;
		handle.Entity = null;
		if (!EntitySystem.Instance.DeSpawn(entity))
		{
			CharacterModel.Instance.EntityPool.RemoveExternal(worldEntity);
			return false;
		}
		TTimerAction val2 = default;
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			TimerSystemInstance instance2 = TimerSystem.Instance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float num) =>
				{
					CharacterModel.Instance.EntityPool.Put(worldEntity);
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			instance2.Next(val, (Stat)null, (string)null);
		}), (Stat)null, (string)null);
		return true;
	}

	public EntityHandle? CreateEntity(BigInteger componentsKey, CreateEntityData createData)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity worldEntity = CharacterModel.Instance.EntityPool.Create(componentsKey);
		if (!EntitySystem.Instance.CreateExternal((Entity)(object)worldEntity, createData.Priority, (IEntityArgs)(object)new EntityArgs<CreateEntityData>(createData)))
		{
			return null;
		}
		return CharacterModel.Instance.CreateHandle(worldEntity);
	}

	public EntityHandle? SpawnEntity(BigInteger componentsKey)
	{
		WorldEntity worldEntity = CharacterModel.Instance.EntityPool.Get(componentsKey);
		if (worldEntity == null)
		{
			return null;
		}
		if (!ObjectSystem.Instance.CreateExternal((ObjectBase)(object)worldEntity))
		{
			return null;
		}
		return CharacterModel.Instance.CreateHandle(worldEntity);
	}

	public CharacterActorComponent? GetCharacterActorComponent(Entity? entity)
	{
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return null;
		}
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		if (!((EntityComponent)component).Valid || component.Actor == null)
		{
			return null;
		}
		return component;
	}

	public CharacterActorComponent? GetCharacterActorComponentById(int id)
	{
		Entity val = EntitySystem.Instance.Get(id);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return null;
		}
		CharacterActorComponent component = val.GetComponent<CharacterActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return null;
		}
		return component;
	}

	public TsBaseCharacter? GetCharacter(Entity? entity)
	{
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return null;
		}
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		if (component != null && ((EntityComponent)component).Valid && component.Actor != null)
		{
			return component.Actor;
		}
		return null;
	}

	public AActor? GetActor(EntityHandle? entity)
	{
		if (entity == null || !entity.Valid)
		{
			return null;
		}
		return GetActorComponent(entity)?.Owner;
	}

	public AActor? GetActorByEntity(Entity entity)
	{
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return null;
		}
		return entity.GetComponent<BaseActorComponent>()?.Owner;
	}

	public BaseActorComponent? GetActorComponent(EntityHandle handle)
	{
		BaseActorComponent component = ((Entity)handle.Entity).GetComponent<SceneItemActorComponent>();
		if (component == null)
		{
			component = ((Entity)handle.Entity).GetComponent<BaseCharacterComponent>();
		}
		if (component == null)
		{
			component = ((Entity)handle.Entity).GetComponent<VehicleActorComponent>();
		}
		return component;
	}

	public TsBaseCharacter? GetTsBaseCharacterByEntity(EntityHandle handle)
	{
		return ((Entity)handle.Entity).GetComponent<CharacterActorComponent>()?.Actor;
	}

	public TsBaseCharacter? GetUeTsBaseCharacterByEntity(Entity entity)
	{
		return entity.GetComponent<CharacterActorComponent>()?.Actor;
	}

	public Entity GetEntityByUeTsBaseCharacter(TsBaseCharacter @char)
	{
		return ((EntityComponent)@char.CharacterActorComponent).Entity;
	}

	public void SetTimeDilation(float timeDilation)
	{
		CreatureModel instance = CreatureModel.Instance;
		foreach (EntityHandle allEntity in instance.GetAllEntities())
		{
			if (allEntity.IsInit)
			{
				((Entity)allEntity.Entity).SetTimeDilation(timeDilation);
			}
		}
		foreach (EntityHandle allEntity2 in instance.DelayRemoveContainer.GetAllEntities())
		{
			if (allEntity2.IsInit)
			{
				((Entity)allEntity2.Entity).SetTimeDilation(timeDilation);
			}
		}
	}

	private bool IsEmpty()
	{
		if (!StartItem.HasValue)
		{
			return CharacterModel.Instance.AwakeQueue.Size == 0;
		}
		return false;
	}

	private void AwakeEntity()
	{
		CharacterModel instance = CharacterModel.Instance;
		if (StartItem.HasValue)
		{
			Func<bool> item = StartItem.Value.Item3;
			StartItem = null;
			if (item())
			{
				return;
			}
		}
		if (instance.AwakeQueue.Size <= 0)
		{
			return;
		}
		(EntityHandle, Func<bool>, Func<bool>)? tuple = null;
		while (true)
		{
			(EntityHandle, Func<bool>, Func<bool>)? tuple2 = (tuple = instance.PopAwakeHandler());
			if (tuple2.HasValue)
			{
				if (tuple.Value.Item2())
				{
					StartItem = tuple;
					break;
				}
				continue;
			}
			break;
		}
	}

	public void SortItem(EntityHandle? handle)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (handle != null && handle.Valid && (((Entity)handle.Entity).Flag & 4) == 0 && !((Entity)handle.Entity).GetComponent<CreatureDataComponent>().GetRemoveState())
		{
			CharacterModel.Instance.SortItem(handle);
		}
	}

	protected override bool OnChangeMode()
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
			{
				((Entity)allEntity.Entity).GetComponent<CharacterAiComponent>()?.SwitchControl(control: true);
			}
		}
		return true;
	}

	public void EnterSelfCenteredMode(ESelfCenteredMode mode, float timeDilation, float duration = -1f)
	{
		CharacterModel.Instance.EnterSelfCenteredMode(mode, timeDilation, duration);
	}

	public void ExitSelfCenteredMode(ESelfCenteredMode mode)
	{
		CharacterModel.Instance.ExitSelfCenteredMode(mode);
	}

	public void ExitSkillSelfCenteredMode()
	{
		CharacterModel.Instance.ExitSkillSelfCenteredMode();
	}

	public void ExitAllSelfCenteredMode()
	{
		CharacterModel.Instance.ExitAllSelfCenteredMode();
	}

	public bool IsSelfCenteredModeEnabled(ESelfCenteredMode mode)
	{
		return CharacterModel.Instance.IsSelfCenteredModeEnabled(mode);
	}

	public static CharacterController GetOrCreateInstance()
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
		_Instance = new CharacterController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CharacterController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
