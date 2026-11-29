using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Activity.ActivityContent.Spring25;

[Model(0)]
public class Spring25Model : ModelBase
{
	private Spring25ConfigContext ConfigContext;

	private Spring25ProtocolContext ProtocolContext;

	private Spring25UiContext UiContext;

	private static Spring25Model? _Instance;

	public ActivityBaseData ActivityData => ProtocolContext;

	public int CurrentActivityId => ProtocolContext.Id;

	public bool IsLetterListViewAvailable => ProtocolContext.InvitedCount > 0;

	public bool IsInviteAvailableExternal => ProtocolContext.IsInviteAvailable;

	public bool IsAllInvited => ConfigContext.SignCount == ProtocolContext.InvitedCount;

	public int HelpId => ProtocolContext.GetHelpId();

	public bool IsSkinRewarded => ProtocolContext.IsSkinRewarded;

	public bool NeedOpenEnvelopeView => UiContext.CurrentSignId.HasValue;

	public bool HasNewLetter
	{
		get
		{
			Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.Spring25FirstLetterClick);
			if (player == null)
			{
				return false;
			}
			foreach (KeyValuePair<int, bool> item in player)
			{
				item.Deconstruct(out var _, out var value);
				if (!value)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool HasAnyRewardExternal => ProtocolContext.HasAnyReward;

	public bool HasRedDot
	{
		get
		{
			if (!HasAnyRewardExternal)
			{
				return IsInviteAvailableExternal;
			}
			return true;
		}
	}

	public ESpring25InfoBottomState BottomStateInInfoView
	{
		get
		{
			if (IsSkinRewarded)
			{
				return ESpring25InfoBottomState.SkinRewarded;
			}
			if (ConfigContext.TaskCount == ProtocolContext.FinishTaskCount)
			{
				if (!LocalStorage.GetPlayer<bool?>(ELocalStoragePlayerKey.Spring25FirstTimeTaskAllDone).HasValue)
				{
					return ESpring25InfoBottomState.QuestAllDoneFirstTime;
				}
				return ESpring25InfoBottomState.QuestAllDoneButNotFirst;
			}
			return ESpring25InfoBottomState.QuestNotAllDone;
		}
	}

	public string SharePhotoPath
	{
		get
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ConfigSettleRewardByActivityId.GetConfig(CurrentActivityId, true);
			object obj;
			SettleReward valueOrDefault;
			if (PlayerInfoModel.Instance.GetPlayerGender() != EPlayerGender.Male)
			{
				if (!config.HasValue)
				{
					obj = null;
				}
				else
				{
					valueOrDefault = config.GetValueOrDefault();
					obj = valueOrDefault.FemalePhotoPath;
				}
			}
			else if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.MalePhotoPath;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			return (string)obj;
		}
	}

	public bool NeedStartDialog
	{
		get
		{
			if (LocalStorage.GetPlayer(ELocalStoragePlayerKey.Spring25FirstEnter, defaultValue: true))
			{
				return ProtocolContext.InvitedCount == 0;
			}
			return false;
		}
	}

	public static Spring25Model Instance => _Instance;

	protected override bool OnInit()
	{
		ConfigContext = new Spring25ConfigContext(this);
		ProtocolContext = new Spring25ProtocolContext(this);
		UiContext = new Spring25UiContext(this);
		return true;
	}

	protected override bool OnClear()
	{
		ConfigContext.Dispose();
		ProtocolContext.Dispose();
		UiContext.Dispose();
		return true;
	}

	public bool IsLetterNewBySignId(int id)
	{
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.Spring25FirstLetterClick);
		if (player == null)
		{
			return false;
		}
		if (player.TryGetValue(id, out var value))
		{
			return !value;
		}
		return false;
	}

