using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Model(0)]
public class PhonographModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetMusicDuration_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<float> _003C_003Et__builder;

		public int musicId;

		private Awaiter<UAkAudioEvent?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			float result;
			try
			{
				Awaiter<UAkAudioEvent> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b0;
				}
				Nullable val2 = PhonographConfig.Instance?.GetMusicById(musicId);
				if (val2.HasValue)
				{
					PhonographMusic value = val2.Value;
					string musicEvent = value.MusicEvent;
					val = AudioSystem.Instance.GetAudioEvent(musicEvent).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UAkAudioEvent>, _003CGetMusicDuration_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_00b0;
				}
				result = 0f;
				goto end_IL_0007;
				IL_00b0:
				UAkAudioEvent result2 = val.GetResult();
				result = ((result2 != null) ? result2.MaximumDuration : 0f);
				end_IL_0007:;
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

	public int CurrentPlayMusicId;

	public int CurrentSelectMusicId;

	public int CurrentPlayActorEntityId;

	public bool IsGlobal;

	public int CurrentPlayMusicTime;

	public int CurrentPlayMusicTotalTime;

	public List<int> UnlockMusicIds = new List<int>();

	public List<int> NewMusicIds = new List<int>();

	public int GlobalMusicId;

	public int CurrentMusicHandleId;

	public readonly Dictionary<int, int> RecordMusicIdMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> PlayIdRecordMap = new Dictionary<int, int>();

	private readonly HashSet<int> MusicItemIdSet = new HashSet<int>();

	private static PhonographModel? _Instance;

	public int RecordMusicId
	{
		get
		{
			if (!RecordMusicIdMap.TryGetValue(CurrentPlayActorEntityId, out var value))
			{
				return 0;
			}
			return value;
		}
		set
		{
			RecordMusicIdMap[CurrentPlayActorEntityId] = value;
		}
	}

	public AActor? EntityActor
	{
		get
		{
			EntityHandle entityHandle = CreatureModel.Instance?.GetEntityByPbDataId(CurrentPlayActorEntityId);
			if (entityHandle == null)
			{
				return null;
			}
			WorldEntity? entity = entityHandle.Entity;
			return ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null)?.Owner;
		}
	}

	public int? EntityId => ((ObjectBase)((CreatureModel.Instance?.GetEntityByPbDataId(CurrentPlayActorEntityId))?.Entity?)).Id;

	public static PhonographModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhonographMusic> readOnlyList = PhonographConfig.Instance?.GetMusicList();
		if (readOnlyList == null)
		{
			return true;
		}
		foreach (PhonographMusic item in readOnlyList)
		{
			PhonographMusic current = item;
			MusicItemIdSet.Add(current.ItemId);
		}
		return true;
	}

	public int GetRecordMusicId(int actorEntityId)
	{
		if (!RecordMusicIdMap.TryGetValue(actorEntityId, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetPlayIdRecord(int actorEntityId)
	{
		if (!PlayIdRecordMap.TryGetValue(actorEntityId, out var value))
		{
			return 0;
		}
		return value;
	}

	public void SetPlayIdRecord(int actorEntityId, int musicId)
	{
		PlayIdRecordMap[actorEntityId] = musicId;
	}

	public void RemovePlayIdRecord(int actorEntityId)
	{
		PlayIdRecordMap.Remove(actorEntityId);
	}

	public bool IsUnlockMusic(int musicId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = PhonographConfig.Instance?.GetMusicById(musicId);
		if (val.HasValue)
		{
			PhonographMusic value = val.Value;
			if (value.Lock)
			{
				return true;
			}
		}
		return UnlockMusicIds.Contains(musicId);
	}

	public bool IsNewMusic(int musicId)
	{
		return NewMusicIds.Contains(musicId);
	}

	public void RemoveNewMusic(int musicId)
	{
		int num = NewMusicIds.IndexOf(musicId);
		if (num >= 0)
		{
			NewMusicIds.RemoveAt(num);
		}
	}

	public bool CheckAlbumHasNewMusic(int albumId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhonographMusic item in PhonographConfig.Instance?.GetMusicList() ?? new List<PhonographMusic>())
		{
			PhonographMusic current = item;
			if (IsNewMusic(current.Id))
			{
				int[] albumArray = current.GetAlbumArray();
				if (albumArray != null && Array.IndexOf(albumArray, albumId) >= 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ClearPlayInfo()
	{
		CurrentPlayMusicId = 0;
		CurrentPlayActorEntityId = 0;
		CurrentPlayMusicTime = 0;
		CurrentPlayMusicTotalTime = 0;
	}

	[AsyncStateMachine(typeof(_003CGetMusicDuration_003Ed__30))]
	public UniTask<float> GetMusicDuration(int musicId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetMusicDuration_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<float>.Create();
		obj.musicId = musicId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetMusicDuration_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int GetCurrentPlayTimeFromAudio()
	{
		if (CurrentMusicHandleId == -1)
		{
			return 0;
		}
		int? sourcePlayPosition = AudioSystem.Instance.GetSourcePlayPosition(CurrentMusicHandleId, false);
		if (!sourcePlayPosition.HasValue)
		{
			return 0;
		}
		return (int)Math.Floor((float)sourcePlayPosition.Value * 0.001f);
	}

	public List<int> GetUnlockItemIds()
	{
		List<int> list = new List<int>();
		List<CommonItemData> list2 = InventoryModel.Instance?.GetCommonItemByItemType(InventoryDefine.EItemType.Phonograph);
		if (list2 == null)
		{
			return list;
		}
		foreach (CommonItemData item in list2)
		{
			if (MusicItemIdSet.Contains(item.GetConfigId()))
			{
				list.Add(item.GetConfigId());
			}
		}
		return list;
	}

	public static PhonographModel GetOrCreateInstance()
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
		_Instance = new PhonographModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhonographModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
