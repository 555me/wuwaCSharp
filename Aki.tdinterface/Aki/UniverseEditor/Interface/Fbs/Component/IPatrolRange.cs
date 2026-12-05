using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPatrolRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? Center
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Radius
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPatrolRange GetRootAsIPatrolRange(ByteBuffer _bb)
	{
		return GetRootAsIPatrolRange(_bb, default);
	}

	public static IPatrolRange GetRootAsIPatrolRange(ByteBuffer _bb, IPatrolRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPatrolRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPatrolRange> CreateIPatrolRange(FlatBufferBuilder builder, Offset<IVectorInfo> CenterOffset = default(Offset<IVectorInfo>), int Radius = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRadius(builder, Radius);
		AddCenter(builder, CenterOffset);
		return EndIPatrolRange(builder);
	}

	public static void StartIPatrolRange(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCenter(FlatBufferBuilder builder, Offset<IVectorInfo> centerOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, centerOffset.Value, 0);
	}

	public static void AddRadius(FlatBufferBuilder builder, int radius)
	{
		builder.AddInt(1, radius, 0);
	}

	public static Offset<IPatrolRange> EndIPatrolRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPatrolRange>(builder.EndTable());
	}

	public IPatrolRangeT UnPack()
	{
		IPatrolRangeT patrolRangeT = new IPatrolRangeT();
		UnPackTo(patrolRangeT);
		return patrolRangeT;
	}

	public void UnPackTo(IPatrolRangeT _o)
	{
		_o.Center = (Center.HasValue ? Center.Value.UnPack() : null);
		_o.Radius = Radius;
	}

	public static Offset<IPatrolRange> Pack(FlatBufferBuilder builder, IPatrolRangeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> centerOffset = ((_o.Center == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Center));
		return CreateIPatrolRange(builder, centerOffset, _o.Radius);
	}
}
