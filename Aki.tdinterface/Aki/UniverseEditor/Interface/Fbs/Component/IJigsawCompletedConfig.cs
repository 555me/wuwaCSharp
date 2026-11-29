using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IJigsawCompletedConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsSilentPiece
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsSilentFoundation
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static IJigsawCompletedConfig GetRootAsIJigsawCompletedConfig(ByteBuffer _bb)
	{
		return GetRootAsIJigsawCompletedConfig(_bb, default);
	}

	public static IJigsawCompletedConfig GetRootAsIJigsawCompletedConfig(ByteBuffer _bb, IJigsawCompletedConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IJigsawCompletedConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IJigsawCompletedConfig> CreateIJigsawCompletedConfig(FlatBufferBuilder builder, bool IsSilentPiece = false, bool IsSilentFoundation = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddIsSilentFoundation(builder, IsSilentFoundation);
		AddIsSilentPiece(builder, IsSilentPiece);
		return EndIJigsawCompletedConfig(builder);
	}

	public static void StartIJigsawCompletedConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddIsSilentPiece(FlatBufferBuilder builder, bool isSilentPiece)
	{
		builder.AddBool(0, isSilentPiece, false);
	}

	public static void AddIsSilentFoundation(FlatBufferBuilder builder, bool isSilentFoundation)
	{
		builder.AddBool(1, isSilentFoundation, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IJigsawCompletedConfig> EndIJigsawCompletedConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IJigsawCompletedConfig>(builder.EndTable());
	}

	public IJigsawCompletedConfigT UnPack()
	{
		IJigsawCompletedConfigT jigsawCompletedConfigT = new IJigsawCompletedConfigT();
		UnPackTo(jigsawCompletedConfigT);
		return jigsawCompletedConfigT;
	}

	public void UnPackTo(IJigsawCompletedConfigT _o)
	{
		_o.IsSilentPiece = IsSilentPiece;
		_o.IsSilentFoundation = IsSilentFoundation;
		_o.NullMask = NullMask;
	}

	public static Offset<IJigsawCompletedConfig> Pack(FlatBufferBuilder builder, IJigsawCompletedConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIJigsawCompletedConfig(builder, _o.IsSilentPiece, _o.IsSilentFoundation, _o.NullMask);
	}
}
