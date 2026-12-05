using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomScreenSpine : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECustomScreenType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECustomScreenType.Spine;
			}
			return (ECustomScreenType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SpineId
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

	public static ICustomScreenSpine GetRootAsICustomScreenSpine(ByteBuffer _bb)
	{
		return GetRootAsICustomScreenSpine(_bb, default);
	}

	public static ICustomScreenSpine GetRootAsICustomScreenSpine(ByteBuffer _bb, ICustomScreenSpine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomScreenSpine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICustomScreenSpine> CreateICustomScreenSpine(FlatBufferBuilder builder, ECustomScreenType Type = ECustomScreenType.Spine, int SpineId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSpineId(builder, SpineId);
		AddType(builder, Type);
		return EndICustomScreenSpine(builder);
	}

	public static void StartICustomScreenSpine(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECustomScreenType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpineId(FlatBufferBuilder builder, int spineId)
	{
		builder.AddInt(1, spineId, 0);
	}

	public static Offset<ICustomScreenSpine> EndICustomScreenSpine(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomScreenSpine>(builder.EndTable());
	}

	public ICustomScreenSpineT UnPack()
	{
		ICustomScreenSpineT customScreenSpineT = new ICustomScreenSpineT();
		UnPackTo(customScreenSpineT);
		return customScreenSpineT;
	}

	public void UnPackTo(ICustomScreenSpineT _o)
	{
		_o.Type = Type;
		_o.SpineId = SpineId;
	}

	public static Offset<ICustomScreenSpine> Pack(FlatBufferBuilder builder, ICustomScreenSpineT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICustomScreenSpine(builder, _o.Type, _o.SpineId);
	}
}
