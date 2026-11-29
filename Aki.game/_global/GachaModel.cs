using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Launcher.BaseConfig;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Model(0)]
public class GachaModel : ModelBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass53_0
	{
		public GachaModel _003C_003E4__this;

		public CustomPromise<bool> loadPromise;

		public CustomPromise<bool> loadWeaponPromise;

		internal void _003CPreloadGachaSequenceOne_003Eb__0(ULevelSequence? sequence, string path)
		{
			_003C_003E4__this.SequenceCache[path] = sequence;
			UKuroSequenceRuntimeFunctionLibrary.HandleSeqTexStreaming(sequence, true, true);
			loadPromise.SetResult(true);
		}

		internal void _003CPreloadGachaSequenceOne_003Eb__1(EUiRoleLoadResult result, Dictionary<string, UObject>? resultMap)
		{
			loadWeaponPromise.SetResult(true);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadGachaSequence_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int[] itemIds;

		public GachaModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaModel gachaModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					int[] array = itemIds;
					foreach (int itemId in array)
					{
						list.Add(gachaModel.PreloadGachaSequenceOne(itemId));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadGachaSequence_003Ed__51>(ref val2, ref this);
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
	private struct _003CPreloadGachaSequenceOne_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaModel _003C_003E4__this;

		public int itemId;

		private _003C_003Ec__DisplayClass53_0 _003C_003E8__1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaModel gachaModel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01c8;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass53_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.loadPromise = new CustomPromise<bool>();
					string gachaSequencePath = gachaModel.GetGachaSequencePath(itemId);
					int item = ResourceSystem.Instance.LoadAsync<ULevelSequence>(gachaSequencePath, (Action<ULevelSequence, string>)((ULevelSequence? sequence, string path) =>
					{
						_003C_003E8__1._003C_003E4__this.SequenceCache[path] = sequence;
						UKuroSequenceRuntimeFunctionLibrary.HandleSeqTexStreaming(sequence, true, true);
						_003C_003E8__1.loadPromise.SetResult(true);
					}), (EResourceLoadPriority)100, "js_undefined");
					gachaModel.LoadHandlers.Add(item);
					val = _003C_003E8__1.loadPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadGachaSequenceOne_003Ed__53>(ref val, ref this);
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
				InventoryDefine.EItemDataType itemIdType = GachaConfig.Instance.GetItemIdType(itemId);
				_003C_003E8__1.loadWeaponPromise = new CustomPromise<bool>();
				int num2 = 0;
				if (itemIdType != InventoryDefine.EItemDataType.CommonItem && itemIdType == InventoryDefine.EItemDataType.WeaponItem)
				{
					List<string> weaponResourcesPath = UiModelResourcesManager.Instance.GetWeaponResourcesPath(itemId);
					num2 = UiModelResourcesManager.Instance.LoadUiModelResources(weaponResourcesPath, (EUiRoleLoadResult result, Dictionary<string, UObject>? resultMap) =>
					{
						_003C_003E8__1.loadWeaponPromise.SetResult(true);
					}, (EResourceLoadPriority)100);
					gachaModel.UiModelLoadHandlers.Add(num2);
					val = _003C_003E8__1.loadWeaponPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadGachaSequenceOne_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_01c8;
				}
				goto end_IL_000e;
				IL_01c8:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	public bool IsCacheShowNewNotify;

	private ProtoGachaInfo[]? GachaInfoArrayInternal;

	private int TodayResultCountInternal;

	private GachaResult[]? CurGachaResultInternal;

	private int[]? GachaPoolOpenRecord;

	private HashSet<int>? GachaPoolSet;

	private bool CanCloseViewInternal = true;

	private string RecordIdInternal = "";

	private ICommonShowRoleInfo[]? CachedGachaInfo;

	private readonly List<int> LoadHandlers = new List<int>();

	private readonly Dictionary<string, ULevelSequence> SequenceCache = new Dictionary<string, ULevelSequence>();

	private readonly List<int> UiModelLoadHandlers = new List<int>();

	private const int WEAPON_DEFAULT_SEQID = 3;

	private int CurGachaPoolId;

	private static GachaModel? _Instance;

	public string RecordId
	{
		get
		{
			return RecordIdInternal;
		}
		set
		{
			RecordIdInternal = value;
		}
	}

	public bool CanCloseView
	{
		get
		{
			return CanCloseViewInternal;
		}
		set
		{
			CanCloseViewInternal = value;
		}
	}

	public int TodayResultCount
	{
		get
		{
			return TodayResultCountInternal;
		}
		set
		{
			TodayResultCountInternal = value;
		}
	}

	public ProtoGachaInfo[]? GachaInfoArray => GachaInfoArrayInternal;

	public GachaResult[]? CurGachaResult
	{
		get
		{
			return CurGachaResultInternal;
		}
		set
		{
			SetCurGachaResult(value);
		}
	}

	public static GachaModel Instance => _Instance;

	public bool IsLimit(ProtoGachaInfo gachaInfo)
	{
		if (gachaInfo.BeginTime == 0.0)
		{
			return gachaInfo.EndTime != 0.0;
		}
		return true;
	}

	public bool IsValid(ProtoGachaInfo gachaInfo)
	{
		if (!IsLimit(gachaInfo))
		{
			return true;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime >= gachaInfo.BeginTime)
		{
			if (!(serverTime < gachaInfo.EndTime))
			{
				return gachaInfo.EndTime == 0.0;
			}
			return true;
		}
		return false;
	}

	public ICommonShowRoleInfo? GetCachedGachaInfo()
	{
		if (CachedGachaInfo != null && CachedGachaInfo.Length != 0)
		{
			ICommonShowRoleInfo result = CachedGachaInfo[0];
			ICommonShowRoleInfo[] array = new ICommonShowRoleInfo[CachedGachaInfo.Length - 1];
			for (int i = 1; i < CachedGachaInfo.Length; i++)
			{
				array[i - 1] = CachedGachaInfo[i];
			}
			CachedGachaInfo = array;
			return result;
		}
		return null;
	}

	public void CacheGachaInfo(ICommonShowRoleInfo info)
	{
		if (CachedGachaInfo == null)
		{
			CachedGachaInfo = new ICommonShowRoleInfo[1] { info };
			return;
		}
		ICommonShowRoleInfo[] array = new ICommonShowRoleInfo[CachedGachaInfo.Length + 1];
		for (int i = 0; i < CachedGachaInfo.Length; i++)
		{
			array[i] = CachedGachaInfo[i];
		}
		array[CachedGachaInfo.Length] = info;
		CachedGachaInfo = array;
	}

	public void SetCurGachaResult(GachaResult[]? result)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		CurGachaResultInternal = result;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (CurGachaResultInternal == null)
		{
			return;
		}
		GachaResult[] curGachaResultInternal = CurGachaResultInternal;
		foreach (GachaResult obj in curGachaResultInternal)
		{
			int? num;
			if (obj == null)
			{
				num = null;
			}
			else
			{
				GachaReward? proto_GachaReward = obj.Proto_GachaReward;
				num = ((proto_GachaReward != null) ? new int?(proto_GachaReward.ItemId) : ((int?)null));
			}
			int? num2 = num;
			int? num3;
			if (obj == null)
			{
				num3 = null;
			}
			else
			{
				GachaReward? proto_GachaReward2 = obj.Proto_GachaReward;
				num3 = ((proto_GachaReward2 != null) ? new int?(proto_GachaReward2.ItemCount) : ((int?)null));
			}
			int? num4 = num3;
			if (num2.HasValue && num4.HasValue)
			{
				dictionary[num2.Value] = (dictionary.ContainsKey(num2.Value) ? dictionary[num2.Value] : 0) + num4.Value;
			}
		}
		curGachaResultInternal = CurGachaResultInternal;
		foreach (GachaResult gachaResult in curGachaResultInternal)
		{
			int? num5;
			if (gachaResult == null)
			{
				num5 = null;
			}
			else
			{
				GachaReward? proto_GachaReward3 = gachaResult.Proto_GachaReward;
				num5 = ((proto_GachaReward3 != null) ? new int?(proto_GachaReward3.ItemId) : ((int?)null));
			}
			int? num6 = num5;
			if (!num6.HasValue)
			{
				continue;
			}
			Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(num6.Value);
			if (roleInfoById.HasValue)
			{
				GachaController instance = GachaController.Instance;
				RoleInfo value = roleInfoById.Value;
				gachaResult.IsNew = instance.IsNewRole(value.Id);
				continue;
			}
			int[] array = LocalStorage.GetPlayer<int[]>(ELocalStoragePlayerKey.GachaWeaponRecord) ?? new int[0];
			bool flag = false;
			int[] array2 = array;
			for (int j = 0; j < array2.Length; j++)
			{
				if (array2[j] == num6.Value)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				gachaResult.IsNew = true;
				int[] array3 = new int[array.Length + 1];
				for (int k = 0; k < array.Length; k++)
				{
					array3[k] = array[k];
				}
				array3[array.Length] = num6.Value;
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.GachaWeaponRecord, array3);
			}
			else
			{
				gachaResult.IsNew = false;
			}
		}
	}

	public ProtoGachaInfo? GetGachaInfoByResourceId(string resourceId)
	{
		if (GachaInfoArrayInternal != null)
		{
			ProtoGachaInfo[] gachaInfoArrayInternal = GachaInfoArrayInternal;
			foreach (ProtoGachaInfo protoGachaInfo in gachaInfoArrayInternal)
			{
				if (protoGachaInfo.ResourcesId == resourceId)
				{
					return protoGachaInfo;
				}
			}
		}
		return null;
	}

	public bool IsAllDiscountUsedUp(ProtoGachaInfo info)
	{
		if (info.GachaDiscountInfos.Length == 0)
		{
			return true;
		}
		GachaDiscountInfo[] gachaDiscountInfos = info.GachaDiscountInfos;
		foreach (GachaDiscountInfo val in gachaDiscountInfos)
		{
			if (val.UsedTimes < val.LimitTimes)
			{
				return false;
			}
		}
		return true;
	}

	public EffectiveGachaButtonInfo[] GetEffectiveGachaButtons(ProtoGachaInfo info)
	{
		List<EffectiveGachaButtonInfo> list = new List<EffectiveGachaButtonInfo>();
		bool flag = IsAllDiscountUsedUp(info);
		if (info.GachaConsumes == null)
		{
			return list.ToArray();
		}
		GachaConsume[] gachaConsumes = info.GachaConsumes;
		foreach (GachaConsume obj in gachaConsumes)
		{
			int times = obj.Times;
			int consume = obj.Consume;
			GachaDiscountInfo val = null;
			GachaDiscountInfo[] gachaDiscountInfos = info.GachaDiscountInfos;
			foreach (GachaDiscountInfo val2 in gachaDiscountInfos)
			{
				if (val2.Times == times)
				{
					val = val2;
					break;
				}
			}
			bool num = val != null && val.UsedTimes < val.LimitTimes;
			info.DiscountTagDetails.TryGetValue(times, out string value);
			if (num)
			{
				list.Add(EffectiveGachaButtonInfo.MakeDiscount(times, val.DiscountConsume, consume, value));
			}
			else if (!info.OnlyViewDiscount || flag)
			{
				list.Add(EffectiveGachaButtonInfo.MakePlain(times, consume, null));
			}
		}
		using (List<EffectiveGachaButtonInfo>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext() && !enumerator.Current.IsDiscount)
			{
			}
		}
		return list.ToArray();
	}

	public GachaTagInfo? GetSelectPoolButtonTag(ProtoGachaInfo info)
	{
		EffectiveGachaButtonInfo[] effectiveGachaButtons = GetEffectiveGachaButtons(info);
		EffectiveGachaButtonInfo effectiveGachaButtonInfo = null;
		EffectiveGachaButtonInfo effectiveGachaButtonInfo2 = null;
		EffectiveGachaButtonInfo[] array = effectiveGachaButtons;
		foreach (EffectiveGachaButtonInfo effectiveGachaButtonInfo3 in array)
		{
			if (effectiveGachaButtonInfo3.Times == 10)
			{
				effectiveGachaButtonInfo = effectiveGachaButtonInfo3;
			}
			else if (effectiveGachaButtonInfo3.Times == 1)
			{
				effectiveGachaButtonInfo2 = effectiveGachaButtonInfo3;
			}
		}
		GachaTagInfo? gachaTagInfo = effectiveGachaButtonInfo?.GetCustomTag();
		if (gachaTagInfo == null)
		{
			gachaTagInfo = effectiveGachaButtonInfo2?.GetCustomTag();
			if (gachaTagInfo == null)
			{
				gachaTagInfo = effectiveGachaButtonInfo?.GetDiscountTag();
				if (gachaTagInfo == null)
				{
					if (effectiveGachaButtonInfo2 == null)
					{
						return null;
					}
					gachaTagInfo = effectiveGachaButtonInfo2.GetDiscountTag();
				}
			}
		}
		return gachaTagInfo;
	}

	protected override bool OnInit()
	{
		CachedGachaInfo = new ICommonShowRoleInfo[0];
		return true;
	}

	protected override bool OnClear()
	{
		CanCloseView = true;
		GachaInfoArrayInternal = null;
		CurGachaResultInternal = null;
		GachaPoolOpenRecord = null;
		GachaPoolSet = null;
		if (CachedGachaInfo != null)
		{
			CachedGachaInfo = new ICommonShowRoleInfo[0];
		}
		CachedGachaInfo = null;
		return true;
	}

	public void InitGachaInfoMap(IReadOnlyList<GachaInfo> gachaInfoArray)
	{
		GachaInfoArrayInternal = new ProtoGachaInfo[gachaInfoArray.Count];
		for (int i = 0; i < gachaInfoArray.Count; i++)
		{
			GachaInfoArrayInternal[i] = new ProtoGachaInfo(gachaInfoArray[i]);
		}
		for (int j = 0; j < GachaInfoArrayInternal.Length - 1; j++)
		{
			for (int k = 0; k < GachaInfoArrayInternal.Length - 1 - j; k++)
			{
				if (GachaInfoArrayInternal[k].Sort > GachaInfoArrayInternal[k + 1].Sort)
				{
					ProtoGachaInfo protoGachaInfo = GachaInfoArrayInternal[k];
					GachaInfoArrayInternal[k] = GachaInfoArrayInternal[k + 1];
					GachaInfoArrayInternal[k + 1] = protoGachaInfo;
				}
			}
		}
	}

	public bool CheckGachaValid(ProtoGachaInfo gachaInfo)
	{
		return IsValid(gachaInfo);
	}

	public bool CheckGachaValidByGachaId(int gachaId)
	{
		ProtoGachaInfo gachaInfo = GetGachaInfo(gachaId);
		if (gachaInfo == null)
		{
			return false;
		}
		return CheckGachaValid(gachaInfo);
	}

	public GachaPoolData[] GetValidGachaList()
	{
		List<GachaPoolData> list = new List<GachaPoolData>();
		if (Instance.GachaInfoArray != null)
		{
			ProtoGachaInfo[] gachaInfoArray = Instance.GachaInfoArray;
			foreach (ProtoGachaInfo protoGachaInfo in gachaInfoArray)
			{
				if (Instance.CheckGachaValid(protoGachaInfo))
				{
					int usePoolId = protoGachaInfo.UsePoolId;
					ProtoGachaPoolInfo protoGachaPoolInfo = ((usePoolId > 0) ? protoGachaInfo.GetPoolInfo(usePoolId) : protoGachaInfo.GetFirstValidPool());
					if (protoGachaPoolInfo != null)
					{
						list.Add(new GachaPoolData(protoGachaInfo, protoGachaPoolInfo));
					}
				}
			}
		}
		return list.ToArray();
	}

	public (bool, EConfirmBoxConfigId?) CheckCountIsEnough(ProtoGachaInfo gachaInfo, int count)
	{
		if (gachaInfo.DailyLimitTimes > 0 && gachaInfo.TodayTimes + count > gachaInfo.DailyLimitTimes)
		{
			return (false, EConfirmBoxConfigId.GachaTimeIsMax);
		}
		if (gachaInfo.TotalLimitTimes > 0 && gachaInfo.TotalTimes + count > gachaInfo.TotalLimitTimes)
		{
			return (false, EConfirmBoxConfigId.TotalLimitTimes);
		}
		if (TodayResultCountInternal >= 0 && count > TodayResultCountInternal)
		{
			return (false, EConfirmBoxConfigId.TodayResult);
		}
		return (true, null);
	}

	public bool IsTotalTimesZero(ProtoGachaInfo gachaInfo)
	{
		if (gachaInfo.TotalLimitTimes > 0)
		{
			return gachaInfo.TotalTimes >= gachaInfo.TotalLimitTimes;
		}
		return false;
	}

	public ProtoGachaInfo? GetGachaInfo(int gachaId)
	{
		if (GachaInfoArray != null)
		{
			ProtoGachaInfo[] gachaInfoArray = GachaInfoArray;
			foreach (ProtoGachaInfo protoGachaInfo in gachaInfoArray)
			{
				if (protoGachaInfo.Id == gachaId)
				{
					return protoGachaInfo;
				}
			}
		}
		return null;
	}

	public bool RecordGachaInfo(ProtoGachaInfo gachaInfo)
	{
		if (GachaPoolSet != null && !GachaPoolSet.Contains(gachaInfo.Id))
		{
			GachaPoolSet.Add(gachaInfo.Id);
			if (GachaPoolOpenRecord != null)
			{
				int[] array = new int[GachaPoolOpenRecord.Length + 1];
				for (int i = 0; i < GachaPoolOpenRecord.Length; i++)
				{
					array[i] = GachaPoolOpenRecord[i];
				}
				array[GachaPoolOpenRecord.Length] = gachaInfo.Id;
				GachaPoolOpenRecord = array;
			}
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.GachaPoolOpenRecord, GachaPoolOpenRecord);
			EventSystem.Instance.Emit(EEventName.OnOpenGachaChanged);
			return true;
		}
		return false;
	}

	public void InitGachaPoolOpenRecord()
	{
		GachaPoolOpenRecord = LocalStorage.GetPlayer<int[]>(ELocalStoragePlayerKey.GachaPoolOpenRecord) ?? Array.Empty<int>();
		GachaPoolSet = new HashSet<int>();
		int[] gachaPoolOpenRecord = GachaPoolOpenRecord;
		foreach (int item in gachaPoolOpenRecord)
		{
			GachaPoolSet.Add(item);
		}
	}

	public void UpdateCount(int gachaId, int count, int poolId)
	{
		CurGachaPoolId = poolId;
		TodayResultCountInternal -= count;
		if (GachaInfoArray == null)
		{
			return;
		}
		ProtoGachaInfo[] gachaInfoArray = GachaInfoArray;
		foreach (ProtoGachaInfo protoGachaInfo in gachaInfoArray)
		{
			if (protoGachaInfo.Id == gachaId)
			{
				protoGachaInfo.TodayTimes += count;
				protoGachaInfo.TotalTimes += count;
				break;
			}
		}
	}

	public bool CheckNewGachaPool()
	{
		Log.Instance.Warn((ELogModule)160, (ELogAuthor)8, "当前打开过的卡池", new ReadOnlySpan<(string, object)>(("GachaPoolOpenRecord", (object)GachaPoolOpenRecord)));
		if (GachaInfoArray == null)
		{
			return false;
		}
		ProtoGachaInfo[] gachaInfoArray = GachaInfoArray;
		foreach (ProtoGachaInfo protoGachaInfo in gachaInfoArray)
		{
			if (GachaPoolSet != null && !GachaPoolSet.Contains(protoGachaInfo.Id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckNewGachaPoolById(int id)
	{
		if (GachaPoolSet != null)
		{
			return !GachaPoolSet.Contains(id);
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CPreloadGachaSequence_003Ed__51))]
	public UniTask PreloadGachaSequence(int[] itemIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadGachaSequence_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemIds = itemIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadGachaSequence_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public ULevelSequence? GetLoadedSequence(string path)
	{
		if (!SequenceCache.ContainsKey(path))
		{
			return null;
		}
		return SequenceCache[path];
	}

	[AsyncStateMachine(typeof(_003CPreloadGachaSequenceOne_003Ed__53))]
	public UniTask PreloadGachaSequenceOne(int itemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadGachaSequenceOne_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemId = itemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadGachaSequenceOne_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool ShouldUseWeaponGachaAnim()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		GachaDefine.EGachaViewType? gachaViewType = GachaConfig.Instance.GetGachaViewType(CurGachaPoolId);
		if (!gachaViewType.HasValue)
		{
			return true;
		}
		Nullable gachaViewTypeConfig = GachaConfig.Instance.GetGachaViewTypeConfig((int)gachaViewType.Value);
		if (gachaViewTypeConfig.HasValue)
		{
			GachaViewTypeInfo value = gachaViewTypeConfig.Value;
			return value.WeaponUseGachaAnim;
		}
		return true;
	}

	public string GetGachaSequencePath(int itemId)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(itemId);
		GachaTextureInfo value;
		if (GachaConfig.Instance.GetItemIdType(itemId) == InventoryDefine.EItemDataType.WeaponItem)
		{
			int num;
			if (!ShouldUseWeaponGachaAnim())
			{
				num = 3;
			}
			else
			{
				value = gachaTextureInfo.Value;
				num = value.ShowSequence;
			}
			int id = num;
			Nullable gachaWeaponSeqConfigById = GachaConfig.Instance.GetGachaWeaponSeqConfigById(id);
			if (gachaWeaponSeqConfigById.HasValue)
			{
				GachaWeaponSeqConfig value2 = gachaWeaponSeqConfigById.Value;
				return value2.SequencePath;
			}
		}
		GachaConfig instance = GachaConfig.Instance;
		value = gachaTextureInfo.Value;
		GachaSequenceConfig value3 = instance.GetGachaSequenceConfigById(value.ShowSequence).Value;
		return value3.SequencePath;
	}

	public int GetGachaSequenceEndFrame(int itemId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (GachaConfig.Instance.GetItemIdType(itemId) != InventoryDefine.EItemDataType.WeaponItem)
		{
			return 190;
		}
		Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(itemId);
		int num;
		if (!ShouldUseWeaponGachaAnim())
		{
			num = 3;
		}
		else
		{
			GachaTextureInfo value = gachaTextureInfo.Value;
			num = value.ShowSequence;
		}
		int id = num;
		GachaWeaponSeqConfig value2 = GachaConfig.Instance.GetGachaWeaponSeqConfigById(id).Value;
		return value2.BeforeEndFrame;
	}

	public void ReleaseLoadGachaSequence()
	{
		bool isApplicationLowMemoryDevice = Info.Instance.IsApplicationLowMemoryDevice;
		foreach (int loadHandler in LoadHandlers)
		{
			ResourceSystem.Instance.CancelAsyncLoad(loadHandler);
		}
		foreach (int uiModelLoadHandler in UiModelLoadHandlers)
		{
			UiModelResourcesManager.Instance.CancelUiModelResourceLoad(uiModelLoadHandler);
		}
		foreach (ULevelSequence value in SequenceCache.Values)
		{
			UKuroSequenceRuntimeFunctionLibrary.HandleSeqTexStreaming(value, false, true);
			if (isApplicationLowMemoryDevice && ((UnrealObject)value).IsValid())
			{
				UKuroStaticLibrary.DestroyObject((UObject)(object)value);
			}
		}
		LoadHandlers.Clear();
		UiModelLoadHandlers.Clear();
		SequenceCache.Clear();
		if (isApplicationLowMemoryDevice)
		{
			WorldController.Instance.ForceGarbageCollection(bFullPurge: true);
		}
	}

	public bool IsRolePool(GachaDefine.EGachaViewType type)
	{
		if (type != GachaDefine.EGachaViewType.NewPlayer && type != GachaDefine.EGachaViewType.RoleCommon && type != GachaDefine.EGachaViewType.RoleUp && type != GachaDefine.EGachaViewType.AnniversaryRole && type != GachaDefine.EGachaViewType.NewPlayerCustom && type != GachaDefine.EGachaViewType.CarnivalRole && type != GachaDefine.EGachaViewType.CyberRole)
		{
			return type == GachaDefine.EGachaViewType.OldCarnivalRole;
		}
		return true;
	}

	public GachaDefine.EItemQuality GetGachaQuality(int itemId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		InventoryDefine.EItemDataType itemIdType = GachaConfig.Instance.GetItemIdType(itemId);
		int result = 0;
		switch (itemIdType)
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(itemId);
			int num;
			if (!roleInfoById.HasValue)
			{
				num = 0;
			}
			else
			{
				RoleInfo valueOrDefault = roleInfoById.GetValueOrDefault();
				num = valueOrDefault.QualityId;
			}
			result = num;
			break;
		}
		case InventoryDefine.EItemDataType.WeaponItem:
		{
			WeaponConf value = WeaponConfig.Instance.GetWeaponConfigByItemId(itemId).Value;
			result = value.QualityId;
			break;
		}
		default:
			Log.Instance.Error((ELogModule)160, (ELogAuthor)44, "抽卡获得物品的类型错误，必须是角色或武器", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
			break;
		}
		return (GachaDefine.EItemQuality)result;
	}

	public string GetGachaRecordUrlPrefix()
	{
		return BaseConfigController.Instance.GetGachaUrl().GachaRecord;
	}

	public string GetServerArea()
	{
		if (!KuroSdkController.Instance.GetIfGlobalSdk())
		{
			return "cn";
		}
		return "global";
	}

	public static GachaModel GetOrCreateInstance()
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
		_Instance = new GachaModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GachaModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
