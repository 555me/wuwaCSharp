using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStartRoadNetworkNavigation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ISceneItemRoadNetworkNavigation? Target
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ISceneItemRoadNetworkNavigation).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISplineWayPoint? Start
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISplineWayPoint).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISplineWayPoint? End
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISplineWayPoint).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStartRoadNetworkNavigation GetRootAsIStartRoadNetworkNavigation(ByteBuffer _bb)
	{
		return GetRootAsIStartRoadNetworkNavigation(_bb, default);
	}

	public static IStartRoadNetworkNavigation GetRootAsIStartRoadNetworkNavigation(ByteBuffer _bb, IStartRoadNetworkNavigation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStartRoadNetworkNavigation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStartRoadNetworkNavigation> CreateIStartRoadNetworkNavigation(FlatBufferBuilder builder, Offset<ISceneItemRoadNetworkNavigation> TargetOffset = default(Offset<ISceneItemRoadNetworkNavigation>), Offset<ISplineWayPoint> StartOffset = default(Offset<ISplineWayPoint>), Offset<ISplineWayPoint> EndOffset = default(Offset<ISplineWayPoint>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEnd(builder, EndOffset);
		AddStart(builder, StartOffset);
		AddTarget(builder, TargetOffset);
		return EndIStartRoadNetworkNavigation(builder);
	}

	public static void StartIStartRoadNetworkNavigation(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTarget(FlatBufferBuilder builder, Offset<ISceneItemRoadNetworkNavigation> targetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, targetOffset.Value, 0);
	}

	public static void AddStart(FlatBufferBuilder builder, Offset<ISplineWayPoint> startOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, startOffset.Value, 0);
	}

	public static void AddEnd(FlatBufferBuilder builder, Offset<ISplineWayPoint> endOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, endOffset.Value, 0);
	}

	public static Offset<IStartRoadNetworkNavigation> EndIStartRoadNetworkNavigation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStartRoadNetworkNavigation>(builder.EndTable());
	}

	public IStartRoadNetworkNavigationT UnPack()
	{
		IStartRoadNetworkNavigationT startRoadNetworkNavigationT = new IStartRoadNetworkNavigationT();
		UnPackTo(startRoadNetworkNavigationT);
		return startRoadNetworkNavigationT;
	}

	public void UnPackTo(IStartRoadNetworkNavigationT _o)
	{
		_o.Target = (Target.HasValue ? Target.Value.UnPack() : null);
		_o.Start = (Start.HasValue ? Start.Value.UnPack() : null);
		_o.End = (End.HasValue ? End.Value.UnPack() : null);
	}

	public static Offset<IStartRoadNetworkNavigation> Pack(FlatBufferBuilder builder, IStartRoadNetworkNavigationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISceneItemRoadNetworkNavigation> targetOffset = ((_o.Target == null) ? default(Offset<ISceneItemRoadNetworkNavigation>) : ISceneItemRoadNetworkNavigation.Pack(builder, _o.Target));
		Offset<ISplineWayPoint> startOffset = ((_o.Start == null) ? default(Offset<ISplineWayPoint>) : ISplineWayPoint.Pack(builder, _o.Start));
		Offset<ISplineWayPoint> endOffset = ((_o.End == null) ? default(Offset<ISplineWayPoint>) : ISplineWayPoint.Pack(builder, _o.End));
		return CreateIStartRoadNetworkNavigation(builder, targetOffset, startOffset, endOffset);
	}
}
