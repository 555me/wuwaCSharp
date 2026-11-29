using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IUnlockAtlasSystemTypeV2 : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUnlockAtlasSystemTypeV2 GetRootAsIUnlockAtlasSystemTypeV2(ByteBuffer _bb)
	{
		return GetRootAsIUnlockAtlasSystemTypeV2(_bb, default);
	}

	public static IUnlockAtlasSystemTypeV2 GetRootAsIUnlockAtlasSystemTypeV2(ByteBuffer _bb, IUnlockAtlasSystemTypeV2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnlockAtlasSystemTypeV2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUnlockAtlasSystemTypeV2> CreateIUnlockAtlasSystemTypeV2(FlatBufferBuilder builder, EUnlockAtlasSystemTypeV2 Type = EUnlockAtlasSystemTypeV2.GeographicalAtlas)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIUnlockAtlasSystemTypeV2(builder);
	}

	public static void StartIUnlockAtlasSystemTypeV2(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EUnlockAtlasSystemTypeV2 type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IUnlockAtlasSystemTypeV2> EndIUnlockAtlasSystemTypeV2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUnlockAtlasSystemTypeV2>(builder.EndTable());
	}

	public IUnlockAtlasSystemTypeV2T UnPack()
	{
		IUnlockAtlasSystemTypeV2T unlockAtlasSystemTypeV2T = new IUnlockAtlasSystemTypeV2T();
		UnPackTo(unlockAtlasSystemTypeV2T);
		return unlockAtlasSystemTypeV2T;
	}

	public void UnPackTo(IUnlockAtlasSystemTypeV2T _o)
	{
		_o.Type = Type;
	}

	public static Offset<IUnlockAtlasSystemTypeV2> Pack(FlatBufferBuilder builder, IUnlockAtlasSystemTypeV2T _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUnlockAtlasSystemTypeV2(builder, _o.Type);
	}
}
