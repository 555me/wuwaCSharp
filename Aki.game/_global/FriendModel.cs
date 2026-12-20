using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

[Model(0)]
public class FriendModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CInitRecentlyTeamDataByResponse_003Eb__56_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RecentlyTeamInfo data;

		public FriendModel _003C_003E4__this;

		private RecentlyTeamData _003CrecentlyData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FriendModel friendModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CrecentlyData_003E5__2 = new RecentlyTeamData();
					UniTask val = _003CrecentlyData_003E5__2.InitData(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CInitRecentlyTeamDataByResponse_003Eb__56_0_003Ed>(ref val2, ref this);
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
				friendModel.RecentlyTeamList[_003CrecentlyData_003E5__2.PlayerData.PlayerId] = _003CrecentlyData_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrecentlyData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrecentlyData_003E5__2 = null;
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
	private struct _003CInitRecentlyTeamDataByResponse_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RecentlyTeamInfo[] responseInfo;

		public FriendModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FriendModel CS_0024_003C_003E8__locals2 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0093;
				}
				if (responseInfo != null)
				{
					CS_0024_003C_003E8__locals2.RecentlyTeamList.Clear();
					UniTask val2 = UniTask.WhenAll(EnumerableAsyncExtensions.Select<RecentlyTeamInfo>((IEnumerable<RecentlyTeamInfo>)responseInfo, (Func<RecentlyTeamInfo, UniTask>)([AsyncStateMachine(typeof(_003C_003CInitRecentlyTeamDataByResponse_003Eb__56_0_003Ed))] (RecentlyTeamInfo data) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003CInitRecentlyTeamDataByResponse_003Eb__56_0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
						obj.data = data;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003CInitRecentlyTeamDataByResponse_003Eb__56_0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					})));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRecentlyTeamDataByResponse_003Ed__56>(ref val, ref this);
						return;
					}
					goto IL_0093;
				}
				goto end_IL_000e;
				IL_0093:
				val.GetResult();
				EventSystem.Instance.Emit(EEventName.UpdateRecentlyTeamDataEvent);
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

	private readonly Dictionary<int, FriendData> MyFriends = new Dictionary<int, FriendData>();

	private readonly Dictionary<int, FriendApplyData> MyFriendApplyList = new Dictionary<int, FriendApplyData>();

	private readonly Dictionary<int, FriendData> FriendSearchResults = new Dictionary<int, FriendData>();

	private readonly Dictionary<int, FriendBlackListData> MyBlackList = new Dictionary<int, FriendBlackListData>();

	public readonly HashSet<int> FreshFriendApplicationIds = new HashSet<int>();

	public Dictionary<int, RecentlyTeamData> RecentlyTeamList = new Dictionary<int, RecentlyTeamData>();

	private int? CurrentSelectedPlayerId;

	private int? CurrentOperationPlayerId;

	private EFriendFilter? FriendFilterState;

	private EUiViewName? CurrentlyShowingView;

	public bool TestDataLoaded;

	public FriendData? CachePlayerData;

	private readonly HashSet<int> CurrentApplyFriendList = new HashSet<int>();

	private readonly HashSet<int> CurrentApproveFriendList = new HashSet<int>();

	private readonly HashSet<int> CurrentRefuseFriendList = new HashSet<int>();

	public int ApplyCdTime;

	private static FriendModel? _Instance;

	public int? SelectedPlayerId
	{
		get
		{
			return CurrentSelectedPlayerId;
		}
		set
		{
			CurrentSelectedPlayerId = value;
			EventSystem.Instance.Emit(EEventName.CsSyncSelectedPlayerId, value.GetValueOrDefault());
		}
	}

	public EFriendFilter? FilterState
	{
		get
		{
			return FriendFilterState;
		}
		set
		{
			FriendFilterState = value;
		}
	}

	public EUiViewName? ShowingView
	{
		get
		{
			return CurrentlyShowingView;
		}
		set
		{
			CurrentlyShowingView = value;
		}
	}

	public static FriendModel Instance => _Instance;

	protected override bool OnInit()
	{
		ApplyCdTime = ConfigCommonParamById.GetIntConfig("apply_valid_time").Value;
		return ((ModelBase)this).OnInit();
	}

	protected override bool OnClear()
	{
		CurrentSelectedPlayerId = null;
		FriendFilterState = null;
		CurrentlyShowingView = null;
		FriendSearchResults.Clear();
		CurrentApplyFriendList.Clear();
		CurrentApproveFriendList.Clear();
		CurrentRefuseFriendList.Clear();
		SaveLocalFriendApplication();
		return true;
	}

	public void LoadLocalFriendApplication()
	{
		Dictionary<int, LocalFriendApplication> dictionary = LocalStorage.GetPlayer<Dictionary<int, LocalFriendApplication>>(ELocalStoragePlayerKey.LocalFriendApplication) ?? new Dictionary<int, LocalFriendApplication>();
		foreach (FriendApplyData value2 in MyFriendApplyList.Values)
		{
			if (dictionary.TryGetValue(value2.ApplyPlayerData.PlayerId, out var value) && value.CreatedTime == value2.ApplyCreatedTime)
			{
				value2.Fresh = value.Fresh;
				if (!value2.Fresh)
				{
					FreshFriendApplicationIds.Remove(value2.ApplyPlayerData.PlayerId);
				}
			}
		}
	}

	private void SaveLocalFriendApplication()
	{
		if (!LocalStorage.HasPlayerId())
		{
			Log.Instance.Warn((ELogModule)150, (ELogAuthor)91, "尚未获取到playerId，跳过好友申请本地缓存", new ReadOnlySpan<(string, object)>(("申请数", (object)MyFriendApplyList.Count)));
			return;
		}
		Dictionary<int, LocalFriendApplication> dictionary = new Dictionary<int, LocalFriendApplication>();
		foreach (int key in MyFriendApplyList.Keys)
		{
			LocalFriendApplication localFriendApplication = new LocalFriendApplication();
			localFriendApplication.Fresh = MyFriendApplyList[key].Fresh;
			localFriendApplication.CreatedTime = MyFriendApplyList[key].ApplyCreatedTime;
			dictionary[key] = localFriendApplication;
		}
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.LocalFriendApplication, dictionary);
	}

	public int GetFriendListCount()
	{
		return MyFriends.Count;
	}

	public List<int> GetFriendSortedListIds()
	{
		List<int> list = new List<int>();
		foreach (FriendData value in MyFriends.Values)
		{
			if (value.CanShowInFriendList())
			{
				list.Add(value.PlayerId);
			}
		}
		return FriendController.Instance.GetSortedFriendListByRules(list, FriendController.Instance.FriendListSortHook);
	}

	public List<int> GetFriendApplyListIds()
	{
		List<int> list = new List<int>();
		foreach (FriendApplyData value in MyFriendApplyList.Values)
		{
			if (value.ApplyPlayerData != null && value.ApplyPlayerData.CanShowInFriendList())
			{
				list.Add(value.ApplyPlayerData.PlayerId);
			}
		}
		return FriendController.Instance.GetSortedBlackOrApplyList(list);
	}

	public List<int> GetRecentlyTeamIds()
	{
		List<int> list = new List<int>();
		foreach (RecentlyTeamData value in RecentlyTeamList.Values)
		{
			if (value.PlayerData != null && value.PlayerData.CanShowInFriendList())
			{
				list.Add(value.PlayerData.PlayerId);
			}
		}
		list.Sort((int a, int b) =>
		{
			RecentlyTeamData? recentlyTeamData = GetRecentlyTeamData(a);
			RecentlyTeamData recentlyTeamData2 = GetRecentlyTeamData(b);
			return recentlyTeamData.TeamTime.CompareTo(recentlyTeamData2.TeamTime);
		});
		return list;
	}

	public bool HasNewFriendApplication()
	{
		return FreshFriendApplicationIds.Count > 0;
	}

	public List<int> GetFriendSearchResultListIds()
	{
		List<int> list = new List<int>();
		foreach (FriendData value in FriendSearchResults.Values)
		{
			list.Add(value.PlayerId);
		}
		list.Sort((int a, int b) =>
		{
			FriendData? friendById = GetFriendById(a);
			FriendData friendById2 = GetFriendById(b);
			return friendById.PlayerId - friendById2.PlayerId;
		});
		return list;
	}

	public List<int> GetBlackListIds()
	{
		List<int> list = new List<int>();
		foreach (int key in MyBlackList.Keys)
		{
			list.Add(key);
		}
		return FriendController.Instance.GetSortedBlackOrApplyList(list);
	}

	public FriendData? GetFriendById(int friendId)
	{
		if (friendId != 0)
		{
			if (!MyFriends.ContainsKey(friendId))
			{
				return null;
			}
			return MyFriends[friendId];
		}
		Log.Instance.Error((ELogModule)150, (ELogAuthor)28, "获取选中玩家时id不存在", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	public FriendData? GetFriendDataInApplicationById(int playerId)
	{
		if (MyFriendApplyList.ContainsKey(playerId))
		{
			return MyFriendApplyList[playerId].ApplyPlayerData;
		}
		return null;
	}

	public FriendBlackListData? GetBlockedPlayerById(int playerId)
	{
		if (!MyBlackList.ContainsKey(playerId))
		{
			return null;
		}
		return MyBlackList[playerId];
	}

	public FriendData? GetFriendSearchResultById(int playerId)
	{
		if (!FriendSearchResults.ContainsKey(playerId))
		{
			return null;
		}
		return FriendSearchResults[playerId];
	}

	public void AddFriend(FriendData friend)
	{
		MyFriends.TryAdd(friend.PlayerId, friend);
	}

	public bool HasFriend(int id)
	{
		return MyFriends.ContainsKey(id);
	}

	public void DeleteFriend(int id)
	{
		if (MyFriends.ContainsKey(id))
		{
			MyFriends.Remove(id);
			EventSystem.Instance.Emit(EEventName.OnRemoveFriend, id);
		}
		EventSystem.Instance.Emit(EEventName.UpdateFriendViewShow);
	}

	public bool IsMyFriend(int id)
	{
		return MyFriends.ContainsKey(id);
	}

	public void AddFriendApplication(FriendApplyData friendApply)
	{
		MyFriendApplyList[friendApply.ApplyPlayerData.PlayerId] = friendApply;
		if (friendApply.ApplyPlayerData.CanShowInFriendList())
		{
			FreshFriendApplicationIds.Add(friendApply.ApplyPlayerData.PlayerId);
		}
	}

	public bool HasFriendApplication(int id)
	{
		return MyFriendApplyList.ContainsKey(id);
	}

	public void DeleteFriendApplication(int id)
	{
		if (MyFriendApplyList.ContainsKey(id))
		{
			MyFriendApplyList.Remove(id);
			if (FreshFriendApplicationIds.Contains(id))
			{
				FreshFriendApplicationIds.Remove(id);
			}
		}
		EventSystem.Instance.Emit(EEventName.UpdateFriendViewShow);
	}

	public void MarkDirtyNewApplications()
	{
		foreach (FriendApplyData value in MyFriendApplyList.Values)
		{
			value.Fresh = false;
			FreshFriendApplicationIds.Remove(value.ApplyPlayerData.PlayerId);
		}
	}

	public void AddFriendSearchResults(FriendData playerResult)
	{
		FriendSearchResults[playerResult.PlayerId] = playerResult;
	}

	public void ClearFriendSearchResults()
	{
		FriendSearchResults.Clear();
	}

	public void AddToBlackList(FriendBlackListData playerInfo)
	{
		MyBlackList[playerInfo.GetBlockedPlayerData.PlayerId] = playerInfo;
	}

	public bool HasBlockedPlayer(int id)
	{
		return MyBlackList.ContainsKey(id);
	}

	public void DeleteBlockedPlayer(int playerId)
	{
		MyBlackList.Remove(playerId);
	}

	public FriendData? GetSelectedPlayerOrItemInstance(int? id = null, EUiViewName? sourceView = null)
	{
		int? num = id ?? CurrentSelectedPlayerId;
		EUiViewName? eUiViewName = sourceView ?? ShowingView;
		if (!eUiViewName.HasValue)
		{
			return null;
		}
		if (eUiViewName == EUiViewName.FriendView)
		{
			if (FilterState == EFriendFilter.FriendList)
			{
				return GetFriendById(num.Value);
			}
			if (FilterState == EFriendFilter.FriendRequest)
			{
				return GetFriendDataInApplicationById(num.Value);
			}
			if (FilterState == EFriendFilter.RecentMultiple)
			{
				return GetRecentlyTeamData(num.Value).PlayerData;
			}
			Log.Instance.Error((ELogModule)150, (ELogAuthor)28, "所属页签错误！", new ReadOnlySpan<(string, object)>(("页签filter", (object)FilterState)));
			return null;
		}
		if (eUiViewName == EUiViewName.FriendSearchView)
		{
			if (IsMyFriend(num.Value))
			{
				return GetFriendById(num.Value);
			}
			return GetFriendSearchResultById(num.Value);
		}
		if (eUiViewName == EUiViewName.FriendBlackListView)
		{
			return GetBlockedPlayerById(num.Value).GetBlockedPlayerData;
		}
		if (eUiViewName == EUiViewName.OnlineWorldHallView)
		{
			return GetFriendById(num.Value);
		}
		Log.Instance.Error((ELogModule)150, (ELogAuthor)28, "当前展示View错误！", new ReadOnlySpan<(string, object)>(("view名", (object)eUiViewName)));
		return null;
	}

	public void ResetShowingView()
	{
		ShowingView = EUiViewName.FriendView;
	}

	public void ClearTestFriendData()
	{
		if (!TestDataLoaded)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int key in MyFriends.Keys)
		{
			if (MyFriends[key].Debug)
			{
				list.Add(key);
			}
		}
		foreach (int item in list)
		{
			MyFriends.Remove(item);
		}
		list.Clear();
		foreach (int key2 in MyFriendApplyList.Keys)
		{
			if (MyFriendApplyList[key2].ApplyPlayerData.Debug)
			{
				list.Add(key2);
			}
		}
		foreach (int item2 in list)
		{
			MyFriendApplyList.Remove(item2);
			if (FreshFriendApplicationIds.Contains(item2))
			{
				FreshFriendApplicationIds.Remove(item2);
			}
		}
		list.Clear();
		foreach (int key3 in MyBlackList.Keys)
		{
			if (MyBlackList[key3].GetBlockedPlayerData.Debug)
			{
				list.Add(key3);
			}
		}
		foreach (int item3 in list)
		{
			MyBlackList.Remove(item3);
		}
		list.Clear();
		foreach (int key4 in FriendSearchResults.Keys)
		{
			if (FriendSearchResults[key4].Debug)
			{
				list.Add(key4);
			}
		}
		foreach (int item4 in list)
		{
			FriendSearchResults.Remove(item4);
		}
		TestDataLoaded = false;
	}

	public bool CurrentApplyFriendListHasPlayer(int playerId)
	{
		return CurrentApplyFriendList.Contains(playerId);
	}

	public void AddPlayerToApplyFriendList(int playerId)
	{
		if (!CurrentApplyFriendList.Contains(playerId))
		{
			CurrentApplyFriendList.Add(playerId);
		}
	}

	public void ClearApplyFriendList()
	{
		CurrentApplyFriendList.Clear();
	}

	public bool CurrentApproveFriendListHasPlayer(int playerId)
	{
		return CurrentApproveFriendList.Contains(playerId);
	}

	public void AddPlayerToApproveFriendList(int playerId)
	{
		if (!CurrentApproveFriendList.Contains(playerId))
		{
			CurrentApproveFriendList.Add(playerId);
		}
	}

	public void ClearApproveFriendList()
	{
		CurrentApproveFriendList.Clear();
	}

	public bool CurrentRefuseFriendListHasPlayer(int playerId)
	{
		return CurrentRefuseFriendList.Contains(playerId);
	}

	public void AddPlayerToRefuseFriendList(int playerId)
	{
		if (!CurrentRefuseFriendList.Contains(playerId))
		{
			CurrentRefuseFriendList.Add(playerId);
		}
	}

	public static (string, int) GetOfflineStrAndGap(long offlineTimeStamp)
	{
		int num = TimeUtil.Instance.CalculateDayTimeStampGapBetweenNow(offlineTimeStamp, isFuture: false);
		string item = "FriendOfflineToday";
		if (num <= 1)
		{
			item = "FriendOfflineToday";
		}
		else if (num > 1 && num <= 30)
		{
			item = "FriendOfflineSomeDay";
		}
		else if (num > 30)
		{
			item = "FriendOfflineOverMonth";
		}
		return (item, num);
	}

	[AsyncStateMachine(typeof(_003CInitRecentlyTeamDataByResponse_003Ed__56))]
	public UniTask InitRecentlyTeamDataByResponse(RecentlyTeamInfo[] responseInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRecentlyTeamDataByResponse_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.responseInfo = responseInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRecentlyTeamDataByResponse_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public RecentlyTeamData? GetRecentlyTeamData(int playerId)
	{
		if (!RecentlyTeamList.ContainsKey(playerId))
		{
			return null;
		}
		return RecentlyTeamList[playerId];
	}

	public void ClearRefuseFriendList()
	{
		CurrentRefuseFriendList.Clear();
	}

	public List<FriendApplyData> GetApplyViewDataList(List<int>? playerIdFilterList = null)
	{
		List<FriendApplyData> list = new List<FriendApplyData>();
		if (playerIdFilterList != null)
		{
			foreach (int playerIdFilter in playerIdFilterList)
			{
				if (MyFriendApplyList.ContainsKey(playerIdFilter))
				{
					list.Add(MyFriendApplyList[playerIdFilter]);
				}
			}
		}
		else
		{
			foreach (FriendApplyData value in MyFriendApplyList.Values)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public void SetCurrentOperationPlayerId(int playerId)
	{
		CurrentOperationPlayerId = playerId;
	}

	public int? GetCurrentOperationPlayerId()
	{
		return CurrentOperationPlayerId;
	}

	public static FriendModel GetOrCreateInstance()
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
		_Instance = new FriendModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FriendModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
