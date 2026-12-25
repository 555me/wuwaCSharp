using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

[Controller(0)]
public class MotorcycleMusicPlayerController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckAndUnlockMusic_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleMusicPlayerController _003C_003E4__this;

		private List<int> _003CnewMusicIds_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<List<int>> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleMusicPlayerController motorcycleMusicPlayerController = _003C_003E4__this;
			try
			{
				UniTask musicInfoRequest;
				Awaiter val;
				Awaiter<List<int>> val2;
				List<int> result;
				switch (num)
				{
				default:
				{
					List<int> unlockItemIds = PhonographModel.Instance.GetUnlockItemIds();
					if (unlockItemIds.Count == 0)
					{
						musicInfoRequest = motorcycleMusicPlayerController.GetMusicInfoRequest();
						val = musicInfoRequest.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckAndUnlockMusic_003Ed__53>(ref val, ref this);
							return;
						}
						goto IL_008b;
					}
					val2 = motorcycleMusicPlayerController.UnlockMusicRequest(unlockItemIds).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<int>>, _003CCheckAndUnlockMusic_003Ed__53>(ref val2, ref this);
						return;
					}
					goto IL_00f9;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f9;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_008b:
					val.GetResult();
					motorcycleMusicPlayerController.CheckAndFallbackToDefaultAlbum();
					goto end_IL_000e;
					IL_00f9:
					result = val2.GetResult();
					_003CnewMusicIds_003E5__2 = result;
					musicInfoRequest = motorcycleMusicPlayerController.GetMusicInfoRequest();
					val = musicInfoRequest.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckAndUnlockMusic_003Ed__53>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				motorcycleMusicPlayerController.CheckAndFallbackToDefaultAlbum();
				if (_003CnewMusicIds_003E5__2 != null && _003CnewMusicIds_003E5__2.Count > 0)
				{
					MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
					List<PhonographMusic> unlockMusicByAlbum = instance.GetUnlockMusicByAlbum(instance.GetCurPlayAlbum());
					List<int> list = new List<int>();
					List<PhonographMusic>.Enumerator enumerator = unlockMusicByAlbum.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhonographMusic current = enumerator.Current;
							list.Add(current.Id);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					instance.SetPlayList(list);
					instance.AddMusicListToNew(_003CnewMusicIds_003E5__2);
					UiManager.Instance.OpenView(EUiViewName.MotorMusicNewMusicTips, _003CnewMusicIds_003E5__2);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnewMusicIds_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnewMusicIds_003E5__2 = null;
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
	private struct _003CGetMusicDurationAsync_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int musicId;

		private MotorcycleMusicPlayerModel _003Cmodel_003E5__2;

		private Awaiter<float> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<float> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				}
				if (musicId > 0)
				{
					_003Cmodel_003E5__2 = MotorcycleMusicPlayerModel.Instance;
					val = PhonographModel.Instance.GetMusicDuration(musicId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<float>, _003CGetMusicDurationAsync_003Ed__72>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				goto end_IL_0007;
				IL_0084:
				float result = val.GetResult();
				if (_003Cmodel_003E5__2 == MotorcycleMusicPlayerModel.Instance && _003Cmodel_003E5__2.GetCurPlayMusicId() == musicId)
				{
					_003Cmodel_003E5__2.CurrentPlayMusicTotalTime = (int)Math.Truncate(result);
					EventSystem.Instance.Emit(EEventName.OnMotorSwitchMusic);
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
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
	private struct _003CGetMusicInfoRequest_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleMusicPlayerController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected Obj, but got Unknown
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleMusicPlayerController motorcycleMusicPlayerController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomMusicInfoRequest val = PhantomMusicInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)23419, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CGetMusicInfoRequest_003Ed__39>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomMusicInfoResponse val3 = (PhantomMusicInfoResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 23419);
				}
				else
				{
					GetLimitMusicInfoRequest(val3.AlbumTimeInfos);
					List<int> list = new List<int>();
					List<int> list2 = new List<int>((IEnumerable<int>)val3.CollectMusicIds);
					if (val3.AlbumTimeInfos != null)
					{
						IEnumerator<PhonographAlbumTimeInfo> enumerator = val3.AlbumTimeInfos.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								PhonographAlbumTimeInfo current = enumerator.Current;
								if (current.MusicIds != null)
								{
									list.AddRange((IEnumerable<int>)current.MusicIds);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
					}
					motorcycleMusicPlayerController.PrevFavoriteList = list2;
					PhonographModel.Instance.UnlockMusicIds = list;
					MotorcycleMusicPlayerModel.Instance.SetFavoriteMusicList(list2);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUnlockMusicRequest_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<int>> _003C_003Et__builder;

		public List<int> itemList;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<int> result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomMusicUnlockRequest val = PhantomMusicUnlockRequest.Create();
					val.Items.Add((IEnumerable<int>)itemList);
					val2 = Net.Instance.CallAsync((ERequestMessageId)24241, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CUnlockMusicRequest_003Ed__65>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomMusicUnlockResponse val3 = (PhantomMusicUnlockResponse)val2.GetResult();
				if (val3 == null)
				{
					result = new List<int>();
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 15129);
					result = new List<int>();
				}
				else
				{
					List<int> list = new List<int>((IEnumerable<int>)val3.AddMusicIds);
					PhonographModel.Instance.NewMusicIds = list;
					result = list;
				}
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

	private const int DELAY_SEND_FAVORITE_UPDATE_REQUEST_TIME = 1000;

	private int CurHandleId = -1;

	private List<int> PrevFavoriteList = new List<int>();

	private TimerHandle? DelayPlayTimer;

	private bool IsMechaMusicStartPending;

	private bool IsPlaying;

	private bool IsInVehicle;

	private TimerHandle? DelaySendFavoriteUpdateRequestTimer;

	private TimerHandle? LeaveVehicleTimer;

	private const string InFightTagStr = "行为状态.逻辑状态.进入战斗";

	private const string FlyingModeTagStr = "行为状态.动作状态.机甲喷射飞行";

	private BaseTagComponent? MechaTagComponent;

	private ITagTask? InFightTagTask;

	private ITagTask? FlyingModeTagTask;

	private Entity? MechaGoDownEventEntity;

	private HashSet<int> FightMusicBanRadioEntityIdSet = new HashSet<int>();

	private static MotorcycleMusicPlayerController? _Instance;

	public bool IsRadioPlaying => IsPlaying;

	public bool IsOnMotorcycle => IsInVehicle;

	public bool IsInMecha { get; private set; }

	private int InFightTag => GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"];

	private int FlyingModeTag => GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行"];

	public bool IsInFight => MechaTagComponent?.HasTag(InFightTag) ?? false;

	public bool IsFlyingMode => MechaTagComponent?.HasTag(FlyingModeTag) ?? false;

	public bool HasLeftLastFight { get; private set; } = true;

	public bool MechaCanPlayMusic { get; private set; } = true;

	public bool FightMusicEnable
	{
		get
		{
			if (IsInMecha)
			{
				return MechaCanPlayMusic;
			}
			return FightMusicBanRadioEntityIdSet.Count == 0;
		}
	}

	public static MotorcycleMusicPlayerController Instance => _Instance;

	[AsyncStateMachine(typeof(_003CGetMusicInfoRequest_003Ed__39))]
	public UniTask GetMusicInfoRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetMusicInfoRequest_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetMusicInfoRequest_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void GetLimitMusicInfoRequest(RepeatedField<PhonographAlbumTimeInfo>? infos)
	{
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		if (infos == null || infos.Count == 0)
		{
			instance.ClearAlbumTimeInfos();
			return;
		}
		Dictionary<int, IAlbumTimeInfo> dictionary = new Dictionary<int, IAlbumTimeInfo>();
		Dictionary<int, IAlbumTimeInfo> dictionary2 = new Dictionary<int, IAlbumTimeInfo>();
		foreach (PhonographAlbumTimeInfo info in infos)
		{
			long beginTime = info.BeginTime;
			long endTime = info.EndTime;
			AlbumTimeInfo albumTimeInfo = new AlbumTimeInfo
			{
				AlbumId = info.AlbumId,
				BeginTime = beginTime,
				EndTime = endTime,
				MusicIds = ((info.MusicIds != null) ? new HashSet<int>((IEnumerable<int>)info.MusicIds) : new HashSet<int>())
			};
			dictionary[albumTimeInfo.AlbumId] = albumTimeInfo;
			foreach (int musicId in albumTimeInfo.MusicIds)
			{
				dictionary2[musicId] = albumTimeInfo;
			}
		}
		instance.SetAlbumTimeInfoMaps(dictionary, dictionary2);
	}

	protected override bool OnInit()
	{
		OnRegisterNetEvent();
		OnAddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		OnUnRegisterNetEvent();
		OnRemoveEvents();
		ClearDelayPlayTimer();
		ClearDelaySendFavoriteTimer();
		ClearLeaveVehicleTimer();
		FightMusicBanRadioEntityIdSet.Clear();
		IsMechaMusicStartPending = false;
		return true;
	}

	private void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)20221, (Action<IMessage, CallbackStatus>)OnUpdateMotorRadioDisableNotify);
	}

	private void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)20221);
	}

	private void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnGetPlayerBasicInfo, (Action)OnGetPlayerBasicInfo);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.BackLoginView, (Action)OnBackLoginView);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnAggroAdd, OnAggroAdd);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnAggroRemoved, OnAggroRemoved);
	}

	private void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnGetPlayerBasicInfo, (Action)OnGetPlayerBasicInfo);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Remove(EEventName.BackLoginView, (Action)OnBackLoginView);
		EventSystem.Instance.Remove<IReadOnlyList<int>>(EEventName.OnAggroAdd, OnAggroAdd);
		EventSystem.Instance.Remove<IReadOnlyList<int>>(EEventName.OnAggroRemoved, OnAggroRemoved);
	}

	private void OnUpdateMotorRadioDisableNotify(IMessage? msg, CallbackStatus? status)
	{
		UpdateMotorRadioDisableNotify val = (UpdateMotorRadioDisableNotify)(object)((msg is UpdateMotorRadioDisableNotify) ? msg : null);
		if (val != null)
		{
			MotorcycleMusicPlayerModel.Instance.UpdateMotorRadioDisableData(val);
		}
	}

	private void DelayPlayMusic(float delta)
	{
		if (MotorcycleMusicPlayerModel.Instance.GetCurPlayMusicId() == -1 || CurHandleId == -1)
		{
			PlayDefaultMusic();
		}
		else if (!MotorcycleMusicPlayerModel.Instance.GetIsPause())
		{
			ResumeMusic();
		}
		DelayPlayTimer = null;
	}

	private void MechaDelayPlayMusic(float delta)
	{
		if (CheckIsEnable())
		{
			DelayPlayMusic(delta);
			return;
		}
		MarkMechaMusicStartPending();
		DelayPlayTimer = null;
	}

	private void MarkMechaMusicStartPending()
	{
		IsMechaMusicStartPending = IsInMecha && CurHandleId == -1 && IsInFight && !MechaCanPlayMusic && !MotorcycleMusicPlayerModel.Instance.GetIsPause();
	}

	private void TryStartPendingMechaMusic()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		if (IsMechaMusicStartPending && IsInMecha && CheckIsEnable() && !MotorcycleMusicPlayerModel.Instance.GetIsPause() && DelayPlayTimer == null)
		{
			DelayPlayTimer = TimerSystem.Instance.Delay((TTimerAction)PendingMechaDelayPlayMusic, (float)MotorcycleMusicPlayerConfig.Instance.GetStartDelay(), (Stat)null, (string)null, true, 1f);
		}
	}

	private void PendingMechaDelayPlayMusic(float delta)
	{
		DelayPlayTimer = null;
		if (IsMechaMusicStartPending && IsInMecha && CheckIsEnable())
		{
			if (MotorcycleMusicPlayerModel.Instance.GetIsPause())
			{
				IsMechaMusicStartPending = false;
			}
			else
			{
				DelayPlayMusic(delta);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCheckAndUnlockMusic_003Ed__53))]
	private UniTask CheckAndUnlockMusic()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckAndUnlockMusic_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckAndUnlockMusic_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckAndFallbackToDefaultAlbum()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		int curPlayAlbum = instance.GetCurPlayAlbum();
		int curPlayMusicId = instance.GetCurPlayMusicId();
		PhonographConfig instance2 = PhonographConfig.Instance;
		int num;
		if (curPlayMusicId <= 0)
		{
			num = -1;
		}
		else
		{
			int? num2;
			if (instance2 == null)
			{
				num2 = null;
			}
			else
			{
				Nullable musicById = instance2.GetMusicById(curPlayMusicId);
				if (!musicById.HasValue)
				{
					num2 = null;
				}
				else
				{
					PhonographMusic valueOrDefault = musicById.GetValueOrDefault();
					num2 = valueOrDefault.AlbumId;
				}
			}
			num = num2 ?? (-1);
		}
		int num3 = num;
		int num4;
		if (instance.ShouldFallbackForExpired(num3))
		{
			if (!instance.IsTimeLimitAlbum(num3))
			{
				if (instance2 == null)
				{
					num4 = 0;
				}
				else
				{
					Nullable musicAlbumById = instance2.GetMusicAlbumById(num3);
					int? num5;
					if (!musicAlbumById.HasValue)
					{
						num5 = null;
					}
					else
					{
						PhonographAlbum valueOrDefault2 = musicAlbumById.GetValueOrDefault();
						num5 = valueOrDefault2.TimeQuantum;
					}
					num4 = ((num5 > 0) ? 1 : 0);
				}
			}
			else
			{
				num4 = 1;
			}
		}
		else
		{
			num4 = 0;
		}
		bool flag = (byte)num4 != 0;
		if (instance.ShouldFallbackForExpired(curPlayAlbum) || flag)
		{
			ClearDelayPlayTimer();
			HandleCurAlbumTimeLimitExpired();
		}
	}

	private void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		if (!FunctionModel.Instance.IsOpen(10098) || !info.IsDriver || (int)info.VehicleType != 5 || !info.IsRolePassenger(control: true))
		{
			return;
		}
		if (LeaveVehicleTimer != null)
		{
			ClearLeaveVehicleTimer();
			return;
		}
		IsInVehicle = true;
		EventSystem.Instance.Emit(EEventName.OnMotorRadioStateChanged);
		MotorcycleMusicPlayerModel.Instance.RefreshMotorRadioDisableRanges();
		CheckAndUnlockMusic();
		AudioSystem.Instance.SetRtpcValue("phonograph_switch_to_2d", 1f, (Nullable)null);
		ClearDelayPlayTimer();
		if (MotorcycleMusicPlayerModel.Instance.IsEnable)
		{
			DelayPlayTimer = TimerSystem.Instance.Delay((TTimerAction)DelayPlayMusic, (float)MotorcycleMusicPlayerConfig.Instance.GetStartDelay(), (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnLeaveVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		FunctionModel instance = FunctionModel.Instance;
		if (instance == null || !instance.IsOpen(10098) || !info.IsDriver || (int)info.VehicleType != 5 || !info.IsRolePassenger(control: true))
		{
			return;
		}
		ClearLeaveVehicleTimer();
		LeaveVehicleTimer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			LeaveVehicleTimer = null;
			IsInVehicle = false;
			EventSystem.Instance.Emit(EEventName.OnMotorRadioStateChanged);
			MotorcycleMusicPlayerModel.Instance.ClearMotorRadioEnableRefreshTimer();
			ClearDelayPlayTimer();
			AudioSystem.Instance.SetRtpcValue("phonograph_switch_to_2d", 0f, (Nullable)null);
			if (!MotorcycleMusicPlayerModel.Instance.GetIsPause())
			{
				PauseMusicInner(MotorcycleMusicPlayerConfig.Instance.GetFadeOutTime());
			}
		}), (Stat)null, (string)null);
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		bool flag = CheckIsMechaEntity(newEntity);
		if (flag)
		{
			WorldEntity? entity = newEntity.Entity;
			MechaTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		RefreshMechaRadioActive(flag);
	}

	private bool CheckIsMechaEntity(EntityHandle? handle)
	{
		if (handle == null)
		{
			return false;
		}
		WorldEntity? entity = handle.Entity;
		return ((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.IsMecha()) == true;
	}

	private void RefreshMechaRadioActive(bool isInMecha)
	{
		if (IsInMecha != isInMecha)
		{
			if (isInMecha)
			{
				OnEnterMecha();
			}
			else
			{
				OnLeaveMecha();
			}
		}
	}

	private void OnEnterMecha()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		FunctionModel instance = FunctionModel.Instance;
		if (instance != null && instance.IsOpen(10171))
		{
			IsInMecha = true;
			EventSystem.Instance.Emit(EEventName.OnMotorRadioStateChanged);
			ListenMechaTags();
			ListenMechaGoDownFinish();
			MotorcycleMusicPlayerModel.Instance.RefreshMotorRadioDisableRanges();
			CheckAndUnlockMusic();
			AudioSystem.Instance.SetRtpcValue("phonograph_switch_to_2d", 1f, (Nullable)null);
			ClearDelayPlayTimer();
			RefreshEnableStateByMechaState();
			MarkMechaMusicStartPending();
			if (MotorcycleMusicPlayerModel.Instance.IsEnable)
			{
				DelayPlayTimer = TimerSystem.Instance.Delay((TTimerAction)MechaDelayPlayMusic, (float)MotorcycleMusicPlayerConfig.Instance.GetStartDelay(), (Stat)null, (string)null, true, 1f);
			}
		}
	}

	private void OnLeaveMecha()
	{
		IsMechaMusicStartPending = false;
		IsInMecha = false;
		EventSystem.Instance.Emit(EEventName.OnMotorRadioStateChanged);
		if (!IsInVehicle)
		{
			MotorcycleMusicPlayerModel.Instance.ClearMotorRadioEnableRefreshTimer();
			ClearDelayPlayTimer();
			AudioSystem.Instance.SetRtpcValue("phonograph_switch_to_2d", 0f, (Nullable)null);
			if (!MotorcycleMusicPlayerModel.Instance.GetIsPause())
			{
				PauseMusicInner(MotorcycleMusicPlayerConfig.Instance.GetFadeOutTime());
			}
		}
	}

	private void OnGetPlayerBasicInfo()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		GetMusicInfoRequest();
		MotorcycleMusicPlayerModel.Instance.LoadLocalStorageData();
	}

	private void OnBackLoginView()
	{
		StopMusic();
	}

	private void ClearDelayPlayTimer()
	{
		if (DelayPlayTimer != null)
		{
			TimerSystem.Instance.Remove(DelayPlayTimer);
			DelayPlayTimer = null;
		}
	}

	[AsyncStateMachine(typeof(_003CUnlockMusicRequest_003Ed__65))]
	public UniTask<List<int>> UnlockMusicRequest(List<int> itemList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUnlockMusicRequest_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<int>>.Create();
		obj.itemList = itemList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUnlockMusicRequest_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool IsInRadioVehicle()
	{
		if (!IsInVehicle)
		{
			return IsInMecha;
		}
		return true;
	}

	public bool CanPlayMusic()
	{
		if (IsInMecha)
		{
			return MechaCanPlayMusic;
		}
		return IsInRadioVehicle();
	}

	public bool CheckIsEnable(bool showFailTips = false)
	{
		if (!MotorcycleMusicPlayerModel.Instance.IsEnable || !CanPlayMusic())
		{
			if (showFailTips)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorMusicTips08");
			}
			return false;
		}
		return true;
	}

	public void OpenMusicPlayerView()
	{
		if (CheckIsEnable(showFailTips: true))
		{
			UiManager.Instance.OpenView(EUiViewName.MotorcycleMusicPlayerView);
		}
	}

	public void PlayDefaultMusic(bool keepPauseState = true)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		int? num = LocalStorage.GetPlayer(ELocalStoragePlayerKey.MotorcycleCurPlayAlbumId, 0);
		int? num2 = LocalStorage.GetPlayer(ELocalStoragePlayerKey.MotorcycleCurPlayMusicId, 0);
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		if (num.Value <= 0)
		{
			num = MotorcycleMusicPlayerConfig.Instance.GetDefaultAlbumId();
		}
		List<PhonographMusic> unlockMusicByAlbum = instance.GetUnlockMusicByAlbum(num.Value);
		List<int> list = new List<int>();
		foreach (PhonographMusic item in unlockMusicByAlbum)
		{
			PhonographMusic current = item;
			list.Add(current.Id);
		}
		if (num2.Value <= 0)
		{
			num2 = ((list.Count > 0) ? list[0] : (-1));
		}
		instance.SetPlayList(list);
		PlayAlbumMusic(num.Value, num2.Value, keepPauseState && instance.GetIsPause());
	}

	public void PlayAlbumMusic(int albumId, int musicId, bool startPaused = false)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckIsEnable(showFailTips: true))
		{
			return;
		}
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		PhonographConfig instance2 = PhonographConfig.Instance;
		Nullable val = instance2?.GetMusicById(musicId);
		int num;
		PhonographMusic val2;
		if (!val.HasValue)
		{
			num = -1;
		}
		else
		{
			val2 = val.GetValueOrDefault();
			num = val2.AlbumId;
		}
		int num2 = num;
		int num3;
		if (instance.ShouldFallbackForExpired(num2))
		{
			if (!instance.IsTimeLimitAlbum(num2))
			{
				if (instance2 == null)
				{
					num3 = 0;
				}
				else
				{
					Nullable musicAlbumById = instance2.GetMusicAlbumById(num2);
					int? num4;
					if (!musicAlbumById.HasValue)
					{
						num4 = null;
					}
					else
					{
						PhonographAlbum valueOrDefault = musicAlbumById.GetValueOrDefault();
						num4 = valueOrDefault.TimeQuantum;
					}
					num3 = ((num4 > 0) ? 1 : 0);
				}
			}
			else
			{
				num3 = 1;
			}
		}
		else
		{
			num3 = 0;
		}
		bool flag = (byte)num3 != 0;
		if (instance.ShouldFallbackForExpired(albumId) | flag)
		{
			HandleCurAlbumTimeLimitExpired();
		}
		else
		{
			if (!val.HasValue)
			{
				return;
			}
			if (instance.IsMusicNew(musicId))
			{
				instance.ClearMusicNew(musicId);
			}
			instance.SetCurPlayMusic(albumId, musicId);
			instance.SetIsPause(startPaused, !startPaused);
			StopMusic();
			int handleId = -1;
			AudioSystem instance3 = AudioSystem.Instance;
			val2 = val.Value;
			handleId = instance3.PostEvent(val2.MusicEvent, (AActor)(object)Global.CharacterCameraManager, (Nullable)new PostEventArgs
			{
				CallbackMask = (ECallbackMask)1,
				CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					if ((int)callbackType == 0 && handleId == CurHandleId)
					{
						OnMusicEnd();
					}
				}
			});
			if (startPaused)
			{
				AudioSystem.Instance.ExecuteAction(handleId, (EAudioActionType)1, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = 0
				});
			}
			GetMusicDurationAsync(musicId);
			IsPlaying = !startPaused;
			EventSystem.Instance.Emit(EEventName.OnMotorRadioStateChanged);
			EventSystem.Instance.Emit(EEventName.OnMotorSwitchMusic);
			CurHandleId = handleId;
			AudioSystem.Instance.SetState("system_motor_radio", startPaused ? "none" : "playing", true);
			if (IsInMecha)
			{
				MechaMusicPlayLogEvent mechaMusicPlayLogEvent = new MechaMusicPlayLogEvent();
				mechaMusicPlayLogEvent.i_item_id = musicId;
				mechaMusicPlayLogEvent.i_album_id = albumId;
				LogReportController.Instance.LogReport(mechaMusicPlayLogEvent);
			}
			else
			{
				MotorcycleMusicPlayLogEvent motorcycleMusicPlayLogEvent = new MotorcycleMusicPlayLogEvent();
				motorcycleMusicPlayLogEvent.i_item_id = musicId;
				motorcycleMusicPlayLogEvent.i_album_id = albumId;
				LogReportController.Instance.LogReport(motorcycleMusicPlayLogEvent);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CGetMusicDurationAsync_003Ed__72))]
	private UniTask GetMusicDurationAsync(int musicId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetMusicDurationAsync_003Ed__72 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.musicId = musicId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetMusicDurationAsync_003Ed__72>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopMusic()
	{
		IsMechaMusicStartPending = false;
		MotorcycleMusicPlayerModel.Instance.ClearMotorRadioEnableRefreshTimer();
		int curHandleId = CurHandleId;
		CurHandleId = -1;
		IsPlaying = false;
		EventSystem.Instance.Emit(EEventName.OnMotorRadioStateChanged);
		if (curHandleId != -1)
		{
			AudioSystem.Instance.ExecuteAction(curHandleId, (EAudioActionType)0, (Nullable)null);
		}
		MotorcycleMusicPlayerModel.Instance.CurrentPlayMusicTotalTime = 0;
		AudioSystem.Instance.SetState("system_motor_radio", "none", true);
	}

	public int GetCurrentPlayTimeFromAudio()
	{
		if (CurHandleId == -1)
		{
			return 0;
		}
		float? num = AudioSystem.Instance.GetSourcePlayPosition(CurHandleId, false);
		if (!num.HasValue)
		{
			return 0;
		}
		return (int)Math.Floor(num.Value * 0.001f);
	}

	private void PauseMusicInner(int fadeOutTime)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (IsPlaying)
		{
			AudioSystem.Instance.ExecuteAction(CurHandleId, (EAudioActionType)1, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = fadeOutTime
			});
			IsPlaying = false;
			EventSystem.Instance.Emit(EEventName.OnMotorRadioStateChanged);
			AudioSystem.Instance.SetState("system_motor_radio", "none", true);
		}
	}

	public void PauseMusic()
	{
		if (CheckIsEnable(showFailTips: true))
		{
			IsMechaMusicStartPending = false;
			MotorcycleMusicPlayerModel.Instance.SetIsPause(isPause: true, saveToLocalStorage: true);
			if (CurHandleId != -1)
			{
				PauseMusicInner(MotorcycleMusicPlayerConfig.Instance.GetFadeOutTime());
			}
		}
	}

	public void ResumeMusic()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckIsEnable(showFailTips: true))
		{
			return;
		}
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		if (CurHandleId == -1)
		{
			int curPlayAlbum = instance.GetCurPlayAlbum();
			int curPlayMusicId = instance.GetCurPlayMusicId();
			if (curPlayAlbum == -1 || curPlayMusicId == -1)
			{
				PlayDefaultMusic(keepPauseState: false);
				return;
			}
			if (instance.GetCurrentPlayList().Count == 0)
			{
				List<PhonographMusic> unlockMusicByAlbum = instance.GetUnlockMusicByAlbum(curPlayAlbum);
				List<int> list = new List<int>();
				foreach (PhonographMusic item in unlockMusicByAlbum)
				{
					PhonographMusic current = item;
					list.Add(current.Id);
				}
				instance.SetPlayList(list);
			}
			PlayAlbumMusic(curPlayAlbum, curPlayMusicId);
		}
		else
		{
			CheckAndFallbackToDefaultAlbum();
			if (CurHandleId != -1)
			{
				instance.SetIsPause(isPause: false, saveToLocalStorage: true);
				ResumeMusicInner(MotorcycleMusicPlayerConfig.Instance.GetFadeInTime());
			}
		}
	}

	private void ResumeMusicInner(int? fadeInTime = null)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (!IsPlaying)
		{
			int value = fadeInTime ?? MotorcycleMusicPlayerConfig.Instance.GetFadeInTime();
			AudioSystem.Instance.ExecuteAction(CurHandleId, (EAudioActionType)2, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = value
			});
			IsPlaying = true;
			EventSystem.Instance.Emit(EEventName.OnMotorRadioStateChanged);
			MotorcycleMusicPlayerModel.Instance.SetIsPause(isPause: false);
			AudioSystem.Instance.SetState("system_motor_radio", "playing", true);
		}
	}

	public void QuickPlayMusic(bool isNext = true)
	{
		if (!CheckIsEnable(showFailTips: true))
		{
			return;
		}
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		int curPlayAlbum = instance.GetCurPlayAlbum();
		if (instance.GetCurrentPlayList().Count == 0)
		{
			PlayAlbumMusic(instance.GetCurPlayAlbum(), instance.GetCurPlayMusicId());
			return;
		}
		switch (instance.GetPlayMode())
		{
		case EMotorMusicPlayMode.Order:
		case EMotorMusicPlayMode.Repeat:
		{
			IReadOnlyList<int> currentPlayList = instance.GetCurrentPlayList();
			int num = -1;
			for (int i = 0; i < currentPlayList.Count; i++)
			{
				if (currentPlayList[i] == instance.GetCurPlayMusicId())
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				int num2 = 0;
				num2 = ((!isNext) ? ((num - 1 + currentPlayList.Count) % currentPlayList.Count) : ((num + 1) % currentPlayList.Count));
				PlayAlbumMusic(curPlayAlbum, currentPlayList[num2]);
			}
			else if (currentPlayList.Count > 0)
			{
				PlayAlbumMusic(curPlayAlbum, currentPlayList[0]);
			}
			break;
		}
		case EMotorMusicPlayMode.Random:
		{
			if (isNext)
			{
				PlayRandomMusic(curPlayAlbum);
				break;
			}
			int prevMusicId = instance.GetPrevMusicId();
			if (prevMusicId == -1)
			{
				PlayRandomMusic(curPlayAlbum);
			}
			else
			{
				PlayAlbumMusic(curPlayAlbum, prevMusicId);
			}
			instance.ClearPrevMusicId();
			break;
		}
		}
	}

	private void PlayRandomMusic(int albumId)
	{
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		List<int> list = new List<int>(instance.GetCurrentPlayList());
		if (list.Count > 1)
		{
			int num = -1;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] == instance.GetCurPlayMusicId())
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				list.RemoveAt(num);
			}
		}
		int? num2 = MathUtils.Instance.GetRandomItem<int>((IReadOnlyList<int>)list);
		if (num2.HasValue)
		{
			PlayAlbumMusic(albumId, num2.Value);
		}
	}

	private void OnMusicEnd()
	{
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		if (instance.ShouldFallbackForExpired(instance.GetCurPlayAlbum()))
		{
			HandleCurAlbumTimeLimitExpired();
		}
		else if (!IsPlaying)
		{
			StopMusic();
		}
		else if (instance.GetPlayMode() != EMotorMusicPlayMode.Repeat)
		{
			QuickPlayMusic();
		}
		else
		{
			PlayAlbumMusic(instance.GetCurPlayAlbum(), instance.GetCurPlayMusicId());
		}
	}

	private void HandleCurAlbumTimeLimitExpired()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		StopMusic();
		instance.SwitchToDefaultAlbumWithoutPlay();
		List<PhonographMusic> unlockMusicByAlbum = instance.GetUnlockMusicByAlbum(instance.GetCurPlayAlbum());
		List<int> list = new List<int>();
		foreach (PhonographMusic item in unlockMusicByAlbum)
		{
			PhonographMusic current = item;
			list.Add(current.Id);
		}
		instance.SetPlayList(list);
		EventSystem.Instance.Emit(EEventName.OnMotorMusicForceRefresh, instance.GetCurPlayAlbum());
		EventSystem.Instance.Emit(EEventName.OnMotorSwitchMusic);
		ScrollingTipsController.Instance.ShowTipsByTextId("MotorMusic_TimeLimited_tips");
	}

	public void SendFavoriteUpdateRequest()
	{
		List<int> prevFavoriteList = PrevFavoriteList;
		IReadOnlyList<int> favoriteMusicList = MotorcycleMusicPlayerModel.Instance.GetFavoriteMusicList();
		if (favoriteMusicList.Count == prevFavoriteList.Count)
		{
			bool flag = true;
			for (int i = 0; i < favoriteMusicList.Count; i++)
			{
				if (favoriteMusicList[i] != prevFavoriteList[i])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return;
			}
		}
		PhantomMusicCollectUpdateRequest val = PhantomMusicCollectUpdateRequest.Create();
		val.CollectMusicIds.Add((IEnumerable<int>)favoriteMusicList);
		PrevFavoriteList = new List<int>((IEnumerable<int>)val.CollectMusicIds);
		Net.Instance.Call((ERequestMessageId)15951, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhantomMusicCollectUpdateResponse val2 = (PhantomMusicCollectUpdateResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21109);
			}
		}), 0);
	}

	private void UpdateEnableStateAndRefresh(Action updateFn, Func<bool>? preCheckFn = null)
	{
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		if (preCheckFn == null || preCheckFn())
		{
			bool isEnable = instance.IsEnable;
			updateFn();
			bool isEnable2 = instance.IsEnable;
			if (isEnable != isEnable2)
			{
				RefreshEnableState();
			}
		}
	}

	public void PushAreaDisableCount()
	{
		UpdateEnableStateAndRefresh(() =>
		{
			MotorcycleMusicPlayerModel.Instance.IncreaseDisableCount();
		});
	}

	public void PopAreaDisableCount()
	{
		UpdateEnableStateAndRefresh(() =>
		{
			MotorcycleMusicPlayerModel.Instance.DecreaseDisableCount();
		}, () => !MotorcycleMusicPlayerModel.Instance.IsEnable);
	}

	public void SetFunctionEnable(bool isEnable)
	{
		UpdateEnableStateAndRefresh(() =>
		{
			MotorcycleMusicPlayerModel.Instance.SetFunctionEnable(isEnable);
		});
	}

	public void SetBehaviorTreeRangeEnable(bool isEnable)
	{
		UpdateEnableStateAndRefresh(() =>
		{
			MotorcycleMusicPlayerModel.Instance.SetBehaviorTreeRangeEnable(isEnable);
		});
	}

	private void RefreshEnableState()
	{
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		instance.ClearMotorRadioEnableRefreshTimer();
		bool isEnable = instance.IsEnable;
		EventSystem.Instance.Emit(EEventName.OnMotorMusicEnableStateChanged, isEnable);
		if (IsInRadioVehicle())
		{
			instance.DelayMotorRadioEnableRefresh(ApplyMotorRadioEnableState);
		}
	}

	public bool RequestToggleMusicFavorite(int id)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		PhonographConfig instance2 = PhonographConfig.Instance;
		int? num;
		if (instance2 == null)
		{
			num = null;
		}
		else
		{
			Nullable musicById = instance2.GetMusicById(id);
			if (!musicById.HasValue)
			{
				num = null;
			}
			else
			{
				PhonographMusic valueOrDefault = musicById.GetValueOrDefault();
				num = valueOrDefault.AlbumId;
			}
		}
		int num2 = num ?? (-1);
		if (!instance.IsMusicFavorite(id) && instance.ShouldFallbackForExpired(num2))
		{
			if (instance.IsTimeLimitAlbum(num2))
			{
				goto IL_00c0;
			}
			if (instance2 != null)
			{
				Nullable musicAlbumById = instance2.GetMusicAlbumById(num2);
				int? num3;
				if (!musicAlbumById.HasValue)
				{
					num3 = null;
				}
				else
				{
					PhonographAlbum valueOrDefault2 = musicAlbumById.GetValueOrDefault();
					num3 = valueOrDefault2.TimeQuantum;
				}
				if (num3 > 0)
				{
					goto IL_00c0;
				}
			}
		}
		if (instance.ToggleMusicFavorite(id))
		{
			DelaySendFavoriteUpdateRequest();
			return true;
		}
		return false;
		IL_00c0:
		ScrollingTipsController.Instance.ShowTipsByTextId("MotorMusic_TimeLimited_tips");
		return false;
	}

	private void DelaySendFavoriteUpdateRequest()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		if (DelaySendFavoriteUpdateRequestTimer != null)
		{
			TimerSystem.Instance.Remove(DelaySendFavoriteUpdateRequestTimer);
			DelaySendFavoriteUpdateRequestTimer = null;
		}
		DelaySendFavoriteUpdateRequestTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			SendFavoriteUpdateRequest();
			DelaySendFavoriteUpdateRequestTimer = null;
		}), 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void ClearDelaySendFavoriteTimer()
	{
		if (DelaySendFavoriteUpdateRequestTimer != null)
		{
			TimerSystem.Instance.Remove(DelaySendFavoriteUpdateRequestTimer);
			DelaySendFavoriteUpdateRequestTimer = null;
		}
	}

	private void ClearLeaveVehicleTimer()
	{
		if (LeaveVehicleTimer != null)
		{
			TimerSystem.Instance.Remove(LeaveVehicleTimer);
			LeaveVehicleTimer = null;
		}
	}

	private void OnAggroAdd(IReadOnlyList<int> entityIds)
	{
		foreach (int entityId in entityIds)
		{
			Entity val = EntitySystem.Instance.Get(entityId);
			AttributeComponent? obj = ((val == null) ? null : val.GetComponent<CreatureDataComponent>()?.GetAttributeComponent());
			if (obj != null && obj.FightMusicBanRadioMusic == true)
			{
				FightMusicBanRadioEntityIdSet.Add(entityId);
			}
		}
		UpdateEnableStateAndRefresh(() =>
		{
			MotorcycleMusicPlayerModel.Instance.SetFightMusicEnable(FightMusicEnable);
		});
	}

	private void OnAggroRemoved(IReadOnlyList<int> entityIds)
	{
		foreach (int entityId in entityIds)
		{
			if (FightMusicBanRadioEntityIdSet.Contains(entityId))
			{
				FightMusicBanRadioEntityIdSet.Remove(entityId);
			}
		}
		UpdateEnableStateAndRefresh(() =>
		{
			MotorcycleMusicPlayerModel.Instance.SetFightMusicEnable(FightMusicEnable);
		});
	}

	private void ApplyMotorRadioEnableState()
	{
		if (!IsInRadioVehicle())
		{
			return;
		}
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		if (!instance.IsEnable)
		{
			PauseMusicInner(MotorcycleMusicPlayerConfig.Instance.GetInterruptFadeOutTime());
			return;
		}
		if (instance.GetIsPause())
		{
			IsMechaMusicStartPending = false;
			return;
		}
		CheckAndFallbackToDefaultAlbum();
		if (CurHandleId == -1)
		{
			TryStartPendingMechaMusic();
		}
		else
		{
			ResumeMusicInner(MotorcycleMusicPlayerConfig.Instance.GetRestartFadeInTime());
		}
	}

	private void ListenMechaTags()
	{
		InFightTagTask = MechaTagComponent?.ListenForTagAddOrRemove(InFightTag, OnMechaTagChanged);
		FlyingModeTagTask = MechaTagComponent?.ListenForTagAddOrRemove(FlyingModeTag, OnMechaTagChanged);
	}

	private void ClearMechaTagTasks()
	{
		InFightTagTask?.EndTask();
		FlyingModeTagTask?.EndTask();
		InFightTagTask = null;
		FlyingModeTagTask = null;
	}

	private void OnMechaTagChanged(int tagId, bool tagExist)
	{
		RefreshEnableStateByMechaState();
	}

	private void RefreshEnableStateByMechaState()
	{
		if (IsInFight)
		{
			MechaCanPlayMusic = IsFlyingMode && HasLeftLastFight;
			HasLeftLastFight = false;
		}
		else
		{
			MechaCanPlayMusic = true;
			HasLeftLastFight = true;
		}
		UpdateEnableStateAndRefresh(() =>
		{
			MotorcycleMusicPlayerModel.Instance.SetFightMusicEnable(FightMusicEnable);
		});
	}

	private void ListenMechaGoDownFinish()
	{
		WorldEntity worldEntity = CharacterUtils.GetPlayerMecha()?.Entity;
		if (worldEntity != null && (object)MechaGoDownEventEntity != worldEntity)
		{
			ClearMechaGoDownFinishListener();
			MechaGoDownEventEntity = (Entity?)(object)worldEntity;
			EventSystem.Instance.AddWithTarget(worldEntity, EEventName.OnRoleGoDownFinish, OnMechaGoDownFinish);
		}
	}

	private void ClearMechaGoDownFinishListener()
	{
		if (MechaGoDownEventEntity != null)
		{
			EventSystem.Instance.RemoveWithTarget(MechaGoDownEventEntity, EEventName.OnRoleGoDownFinish, OnMechaGoDownFinish);
			MechaGoDownEventEntity = null;
		}
	}

	private void OnMechaGoDownFinish()
	{
		IsMechaMusicStartPending = false;
		ClearMechaTagTasks();
	}

	public static MotorcycleMusicPlayerController GetOrCreateInstance()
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
		_Instance = new MotorcycleMusicPlayerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorcycleMusicPlayerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
