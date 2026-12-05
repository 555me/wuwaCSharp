using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DamageUiManager : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadCriticalNiagara_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string path;

		public int id;

		public DamageUiManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					string path = this.path;
					int id = this.id;
					DamageUiManager damageUiManager = _003C_003E4__this;
					CustomPromise promise = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(path, (Action<UNiagaraSystem, string>)((UNiagaraSystem? res, string _) =>
					{
						if (res == null)
						{
							Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "LoadCriticalNiagara失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
						}
						else
						{
							if (id >= damageUiManager.CriticalNiagaraList.Count)
							{
								damageUiManager.CriticalNiagaraList.Capacity = id + 1;
								while (damageUiManager.CriticalNiagaraList.Count <= id)
								{
									damageUiManager.CriticalNiagaraList.Add(null);
								}
							}
							damageUiManager.CriticalNiagaraList[id] = res;
						}
						promise.SetResult();
					}), 100, "js_undefined");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadCriticalNiagara_003Ed__62>(ref val, ref this);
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
	private struct _003CLoadDamageDynamicBatchActor_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DamageUiManager _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DamageUiManager damageUiManager = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync(damageUiManager.GetDamageBatchResourceId(), damageUiManager.GetDamageParentItem(), GlobalData.World, (EResourceLoadPriority)100, "Ui.DamageUi").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadDamageDynamicBatchActor_003Ed__63>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				damageUiManager.DamageDynamicBatchActor = (AUIBaseActor?)(object)((result is AUIBaseActor) ? result : null);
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
	private struct _003CLoadDamageViewActor_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DamageUiManager _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DamageUiManager damageUiManager = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync(damageUiManager.GetDamageViewResourceId(), damageUiManager.GetDamageParentItem(), GlobalData.World, (EResourceLoadPriority)100, "Ui.HeadStateUi").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadDamageViewActor_003Ed__64>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				damageUiManager.DamageViewActor = (AUIBaseActor?)(object)((result is AUIBaseActor) ? result : null);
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
	private struct _003CPreloadAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DamageUiManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DamageUiManager damageUiManager = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					Dictionary<string, int>.Enumerator enumerator = damageUiManager.CriticalNiagaraPathMap.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, int> current = enumerator.Current;
							list.Add(damageUiManager.LoadCriticalNiagara(current.Key, current.Value));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					list.Add(damageUiManager.LoadDamageDynamicBatchActor());
					list.Add(damageUiManager.LoadDamageViewActor());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadAsync_003Ed__61>(ref val2, ref this);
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

	private const int PRELOAD_DAMAGE_VIEW_COUNT = 21;

	private const int MAX_DAMAGE_PER_FRAME = 1;

	private readonly Queue<DamageInfo> DamageInfoQueue = new Queue<DamageInfo>(4);

	private readonly List<DamageInfo> UnusedDamageInfoList = new List<DamageInfo>();

	public int TotalDamageViewNum;

	private readonly HashSet<DamageView> DamageViewSet = new HashSet<DamageView>();

	private readonly List<DamageView> UnusedDamageViewList = new List<DamageView>();

	private readonly Dictionary<int, DamageViewData> DamageViewDataMap = new Dictionary<int, DamageViewData>();

	private bool IsDamageViewVisible = true;

	public float MinDamageOffsetScale;

	public float MaxDamageOffsetScale;

	public float MinDamageOffsetDistance;

	public float MaxDamageOffsetDistance;

	public Vector? DamagePositionCache;

	private IReadOnlyList<DamageText>? DamageTextConfigList;

	private readonly Dictionary<int, DamageTextArea> DamageTextAreaMap = new Dictionary<int, DamageTextArea>();

	private FVector2D ResultDamagePositionRef = new FVector2D();

	private bool TimeScaleEnable;

	public bool EnableOptimization;

	private int EnableOptimizationIdGen;

	private readonly HashSet<int> EnableOptimizationHandleSet = new HashSet<int>();

	private readonly Dictionary<string, int> CriticalNiagaraPathMap = new Dictionary<string, int>();

	private readonly List<UNiagaraSystem> CriticalNiagaraList = new List<UNiagaraSystem>();

	private int CriticalNiagaraId;

	private AUIBaseActor? DamageDynamicBatchActor;

	private AUIBaseActor? DamageViewActor;

	public readonly Dictionary<string, int> DamageAnimMap = new Dictionary<string, int>
	{
		{ "", 0 },
		{ "Ani_OwnDamageSequence", 1 },
		{ "Ani_OwnCriticalDamageSequence", 2 },
		{ "Ani_MonsterDamageSequence", 3 },
		{ "Ani_MonsterCriticalDamageSequence", 4 },
		{ "Ani_BuffSequence", 5 },
		{ "Ani_SpecialDamage", 6 },
		{ "Ani_SpecialCriticalDamage", 7 },
		{ "Ani_SpecialPathDamage", 8 },
		{ "Ani_HeavyDamage", 9 },
		{ "Ani_HeavyCriticalDamage", 10 },
		{ "Ani_OwnShieldCoverSequence", 11 },
		{ "Ani_Heal", 12 }
	};

	private readonly Stat TickStat1 = Stat.Create("DamageUiManager.TickStat1", "", "");

	private UDamageUiManager? UeDamageUiManagerInternal;

	private FDamageConfig? UeDamageConfig;

	public bool HideDamageCritEffect;

	private int CachedCurInstId;

	private IDamageNumFormatRule? CachedDamageNumFormatRule;

	private static DamageUiManager? _instance;

	public UDamageUiManager? UeDamageUiManager => UeDamageUiManagerInternal;

	public static DamageUiManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new DamageUiManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		MinDamageOffsetScale = (float)ConfigCommonParamById.GetIntConfig("MinDamageOffsetScale").Value / 100f;
		MaxDamageOffsetScale = (float)ConfigCommonParamById.GetIntConfig("MaxDamageOffsetScale").Value / 100f;
		MinDamageOffsetDistance = ConfigCommonParamById.GetIntConfig("MinDamageOffsetDistance").Value;
		MaxDamageOffsetDistance = ConfigCommonParamById.GetIntConfig("MaxDamageOffsetDistance").Value;
		DamagePositionCache = Vector.Create();
		DamageTextConfigList = DamageUiConfig.Instance.GetAllDamageTextConfig();
		IReadOnlyList<DamageTextArea> allDamageTextArea = DamageUiConfig.Instance.GetAllDamageTextArea();
		if (allDamageTextArea != null)
		{
			foreach (DamageTextArea item in allDamageTextArea)
			{
				DamageTextArea current = item;
				DamageTextAreaMap.Add(current.Id, current);
			}
		}
		InitializeDamageViewData();
	}

	public void InitializeDamageViewData()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (DamageTextConfigList == null)
		{
			return;
		}
		foreach (DamageText damageTextConfig in DamageTextConfigList)
		{
			DamageText current = damageTextConfig;
			DamageViewData damageViewData = new DamageViewData();
			damageViewData.Initialize(current);
			DamageViewDataMap.Add(current.Id, damageViewData);
			if (!StringUtils.IsEmpty(damageViewData.CriticalNiagaraPath))
			{
				if (!CriticalNiagaraPathMap.TryGetValue(damageViewData.CriticalNiagaraPath, out var value))
				{
					damageViewData.CriticalNiagaraId = CriticalNiagaraId;
					CriticalNiagaraPathMap.Add(damageViewData.CriticalNiagaraPath, damageViewData.CriticalNiagaraId);
					CriticalNiagaraId++;
				}
				else
				{
					damageViewData.CriticalNiagaraId = value;
				}
			}
		}
	}

	public void ClearDamageViewData()
	{
		DamageViewDataMap.Clear();
	}

	public DamageViewData? GetDamageViewData(int damageTextId)
	{
		if (DamageViewDataMap.TryGetValue(damageTextId, out DamageViewData value))
		{
			return value;
		}
		return null;
	}

	public bool IsUeDamageConfigRegistered(int damageTextId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (UeDamageUiManagerInternal == null)
		{
			return false;
		}
		Nullable val = GetDamageViewData(damageTextId)?.DamageTextConfig;
		if (val.HasValue)
		{
			DamageText value = val.Value;
			return value.UseForOptimization;
		}
		return false;
	}

	public FDamageInfo CreateDamageInfoForScene(int damage, int damageConfigId, FVectorDouble damagePosition, bool bOwnPlayer, bool bCrit, bool bCure, string damageText)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		return new FDamageInfo
		{
			Damage = damage,
			DamageConfigId = damageConfigId,
			DamagePosition = damagePosition,
			bOwnPlayer = bOwnPlayer,
			bCrit = bCrit,
			bCure = bCure,
			DamageText = damageText,
			ExpiredTime = 0f
		};
	}

	public FDamageInfo CreateDamageInfoForLgui(int damage, int damageConfigId, FVector2D lguiPos, bool bOwnPlayer, bool bCrit, bool bCure, string damageText)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		return new FDamageInfo
		{
			Damage = damage,
			bUseLGUIPos = true,
			LGUIPos = lguiPos,
			DamageConfigId = damageConfigId,
			bOwnPlayer = bOwnPlayer,
			bCrit = bCrit,
			bCure = bCure,
			DamageText = damageText,
			ExpiredTime = 0f
		};
	}

	public void PreloadDamageView()
	{
		for (int i = UnusedDamageViewList.Count; i < 21; i++)
		{
			DamageView damageView = new DamageView();
			damageView.Init();
			TotalDamageViewNum++;
			UnusedDamageViewList.Add(damageView);
		}
	}

	public void ApplyDamage(float damage, int elementId, FVectorDouble damagePosition, Entity target, bool bCritical, bool bCure, int damageTextId = -1, string damageText = "", int damageTextAreaId = 0)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDamageViewVisible || !target.Active || damageTextId < 0 || (((damageTextId == 1) & bCure) && damage == 0f))
		{
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			return;
		}
		bool flag = getCurrentEntity.Id == ((ObjectBase)target).Id;
		if (EnableOptimization || damageTextId == 2)
		{
			if (UeDamageUiManagerInternal != null)
			{
				int num = (int)Math.Floor(Math.Abs(damage));
				int damageConfigId = MakeDamageTextId(elementId, bCure, num, damageTextId);
				string damageText2 = damageText;
				if (!StringUtils.IsEmpty(damageText))
				{
					string textContentIdById = TextConfig.Instance.GetTextContentIdById(damageText);
					damageText2 = TextConfig.Instance.GetMultiTextByKey(textContentIdById) ?? " ";
				}
				FDamageInfo val = new FDamageInfo();
				val.Damage = num;
				val.DamageConfigId = damageConfigId;
				val.DamagePosition = damagePosition;
				val.bOwnPlayer = flag;
				val.bCrit = bCritical;
				val.bCure = bCure;
				val.DamageText = damageText2;
				val.ExpiredTime = 0f;
				UeDamageUiManagerInternal.AddDamageInfo(ref val);
				return;
			}
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)17, "产生性能伤害飘字时，缺少ueDamageUiManager", default(ReadOnlySpan<(string, object)>));
		}
		DamageInfo damageInfo = null;
		if (UnusedDamageInfoList.Count > 0)
		{
			int index = UnusedDamageInfoList.Count - 1;
			damageInfo = UnusedDamageInfoList[index];
			UnusedDamageInfoList.RemoveAt(index);
		}
		else
		{
			damageInfo = new DamageInfo();
		}
		damageInfo.Damage = damage;
		damageInfo.ElementId = elementId;
		damageInfo.DamagePosition = damagePosition;
		damageInfo.IsOwnPlayer = flag;
		damageInfo.IsCritical = bCritical;
		damageInfo.IsCure = bCure;
		damageInfo.DamageTextId = damageTextId;
		damageInfo.DamageText = damageText;
		damageInfo.DamageTextAreaId = damageTextAreaId;
		damageInfo.EntityId = ((ObjectBase)target).Id;
		damageInfo.EnableOptimization = false;
		damageInfo.Valid = true;
		if (flag)
		{
			Vector actorLocationProxy = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>().ActorLocationProxy;
			if (actorLocationProxy != null)
			{
				damageInfo.BaseLocation.FromUeVector(actorLocationProxy);
			}
			else
			{
				damageInfo.BaseLocation.Reset();
			}
		}
		DamageInfoQueue.Push(damageInfo);
	}

	private void ApplyDamageInner(DamageInfo damageInfo, List<DamageInfo>? mergeDamageInfoList = null)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDamageViewVisible)
		{
			return;
		}
		int num = (int)Math.Floor(Math.Abs(damageInfo.Damage));
		int num2 = MakeDamageTextId(damageInfo.ElementId, damageInfo.IsCure, num, damageInfo.DamageTextId);
		if (num2 < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("textId", num2);
			buffer[1] = ("elementId", damageInfo.ElementId);
			buffer[2] = ("bCure", damageInfo.IsCure);
			buffer[3] = ("damageTextId", damageInfo.DamageTextId);
			instance.Info((ELogModule)35, (ELogAuthor)17, "[DamageText]产生伤害飘字时，伤害飘字Id无效", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Vector? damagePositionCache = DamagePositionCache;
		FVectorDouble value = damageInfo.DamagePosition.Value;
		damagePositionCache.DeepCopy(ref value);
		DamageViewData damageViewData = GetDamageViewData(num2);
		if (damageViewData == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)17, "找不到对应的伤害飘字配置", new ReadOnlySpan<(string, object)>(("伤害飘字Id", (object)num2)));
		}
		else if (ProjectWorldLocationToScreenPosition(damageInfo.DamagePosition.Value).HasValue)
		{
			DamageView damageView = null;
			if (UnusedDamageViewList.Count > 0)
			{
				int index = UnusedDamageViewList.Count - 1;
				damageView = UnusedDamageViewList[index];
				UnusedDamageViewList.RemoveAt(index);
			}
			else
			{
				damageView = new DamageView();
				damageView.Init();
				TotalDamageViewNum++;
			}
			DamageViewSet.Add(damageView);
			damageView.InitializeData(num, DamagePositionCache, damageInfo.BaseLocation, damageViewData, damageInfo.IsCritical, damageInfo.IsCure, damageInfo.IsOwnPlayer, damageInfo.DamageText, damageInfo.DamageTextAreaId, mergeDamageInfoList);
		}
	}

	public void Tick(float delta)
	{
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		float delta2 = delta * Time.Instance.InverseSelfCenteredTimeDilation;
		if (TimeScaleEnable)
		{
			EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			if (getCurrentEntity != null && getCurrentEntity.Valid)
			{
				WorldEntity? entity = getCurrentEntity.Entity;
				float timeScale = ((entity == null) ? ((float?)null) : ((Entity)entity).GetComponent<CharacterTimeScaleComponent>()?.CurrentTimeScale) ?? 1f;
				foreach (DamageView item in DamageViewSet)
				{
					item.SetTimeScale(timeScale);
				}
			}
		}
		foreach (DamageView item2 in DamageViewSet)
		{
			item2.Tick(delta2);
		}
		for (int i = 0; i < 1; i++)
		{
			if (DamageInfoQueue.Empty)
			{
				break;
			}
			DamageInfo damageInfo = DamageInfoQueue.Pop();
			if (!damageInfo.Valid)
			{
				i--;
				UnusedDamageInfoList.Add(damageInfo);
				continue;
			}
			if (!CharacterModel.Instance.IsValid(damageInfo.EntityId))
			{
				List<DamageInfo> list = new List<DamageInfo>();
				for (int j = 0; j < DamageInfoQueue.Size; j++)
				{
					DamageInfo damageInfo2 = DamageInfoQueue.Get(j);
					if (damageInfo2.EntityId == damageInfo.EntityId)
					{
						list.Add(damageInfo2);
						damageInfo2.Valid = false;
					}
				}
				ApplyDamageInner(damageInfo, list);
			}
			else
			{
				ApplyDamageInner(damageInfo);
			}
			UnusedDamageInfoList.Add(damageInfo);
		}
		if (UeDamageUiManager != null)
		{
			Vector cameraLocation = CameraController.Instance.MainModel.CameraLocation;
			UDamageUiManager? ueDamageUiManager = UeDamageUiManager;
			float num = delta * (float)TimeUtil.Instance.Millisecond;
			FVectorDouble val = cameraLocation.ToUeVector(false);
			ueDamageUiManager.Update(ref num, ref val, (APlayerController)(object)Global.CharacterController);
		}
	}

	private int MakeDamageTextId(int elementId, bool bCure, float damage, int damageTextId = -1)
	{
		int num = -1;
		if (damageTextId != 0 && damageTextId != -1 && damageTextId != 2)
		{
			return damageTextId;
		}
		if (damage == 0f)
		{
			return 9;
		}
		if (elementId > 0)
		{
			return elementId;
		}
		if (bCure)
		{
			return 8;
		}
		return 10;
	}

	public Nullable ProjectWorldLocationToScreenPosition(FVectorDouble worldLocation)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)Global.CharacterController, ref worldLocation, ref ResultDamagePositionRef, false))
		{
			return null;
		}
		FVector2D resultDamagePositionRef = ResultDamagePositionRef;
		float x = resultDamagePositionRef.X;
		float y = resultDamagePositionRef.Y;
		if (float.IsNaN(x) || float.IsNaN(y) || !float.IsFinite(x) || !float.IsFinite(y))
		{
			return null;
		}
		return resultDamagePositionRef;
	}

	public FVector2D ScreenPositionToLguiPosition(FVector2D screenPosition)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return UiLayer.Instance.UiRootItem.GetCanvasScaler().ConvertPositionFromViewportToLGUICanvas(ref screenPosition);
	}

	public FVector2D ConvertUiItemToLguiPosition(UUIItem? uiItem = null, Nullable offset = null)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		FVector2D result = new FVector2D(0f, 0f);
		if (uiItem != null)
		{
			ULGUIBPLibrary.GetUIWorldPosForceUpdate(uiItem);
			FVector2D val = new FVector2D(0.5f, 0.5f);
			FVector2D positionInViewportWithPivot = uiItem.GetPositionInViewportWithPivot(true, ref val);
			FVector2D val2 = ScreenPositionToLguiPosition(positionInViewportWithPivot);
			result.X = val2.X;
			result.Y = val2.Y;
		}
		if (offset.HasValue)
		{
			result.X += offset.Value.X;
			result.Y += offset.Value.Y;
		}
		return result;
	}

	public void RemoveDamageView(DamageView damageView)
	{
		if (DamageViewSet.Contains(damageView))
		{
			damageView.ClearData();
			DamageViewSet.Remove(damageView);
			UnusedDamageViewList.Add(damageView);
		}
	}

	public void OnEditorPlatformChanged()
	{
		foreach (DamageView item in DamageViewSet)
		{
			item.RefreshFontSize();
		}
		foreach (DamageView unusedDamageView in UnusedDamageViewList)
		{
			unusedDamageView.RefreshFontSize();
		}
	}

	public void SetDamageTimeScaleEnable(bool bEnable)
	{
		TimeScaleEnable = bEnable;
		if (TimeScaleEnable)
		{
			return;
		}
		foreach (DamageView item in DamageViewSet)
		{
			item.SetTimeScale(1f);
		}
	}

	public void SetDamageViewVisible(bool bVisible)
	{
		IsDamageViewVisible = bVisible;
		if (UeDamageUiManagerInternal != null)
		{
			UeDamageUiManagerInternal.bDamageViewVisible = IsDamageViewVisible;
			if (!bVisible)
			{
				UeDamageUiManagerInternal.ClearDamageInfo();
			}
		}
	}

	public bool GetDamageViewVisible()
	{
		return IsDamageViewVisible;
	}

	public UGeometryHandle? PlayDamageNumBatch(string damageTextString, FVector2D uiPosition, FColor textColor, int animType = 1)
	{
		return null;
	}

	public void UpdateDamageLocation(UGeometryHandle geometryHandle, FVector2D uiPosition, int animType = 1)
	{
	}

	public int EnableDamageViewOptimization()
	{
		int num = EnableOptimizationIdGen++;
		EnableOptimizationHandleSet.Add(num);
		EnableOptimization = true;
		return num;
	}

	public void DisableDamageViewOptimization(int id)
	{
		EnableOptimizationHandleSet.Remove(id);
		bool enableOptimization = EnableOptimizationHandleSet.Count > 0;
		EnableOptimization = enableOptimization;
	}

	public Nullable GetDamageTextAreaById(int id)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (DamageTextAreaMap.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public void OnLeaveLevel()
	{
		foreach (DamageView item in DamageViewSet)
		{
			item.ClearData();
			item.Destroy();
		}
		DamageViewSet.Clear();
		foreach (DamageView unusedDamageView in UnusedDamageViewList)
		{
			unusedDamageView.Destroy();
		}
		UnusedDamageViewList.Clear();
		TotalDamageViewNum = 0;
		DamageInfoQueue.Clear();
		UnusedDamageInfoList.Clear();
		CriticalNiagaraList.Clear();
		CriticalNiagaraId = 0;
	}

	public void Clear()
	{
		EnableOptimizationHandleSet.Clear();
		EnableOptimization = false;
	}

	public void InitUeDamageUiManager(UDamageUiManager ueDamageUiManager)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)UeDamageConfig != (UnrealScriptStructProxy)null)
		{
			ueDamageUiManager.InitDamageConfig(ref UeDamageConfig);
		}
		if (DamageDynamicBatchActor == null || DamageViewActor == null)
		{
			return;
		}
		ueDamageUiManager.InitAllRes((USceneComponent)(object)GetDamageParentItem(), DamageDynamicBatchActor, DamageViewActor, HideDamageCritEffect ? 1 : 20, Info.Instance.IsMobilePlatform());
		foreach (DamageText damageTextConfig in DamageTextConfigList)
		{
			DamageText current = damageTextConfig;
			if (current.UseForOptimization)
			{
				int id = current.Id;
				if (DamageViewDataMap.TryGetValue(id, out DamageViewData value))
				{
					FDamageViewData val = new FDamageViewData();
					val.ConfigId = value.ConfigId;
					val.MinRandomOffsetX = (int)value.MinRandomOffsetX;
					val.MinRandomOffsetY = (int)value.MinRandomOffsetY;
					val.MaxRandomOffsetX = (int)value.MaxRandomOffsetX;
					val.MaxRandomOffsetY = (int)value.MaxRandomOffsetY;
					val.TextColor = value.TextColor.Value;
					val.CritTextColor = value.CriticalTextColor.Value;
					val.OutlineColor = value.StrokeColor.Value;
					val.CritOutlineColor = value.CriticalStrokeColor.Value;
					val.CritNiagaraType = (HideDamageCritEffect ? (-1) : value.CriticalNiagaraId);
					FDamageViewData val2 = val;
					Dictionary<string, int> damageAnimMap = DamageAnimMap;
					DamageText value2 = value.DamageTextConfig.Value;
					val2.OwnDamageAnimType = (damageAnimMap.TryGetValue(value2.OwnDamageSequence, out var value3) ? value3 : 0);
					FDamageViewData val3 = val;
					Dictionary<string, int> damageAnimMap2 = DamageAnimMap;
					value2 = value.DamageTextConfig.Value;
					val3.OwnCritDamageAnimType = (damageAnimMap2.TryGetValue(value2.OwnCriticalDamageSequence, out var value4) ? value4 : 0);
					FDamageViewData val4 = val;
					Dictionary<string, int> damageAnimMap3 = DamageAnimMap;
					value2 = value.DamageTextConfig.Value;
					val4.MonsterDamageAnimType = (damageAnimMap3.TryGetValue(value2.MonsterDamageSequence, out var value5) ? value5 : 0);
					FDamageViewData val5 = val;
					Dictionary<string, int> damageAnimMap4 = DamageAnimMap;
					value2 = value.DamageTextConfig.Value;
					val5.MonsterCritDamageAnimType = (damageAnimMap4.TryGetValue(value2.MonsterCriticalDamageSequence, out var value6) ? value6 : 0);
					FDamageViewData val6 = val;
					Dictionary<string, int> damageAnimMap5 = DamageAnimMap;
					value2 = value.DamageTextConfig.Value;
					val6.TextDamageAnimType = (damageAnimMap5.TryGetValue(value2.DamageTextSequence, out var value7) ? value7 : 0);
					FDamageViewData val7 = val;
					value2 = value.DamageTextConfig.Value;
					val7.IconPath = value2.Icon;
					FDamageViewData val8 = val;
					value2 = value.DamageTextConfig.Value;
					val8.IconScale = value2.IconScale;
					ueDamageUiManager.AddDamageViewData(ref val);
				}
			}
		}
		foreach (UNiagaraSystem criticalNiagara in CriticalNiagaraList)
		{
			ueDamageUiManager.AddCritNiagara(criticalNiagara);
		}
		ueDamageUiManager.bDamageViewVisible = IsDamageViewVisible;
	}

	[AsyncStateMachine(typeof(_003CPreloadAsync_003Ed__61))]
	public UniTask PreloadAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadAsync_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadAsync_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadCriticalNiagara_003Ed__62))]
	private UniTask LoadCriticalNiagara(string path, int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCriticalNiagara_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCriticalNiagara_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadDamageDynamicBatchActor_003Ed__63))]
	private UniTask LoadDamageDynamicBatchActor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDamageDynamicBatchActor_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDamageDynamicBatchActor_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadDamageViewActor_003Ed__64))]
	private UniTask LoadDamageViewActor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDamageViewActor_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDamageViewActor_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private string GetDamageBatchResourceId()
	{
		int curInstSubType = GetCurInstSubType();
		if (curInstSubType < 0)
		{
			return "UiItem_DamageView_Num_Prefab";
		}
		return DamageUiDefine.inst2DamageDynamicBatch.GetValueOrDefault((EDungeonSubType)curInstSubType) ?? "UiItem_DamageView_Num_Prefab";
	}

	private string GetDamageViewResourceId()
	{
		int curInstSubType = GetCurInstSubType();
		if (curInstSubType < 0)
		{
			return "UiItem_DamageView_Sim_Prefab";
		}
		return DamageUiDefine.inst2DamageView.GetValueOrDefault((EDungeonSubType)curInstSubType) ?? "UiItem_DamageView_Sim_Prefab";
	}

	private UUIItem GetDamageParentItem()
	{
		DamageUiDefine.DamageParentSlot damageParentSlot = DamageUiDefine.DefaultDamageParent;
		int curInstSubType = GetCurInstSubType();
		if (curInstSubType >= 0 && DamageUiDefine.inst2DamageParent.TryGetValue((EDungeonSubType)curInstSubType, out var value))
		{
			damageParentSlot = value;
		}
		UUIItem layerUnit = UiLayer.Instance.GetLayerUnit(damageParentSlot.Layer, damageParentSlot.Index);
		if (layerUnit == null)
		{
			return UiLayer.Instance.GetBattleViewUnit(0);
		}
		return layerUnit;
	}

	private int GetCurInstSubType()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return -1;
		}
		InstanceDungeon value = config.Value;
		return value.InstSubType;
	}

	public string FormatDamageNumber(float num)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (instanceId == 0)
		{
			return num.ToString();
		}
		if (instanceId == CachedCurInstId)
		{
			return CachedDamageNumFormatRule?.FormatNumber(num) ?? num.ToString();
		}
		CachedCurInstId = instanceId;
		CachedDamageNumFormatRule = null;
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return num.ToString();
		}
		InstanceDungeon value = config.Value;
		int instSubType = value.InstSubType;
		IDamageNumFormatRule valueOrDefault = DamageNumFormatRuleDefine.DamageNumFormatRuleMap.GetValueOrDefault((EDungeonSubType)instSubType);
		if (valueOrDefault == null)
		{
			return num.ToString();
		}
		CachedDamageNumFormatRule = valueOrDefault;
		return valueOrDefault.FormatNumber(num);
	}

	public void StartUeDamageUiManager()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (UeDamageUiManagerInternal != null)
		{
			return;
		}
		UeDamageUiManagerInternal = UDamageUiManager.CreateInstance((UObject)(object)GlobalData.World);
		if (DamageDynamicBatchActor == null)
		{
			UniTaskExtensions.ContinueWith(PreloadAsync(), (Action)(() =>
			{
				if (UeDamageUiManagerInternal != null)
				{
					InitUeDamageUiManager(UeDamageUiManagerInternal);
				}
				else
				{
					DamageDynamicBatchActor = null;
					DamageViewActor = null;
				}
			}));
		}
		else
		{
			InitUeDamageUiManager(UeDamageUiManagerInternal);
		}
	}

	public void StopUeDamageUiManager()
	{
		if (UeDamageUiManagerInternal != null)
		{
			UDamageUiManager.DestroyInstance();
			UeDamageUiManagerInternal = null;
		}
		UeDamageConfig = null;
		HideDamageCritEffect = false;
		DamageDynamicBatchActor = null;
		DamageViewActor = null;
	}

	public void SetUeDamageConfig(FDamageConfig config, bool hideDamageCritEffect = false)
	{
		if (UeDamageUiManager != null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "UeDamageUiManager已经初始化过，此时再设置DamageConfig不会生效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UeDamageConfig = config;
		HideDamageCritEffect = hideDamageCritEffect;
	}

	public void UpdateKscWorld()
	{
		UDamageUiManager? ueDamageUiManager = UeDamageUiManager;
		if (ueDamageUiManager != null)
		{
			ueDamageUiManager.UpdateKscWorld();
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		DamageUiManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static DamageUiManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public DamageUiManager()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
	}
}
