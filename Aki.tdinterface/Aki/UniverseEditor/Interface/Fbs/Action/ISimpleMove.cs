using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISimpleMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Who
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float UseTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Pos
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISimpleMove GetRootAsISimpleMove(ByteBuffer _bb)
	{
		return GetRootAsISimpleMove(_bb, default);
	}

	public static ISimpleMove GetRootAsISimpleMove(ByteBuffer _bb, ISimpleMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISimpleMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISimpleMove> CreateISimpleMove(FlatBufferBuilder builder, int Who = 0, float UseTime = 0f, Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPos(builder, PosOffset);
		AddUseTime(builder, UseTime);
		AddWho(builder, Who);
		return EndISimpleMove(builder);
	}

	public static void StartISimpleMove(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddWho(FlatBufferBuilder builder, int who)
	{
		builder.AddInt(0, who, 0);
	}

	public static void AddUseTime(FlatBufferBuilder builder, float useTime)
	{
		builder.AddFloat(1, useTime, 0.0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, posOffset.Value, 0);
	}

	public static Offset<ISimpleMove> EndISimpleMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISimpleMove>(builder.EndTable());
	}

	public ISimpleMoveT UnPack()
	{
		ISimpleMoveT simpleMoveT = new ISimpleMoveT();
		UnPackTo(simpleMoveT);
		return simpleMoveT;
	}

	public void UnPackTo(ISimpleMoveT _o)
	{
		_o.Who = Who;
		_o.UseTime = UseTime;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
	}

	public static Offset<ISimpleMove> Pack(FlatBufferBuilder builder, ISimpleMoveT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		return CreateISimpleMove(builder, _o.Who, _o.UseTime, posOffset);
	}
}
