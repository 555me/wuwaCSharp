using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkBackgroundSpineImage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkBackgroundType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkBackgroundType.Clean;
			}
			return (ETalkBackgroundType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public bool IsLoop
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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

	public static ITalkBackgroundSpineImage GetRootAsITalkBackgroundSpineImage(ByteBuffer _bb)
	{
		return GetRootAsITalkBackgroundSpineImage(_bb, default);
	}

	public static ITalkBackgroundSpineImage GetRootAsITalkBackgroundSpineImage(ByteBuffer _bb, ITalkBackgroundSpineImage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkBackgroundSpineImage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkBackgroundSpineImage> CreateITalkBackgroundSpineImage(FlatBufferBuilder builder, ETalkBackgroundType Type = ETalkBackgroundType.Clean, int Id = 0, bool IsLoop = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddIsLoop(builder, IsLoop);
		AddType(builder, Type);
		return EndITalkBackgroundSpineImage(builder);
	}

	public static void StartITalkBackgroundSpineImage(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkBackgroundType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddIsLoop(FlatBufferBuilder builder, bool isLoop)
	{
		builder.AddBool(2, isLoop, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITalkBackgroundSpineImage> EndITalkBackgroundSpineImage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkBackgroundSpineImage>(builder.EndTable());
	}

	public ITalkBackgroundSpineImageT UnPack()
	{
		ITalkBackgroundSpineImageT talkBackgroundSpineImageT = new ITalkBackgroundSpineImageT();
		UnPackTo(talkBackgroundSpineImageT);
		return talkBackgroundSpineImageT;
	}

	public void UnPackTo(ITalkBackgroundSpineImageT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.IsLoop = IsLoop;
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkBackgroundSpineImage> Pack(FlatBufferBuilder builder, ITalkBackgroundSpineImageT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkBackgroundSpineImage(builder, _o.Type, _o.Id, _o.IsLoop, _o.NullMask);
	}
}
