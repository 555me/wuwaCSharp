using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseMiniMapPanel : BattleChildViewPanel
{
	private static class EChildComponentType
	{
		public const int TextureMap = 0;

		public const int PanelAnim = 1;

		public const int Arrow = 2;

		public const int MiniMapRoot = 3;

		public const int PlayerItem = 4;

		public const int PlayerSight = 5;

		public const int TextureLight = 6;

		public const int PanelPos = 7;
	}

	private static class EMapShowType
	{
		public const int MiniMap = 0;

		public const int BigMap = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAllMarks_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMiniMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMiniMapPanel trapDefenseMiniMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Dictionary<int, TrapDefenseMarkItem> allDynamicMarkInfo = TrapDefenseModel.Instance.MapData.GetAllDynamicMarkInfo();
					List<UniTask> list = new List<UniTask>();
					Dictionary<int, TrapDefenseMarkItem>.Enumerator enumerator = allDynamicMarkInfo.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							list.Add(trapDefenseMiniMapPanel.CreateMark(enumerator.Current.Key));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllMarks_003Ed__22>(ref val2, ref this);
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
				trapDefenseMiniMapPanel.ProcessPhantomPointVisible();
				trapDefenseMiniMapPanel.UpdateAllMarkItems(force: true);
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
	private struct _003CCreateMark_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMiniMapPanel _003C_003E4__this;

		public int markId;

		private TrapDefenseMarkView _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0336: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMiniMapPanel trapDefenseMiniMapPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (!trapDefenseMiniMapPanel.MarkViewMap.ContainsKey(markId))
					{
						TrapDefenseMarkItem dynamicMarkInfoByMarkId = TrapDefenseModel.Instance.MapData.GetDynamicMarkInfoByMarkId(markId);
						if (dynamicMarkInfoByMarkId != null)
						{
							_003Cpanel_003E5__2 = null;
							switch (dynamicMarkInfoByMarkId.MarkType)
							{
							case TrapDefenseDefine.ETrapDefenseMarkType.Camp:
								break;
							case TrapDefenseDefine.ETrapDefenseMarkType.Phantom:
								goto IL_0126;
							case TrapDefenseDefine.ETrapDefenseMarkType.PhantomPoint:
								goto IL_01c7;
							case TrapDefenseDefine.ETrapDefenseMarkType.Player:
								goto IL_0268;
							default:
								goto end_IL_000f;
							}
							_003Cpanel_003E5__2 = new TrapDefenseCampMarkView(markId);
							trapDefenseMiniMapPanel.MarkViewMap[markId] = _003Cpanel_003E5__2;
							val2 = _003Cpanel_003E5__2.CreateThenShowByPathAsync("/Game/Aki/UI/UIResources/UiFight/Prefabs/Activity/TowerDefense/DynMapIcon.DynMapIcon", trapDefenseMiniMapPanel.GetItem(3));
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMark_003Ed__23>(ref val, ref this);
								return;
							}
							goto IL_011a;
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bb;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025c;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02ee;
					}
					IL_025c:
					val.GetResult();
					break;
					IL_0126:
					_003Cpanel_003E5__2 = new TrapDefenseMonsterMarkView(markId);
					trapDefenseMiniMapPanel.MarkViewMap[markId] = _003Cpanel_003E5__2;
					val2 = _003Cpanel_003E5__2.CreateThenShowByPathAsync("/Game/Aki/UI/UIResources/UiFight/Prefabs/Activity/TowerDefense/DynMapIcon.DynMapIcon", trapDefenseMiniMapPanel.GetItem(3));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMark_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_01bb;
					IL_0268:
					_003Cpanel_003E5__2 = new TrapDefensePlayerMarkView(markId, trapDefenseMiniMapPanel.GetSprite(5));
					val2 = _003Cpanel_003E5__2.CreateThenShowByActorAsync(((UActorComponent)trapDefenseMiniMapPanel.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMark_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_02ee;
					IL_011a:
					val.GetResult();
					break;
					IL_02ee:
					val.GetResult();
					trapDefenseMiniMapPanel.MarkViewMap[markId] = _003Cpanel_003E5__2;
					break;
					IL_01c7:
					_003Cpanel_003E5__2 = new TrapDefensePhantomPointMarkView(markId);
					trapDefenseMiniMapPanel.MarkViewMap[markId] = _003Cpanel_003E5__2;
					val2 = _003Cpanel_003E5__2.CreateThenShowByPathAsync("/Game/Aki/UI/UIResources/UiFight/Prefabs/Activity/TowerDefense/DynMapIcon.DynMapIcon", trapDefenseMiniMapPanel.GetItem(3));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMark_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_025c;
					IL_01bb:
					val.GetResult();
					break;
					end_IL_000f:
					break;
				}
				if (trapDefenseMiniMapPanel.MapType == 0 && _003Cpanel_003E5__2 != null)
				{
					_003Cpanel_003E5__2.GetRootItem().SetUIItemScale(new FVector(0.5f, 0.5f, 0.5f));
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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

	private const int UPDATE_INTERVAL = 50;

	private int MapType;

	private readonly Dictionary<int, TrapDefenseMarkView> MarkViewMap = new Dictionary<int, TrapDefenseMarkView>();

	private TimerHandle? TimerId;

	private readonly Vector2D UiOffset = Vector2D.Create();

	private readonly Vector2D CenterOffset = Vector2D.Create();

	private float Scale = 1f;

	private TimerHandle? PreviewRouteTimerId;

	private readonly Dictionary<int, List<List<TrapDefenseRoutePointView>>> SplinePointView = new Dictionary<int, List<List<TrapDefenseRoutePointView>>>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OpenMap)) };
	}

	public override void InitializeTemp()
	{
		MapType = ((OpenParam as EBattleUiChild? != EBattleUiChild.MiniMap) ? 1 : 0);
		SetUp();
	}

	public void OnTowerDefenseStepUpdate(ETowerDefenseEventProcessStatus status)
	{
		foreach (KeyValuePair<int, TrapDefenseMarkView> item in MarkViewMap)
		{
			item.Value.OnTowerDefenseStepUpdate(status);
		}
		ProcessPhantomPointVisible();
		if (status == ETowerDefenseEventProcessStatus.Ready)
		{
			TrapDefenseModel.Instance.MapData.InitSplineData();
			ShowPhantomPreviewRoute();
		}
		else
		{
			StopShowPhantomPreviewRoute();
		}
	}

	private void ProcessPhantomPointVisible()
	{
		List<TrapDefensePhantomPointMarkItem> dynamicMarksByMarkType = TrapDefenseModel.Instance.MapData.GetDynamicMarksByMarkType<TrapDefensePhantomPointMarkItem>(TrapDefenseDefine.ETrapDefenseMarkType.PhantomPoint);
		dynamicMarksByMarkType.Sort((TrapDefensePhantomPointMarkItem a, TrapDefensePhantomPointMarkItem b) => (a.IsActivated() != b.IsActivated()) ? (a.IsActivated() ? 1 : (-1)) : (a.MarkId - b.MarkId));
		List<Vector> list = new List<Vector>();
		foreach (TrapDefensePhantomPointMarkItem item in dynamicMarksByMarkType)
		{
			list.Add(item.WorldPosition);
		}
		Vector val = Vector.Create();
		for (int num = 0; num < dynamicMarksByMarkType.Count; num++)
		{
			bool uiActive = true;
			for (int num2 = num + 1; num2 < dynamicMarksByMarkType.Count; num2++)
			{
				list[num2].Subtraction(list[num], val);
				if (val.IsNearlyZero(9.999999747378752E-05))
				{
					uiActive = false;
					break;
				}
			}
			if (MarkViewMap.TryGetValue(dynamicMarksByMarkType[num].MarkId, out TrapDefenseMarkView value))
			{
				value.SetUiActive(uiActive);
			}
		}
	}

	private void RefreshMap(int mapId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		Nullable trapDefenseMapConfigById = TrapDefenseConfig.Instance.GetTrapDefenseMapConfigById(mapId);
		if (!trapDefenseMapConfigById.HasValue)
		{
			RootItem.SetUIActive(false);
			return;
		}
		TrapDefenseMap value;
		string text;
		if (MapType != 0)
		{
			value = trapDefenseMapConfigById.Value;
			text = value.MapResourcePath;
		}
		else
		{
			value = trapDefenseMapConfigById.Value;
			text = value.MiniMapResourcePath;
		}
		string path = text;
		float scale;
		if (MapType != 0)
		{
			value = trapDefenseMapConfigById.Value;
			scale = value.MapScale;
		}
		else
		{
			value = trapDefenseMapConfigById.Value;
			scale = value.MiniMapScale;
		}
		Scale = scale;
		float[] array;
		if (MapType != 0)
		{
			value = trapDefenseMapConfigById.Value;
			array = value.GetBigMapUiOffsetArray();
		}
		else
		{
			value = trapDefenseMapConfigById.Value;
			array = value.GetUiOffsetArray();
		}
		float[] array2 = array;
		if (array2 != null && array2.Length >= 2)
		{
			UiOffset.Set((double)array2[0], (double)array2[1]);
		}
		else
		{
			UiOffset.Reset();
		}
		value = trapDefenseMapConfigById.Value;
		if (value.GetCenterOffsetArray() != null)
		{
			value = trapDefenseMapConfigById.Value;
			if (value.GetCenterOffsetArray().Length >= 2)
			{
				Vector2D centerOffset = CenterOffset;
				value = trapDefenseMapConfigById.Value;
				double num = value.GetCenterOffsetArray()[0];
				value = trapDefenseMapConfigById.Value;
				centerOffset.Set(num, (double)value.GetCenterOffsetArray()[1]);
				if (MapType == 1)
				{
					CenterOffset.MultiplyEqual(2.0);
				}
			}
		}
		AActor owner = ((UActorComponent)GetButton(7)).GetOwner();
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		UActorComponent obj2 = ((obj is UUIItem) ? obj : null);
		if (obj2 != null)
		{
			((UUIItem)obj2).SetAnchorOffset(UiOffset.ToUeVector2D(false));
		}
		SetTextureByPath(path, GetTexture(0));
		GetItem(1).SetUIActive(false);
		value = trapDefenseMapConfigById.Value;
		SetTextureByPath(value.MiniMapLightResourcePath, GetTexture(6));
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)Update, 50f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
			TimerId = null;
		}
		StopShowPhantomPreviewRoute();
		if (MapType == 0)
		{
			TrapDefenseModel.Instance.MapData.ClearAllSpline();
			TrapDefenseModel.Instance.MapData.ClearMapChanged();
		}
		foreach (KeyValuePair<int, TrapDefenseMarkView> item in MarkViewMap)
		{
			item.Value.Destroy();
		}
		MarkViewMap.Clear();
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.TrapDefenseActivityDataUpdate, (Action)SetUp);
		EventSystem.Instance.Add(EEventName.TrapDefenseMapMarkRemoved, (Delegate)new Action<int>(RemoveMark));
		EventSystem.Instance.Add(EEventName.TrapDefenseMapChanged, (Delegate)new Action<int>(OnChangeMap));
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.TrapDefenseActivityDataUpdate, (Action)SetUp);
		EventSystem.Instance.Remove(EEventName.TrapDefenseMapMarkRemoved, (Delegate)new Action<int>(RemoveMark));
		EventSystem.Instance.Remove(EEventName.TrapDefenseMapChanged, (Delegate)new Action<int>(OnChangeMap));
	}

	private void SetUp()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (TrapDefenseModel.Instance.MapData.MapId != 0)
		{
			RootItem.SetUIActive(true);
			CreateAllMarks();
			RefreshMap(TrapDefenseModel.Instance.MapData.MapId);
			ETowerDefenseEventProcessStatus processStatus = TowerDefenseEventController.Instance.ProcessStatus;
			OnTowerDefenseStepUpdate(processStatus);
		}
	}

	public override void Reset()
	{
		if (TimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
			TimerId = null;
		}
		base.Reset();
	}

	[AsyncStateMachine(typeof(_003CCreateAllMarks_003Ed__22))]
	private UniTask CreateAllMarks()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAllMarks_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAllMarks_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMark_003Ed__23))]
	private UniTask CreateMark(int markId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMark_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.markId = markId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMark_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Update(float deltaTime)
	{
		UpdateEnemyPosition();
		UpdateAllMarkItems();
		UpdatePointPositions();
	}

	private void UpdateAllMarkItems(bool force = false)
	{
		foreach (KeyValuePair<int, TrapDefenseMarkView> item in MarkViewMap)
		{
			TrapDefenseMarkView value = item.Value;
			if ((value.NeedUpdatePosition | force) && value.IsShow && value.GetMarkData() != null)
			{
				value.UpdatePosition(Scale, CenterOffset);
			}
		}
	}

	private void UpdateEnemyPosition()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseController.Instance.UpdateEnemyPositions();
		foreach (TrapDefenseMonsterMarkItem item in TrapDefenseModel.Instance.MapData.GetDynamicMarksByMarkType<TrapDefenseMonsterMarkItem>(TrapDefenseDefine.ETrapDefenseMarkType.Phantom))
		{
			if (MarkViewMap.TryGetValue(item.MarkId, out TrapDefenseMarkView value))
			{
				if (value.NeedUpdatePosition && value.IsShow && value.GetMarkData() != null)
				{
					value.UpdatePosition(Scale, CenterOffset);
				}
			}
			else
			{
				CreateMark(item.MarkId);
			}
		}
	}

	private void RemoveMark(int markId)
	{
		if (MarkViewMap.TryGetValue(markId, out TrapDefenseMarkView value))
		{
			value.Destroy();
			MarkViewMap.Remove(markId);
		}
	}

	private void OnChangeMap(int mapId)
	{
		RefreshMap(mapId);
	}

	private void ShowPhantomPreviewRoute()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		if (PreviewRouteTimerId == null)
		{
			PreviewRouteTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)GenerateRoutePreviewGroup, (float)TrapDefenseConfig.Instance.GetTrapDefenseRoutePreviewInterval(), 1f, (Stat)null, (string)null, true);
		}
	}

	private void GenerateRoutePreviewGroup(float deltaTime)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		List<TrapDefensePhantomPointMarkItem> dynamicMarksByMarkType = TrapDefenseModel.Instance.MapData.GetDynamicMarksByMarkType<TrapDefensePhantomPointMarkItem>(TrapDefenseDefine.ETrapDefenseMarkType.PhantomPoint);
		List<int> list = new List<int>();
		foreach (TrapDefensePhantomPointMarkItem item in dynamicMarksByMarkType)
		{
			if (item.IsActivated())
			{
				list.Add(item.SplineId);
			}
		}
		foreach (int item2 in list)
		{
			if (!SplinePointView.ContainsKey(item2))
			{
				SplinePointView[item2] = new List<List<TrapDefenseRoutePointView>>();
			}
			SplinePointView[item2].Add(new List<TrapDefenseRoutePointView>());
			List<List<TrapDefenseRoutePointView>> list2 = SplinePointView[item2];
			List<TrapDefenseRoutePointView> list3 = list2[list2.Count - 1];
			int trapDefenseRoutePointShootInterval = TrapDefenseConfig.Instance.GetTrapDefenseRoutePointShootInterval();
			for (int i = 0; i < TrapDefenseConfig.Instance.GetTrapDefenseRoutePointNum(); i++)
			{
				TrapDefenseRoutePointView trapDefenseRoutePointView = new TrapDefenseRoutePointView();
				trapDefenseRoutePointView.StartTimestamp = TimerSystem.GameplayTimeInstance.Now + (double)(trapDefenseRoutePointShootInterval * i);
				trapDefenseRoutePointView.Index = i;
				trapDefenseRoutePointView.CreateThenShowByPathAsync("/Game/Aki/UI/UIResources/UiFight/Prefabs/Activity/TowerDefense/DynMapPointIcon.DynMapPointIcon", GetItem(3));
				list3.Add(trapDefenseRoutePointView);
			}
		}
	}

	private void UpdatePointPositions()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		int trapDefenseRoutePreviewTime = TrapDefenseConfig.Instance.GetTrapDefenseRoutePreviewTime();
		foreach (KeyValuePair<int, List<List<TrapDefenseRoutePointView>>> item in SplinePointView)
		{
			int key = item.Key;
			List<List<TrapDefenseRoutePointView>> value = item.Value;
			USplineComponent splineComponent = TrapDefenseModel.Instance.MapData.GetSplineComponent(key);
			float splineLength = splineComponent.GetSplineLength();
			for (int i = 0; i < value.Count; i++)
			{
				List<TrapDefenseRoutePointView> list = value[i];
				List<TrapDefenseRoutePointView> list2 = new List<TrapDefenseRoutePointView>();
				for (int j = 0; j < list.Count; j++)
				{
					TrapDefenseRoutePointView trapDefenseRoutePointView = list[j];
					double num = TimerSystem.GameplayTimeInstance.Now - trapDefenseRoutePointView.StartTimestamp;
					if (num >= (double)trapDefenseRoutePreviewTime)
					{
						trapDefenseRoutePointView.Destroy();
						continue;
					}
					double num2 = (double)splineLength * Math.Min(trapDefenseRoutePreviewTime, num) / (double)trapDefenseRoutePreviewTime;
					FVectorDouble val = splineComponent.D_GetLocationAtDistanceAlongSpline((float)num2, (ESplineCoordinateSpace)1);
					trapDefenseRoutePointView.UpdatePosition(FVectorDouble.op_Implicit(ref val), Scale, CenterOffset);
					list2.Add(trapDefenseRoutePointView);
				}
				value[i] = list2;
			}
		}
	}

	private void StopShowPhantomPreviewRoute()
	{
		StopSplineTimers();
		ClearPreviewRoute();
		if (MapType == 0)
		{
			TrapDefenseModel.Instance.MapData.ClearAllSpline();
		}
	}

	private void StopSplineTimers()
	{
		if (PreviewRouteTimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(PreviewRouteTimerId);
			PreviewRouteTimerId = null;
		}
	}

	private void ClearPreviewRoute()
	{
		foreach (List<List<TrapDefenseRoutePointView>> value in SplinePointView.Values)
		{
			foreach (List<TrapDefenseRoutePointView> item in value)
			{
				foreach (TrapDefenseRoutePointView item2 in item)
				{
					item2.Destroy();
				}
			}
		}
		SplinePointView.Clear();
	}

	private void OpenMap()
	{
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseMapView);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] != "DynActivityTowerMap")
		{
			return null;
		}
		UUIItem guideUiItem = GetGuideUiItem("0");
		if (guideUiItem == null)
		{
			return null;
		}
		UUIButtonComponent? button = GetButton(7);
		UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).GetRootComponent() : null);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, guideUiItem };
	}
}
