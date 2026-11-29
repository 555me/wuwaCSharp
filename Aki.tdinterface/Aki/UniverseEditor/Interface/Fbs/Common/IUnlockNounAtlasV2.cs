using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IUnlockNounAtlasV2 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUnlockAtlasSystemTypeV2 Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUnlockAtlasSystemTypeV2.GeographicalAtlas;
			}
			return (EUnlockAtlasSystemTypeV2)__p.bb.Get(num + __p.bb_pos);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUnlockNounAtlasV2 GetRootAsIUnlockNounAtlasV2(ByteBuffer _bb)
	{
		return GetRootAsIUnlockNounAtlasV2(_bb, default);
	}

	public static IUnlockNounAtlasV2 GetRootAsIUnlockNounAtlasV2(ByteBuffer _bb, IUnlockNounAtlasV2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnlockNounAtlasV2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUnlockNounAtlasV2> CreateIUnlockNounAtlasV2(FlatBufferBuilder builder, EUnlockAtlasSystemTypeV2 Type = EUnlockAtlasSystemTypeV2.GeographicalAtlas, int Id = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddId(builder, Id);
		AddType(builder, Type);
		return EndIUnlockNounAtlasV2(builder);
	}

	public static void StartIUnlockNounAtlasV2(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EUnlockAtlasSystemTypeV2 type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static Offset<IUnlockNounAtlasV2> EndIUnlockNounAtlasV2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUnlockNounAtlasV2>(builder.EndTable());
	}

	public IUnlockNounAtlasV2T UnPack()
	{
		IUnlockNounAtlasV2T unlockNounAtlasV2T = new IUnlockNounAtlasV2T();
		UnPackTo(unlockNounAtlasV2T);
		return unlockNounAtlasV2T;
	}

	public void UnPackTo(IUnlockNounAtlasV2T _o)
	{
		_o.Type = Type;
		_o.Id = Id;
	}

	public static Offset<IUnlockNounAtlasV2> Pack(FlatBufferBuilder builder, IUnlockNounAtlasV2T _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUnlockNounAtlasV2(builder, _o.Type, _o.Id);
	}
}
