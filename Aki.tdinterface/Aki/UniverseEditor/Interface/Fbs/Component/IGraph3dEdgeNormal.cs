using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGraph3dEdgeNormal : IFlatbufferObject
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

	public int From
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

	public int To
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IGraph3dEdgeNormal GetRootAsIGraph3dEdgeNormal(ByteBuffer _bb)
	{
		return GetRootAsIGraph3dEdgeNormal(_bb, default);
	}

	public static IGraph3dEdgeNormal GetRootAsIGraph3dEdgeNormal(ByteBuffer _bb, IGraph3dEdgeNormal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGraph3dEdgeNormal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGraph3dEdgeNormal> CreateIGraph3dEdgeNormal(FlatBufferBuilder builder, int Id = 0, int From = 0, int To = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTo(builder, To);
		AddFrom(builder, From);
		AddId(builder, Id);
		return EndIGraph3dEdgeNormal(builder);
	}

	public static void StartIGraph3dEdgeNormal(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddFrom(FlatBufferBuilder builder, int from)
	{
		builder.AddInt(1, from, 0);
	}

	public static void AddTo(FlatBufferBuilder builder, int to)
	{
		builder.AddInt(2, to, 0);
	}

	public static Offset<IGraph3dEdgeNormal> EndIGraph3dEdgeNormal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGraph3dEdgeNormal>(builder.EndTable());
	}

	public IGraph3dEdgeNormalT UnPack()
	{
		IGraph3dEdgeNormalT graph3dEdgeNormalT = new IGraph3dEdgeNormalT();
		UnPackTo(graph3dEdgeNormalT);
		return graph3dEdgeNormalT;
	}

	public void UnPackTo(IGraph3dEdgeNormalT _o)
	{
		_o.Id = Id;
		_o.From = From;
		_o.To = To;
	}

	public static Offset<IGraph3dEdgeNormal> Pack(FlatBufferBuilder builder, IGraph3dEdgeNormalT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGraph3dEdgeNormal(builder, _o.Id, _o.From, _o.To);
	}
}
