using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ArtemisQteProgressItem : UiPanelBase
{
	private class EComponents
	{
		public const int Setoff1Texture1 = 0;

		public const int Setoff1Texture2 = 1;

		public const int Setoff1Texture3 = 2;

		public const int ClickPointPnl = 3;

		public const int ControlBar = 4;

		public const int ProgressPercebtText = 5;

		public const int RotationBarPnl = 6;

		public const int PointRotationPnl = 7;

		public const int PnlClickPointLayout = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGenerateAreaWithTexture_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtemisQteProgressItem _003C_003E4__this;

		public int startIndex;

		public int areaSize;

		public EArtemisAreaType areaType;

		public int continuousIndex;

		private ArtemisQteRingSingleItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisQteProgressItem artemisQteProgressItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					_003Citem_003E5__2 = null;
					if (artemisQteProgressItem.CachedTexture.Count > 0)
					{
						int index = artemisQteProgressItem.CachedTexture.Count - 1;
						_003Citem_003E5__2 = artemisQteProgressItem.CachedTexture[index];
						artemisQteProgressItem.CachedTexture.RemoveAt(index);
					}
					if (_003Citem_003E5__2 != null)
					{
						goto IL_00fc;
					}
					_003Citem_003E5__2 = new ArtemisQteRingSingleItem();
					UUIItem item = artemisQteProgressItem.GetItem(3);
					UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)artemisQteProgressItem.GetItem(8));
					UniTask val2 = _003Citem_003E5__2.CreateByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGenerateAreaWithTexture_003Ed__54>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				goto IL_00fc;
				IL_00fc:
				int num2 = ArtemisQteDefine.FixedCellIndex(startIndex);
				int endCellIndex = ArtemisQteDefine.FixedCellIndex(num2 + areaSize - 1);
				int num3 = (num2 - 1) * 10;
				_003Citem_003E5__2.InitItem();
				_003Citem_003E5__2.SetRotation(-num3);
				_003Citem_003E5__2.SetFill((float)areaSize / 36f);
				_003Citem_003E5__2.SetType(areaType);
				switch (areaType)
				{
				case EArtemisAreaType.QteArea:
					artemisQteProgressItem.RingInfo.AddQteArea(continuousIndex, num2, endCellIndex);
					artemisQteProgressItem.QteAreaTextures[continuousIndex] = _003Citem_003E5__2;
					break;
				case EArtemisAreaType.PerfectArea:
					artemisQteProgressItem.RingInfo.AddPerfectArea(continuousIndex, num2, endCellIndex);
					artemisQteProgressItem.PerfectAreaTextures[continuousIndex] = _003Citem_003E5__2;
					_003Citem_003E5__2.GetRootItem().SetAsLastHierarchy();
					break;
				}
				_003Citem_003E5__2.SetUiActive(visibility: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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
	private struct _003CGenerateQteArea_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtemisQteProgressItem _003C_003E4__this;

		public int continuousIndex;

		public int startIndex;

		public int areaSize;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisQteProgressItem artemisQteProgressItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0190;
					}
					val2 = artemisQteProgressItem.GenerateAreaWithTexture(continuousIndex, EArtemisAreaType.QteArea, startIndex, areaSize);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGenerateQteArea_003Ed__55>(ref val, ref this);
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
				artemisQteProgressItem.PlayCacheAnim(EArtemisAreaType.QteArea, continuousIndex);
				ArtemisQte value = ArtemisActivityConfig.Instance.GetArtemisQteConfigById(artemisQteProgressItem.GamePlayId).Value;
				if ((float)artemisQteProgressItem.RandomRangeInt(0, 100) <= artemisQteProgressItem.GameInfo.PerfectAppearRate)
				{
					int num2 = Math.Min(areaSize, value.PerfectSize);
					int num3 = startIndex;
					int num4 = (startIndex + num2) % 36;
					int num5;
					if (num4 >= num3)
					{
						num5 = artemisQteProgressItem.RandomRangeInt(num3, num4 - num2 + 1);
					}
					else
					{
						int num6 = num3 + num2 - 1;
						num5 = artemisQteProgressItem.RandomRangeInt(num3, num6 - num2 + 1) % 36;
					}
					val2 = artemisQteProgressItem.GenerateAreaWithTexture(continuousIndex, EArtemisAreaType.PerfectArea, num5, num2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGenerateQteArea_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_0190;
				}
				goto end_IL_000e;
				IL_0190:
				val.GetResult();
				artemisQteProgressItem.PlayCacheAnim(EArtemisAreaType.PerfectArea, continuousIndex);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSpawnBgArea_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtemisQteProgressItem _003C_003E4__this;

		private ArtemisQteRingBgSingleItem _003CsingleBgItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisQteProgressItem artemisQteProgressItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				}
				if (num != 1)
				{
					UUIItem item = artemisQteProgressItem.GetItem(3);
					UniTask val2;
					if (artemisQteProgressItem.RingInfo.IsWholeRing)
					{
						_003CsingleBgItem_003E5__2 = new ArtemisQteRingBgSingleItem(1, 36, isWholeRing: true);
						val2 = _003CsingleBgItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSpawnBgArea_003Ed__63>(ref val, ref this);
							return;
						}
						goto IL_00a7;
					}
					ArtemisQte value = ArtemisActivityConfig.Instance.GetArtemisQteConfigById(artemisQteProgressItem.GamePlayId).Value;
					List<int[]> list = new List<int[]>();
					for (int i = 0; i < value.InvalidAreaLength; i++)
					{
						Nullable val3 = value.InvalidArea(i);
						if (val3.HasValue)
						{
							IntArray value2 = val3.Value;
							int[] array = value2.ArrayInt();
							if (array != null && array.Length >= 2)
							{
								list.Add(new int[2]
								{
									array[0],
									array[1]
								});
							}
						}
					}
					list.Sort((int[] a, int[] b) => a[0].CompareTo(b[0]));
					int startCellIndex = ArtemisQteDefine.FixedCellIndex(list[list.Count - 1][1] + 1);
					List<int[]>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int[] current = enumerator.Current;
							int num2 = current[0];
							int num3 = current[1];
							artemisQteProgressItem.RingInfo.AddValidArea(startCellIndex, ArtemisQteDefine.FixedCellIndex(num2 - 1));
							startCellIndex = ArtemisQteDefine.FixedCellIndex(num3 + 1);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<RingArea> validAreas = artemisQteProgressItem.RingInfo.GetValidAreas();
					List<UniTask> list2 = new List<UniTask>();
					List<RingArea>.Enumerator enumerator2 = validAreas.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							RingArea current2 = enumerator2.Current;
							int startCellIndex2 = current2.StartCellIndex;
							int endCellIndex = current2.EndCellIndex;
							ArtemisQteRingBgSingleItem artemisQteRingBgSingleItem = new ArtemisQteRingBgSingleItem(startCellIndex2, endCellIndex, isWholeRing: false);
							UUIItem val4 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)artemisQteProgressItem.GetItem(8));
							list2.Add(artemisQteRingBgSingleItem.CreateThenShowByActorAsync(((UActorComponent)val4).GetOwner()));
							artemisQteProgressItem.BgItemList.Add(artemisQteRingBgSingleItem);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSpawnBgArea_003Ed__63>(ref val, ref this);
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
				goto end_IL_000e;
				IL_00a7:
				val.GetResult();
				artemisQteProgressItem.BgItemList.Add(_003CsingleBgItem_003E5__2);
				_003CsingleBgItem_003E5__2?.SetType(EArtemisAreaType.BlankArea);
				artemisQteProgressItem.RingInfo.AddValidArea(1, 36);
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

	private const int MIN_ANIM_TIME = 100;

	private const int PROGRESS_START_ANGLE = -53;

	private const int PROGRESS_END_ANGLE = 0;

	private const int PAUSE_TIME = 0;

	private static readonly int YAW_MAX_ANGLE = 720;

	protected int GamePlayId;

	protected ArtemisQteGameInfo GameInfo;

	protected ArtemisQteRingInfo? RingInfo;

	private readonly Rotator CurrentRotator = Rotator.Create();

	private readonly Rotator CurrentFillAmountRotator = Rotator.Create();

	private readonly Rotator AnimRotator = Rotator.Create();

	private bool InAnim;

	private int CurrentAnimTime;

	private float AnimStartProgress;

	private int AnimTime;

	private float ArrowActiveStartYawAngle;

	private float ArrowActiveEndYawAngle;

	protected EArtemisRotateMode RotateMode;

	protected float PeriodAlphaTotalTime;

	protected float PeriodAlphaCurrentTime;

	private readonly Dictionary<int, ArtemisQteRingSingleItem> QteAreaTextures = new Dictionary<int, ArtemisQteRingSingleItem>();

	private readonly Dictionary<int, ArtemisQteRingSingleItem> PerfectAreaTextures = new Dictionary<int, ArtemisQteRingSingleItem>();

	private readonly List<ArtemisQteRingSingleItem> CachedTexture = new List<ArtemisQteRingSingleItem>();

	private string? AllAreaPlayingSequenceName;

	private string? OncePlayingSequenceName;

	private readonly List<ArtemisQteRingBgSingleItem> BgItemList = new List<ArtemisQteRingBgSingleItem>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		GetItem(3).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		BgItemList.Clear();
		QteAreaTextures.Clear();
		PerfectAreaTextures.Clear();
		CachedTexture.Clear();
	}

	public void Init(int gamePlayId, ArtemisQteGameInfo gameInfo)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		GameInfo = gameInfo;
		RingInfo = GameInfo.GetRingInfo();
		GamePlayId = gamePlayId;
		ArtemisQte value = ArtemisActivityConfig.Instance.GetArtemisQteConfigById(GamePlayId).Value;
		AnimTime = Math.Max(value.HitColdTime, 100);
		float num = value.HiddenInterval(0);
		float num2 = value.HiddenInterval(1);
		float num3 = 2f * num + num2;
		if (num3 > 0f)
		{
			PeriodAlphaTotalTime = num3;
		}
	}

	public void InitRing()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		RingInfo.ClearValidAreas();
		UniTaskExtensions.Forget(SpawnBgArea());
		InitAllQteAreas();
		float cursorSpeed = GameInfo.CursorSpeed;
		float ringSpeed = GameInfo.RingSpeed;
		if (!(cursorSpeed > 0f) || !(ringSpeed > 0f))
		{
			RotateMode = ((!(cursorSpeed > 0f)) ? EArtemisRotateMode.Ring : EArtemisRotateMode.Arrow);
		}
	}

	public void OnTick(float delta)
	{
		float currentProgress = GetCurrentProgress();
		RefreshAnimProgress(currentProgress, delta);
		RefreshProgress(currentProgress);
		RefreshArrow(delta);
	}

	private void RefreshArrow(float delta)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		if (GameInfo.IsGamePause())
		{
			return;
		}
		float cursorSpeed = GameInfo.CursorSpeed;
		float ringSpeed = GameInfo.RingSpeed;
		float cursorSpeed2 = ((RotateMode == EArtemisRotateMode.Arrow) ? cursorSpeed : ringSpeed);
		ArtemisQteRingInfo? ringInfo = RingInfo;
		int direction = ((ringInfo == null || ringInfo.ArrowDirection != EArrowDirection.Clockwise) ? 1 : (-1));
		float deltaSecond = delta / 1000f;
		CurrentRotator.Yaw = GetRotatorYaw(direction, cursorSpeed2, deltaSecond);
		UUIItem item = GetItem(7);
		switch (RotateMode)
		{
		case EArtemisRotateMode.Arrow:
			if (item != null)
			{
				FRotator val2 = CurrentRotator.ToUeRotator();
				item.SetUIRelativeRotation(ref val2);
			}
			RingInfo.CurrentArrowStayCellIndex = GetCurrentArrowStayCellIndex();
			break;
		case EArtemisRotateMode.Ring:
			foreach (ArtemisQteRingBgSingleItem bgItem in BgItemList)
			{
				UUIItem val = bgItem?.GetRootItem();
				if (val != null && val.IsUIActiveSelf())
				{
					FRotator val2 = CurrentRotator.ToUeRotator();
					val.SetUIRelativeRotation(ref val2);
				}
			}
			foreach (int key in RingInfo.GetQteAreas().Keys)
			{
				UUIItem qteAreaTexture = GetQteAreaTexture(key);
				FRotator val2 = CurrentRotator.ToUeRotator();
				qteAreaTexture.SetUIRelativeRotation(ref val2);
			}
			foreach (int key2 in RingInfo.GetPerfectAreas().Keys)
			{
				UUIItem perfectAreaTexture = GetPerfectAreaTexture(key2);
				FRotator val2 = CurrentRotator.ToUeRotator();
				perfectAreaTexture.SetUIRelativeRotation(ref val2);
			}
			RingInfo.CurrentArrowStayCellIndex = 36 - GetCurrentArrowStayCellIndex() + 1;
			break;
		}
		if (!(PeriodAlphaTotalTime > 0f))
		{
			return;
		}
		float alphaInAlphaPeriod = GetAlphaInAlphaPeriod(PeriodAlphaCurrentTime);
		foreach (int key3 in RingInfo.GetQteAreas().Keys)
		{
			GetQteAreaTexture(key3).SetAlpha(alphaInAlphaPeriod);
		}
		foreach (int key4 in RingInfo.GetPerfectAreas().Keys)
		{
			GetPerfectAreaTexture(key4).SetAlpha(alphaInAlphaPeriod);
		}
		PeriodAlphaCurrentTime += delta;
		if (PeriodAlphaCurrentTime >= PeriodAlphaTotalTime)
		{
			PeriodAlphaCurrentTime = 0f;
		}
	}

	private float GetAlphaInAlphaPeriod(float currentTime)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		ArtemisQte value = ArtemisActivityConfig.Instance.GetArtemisQteConfigById(GamePlayId).Value;
		float num = value.HiddenInterval(0);
		float num2 = value.HiddenInterval(1);
		float num3 = value.HiddenInterval(2);
		float num4 = (num2 - num3) / 2f;
		if (currentTime < num)
		{
			return 1f;
		}
		if (currentTime < num + num4)
		{
			return 1f - (currentTime - num) / num4;
		}
		if (currentTime < num + num4 + num3)
		{
			return 0f;
		}
		if (currentTime < num + num2)
		{
			return (currentTime - num - num4 - num3) / num4;
		}
		return 1f;
	}

	private int GetCurrentArrowStayCellIndex()
	{
		return (int)(Math.Floor(Math.Abs(CurrentRotator.Yaw) % 360f / 10f) + 1.0);
	}

	private float GetRotatorYaw(int direction, float cursorSpeed, float deltaSecond)
	{
		float yaw = CurrentRotator.Yaw;
		ArtemisQteRingInfo? ringInfo = RingInfo;
		if (ringInfo != null && ringInfo.IsWholeRing)
		{
			yaw += (float)direction * (cursorSpeed * deltaSecond);
		}
		else
		{
			yaw += (float)direction * (cursorSpeed * deltaSecond);
			if (yaw < ArrowActiveEndYawAngle)
			{
				yaw = ArrowActiveEndYawAngle + 1f;
				RingInfo.OnArrowDirectionReverse();
			}
			if (yaw > ArrowActiveStartYawAngle)
			{
				yaw = ArrowActiveStartYawAngle;
				RingInfo.OnArrowDirectionReverse();
			}
		}
		if (yaw > 0f)
		{
			yaw -= 360f;
		}
		return yaw % (float)YAW_MAX_ANGLE;
	}

	public void OnAreaClick(EArtemisAreaType areaType, ContinuousRingArea? area)
	{
		switch (areaType)
		{
		case EArtemisAreaType.BlankArea:
			AllAreaPlayingSequenceName = null;
			PlayAnim("Miss");
			break;
		case EArtemisAreaType.QteArea:
			PeriodAlphaCurrentTime = 0f;
			AllAreaPlayingSequenceName = null;
			OncePlayingSequenceName = "Success";
			StopTargetPlayingSequence("Perfect");
			StopTargetPlayingSequence("Perfect_Light");
			if (area != null)
			{
				AnyTargetPlayAnim(areaType, "Success", area.ContinuousIndex, needStop: true);
			}
			break;
		case EArtemisAreaType.PerfectArea:
			PeriodAlphaCurrentTime = 0f;
			AllAreaPlayingSequenceName = "Perfect";
			OncePlayingSequenceName = "Perfect_Light";
			PlayAnim("Perfect");
			if (area != null)
			{
				AnyTargetPlayAnim(areaType, "Perfect_Light", area.ContinuousIndex, needStop: false);
			}
			break;
		}
	}

	public void PlayAnim(string sequenceName)
	{
		foreach (ArtemisQteRingSingleItem value in QteAreaTextures.Values)
		{
			value?.PlayAnim(sequenceName);
		}
		foreach (ArtemisQteRingSingleItem value2 in PerfectAreaTextures.Values)
		{
			value2?.PlayAnim(sequenceName);
		}
	}

	public void StopTargetPlayingSequence(string sequenceName)
	{
		foreach (ArtemisQteRingSingleItem value in QteAreaTextures.Values)
		{
			value?.StopPlayingSequence(sequenceName);
		}
		foreach (ArtemisQteRingSingleItem value2 in PerfectAreaTextures.Values)
		{
			value2?.StopPlayingSequence(sequenceName);
		}
	}

	public void AnyTargetPlayAnim(EArtemisAreaType areaType, string sequenceName, int continuousIndex, bool needStop)
	{
		if (areaType == EArtemisAreaType.PerfectArea)
		{
			foreach (KeyValuePair<int, ArtemisQteRingSingleItem> perfectAreaTexture in PerfectAreaTextures)
			{
				if (PerfectAreaTextures.Count <= 1)
				{
					RingSingleItemPlayAnim(perfectAreaTexture.Value, sequenceName, needStop);
					break;
				}
				if (perfectAreaTexture.Key != continuousIndex)
				{
					RingSingleItemPlayAnim(perfectAreaTexture.Value, sequenceName, needStop);
					break;
				}
			}
			return;
		}
		foreach (KeyValuePair<int, ArtemisQteRingSingleItem> qteAreaTexture in QteAreaTextures)
		{
			if (QteAreaTextures.Count > 1)
			{
				if (qteAreaTexture.Key != continuousIndex)
				{
					RingSingleItemPlayAnim(qteAreaTexture.Value, sequenceName, needStop);
					break;
				}
				continue;
			}
			RingSingleItemPlayAnim(qteAreaTexture.Value, sequenceName, needStop);
			break;
		}
	}

	private void RingSingleItemPlayAnim(ArtemisQteRingSingleItem item, string sequenceName, bool needStop)
	{
		if (item != null)
		{
			if (needStop)
			{
				item.PlayAnim(sequenceName);
			}
			else
			{
				item.PlayLevelSequenceByName(sequenceName);
			}
		}
	}

	private void PlayCacheAnim(EArtemisAreaType areaType, int continuousIndex)
	{
		ArtemisQteRingSingleItem artemisQteRingSingleItem;
		if (areaType != EArtemisAreaType.PerfectArea)
		{
			artemisQteRingSingleItem = (QteAreaTextures.TryGetValue(continuousIndex, out ArtemisQteRingSingleItem value) ? value : null);
		}
		else
		{
			artemisQteRingSingleItem = (PerfectAreaTextures.TryGetValue(continuousIndex, out ArtemisQteRingSingleItem value2) ? value2 : null);
		}
		if (artemisQteRingSingleItem != null)
		{
			if (AllAreaPlayingSequenceName != null)
			{
				artemisQteRingSingleItem.PlayAnim(AllAreaPlayingSequenceName);
			}
			if (OncePlayingSequenceName != null)
			{
				artemisQteRingSingleItem.PlayLevelSequenceByName(OncePlayingSequenceName);
				OncePlayingSequenceName = null;
			}
		}
	}

	private void RefreshProgress(float progress)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		int value = (int)Math.Ceiling(progress * 100f);
		GetText(5).SetText($"{value}%", true);
		CurrentFillAmountRotator.Yaw = MathUtils.Instance.Lerp(-53f, 0f, progress);
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			FRotator val = CurrentFillAmountRotator.ToUeRotator();
			item.SetUIRelativeRotation(ref val);
		}
	}

	private void RefreshAnimProgress(float currentProgress, float delta)
	{
		float num = currentProgress;
		if (InAnim)
		{
			CurrentAnimTime += (int)delta;
			if (0 < CurrentAnimTime && CurrentAnimTime <= AnimTime)
			{
				float num2 = (float)CurrentAnimTime / (float)AnimTime;
				num = MathUtils.Instance.Lerp(AnimStartProgress, currentProgress, num2);
			}
			else
			{
				InAnim = false;
				num = currentProgress;
			}
		}
		AnimRotator.Yaw = MathUtils.Instance.Lerp(-53f, 0f, num);
	}

	public void OnArrowStayAreaUpdate(int relativeValidAreaIndex)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		List<RingArea> validAreas = GameInfo.GetRingInfo().GetValidAreas();
		if (relativeValidAreaIndex >= 0 && relativeValidAreaIndex < validAreas.Count)
		{
			RingArea ringArea = validAreas[relativeValidAreaIndex];
			ArrowActiveStartYawAngle = -Math.Max(ringArea.StartCellIndex - 1, 0) * 10;
			ArrowActiveEndYawAngle = -ringArea.EndCellIndex * 10;
			if (ArrowActiveEndYawAngle >= ArrowActiveStartYawAngle)
			{
				ArrowActiveEndYawAngle -= 360f;
			}
			switch (ringArea.ArrowDirection)
			{
			case EArrowDirection.Clockwise:
				CurrentRotator.Yaw = ArrowActiveStartYawAngle;
				break;
			case EArrowDirection.Anticlockwise:
				CurrentRotator.Yaw = ArrowActiveEndYawAngle;
				break;
			}
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				FRotator val = CurrentRotator.ToUeRotator();
				item.SetUIRelativeRotation(ref val);
			}
		}
	}

	private float GetCurrentProgress()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int currentScore = GameInfo.CurrentScore;
		ArtemisQte value = ArtemisActivityConfig.Instance.GetArtemisQteConfigById(GamePlayId).Value;
		int maxScore = value.MaxScore;
		return MathUtils.Instance.Clamp((float)currentScore / (float)maxScore, 0f, 1f);
	}

	public void StartAnimProgress()
	{
		AnimStartProgress = GetCurrentProgress();
		CurrentAnimTime = 0;
		InAnim = true;
	}

	public void EnterNextRound()
	{
		AnimStartProgress = 0f;
	}

	private int GetAreaRandomSize(int[] rangeConfig)
	{
		int result = 3;
		if (rangeConfig != null && rangeConfig.Length >= 2)
		{
			result = RandomRangeInt(rangeConfig[0], rangeConfig[1]);
		}
		return result;
	}

	private int RandomRangeInt(int start, int end)
	{
		return Math.Min(end, (int)Math.Floor(MathUtils.Instance.GetRandomRange((double)start, (double)(end + 1))));
	}

	public void ResetArea(int continuousIndex, EArtemisAreaType areaType)
	{
		switch (areaType)
		{
		case EArtemisAreaType.QteArea:
		{
			RingInfo.RemoveQteArea(continuousIndex);
			if (QteAreaTextures.TryGetValue(continuousIndex, out ArtemisQteRingSingleItem value2))
			{
				value2.SetUiActive(visibility: false);
				CachedTexture.Add(value2);
				QteAreaTextures.Remove(continuousIndex);
			}
			break;
		}
		case EArtemisAreaType.PerfectArea:
		{
			RingInfo.RemovePerfectArea(continuousIndex);
			if (PerfectAreaTextures.TryGetValue(continuousIndex, out ArtemisQteRingSingleItem value))
			{
				value.SetUiActive(visibility: false);
				CachedTexture.Add(value);
				PerfectAreaTextures.Remove(continuousIndex);
			}
			break;
		}
		}
	}

	public void ResetAreaInLink(int continuousIndex, EArtemisAreaType areaType)
	{
		switch (areaType)
		{
		case EArtemisAreaType.QteArea:
			ResetArea(continuousIndex, EArtemisAreaType.QteArea);
			if (PerfectAreaTextures.ContainsKey(continuousIndex))
			{
				ResetArea(continuousIndex, EArtemisAreaType.PerfectArea);
			}
			break;
		case EArtemisAreaType.PerfectArea:
			ResetArea(continuousIndex, EArtemisAreaType.PerfectArea);
			ResetArea(continuousIndex, EArtemisAreaType.QteArea);
			break;
		}
	}

	public void ResetAllArea()
	{
		foreach (int item in new List<int>(QteAreaTextures.Keys))
		{
			ResetArea(item, EArtemisAreaType.QteArea);
		}
		foreach (int item2 in new List<int>(PerfectAreaTextures.Keys))
		{
			ResetArea(item2, EArtemisAreaType.PerfectArea);
		}
	}

	[AsyncStateMachine(typeof(_003CGenerateAreaWithTexture_003Ed__54))]
	private UniTask GenerateAreaWithTexture(int continuousIndex, EArtemisAreaType areaType, int startIndex, int areaSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CGenerateAreaWithTexture_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.continuousIndex = continuousIndex;
		obj.areaType = areaType;
		obj.startIndex = startIndex;
		obj.areaSize = areaSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGenerateAreaWithTexture_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGenerateQteArea_003Ed__55))]
	private UniTask GenerateQteArea(int continuousIndex, int startIndex, int areaSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CGenerateQteArea_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.continuousIndex = continuousIndex;
		obj.startIndex = startIndex;
		obj.areaSize = areaSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGenerateQteArea_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SpawnAreaAtValidArea(int continuousIndex, RingArea validArea)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		int startCellIndex = validArea.StartCellIndex;
		int endCellIndex = validArea.EndCellIndex;
		ArtemisQte value = ArtemisActivityConfig.Instance.GetArtemisQteConfigById(GamePlayId).Value;
		int num = ArtemisQteDefine.CalculateCellSize(startCellIndex, endCellIndex);
		int[] randomAreaArray = value.GetRandomAreaArray();
		int areaRandomSize = GetAreaRandomSize(randomAreaArray ?? Array.Empty<int>());
		if (num <= areaRandomSize)
		{
			UniTaskExtensions.Forget(GenerateQteArea(continuousIndex, startCellIndex, num));
		}
		else if (endCellIndex >= startCellIndex)
		{
			int startIndex = RandomRangeInt(startCellIndex, endCellIndex - areaRandomSize + 1);
			UniTaskExtensions.Forget(GenerateQteArea(continuousIndex, startIndex, areaRandomSize));
		}
		else
		{
			int num2 = startCellIndex + num - 1;
			int startIndex2 = RandomRangeInt(startCellIndex, num2 - areaRandomSize + 1) % 36;
			UniTaskExtensions.Forget(GenerateQteArea(continuousIndex, startIndex2, areaRandomSize));
		}
	}

	private void SpawnWholeRingAllArea()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		int num = (RingInfo.GetQteAreas().TryGetValue(0, out ContinuousRingArea value) ? value.StartCellIndex : 0);
		ArtemisQte value2 = ArtemisActivityConfig.Instance.GetArtemisQteConfigById(GamePlayId).Value;
		ResetAllArea();
		float num2 = 36f / (float)value2.MultiBoxGroup;
		if (num2 != (float)(int)num2)
		{
			return;
		}
		int multiBoxGroup = value2.MultiBoxGroup;
		int num3 = RandomRangeInt(1, 36);
		if (multiBoxGroup == 1 && num != 0)
		{
			int[] randomAreaArray = value2.GetRandomAreaArray();
			int areaRandomSize = GetAreaRandomSize(randomAreaArray ?? Array.Empty<int>());
			int startIndex = (num + 18) % 36;
			UniTaskExtensions.Forget(GenerateQteArea(0, startIndex, areaRandomSize));
			return;
		}
		for (int i = 0; i < multiBoxGroup; i++)
		{
			int[] randomAreaArray2 = value2.GetRandomAreaArray();
			int areaRandomSize2 = GetAreaRandomSize(randomAreaArray2 ?? Array.Empty<int>());
			int startIndex2 = i * (int)num2 + num3 + 1;
			UniTaskExtensions.Forget(GenerateQteArea(i, startIndex2, areaRandomSize2));
		}
	}

	private void SpawnIncompleteRingAllArea()
	{
		ResetAllArea();
		List<RingArea> list = RingInfo?.GetValidAreas();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				SpawnAreaAtValidArea(i, list[i]);
			}
		}
	}

	public void InitAllQteAreas()
	{
		ArtemisQteRingInfo? ringInfo = RingInfo;
		if (ringInfo != null && ringInfo.IsWholeRing)
		{
			SpawnWholeRingAllArea();
		}
		else
		{
			SpawnIncompleteRingAllArea();
		}
	}

	public void SpawnContinuousArea(int continuousIndex, EArtemisAreaType type = EArtemisAreaType.QteArea)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		ArtemisQteRingInfo? ringInfo = RingInfo;
		if (ringInfo != null && ringInfo.IsWholeRing)
		{
			ArtemisQte value = ArtemisActivityConfig.Instance.GetArtemisQteConfigById(GamePlayId).Value;
			switch ((EArtemisQteAreaRefreshMode)value.RefreshType)
			{
			case EArtemisQteAreaRefreshMode.Any:
				SpawnWholeRingAllArea();
				break;
			case EArtemisQteAreaRefreshMode.All:
				ResetAreaInLink(continuousIndex, type);
				if (RingInfo.GetQteAreas().Count == 0)
				{
					SpawnWholeRingAllArea();
				}
				break;
			case EArtemisQteAreaRefreshMode.Never:
				break;
			}
		}
		else
		{
			List<RingArea> validAreas = RingInfo.GetValidAreas();
			ResetAreaInLink(continuousIndex, type);
			SpawnAreaAtValidArea(continuousIndex, validAreas[continuousIndex]);
		}
	}

	public UUIItem GetQteAreaTexture(int continuousIndex)
	{
		return QteAreaTextures[continuousIndex].GetRootItem();
	}

	public UUIItem GetPerfectAreaTexture(int continuousIndex)
	{
		return PerfectAreaTextures[continuousIndex].GetRootItem();
	}

	[AsyncStateMachine(typeof(_003CSpawnBgArea_003Ed__63))]
	public UniTask SpawnBgArea()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSpawnBgArea_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSpawnBgArea_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetCurrentPlayingSequenceName(string? sequenceName)
	{
		AllAreaPlayingSequenceName = sequenceName;
	}
}