	public void SetLetterClickedBySignId(int id, bool value)
	{
		Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.Spring25FirstLetterClick) ?? new Dictionary<int, bool>();
		dictionary[id] = value;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.Spring25FirstLetterClick, dictionary);
	}

	public void SyncSpringSignDrawRoleResponse(SpringSignDrawRoleResponse response)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		int drawId = response.DrawId;
		UiContext.CurrentSignId = drawId;
		ProtocolContext.InvitedRoleSet.Add(drawId);
		ProtocolContext.CanInvite = false;
		foreach (var (id, val2) in ProtocolContext.TaskCache)
		{
			int taskThresholdByTaskId = ConfigContext.GetTaskThresholdByTaskId(id);
			if ((int)val2.Status == 0 && ProtocolContext.InvitedCount >= taskThresholdByTaskId)
			{
				val2.Status = (ActivityTaskState)1;
			}
		}
		SetLetterClickedBySignId(drawId, value: false);
	}

	public void SyncSpringSignDrawRewardResponse(int id)
	{
		ProtocolContext.SyncTaskStateByTaskId(id);
	}

	public void SyncSpringSignSkinRewardResponse()
	{
		ProtocolContext.SyncSkinReward();
	}

	public void ResetCurrentSignId()
	{
		UiContext.CurrentSignId = null;
	}

	public void TrySetCurrentLetterSignId(int id)
	{
		if (id != UiContext.CurrentLetterSignId)
		{
			UiContext.CurrentLetterSignId = id;
		}
	}

	public void InitLetterSignIdForLetterListView()
	{
		int? num = null;
		foreach (int item in ProtocolContext.InvitedRoleSet)
		{
			if (!num.HasValue || num > item)
			{
				num = item;
			}
		}
		UiContext.CurrentLetterSignId = num;
	}

	public Spring25ActivitySubViewData BuildActivitySubViewData()
	{
		return new Spring25ActivitySubViewData
		{
			ProgressTextId = "Springsystem_1",
			RewardTextId = "Springsystem_2",
			ButtonTextId = "Springsystem_3",
			Current = ProtocolContext.InvitedCount.ToString(),
			TotalTextId = "Springsystem_5",
			TotalTextArg = ConfigContext.TaskCount.ToString(),
			IsMale = (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male),
			NeedStartDialog = NeedStartDialog
		};
	}

	public Spring25MainViewData BuildMainViewData(bool isOnlyRefresh = false)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<ESpring25RoleType, bool> dictionary = new Dictionary<ESpring25RoleType, bool>();
		ESpring25RoleType value = (ESpring25RoleType)0;
		foreach (KeyValuePair<int, SpringSign> item in ConfigContext.SignCfgMap)
		{
			item.Deconstruct(out var key, out var _);
			int num = key;
			ESpring25RoleType? resourceTypeBySignId = ConfigContext.GetResourceTypeBySignId(num);
			if (resourceTypeBySignId.HasValue)
			{
				dictionary[resourceTypeBySignId.Value] = ProtocolContext.IsRoleInvitedById(num);
				int? currentSignId = UiContext.CurrentSignId;
				key = num;
				if (currentSignId == key && !isOnlyRefresh)
				{
					value = resourceTypeBySignId.Value;
				}
			}
		}
		Spring25MainViewData spring25MainViewData = new Spring25MainViewData();
		ref Nullable localConfig = ref ProtocolContext.LocalConfig;
		object obj;
		if (!localConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			Activity valueOrDefault = localConfig.GetValueOrDefault();
			obj = valueOrDefault.Title;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		spring25MainViewData.TitleTextId = (string)obj;
		spring25MainViewData.InviteRemainCount = ProtocolContext.SignCountRemain.ToString();
		spring25MainViewData.CharacterInvitedMap = dictionary;
		spring25MainViewData.NewRoleType = value;
		return spring25MainViewData;
	}

	public Spring25DialogueViewData BuildDialogueViewData()
	{
		int? currentSignId = UiContext.CurrentSignId;
		if (!currentSignId.HasValue)
		{
			return null;
		}
		Spring25DialogueSpineData[] array = BuildSpineDataBySignId(currentSignId.Value);
		List<Spring25DialogueChatData> chatDataList = BuildChatDataListInDialogViewBySignId(currentSignId.Value);
		return new Spring25DialogueViewData
		{
			IsOpening = false,
			LeftSpineData = array[0],
			RightSpineData = array[1],
			ChatDataList = chatDataList
		};
	}

	public Spring25DialogueViewData BuildStartDialogueViewData()
	{
		Spring25DialogueSpineData[] array = BuildStartSpineData();
		List<Spring25DialogueChatData> chatDataList = BuildStartChatDataListInDialogView();
		return new Spring25DialogueViewData
		{
			IsOpening = true,
			LeftSpineData = array[0],
			RightSpineData = array[1],
			ChatDataList = chatDataList
		};
	}

	public Spring25InfoViewData BuildInfoViewData()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		int invitedCount = ProtocolContext.InvitedCount;
		int taskCount = ConfigContext.TaskCount;
		Spring25InfoViewData spring25InfoViewData = new Spring25InfoViewData();
		ref Nullable localConfig = ref ProtocolContext.LocalConfig;
		object obj;
		if (!localConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			Activity valueOrDefault = localConfig.GetValueOrDefault();
			obj = valueOrDefault.Title;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		spring25InfoViewData.TitleTextId = (string)obj;
		spring25InfoViewData.CurrentNum = invitedCount.ToString();
		spring25InfoViewData.TotalNumTextId = "Springsystem_5";
		spring25InfoViewData.TotalNumTextArg = taskCount.ToString();
		spring25InfoViewData.BottomState = BottomStateInInfoView;
		spring25InfoViewData.ContentList = BuildContentListInInfoView();
		spring25InfoViewData.ProgressList = BuildProgressListInInfoView();
		return spring25InfoViewData;
	}

	public Spring25LetterListViewData BuildLetterListViewData()
	{
		string infoTextId = null;
		string titleTextId = null;
		int? currentLetterSignId = UiContext.CurrentLetterSignId;
		if (currentLetterSignId.HasValue)
		{
			infoTextId = ConfigContext.GetLetterContentTextIdBySignId(currentLetterSignId.Value);
			titleTextId = ConfigContext.GetLetterTitleTextIdBySignId(currentLetterSignId.Value);
		}
		return new Spring25LetterListViewData
		{
			TabDataList = BuildTabDataListInLetterListView(),
			InfoTextId = infoTextId,
			TitleTextId = titleTextId
		};
	}

	public Spring25EnvelopeViewData BuildEnvelopeViewData()
	{
		int? currentSignId = UiContext.CurrentSignId;
		string titleTextId = (currentSignId.HasValue ? ConfigContext.GetLetterTitleTextIdBySignId(currentSignId.Value) : null);
		string infoTextId = (currentSignId.HasValue ? ConfigContext.GetLetterContentTextIdBySignId(currentSignId.Value) : null);
		return new Spring25EnvelopeViewData
		{
			TitleTextId = titleTextId,
			InfoTextId = infoTextId
		};
	}

	private List<Spring25InfoContentData> BuildContentListInInfoView()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Invalid comparison between Unknown and I4
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		List<Spring25InfoContentData> list = new List<Spring25InfoContentData>();
		foreach (KeyValuePair<int, SpringReward> item2 in ConfigContext.TaskCfgMap)
		{
			item2.Deconstruct(out var key, out var value);
			SpringReward val = value;
			int id = val.Id;
			ActivityTaskState taskStateByTaskId = ProtocolContext.GetTaskStateByTaskId(id);
			Spring25InfoContentData spring25InfoContentData = new Spring25InfoContentData
			{
				TaskId = id,
				State = taskStateByTaskId,
				ItemList = ProtocolContext.GetTaskRewardPreviewByTaskId(id),
				NameTextId = (ConfigContext.GetTaskNameTextIdByTaskId(id) ?? string.Empty),
				SubtitleTextId = "Text_ItemRecycleChosen_text"
			};
			key = 2;
			List<string> list2 = new List<string>(key);
			CollectionsMarshal.SetCount(list2, key);
			Span<string> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = (((int)taskStateByTaskId < 1) ? "0" : "1");
			num++;
			span[num] = "1";
			spring25InfoContentData.SubtitleTextArgs = list2;
			spring25InfoContentData.IsDone = (int)taskStateByTaskId == 2;
			spring25InfoContentData.CanReward = (int)taskStateByTaskId == 1;
			spring25InfoContentData.RightTextId = (((int)taskStateByTaskId == 0) ? "Text_NotFinished_Text" : null);
			Spring25InfoContentData item = spring25InfoContentData;
			list.Add(item);
		}
		list.Sort((Spring25InfoContentData a, Spring25InfoContentData b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Invalid comparison between Unknown and I4
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Invalid comparison between Unknown and I4
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			if (a.State == b.State)
			{
				return a.TaskId.CompareTo(b.TaskId);
			}
			if ((int)a.State == 1)
			{
				return -1;
			}
			if ((int)b.State == 1)
			{
				return 1;
			}
			return ((int)a.State != 0) ? 1 : (-1);
		});
		return list;
	}

	private List<Spring25InfoProgressData> BuildProgressListInInfoView()
	{
		List<Spring25InfoProgressData> list = new List<Spring25InfoProgressData>();
		int num = -1;
		for (int i = 0; i < ConfigContext.TaskCount; i++)
		{
			bool flag = i < ProtocolContext.InvitedCount;
			if (flag)
			{
				num = i;
			}
			list.Add(new Spring25InfoProgressData
			{
				IsLight = flag,
				IsBlink = false
			});
		}
		if (num != -1 && LocalStorage.GetPlayer(ELocalStoragePlayerKey.Spring25FirstDoneTaskIndex, -1) < num)
		{
			Spring25InfoProgressData spring25InfoProgressData = list[num];
			spring25InfoProgressData.IsBlink = true;
			list[num] = spring25InfoProgressData;
		}
		return list;
	}

	private List<Spring25LetterListTabData> BuildTabDataListInLetterListView()
	{
		List<int> list = new List<int>(ProtocolContext.InvitedRoleSet);
		list.Sort();
		List<Spring25LetterListTabData> list2 = new List<Spring25LetterListTabData>();
		foreach (int item in list)
		{
			list2.Add(new Spring25LetterListTabData
			{
				SignId = item,
				IsChosen = (item == UiContext.CurrentLetterSignId),
				IsNew = IsLetterNewBySignId(item),
				TexturePath = ConfigContext.GetLetterIconBySignId(item),
				DescriptionTextId = ConfigContext.GetLetterTabTextIdBySignId(item)
			});
		}
		return list2;
	}

	private List<Spring25DialogueChatData> BuildChatDataListInDialogViewByChatCfg(Nullable chatCfg)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		List<Spring25DialogueChatData> list = new List<Spring25DialogueChatData>();
		if (!chatCfg.HasValue)
		{
			return list;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			SpringChat value = chatCfg.Value;
			if (num2 >= value.ContentListLength)
			{
				break;
			}
			Spring25DialogueChatData spring25DialogueChatData = new Spring25DialogueChatData();
			value = chatCfg.Value;
			spring25DialogueChatData.ContentTextId = value.ContentList(num);
			value = chatCfg.Value;
			spring25DialogueChatData.Position = (ESpring25DialogType)value.PosList(num);
			value = chatCfg.Value;
			spring25DialogueChatData.SpineAnimName = value.AnimNameList(num);
			list.Add(spring25DialogueChatData);
			num++;
		}
		return list;
	}

	private Spring25DialogueSpineData[] BuildSpineDataByChatCfg(Nullable chatCfg)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		Spring25DialogueSpineData[] array = new Spring25DialogueSpineData[2];
		Spring25DialogueSpineData spring25DialogueSpineData = new Spring25DialogueSpineData();
		object atlasPath;
		SpringChat valueOrDefault;
		if (!chatCfg.HasValue)
		{
			atlasPath = null;
		}
		else
		{
			valueOrDefault = chatCfg.GetValueOrDefault();
			atlasPath = valueOrDefault.LeftSpineAtlas;
		}
		spring25DialogueSpineData.AtlasPath = (string?)atlasPath;
		object skeletonDataPath;
		if (!chatCfg.HasValue)
		{
			skeletonDataPath = null;
		}
		else
		{
			valueOrDefault = chatCfg.GetValueOrDefault();
			skeletonDataPath = valueOrDefault.LeftSpineSkeletonData;
		}
		spring25DialogueSpineData.SkeletonDataPath = (string?)skeletonDataPath;
		array[0] = spring25DialogueSpineData;
		Spring25DialogueSpineData spring25DialogueSpineData2 = new Spring25DialogueSpineData();
		object atlasPath2;
		if (!chatCfg.HasValue)
		{
			atlasPath2 = null;
		}
		else
		{
			valueOrDefault = chatCfg.GetValueOrDefault();
			atlasPath2 = valueOrDefault.RightSpineAtlas;
		}
		spring25DialogueSpineData2.AtlasPath = (string?)atlasPath2;
		object skeletonDataPath2;
		if (!chatCfg.HasValue)
		{
			skeletonDataPath2 = null;
		}
		else
		{
			valueOrDefault = chatCfg.GetValueOrDefault();
			skeletonDataPath2 = valueOrDefault.RightSpineSkeletonData;
		}
		spring25DialogueSpineData2.SkeletonDataPath = (string?)skeletonDataPath2;
		array[1] = spring25DialogueSpineData2;
		return array;
	}

	private List<Spring25DialogueChatData> BuildChatDataListInDialogViewBySignId(int id)
	{
		Nullable chatConfigBySignId = ConfigContext.GetChatConfigBySignId(id, PlayerInfoModel.Instance.GetPlayerGender());
		return BuildChatDataListInDialogViewByChatCfg(chatConfigBySignId);
	}

	private List<Spring25DialogueChatData> BuildStartChatDataListInDialogView()
	{
		Nullable chatCfg = ConfigContext.StartChatCfgByGender(PlayerInfoModel.Instance.GetPlayerGender());
		return BuildChatDataListInDialogViewByChatCfg(chatCfg);
	}

	private Spring25DialogueSpineData[] BuildSpineDataBySignId(int id)
	{
		Nullable chatConfigBySignId = ConfigContext.GetChatConfigBySignId(id, PlayerInfoModel.Instance.GetPlayerGender());
		return BuildSpineDataByChatCfg(chatConfigBySignId);
	}

	private Spring25DialogueSpineData[] BuildStartSpineData()
	{
		Nullable chatCfg = ConfigContext.StartChatCfgByGender(PlayerInfoModel.Instance.GetPlayerGender());
		return BuildSpineDataByChatCfg(chatCfg);
	}

	public static Spring25Model GetOrCreateInstance()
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
		_Instance = new Spring25Model();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static Spring25Model()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
