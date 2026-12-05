using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPhotographPlayerPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MontageId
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

	public int FaceId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhotographPlayerPerform GetRootAsIPhotographPlayerPerform(ByteBuffer _bb)
	{
		return GetRootAsIPhotographPlayerPerform(_bb, default);
	}

	public static IPhotographPlayerPerform GetRootAsIPhotographPlayerPerform(ByteBuffer _bb, IPhotographPlayerPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographPlayerPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographPlayerPerform> CreateIPhotographPlayerPerform(FlatBufferBuilder builder, int MontageId = 0, int FaceId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFaceId(builder, FaceId);
		AddMontageId(builder, MontageId);
		AddNullMask(builder, NullMask);
		return EndIPhotographPlayerPerform(builder);
	}

	public static void StartIPhotographPlayerPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddMontageId(FlatBufferBuilder builder, int montageId)
	{
		builder.AddInt(0, montageId, 0);
	}

	public static void AddFaceId(FlatBufferBuilder builder, int faceId)
	{
		builder.AddInt(1, faceId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IPhotographPlayerPerform> EndIPhotographPlayerPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographPlayerPerform>(builder.EndTable());
	}

	public IPhotographPlayerPerformT UnPack()
	{
		IPhotographPlayerPerformT photographPlayerPerformT = new IPhotographPlayerPerformT();
		UnPackTo(photographPlayerPerformT);
		return photographPlayerPerformT;
	}

	public void UnPackTo(IPhotographPlayerPerformT _o)
	{
		_o.MontageId = MontageId;
		_o.FaceId = FaceId;
		_o.NullMask = NullMask;
	}

	public static Offset<IPhotographPlayerPerform> Pack(FlatBufferBuilder builder, IPhotographPlayerPerformT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhotographPlayerPerform(builder, _o.MontageId, _o.FaceId, _o.NullMask);
	}
}
