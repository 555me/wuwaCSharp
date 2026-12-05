using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFaceToPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? Pos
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFaceToPos GetRootAsIFaceToPos(ByteBuffer _bb)
	{
		return GetRootAsIFaceToPos(_bb, default);
	}

	public static IFaceToPos GetRootAsIFaceToPos(ByteBuffer _bb, IFaceToPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFaceToPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFaceToPos> CreateIFaceToPos(FlatBufferBuilder builder, Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddPos(builder, PosOffset);
		return EndIFaceToPos(builder);
	}

	public static void StartIFaceToPos(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, posOffset.Value, 0);
	}

	public static Offset<IFaceToPos> EndIFaceToPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFaceToPos>(builder.EndTable());
	}

	public IFaceToPosT UnPack()
	{
		IFaceToPosT faceToPosT = new IFaceToPosT();
		UnPackTo(faceToPosT);
		return faceToPosT;
	}

	public void UnPackTo(IFaceToPosT _o)
	{
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
	}

	public static Offset<IFaceToPos> Pack(FlatBufferBuilder builder, IFaceToPosT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		return CreateIFaceToPos(builder, posOffset);
	}
}
