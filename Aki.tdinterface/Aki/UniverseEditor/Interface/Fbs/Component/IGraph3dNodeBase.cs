using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGraph3dNodeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public IVectorInfo? Position
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IGraph3dNodeBase GetRootAsIGraph3dNodeBase(ByteBuffer _bb)
	{
		return GetRootAsIGraph3dNodeBase(_bb, default);
	}

	public static IGraph3dNodeBase GetRootAsIGraph3dNodeBase(ByteBuffer _bb, IGraph3dNodeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGraph3dNodeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGraph3dNodeBase> CreateIGraph3dNodeBase(FlatBufferBuilder builder, int Id = 0, Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPosition(builder, PositionOffset);
		AddId(builder, Id);
		return EndIGraph3dNodeBase(builder);
	}

	public static void StartIGraph3dNodeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, positionOffset.Value, 0);
	}

	public static Offset<IGraph3dNodeBase> EndIGraph3dNodeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGraph3dNodeBase>(builder.EndTable());
	}

	public IGraph3dNodeBaseT UnPack()
	{
		IGraph3dNodeBaseT graph3dNodeBaseT = new IGraph3dNodeBaseT();
		UnPackTo(graph3dNodeBaseT);
		return graph3dNodeBaseT;
	}

	public void UnPackTo(IGraph3dNodeBaseT _o)
	{
		_o.Id = Id;
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
	}

	public static Offset<IGraph3dNodeBase> Pack(FlatBufferBuilder builder, IGraph3dNodeBaseT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		return CreateIGraph3dNodeBase(builder, _o.Id, positionOffset);
	}
}
