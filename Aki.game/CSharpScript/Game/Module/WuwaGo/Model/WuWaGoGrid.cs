using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Model;

public class WuWaGoGrid(Vector coordinate, Rotator rotator, EGridShape gridShape, IWuWaGoGridLinkData gridLinkConfig, IWuWaGoGridLinkData? gearLinkConfig = null, Vector? attachedCubeCoordinate = null) : WuWaGoBaseUnit(coordinate, rotator)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreate_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public WuWaGoGrid _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGrid wuWaGoGrid = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = wuWaGoGrid.CreateAppliqueActor().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreate_003Ed__62>(ref val, ref this);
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
				result = true;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAppliqueActor_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public WuWaGoGrid _003C_003E4__this;

		private Vector _003CinitPosition_003E5__2;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGrid wuWaGoGrid = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f9;
				}
				if ((int)wuWaGoGrid.GridLinkConfig.GridLinkType != 0)
				{
					AActor? applique = wuWaGoGrid.Applique;
					if (applique != null && ((UnrealObject)applique).IsValid())
					{
						WuWaGoFactory.DestroyApplique(wuWaGoGrid.Applique);
						wuWaGoGrid.Applique = null;
					}
					WuWaGoGameData gameData = WuWaGoModel.Instance.GameData;
					_003CinitPosition_003E5__2 = WuWaGoUtil.GetWorldPositionByCoordinate(gameData.OriginTransform, wuWaGoGrid.Coordinate);
					Rotator worldRotator = WuWaGoUtil.GetWorldRotator(gameData.OriginTransform, wuWaGoGrid.GetLinkRotator());
					val = WuWaGoFactory.CreateGridLinkApplique(wuWaGoGrid.GridLinkConfig.GridLinkType, _003CinitPosition_003E5__2, worldRotator, gameData.PlaneMeshCache).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CCreateAppliqueActor_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_00f9;
				}
				result = true;
				goto end_IL_000e;
				IL_00f9:
				AActor result2 = val.GetResult();
				if (result2 == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("id", wuWaGoGrid.Id);
					buffer[1] = ("InitPosition", _003CinitPosition_003E5__2);
					instance.Error((ELogModule)348, (ELogAuthor)19, "创建Grid贴花失败", (ReadOnlySpan<(string, object)>)buffer);
					result = false;
				}
				else
				{
					wuWaGoGrid.Applique = result2;
					result = true;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CinitPosition_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CinitPosition_003E5__2 = null;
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

	private readonly List<Vector> OpeningDirections = new List<Vector>();

	private readonly List<Vector> GearOpeningDirections = new List<Vector>();

	private readonly List<Vector> LinkDirections = new List<Vector>();

	private readonly List<Vector> GearLinkDirectionsInternal = new List<Vector>();

	private bool HasGearPathInternal;

	private IWallFrame? WallFrameInfo;

	[StaticVariableRuleIgnore]
	private static readonly Vector ProbeBufferTemp = Vector.Create();

	private const int MAX_CUBE_STACK_PROBE = 16;

	private const float GRID_COORDINATE_EPSILON = 0.0001f;

	private int OccupiedUnit;

	private readonly HashSet<WuWaGoGridOccupiedUnitChangedListener> OccupiedUnitChangedListeners = new HashSet<WuWaGoGridOccupiedUnitChangedListener>();

	private readonly HashSet<IWuWaGoGridMoveParticipant> MoveParticipants = new HashSet<IWuWaGoGridMoveParticipant>();

	private int EntityPbDataIdValue;

	private Nullable EntityTypeValue;

	private readonly List<int> AttachedGameplayEntityPbDataIdsValue = new List<int>();

	public EGridShape GridShape = gridShape;

	public IWuWaGoGridLinkData GridLinkConfig = gridLinkConfig;

	public IWuWaGoGridLinkData? GearLinkConfig = gearLinkConfig;

	public Vector? AttachedCubeCoordinate = attachedCubeCoordinate;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EWuWaGoGridRotationType, float> RotationTypeToAngle = new Dictionary<EWuWaGoGridRotationType, float>
	{
		{
			(EWuWaGoGridRotationType)0,
			0f
		},
		{
			(EWuWaGoGridRotationType)1,
			90f
		},
		{
			(EWuWaGoGridRotationType)3,
			180f
		},
		{
			(EWuWaGoGridRotationType)2,
			270f
		}
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EWuWaGoGridLinkType, IReadOnlyList<Vector>> BaseOpeningPatterns = new Dictionary<EWuWaGoGridLinkType, IReadOnlyList<Vector>>
	{
		{
			(EWuWaGoGridLinkType)0,
			new List<Vector>()
		},
		{
			(EWuWaGoGridLinkType)1,
			new List<Vector> { Vector.ForwardVectorProxy }
		},
		{
			(EWuWaGoGridLinkType)2,
			new List<Vector>
			{
				Vector.ForwardVectorProxy,
				Vector.RightVectorProxy
			}
		},
		{
			(EWuWaGoGridLinkType)4,
			new List<Vector>
			{
				Vector.ForwardVectorProxy,
				Vector.BackwardVectorProxy
			}
		},
		{
			(EWuWaGoGridLinkType)3,
			new List<Vector>
			{
				Vector.ForwardVectorProxy,
				Vector.RightVectorProxy,
				Vector.BackwardVectorProxy
			}
		},
		{
			(EWuWaGoGridLinkType)5,
			new List<Vector>
			{
				Vector.ForwardVectorProxy,
				Vector.RightVectorProxy,
				Vector.BackwardVectorProxy,
				Vector.LeftVectorProxy
			}
		}
	};

	public override bool Actionable => false;

	public override bool MoveAbility => false;

	public AActor? Applique { get; private set; }

	public EntityHandle? EntityHandle => CreatureModel.Instance.GetEntityByPbDataId(EntityPbDataIdValue);

	public SceneItemMoveComponent? SceneItemMoveComponent
	{
		get
		{
			EntityHandle? entityHandle = EntityHandle;
			if (entityHandle == null)
			{
				return null;
			}
			WorldEntity? entity = entityHandle.Entity;
			if (entity == null)
			{
				return null;
			}
			return ((Entity)entity).GetComponent<SceneItemMoveComponent>();
		}
	}

	public bool IsOccupied => OccupiedUnit != 0;

	public int OccupiedUnitId => OccupiedUnit;

	public bool IsEntityGrid => EntityPbDataIdValue != 0;

	public int EntityPbDataId => EntityPbDataIdValue;

	public Nullable EntityType => EntityTypeValue;

	public bool HasAttachedGameplayEntity => AttachedGameplayEntityPbDataIdsValue.Count > 0;

	public IReadOnlyList<int> AttachedGameplayEntityPbDataIds => AttachedGameplayEntityPbDataIdsValue;

	public bool IsEndPoint
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)EntityTypeValue.GetValueOrDefault() == 8;
		}
	}

	public IReadOnlyList<Vector> LinkedDirections => LinkDirections;

	public IReadOnlyList<Vector> GearLinkDirections => GearLinkDirectionsInternal;

	public bool HasGearPath => HasGearPathInternal;

	public IWallFrame? WallFrame => WallFrameInfo;

	protected override AActor? GetActorRaw()
	{
		return CharacterController.Instance.GetActor(EntityHandle);
	}

	public override IRollbackCapture CaptureRollback()
	{
		return new GridRollbackCapture(this);
	}

	public bool IsBidirectionalLinkedTo(WuWaGoGrid other)
	{
		double num = other.Coordinate.X - Coordinate.X;
		double num2 = other.Coordinate.Y - Coordinate.Y;
		double num3 = other.Coordinate.Z - Coordinate.Z;
		bool flag = false;
		for (int i = 0; i < LinkDirections.Count; i++)
		{
			Vector val = LinkDirections[i];
			if (val.X.Equals(num) && val.Y.Equals(num2) && val.Z.Equals(num3))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		for (int j = 0; j < other.LinkDirections.Count; j++)
		{
			Vector val2 = other.LinkDirections[j];
			if (val2.X.Equals(0.0 - num) && val2.Y.Equals(0.0 - num2) && val2.Z.Equals(0.0 - num3))
			{
				return true;
			}
		}
		return false;
	}

	public void InitOpeningDirections()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		InitRotatedOpeningDirections(GridLinkConfig.GridLinkType, OpeningDirections);
		IWuWaGoGridLinkData? gearLinkConfig = GearLinkConfig;
		HasGearPathInternal = InitBaseOpeningDirections((gearLinkConfig != null) ? new Nullable(gearLinkConfig.GridLinkType) : ((Nullable)null), GearOpeningDirections);
	}

	private void InitRotatedOpeningDirections(EWuWaGoGridLinkType linkType, List<Vector> targetDirections)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		targetDirections.Clear();
		if (!BaseOpeningPatterns.TryGetValue(linkType, out IReadOnlyList<Vector> value) || value.Count == 0)
		{
			return;
		}
		Quat val = GetLinkRotator().Quaternion((Quat)null);
		foreach (Vector item in value)
		{
			Vector val2 = Vector.Create();
			val.RotateVector(item, val2);
			val2.Set((double)(float)Math.Round(val2.X), (double)(float)Math.Round(val2.Y), (double)(float)Math.Round(val2.Z));
			targetDirections.Add(val2);
		}
	}

	private bool InitBaseOpeningDirections(Nullable linkType, List<Vector> targetDirections)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		targetDirections.Clear();
		if (!linkType.HasValue)
		{
			return false;
		}
		if (!BaseOpeningPatterns.TryGetValue(linkType.Value, out IReadOnlyList<Vector> value) || value.Count == 0)
		{
			return false;
		}
		Quat val = Rotator.Quaternion((Quat)null);
		foreach (Vector item in value)
		{
			Vector val2 = Vector.Create();
			val.RotateVector(item, val2);
			val2.Set((double)(float)Math.Round(val2.X), (double)(float)Math.Round(val2.Y), (double)(float)Math.Round(val2.Z));
			targetDirections.Add(val2);
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CCreate_003Ed__62))]
	public UniTask<bool> Create()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreate_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreate_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Destroy()
	{
		AActor? applique = Applique;
		if (applique != null && ((UnrealObject)applique).IsValid())
		{
			WuWaGoFactory.DestroyApplique(Applique);
		}
		LinkDirections.Clear();
		GearLinkDirectionsInternal.Clear();
		OccupiedUnitChangedListeners.Clear();
		MoveParticipants.Clear();
		OccupiedUnit = 0;
		OpeningDirections.Clear();
		GearOpeningDirections.Clear();
		HasGearPathInternal = false;
		WallFrameInfo = null;
		AActor? applique2 = Applique;
		if (applique2 != null && ((UnrealObject)applique2).IsValid())
		{
			WuWaGoFactory.DestroyApplique(Applique);
		}
		Applique = null;
		EntityPbDataIdValue = 0;
		EntityTypeValue = null;
		AttachedGameplayEntityPbDataIdsValue.Clear();
	}

	[AsyncStateMachine(typeof(_003CCreateAppliqueActor_003Ed__64))]
	private UniTask<bool> CreateAppliqueActor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAppliqueActor_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAppliqueActor_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void BuildLinks(WuWaGoModel model)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		LinkDirections.Clear();
		GearLinkDirectionsInternal.Clear();
		WallFrameInfo = null;
		if (OpeningDirections.Count == 0 && GearOpeningDirections.Count == 0)
		{
			return;
		}
		EGridShape gridShape = GridShape;
		if ((int)gridShape != 0)
		{
			if ((int)gridShape == 1)
			{
				BuildLinksForHorizontal(model, OpeningDirections, LinkDirections);
				BuildLinksForHorizontal(model, GearOpeningDirections, GearLinkDirectionsInternal, requireGearPathOnNeighbor: true);
			}
			return;
		}
		WallFrameInfo = GetVerticalGridWallFrame(model, Coordinate);
		if (WallFrameInfo == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", Id);
			buffer[1] = ("coordinate", ((object)Coordinate).ToString());
			instance.Error((ELogModule)348, (ELogAuthor)19, "VerticalGrid 坐标非法或两侧均无归属cube,放弃构建link", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			BuildLinksForVertical(model, OpeningDirections, LinkDirections);
			BuildLinksForVertical(model, GearOpeningDirections, GearLinkDirectionsInternal, requireGearPathOnNeighbor: true);
		}
	}

	private void BuildLinksForHorizontal(WuWaGoModel model, IReadOnlyList<Vector> openingDirections, List<Vector> targetDirections, bool requireGearPathOnNeighbor = false)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		if (openingDirections.Count == 0)
		{
			return;
		}
		Vector val = Vector.Create();
		foreach (Vector openingDirection in openingDirections)
		{
			Coordinate.Addition(openingDirection, val);
			WuWaGoGrid grid = model.GetGrid(val);
			if (grid != null && (int)grid.GridShape == 1)
			{
				if (!requireGearPathOnNeighbor || grid.HasGearPath)
				{
					Vector val2 = Vector.Create();
					val2.DeepCopy(openingDirection);
					targetDirections.Add(val2);
				}
				continue;
			}
			Vector val3 = Vector.Create(openingDirection.X * 0.5, openingDirection.Y * 0.5, 0.5);
			Coordinate.Addition(val3, val);
			WuWaGoGrid grid2 = model.GetGrid(val);
			if (grid2 != null && (int)grid2.GridShape == 0)
			{
				if (!requireGearPathOnNeighbor || grid2.HasGearPath)
				{
					targetDirections.Add(val3);
				}
				continue;
			}
			Vector val4 = Vector.Create(openingDirection.X * 0.5, openingDirection.Y * 0.5, -0.5);
			Coordinate.Addition(val4, val);
			WuWaGoGrid grid3 = model.GetGrid(val);
			if (grid3 != null && (int)grid3.GridShape == 0 && (!requireGearPathOnNeighbor || grid3.HasGearPath))
			{
				targetDirections.Add(val4);
			}
		}
	}

	private void BuildLinksForVertical(WuWaGoModel model, IReadOnlyList<Vector> openingDirections, List<Vector> targetDirections, bool requireGearPathOnNeighbor = false)
	{
		if (openingDirections.Count == 0 || WallFrameInfo == null)
		{
			return;
		}
		float ownerOffsetX = WallFrameInfo.OwnerOffsetX;
		float ownerOffsetY = WallFrameInfo.OwnerOffsetY;
		int wallTangentX = WallFrameInfo.WallTangentX;
		int wallTangentY = WallFrameInfo.WallTangentY;
		foreach (Vector openingDirection in openingDirections)
		{
			if (openingDirection.Z != 0.0)
			{
				double z = openingDirection.Z;
				if (!TryAddNeighborLink(model, (double)ownerOffsetX * z, (double)ownerOffsetY * z, z * 0.5, (EGridShape)1, targetDirections, requireGearPathOnNeighbor))
				{
					TryAddNeighborLink(model, 0.0, 0.0, z, (EGridShape)0, targetDirections, requireGearPathOnNeighbor);
				}
				continue;
			}
			double num = openingDirection.X * (double)wallTangentX + openingDirection.Y * (double)wallTangentY;
			if (num != 0.0)
			{
				double num2 = (double)wallTangentX * num;
				double num3 = (double)wallTangentY * num;
				if (!TryAddNeighborLink(model, num2 * 0.5 + (double)ownerOffsetX, num3 * 0.5 + (double)ownerOffsetY, 0.0, (EGridShape)0, targetDirections, requireGearPathOnNeighbor))
				{
					TryAddNeighborLink(model, num2, num3, 0.0, (EGridShape)0, targetDirections, requireGearPathOnNeighbor);
				}
			}
		}
	}

	private IWallFrame? GetVerticalGridWallFrame(WuWaGoModel model, Vector coordinate)
	{
		if (AttachedCubeCoordinate != null)
		{
			IWallFrame wallFrame = BuildWallFrameFromAttachedCube(coordinate, AttachedCubeCoordinate);
			if (wallFrame != null)
			{
				return wallFrame;
			}
		}
		if (IsEntityGrid)
		{
			IWallFrame wallFrame2 = TryGetVerticalGridWallFrameByEntityRotator(coordinate);
			if (wallFrame2 != null)
			{
				return wallFrame2;
			}
		}
		return GetVerticalGridWallFrameByGeometry(model, coordinate);
	}

	private IWallFrame? BuildWallFrameFromAttachedCube(Vector coordinate, Vector cubeCoordinate)
	{
		double num = cubeCoordinate.X - coordinate.X;
		double num2 = cubeCoordinate.Y - coordinate.Y;
		bool flag = Math.Abs(num) <= 9.999999747378752E-05;
		bool flag2 = Math.Abs(num2) <= 9.999999747378752E-05;
		bool flag3 = !flag & flag2;
		bool flag4 = !flag2 & flag;
		if (flag3 == flag4)
		{
			return null;
		}
		int num3 = (((flag3 ? num : num2) > 0.0) ? 1 : (-1));
		int num4 = (flag3 ? 1 : 0);
		int num5 = ((!flag3) ? 1 : 0);
		int wallTangentX = ((!flag3) ? 1 : 0);
		int wallTangentY = (flag3 ? 1 : 0);
		float ownerOffsetX = (float)num4 * 0.5f * (float)num3;
		float ownerOffsetY = (float)num5 * 0.5f * (float)num3;
		return new WallFrame
		{
			WallNormalX = num4,
			WallNormalY = num5,
			WallTangentX = wallTangentX,
			WallTangentY = wallTangentY,
			OwnerSign = num3,
			OwnerOffsetX = ownerOffsetX,
			OwnerOffsetY = ownerOffsetY
		};
	}

	private IWallFrame? TryGetVerticalGridWallFrameByEntityRotator(Vector coordinate)
	{
		double num = coordinate.X - Math.Floor(coordinate.X);
		double num2 = coordinate.Y - Math.Floor(coordinate.Y);
		bool flag = num.Equals(0.5);
		bool flag2 = num2.Equals(0.5);
		if (flag == flag2)
		{
			return null;
		}
		Vector val = Vector.Create();
		Rotator.Quaternion((Quat)null).GetAxisZ(val);
		double num3 = (flag ? val.X : val.Y);
		int num4 = ((num3 > 0.0) ? (-1) : ((num3 < 0.0) ? 1 : 0));
		if (num4 == 0)
		{
			return null;
		}
		int num5 = (flag ? 1 : 0);
		int num6 = ((!flag) ? 1 : 0);
		int wallTangentX = ((!flag) ? 1 : 0);
		int wallTangentY = (flag ? 1 : 0);
		float ownerOffsetX = (float)num5 * 0.5f * (float)num4;
		float ownerOffsetY = (float)num6 * 0.5f * (float)num4;
		return new WallFrame
		{
			WallNormalX = num5,
			WallNormalY = num6,
			WallTangentX = wallTangentX,
			WallTangentY = wallTangentY,
			OwnerSign = num4,
			OwnerOffsetX = ownerOffsetX,
			OwnerOffsetY = ownerOffsetY
		};
	}

	private IWallFrame? GetVerticalGridWallFrameByGeometry(WuWaGoModel model, Vector coordinate)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Invalid comparison between Unknown and I4
		double num = coordinate.X - Math.Floor(coordinate.X);
		double num2 = coordinate.Y - Math.Floor(coordinate.Y);
		bool flag = num.Equals(0.5);
		bool flag2 = num2.Equals(0.5);
		if (flag == flag2)
		{
			return null;
		}
		int num3 = (flag ? 1 : 0);
		int num4 = ((!flag) ? 1 : 0);
		int wallTangentX = ((!flag) ? 1 : 0);
		int wallTangentY = (flag ? 1 : 0);
		for (int i = 0; i < 16; i++)
		{
			double num5 = coordinate.Z + 0.5 + (double)i;
			int[] array = new int[2] { 1, -1 };
			foreach (int num6 in array)
			{
				double num7 = coordinate.X + (double)((float)num3 * 0.5f * (float)num6);
				double num8 = coordinate.Y + (double)((float)num4 * 0.5f * (float)num6);
				ProbeBufferTemp.Set(num7, num8, num5);
				WuWaGoGrid grid = model.GetGrid(ProbeBufferTemp);
				if (grid != null && (int)grid.GridShape == 1)
				{
					return new WallFrame
					{
						WallNormalX = num3,
						WallNormalY = num4,
						WallTangentX = wallTangentX,
						WallTangentY = wallTangentY,
						OwnerSign = num6,
						OwnerOffsetX = (float)num3 * 0.5f * (float)num6,
						OwnerOffsetY = (float)num4 * 0.5f * (float)num6
					};
				}
			}
		}
		return null;
	}

	private bool TryAddNeighborLink(WuWaGoModel model, double dx, double dy, double dz, EGridShape expectedShape, List<Vector> targetDirections, bool requireGearPathOnNeighbor = false)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		ProbeBufferTemp.Set(Coordinate.X + dx, Coordinate.Y + dy, Coordinate.Z + dz);
		WuWaGoGrid grid = model.GetGrid(ProbeBufferTemp);
		if (grid == null || grid.GridShape != expectedShape)
		{
			return false;
		}
		if (!requireGearPathOnNeighbor || grid.HasGearPath)
		{
			targetDirections.Add(Vector.Create(dx, dy, dz));
		}
		return true;
	}

	public Rotator GetLinkRotator()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		float num = RotationTypeToAngle[GridLinkConfig.RotationType];
		Rotator val = Rotator.Create(0f, num, 0f);
		Quat val2 = Rotator.Quaternion((Quat)null);
		Quat val3 = val.Quaternion((Quat)null);
		Quat val4 = Quat.Create(0.0, 0.0, 0.0, 1.0);
		val2.Multiply(val3, val4);
		return val4.Rotator((Rotator)null);
	}

	public void AddOccupiedUnitChangedListener(WuWaGoGridOccupiedUnitChangedListener listener)
	{
		OccupiedUnitChangedListeners.Add(listener);
	}

	public void RemoveOccupiedUnitChangedListener(WuWaGoGridOccupiedUnitChangedListener listener)
	{
		OccupiedUnitChangedListeners.Remove(listener);
	}

	public void SetOccupiedUnit(int? unitId = null)
	{
		int valueOrDefault = unitId.GetValueOrDefault();
		if (OccupiedUnit == valueOrDefault)
		{
			return;
		}
		int occupiedUnit = OccupiedUnit;
		OccupiedUnit = valueOrDefault;
		if (WuWaGoRollbackPreStates.IsSuppressed())
		{
			return;
		}
		foreach (WuWaGoGridOccupiedUnitChangedListener occupiedUnitChangedListener in OccupiedUnitChangedListeners)
		{
			occupiedUnitChangedListener(this, occupiedUnit, valueOrDefault);
		}
	}

	public void RegisterMoveParticipant(IWuWaGoGridMoveParticipant participant)
	{
		MoveParticipants.Add(participant);
	}

	public void UnregisterMoveParticipant(IWuWaGoGridMoveParticipant participant)
	{
		MoveParticipants.Remove(participant);
	}

	public IReadOnlyList<IWuWaGoGridMoveParticipant> SnapshotMoveParticipants()
	{
		return new List<IWuWaGoGridMoveParticipant>(MoveParticipants);
	}

	public void SetEntity(int pbDataId, EWuWaGoEntityType type)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		EntityPbDataIdValue = pbDataId;
		EntityTypeValue = type;
	}

	public void AttachGameplayEntity(int pbDataId)
	{
		if (!AttachedGameplayEntityPbDataIdsValue.Contains(pbDataId))
		{
			AttachedGameplayEntityPbDataIdsValue.Add(pbDataId);
		}
	}
}
