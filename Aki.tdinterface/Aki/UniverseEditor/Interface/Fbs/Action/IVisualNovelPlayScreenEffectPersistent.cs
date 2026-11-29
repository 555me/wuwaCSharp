using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPlayScreenEffectPersistent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelScreenEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelScreenEffectType.OneShot;
			}
			return (EVisualNovelScreenEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string PersistentEffectPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelPlayScreenEffectPersistent GetRootAsIVisualNovelPlayScreenEffectPersistent(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPlayScreenEffectPersistent(_bb, default);
	}

	public static IVisualNovelPlayScreenEffectPersistent GetRootAsIVisualNovelPlayScreenEffectPersistent(ByteBuffer _bb, IVisualNovelPlayScreenEffectPersistent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPlayScreenEffectPersistent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPersistentEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPersistentEffectPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IVisualNovelPlayScreenEffectPersistent> CreateIVisualNovelPlayScreenEffectPersistent(FlatBufferBuilder builder, EVisualNovelScreenEffectType Type = EVisualNovelScreenEffectType.OneShot, StringOffset PersistentEffectPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPersistentEffectPath(builder, PersistentEffectPathOffset);
		AddType(builder, Type);
		return EndIVisualNovelPlayScreenEffectPersistent(builder);
	}

	public static void StartIVisualNovelPlayScreenEffectPersistent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelScreenEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPersistentEffectPath(FlatBufferBuilder builder, StringOffset persistentEffectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, persistentEffectPathOffset.Value, 0);
	}

	public static Offset<IVisualNovelPlayScreenEffectPersistent> EndIVisualNovelPlayScreenEffectPersistent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPlayScreenEffectPersistent>(builder.EndTable());
	}

	public IVisualNovelPlayScreenEffectPersistentT UnPack()
	{
		IVisualNovelPlayScreenEffectPersistentT visualNovelPlayScreenEffectPersistentT = new IVisualNovelPlayScreenEffectPersistentT();
		UnPackTo(visualNovelPlayScreenEffectPersistentT);
		return visualNovelPlayScreenEffectPersistentT;
	}

	public void UnPackTo(IVisualNovelPlayScreenEffectPersistentT _o)
	{
		_o.Type = Type;
		_o.PersistentEffectPath = PersistentEffectPath;
	}

	public static Offset<IVisualNovelPlayScreenEffectPersistent> Pack(FlatBufferBuilder builder, IVisualNovelPlayScreenEffectPersistentT _o)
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
		StringOffset persistentEffectPathOffset = ((_o.PersistentEffectPath == null) ? default(StringOffset) : builder.CreateString(_o.PersistentEffectPath));
		return CreateIVisualNovelPlayScreenEffectPersistent(builder, _o.Type, persistentEffectPathOffset);
	}
}
