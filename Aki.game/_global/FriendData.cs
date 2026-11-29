using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class FriendData : IPlayerData
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshSdkBlockState_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FriendData _003C_003E4__this;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FriendData friendData = _003C_003E4__this;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num != 0)
				{
					val = KuroSdkModel.Instance.GetSdkBlockUserMap().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003CRefreshSdkBlockState_003Ed__32>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				Dictionary<string, bool> result = val.GetResult();
				if (result != null && result.TryGetValue(friendData.SdkAccountId, out var value))
				{
					friendData.BlockBySdk = value;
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
	private struct _003CSetFriendDataAttribute_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FriendData _003C_003E4__this;

		public FriendInfo friendInfo;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FriendData friendData = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = friendData.SetPlayerBasicInfo(friendInfo.Info);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetFriendDataAttribute_003Ed__30>(ref val2, ref this);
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
				friendData.Remark = friendInfo.Remark;
				if (string.IsNullOrEmpty(friendData.Remark))
				{
					friendData.Remark = FriendModel.Instance.GetFriendById(friendInfo.Info.PlayerId)?.Remark;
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
	private struct _003CSetPlayerBasicInfo_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FriendData _003C_003E4__this;

		public PlayerDetails friendInfo;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_041b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0420: Unknown result type (might be due to invalid IL or missing references)
			//IL_0428: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0403: Unknown result type (might be due to invalid IL or missing references)
			//IL_0405: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FriendData friendData = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val3;
				if (num != 0)
				{
					if (num != 1)
					{
						friendData.Id = friendInfo.PlayerId;
						friendData.Name = friendInfo.Name;
						friendData.Level = friendInfo.Level;
						friendData.HeadPhoto = friendInfo.HeadId;
						friendData.HeadFrame = friendInfo.HeadFrameId;
						friendData.TitleId = friendInfo.PlayerTitleId;
						friendData.TitleStarLevel = friendInfo.PlayerTitleExtraParam;
						friendData.Sex = friendInfo.Sex;
						friendData.IsOnline = friendInfo.IsOnline;
						friendData.LastOfflineTime = MathUtils.Instance.LongToBigInt(friendInfo.LastOfflineTime);
						if (string.IsNullOrEmpty(friendData.Remark))
						{
							friendData.Remark = FriendModel.Instance.GetFriendById(friendInfo.PlayerId)?.Remark;
						}
						friendData.WorldLevel = friendInfo.CurWorldLevel;
						friendData.TeamMemberCount = friendInfo.TeamMemberCount;
						PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
						if (((platformSdk != null) ? new bool?(platformSdk.NeedLimitUserInfoWhenSocialLimit()) : ((bool?)null)) == true)
						{
							int psnSocialState = friendInfo.PsnSocialState;
							friendData.Signature = ((psnSocialState == 1) ? "" : friendInfo.Signature);
						}
						else
						{
							friendData.Signature = friendInfo.Signature;
						}
						friendData.CurCard = friendInfo.CurCard;
						if (friendData.CurCard == 0)
						{
							friendData.CurCard = FriendConfig.Instance.GetDefaultBackgroundCardId();
						}
						friendData.RoleShowList = new List<RoleShowEntry>();
						int count = friendInfo.RoleShowList.Count;
						for (int i = 0; i < count; i++)
						{
							RoleShowEntry val = friendInfo.RoleShowList[i];
							friendData.RoleShowList.Add(new RoleShowEntry(val.RoleId, val.Level));
						}
						friendData.CardShowList = new List<int>((IEnumerable<int>)friendInfo.CardShowList);
						friendData.CardUnlockList = new List<PersonalCardData>();
						IEnumerator<int> enumerator = friendInfo.CardShowList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								friendData.CardUnlockList.Add(new PersonalCardData(current, isRead: true, isUnLock: true));
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						friendData.Birthday = friendInfo.Birthday;
						friendData.IsBirthdayDisplay = friendInfo.DisplayBirthday;
						friendData.Deactivation = friendInfo.Deactivation;
						if (!string.IsNullOrEmpty(friendInfo.PsnUserId))
						{
							friendData.SdkUserId = friendInfo.PsnUserId;
							friendData.SdkOnlineId = friendInfo.PsnOnlineId;
							friendData.SdkAccountId = friendInfo.PsnAccountId;
							friendData.SdkAvoidId = friendData.SdkAccountId;
							if (!StringUtils.IsEmpty(friendData.SdkUserId))
							{
								val2 = friendData.RefreshSdkBlockState();
								val3 = val2.GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetPlayerBasicInfo_003Ed__31>(ref val3, ref this);
									return;
								}
								goto IL_0377;
							}
						}
						goto IL_037e;
					}
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0437;
				}
				val3 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0377;
				IL_0377:
				val3.GetResult();
				goto IL_037e;
				IL_037e:
				if (!string.IsNullOrEmpty(friendInfo.XboxUserId))
				{
					friendData.SdkUserId = friendInfo.XboxUserId;
					friendData.SdkOnlineId = friendInfo.XboxOnlineId;
					friendData.SdkAccountId = friendInfo.XboxAccountId;
					friendData.SdkAvoidId = friendData.SdkUserId;
					if (!StringUtils.IsEmpty(friendData.SdkUserId))
					{
						val2 = friendData.RefreshSdkBlockState();
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetPlayerBasicInfo_003Ed__31>(ref val3, ref this);
							return;
						}
						goto IL_0437;
					}
					goto IL_043e;
				}
				goto end_IL_000e;
				IL_043e:
				KuroSdkModel.Instance.RefreshPlayerChatPermission(friendData.PlayerId, friendData.SdkUserId);
				goto end_IL_000e;
				IL_0437:
				val3.GetResult();
				goto IL_043e;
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

	private int Id;

	private string Name = "";

	private int Level;

	private int HeadPhoto;

	private int HeadFrame;

	private int TitleId;

	private int TitleStarLevel;

	private int Sex;

	private bool IsOnline;

	private long LastOfflineTime;

	private string? Remark;

	public bool Debug;

	public int WorldLevel;

	public int TeamMemberCount;

	public int CurCard;

	public List<RoleShowEntry> RoleShowList = new List<RoleShowEntry>();

	public List<int> CardShowList = new List<int>();

	public int Birthday;

	public bool IsBirthdayDisplay;

	public bool Deactivation;

	public List<PersonalCardData> CardUnlockList = new List<PersonalCardData>();

	private string SdkUserId = "";

	private string? SdkOnlineId = "";

	private bool BlockBySdk;

	private string SdkAccountId = "";

	private string SdkAvoidId = "";

	public string Signature { get; set; } = "";

	public int PlayerId
	{
		get
		{
			return Id;
		}
		set
		{
			Id = value;
		}
	}

	public string PlayerName
	{
		get
		{
			return Name;
		}
		set
		{
			Name = value;
		}
	}

	public int PlayerLevel
	{
		get
		{
			return Level;
		}
		set
		{
			Level = value;
		}
	}

	public int PlayerHeadPhoto => HeadPhoto;

	public int PlayerHeadFrame => HeadFrame;

	public int PlayerTitleId => TitleId;

	public int PlayerTitleStarLevel => TitleStarLevel;

	public int PlayerSex => Sex;

	public bool PlayerIsOnline
	{
		get
		{
			return IsOnline;
		}
		set
		{
			IsOnline = value;
		}
	}

	public long PlayerLastOfflineTime
	{
		get
		{
			return LastOfflineTime;
		}
		set
		{
			LastOfflineTime = value;
		}
	}

	public string? FriendRemark
	{
		get
		{
			return Remark;
		}
		set
		{
			Remark = value;
		}
	}

	public bool IsDeactivation => Deactivation;

	[AsyncStateMachine(typeof(_003CSetFriendDataAttribute_003Ed__30))]
	public UniTask SetFriendDataAttribute(FriendInfo friendInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetFriendDataAttribute_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.friendInfo = friendInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetFriendDataAttribute_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetPlayerBasicInfo_003Ed__31))]
	public UniTask SetPlayerBasicInfo(PlayerDetails friendInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetPlayerBasicInfo_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.friendInfo = friendInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetPlayerBasicInfo_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSdkBlockState_003Ed__32))]
	public UniTask RefreshSdkBlockState()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSdkBlockState_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSdkBlockState_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int GetOfflineDay()
	{
		long playerLastOfflineTime = PlayerLastOfflineTime;
		return TimeUtil.Instance.CalculateDayTimeStampGapBetweenNow(playerLastOfflineTime, isFuture: false);
	}

	public string? GetSdkOnlineId()
	{
		return SdkOnlineId;
	}

	public string GetSdkUserId()
	{
		return SdkUserId;
	}

	public string GetAvoidId()
	{
		return SdkAvoidId;
	}

	public bool IfSdkCanShowFriend()
	{
		bool sdkFriendOnlyState = KuroSdkController.Instance.GetSdkFriendOnlyState();
		bool flag = KuroSdkController.Instance.PlayOnly();
		if (!sdkFriendOnlyState && !flag)
		{
			return true;
		}
		if ((sdkFriendOnlyState || flag) && SdkUserId == "")
		{
			return false;
		}
		return true;
	}

	public bool GetBlockBySdk()
	{
		return BlockBySdk;
	}

	public bool CanShowInFriendList()
	{
		if (!GetBlockBySdk())
		{
			return IfSdkCanShowFriend();
		}
		return false;
	}
}
