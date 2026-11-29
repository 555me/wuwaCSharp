using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelStopScreenEffectPersistent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelStopScreenEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelStopScreenEffectType.Persistent;
			}
			return (EVisualNovelStopScreenEffectType)__p.bb.Get(num + __p.bb_pos);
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

	public static IVisualNovelStopScreenEffectPersistent GetRootAsIVisualNovelStopScreenEffectPersistent(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelStopScreenEffectPersistent(_bb, default);
	}

	public static IVisualNovelStopScreenEffectPersistent GetRootAsIVisualNovelStopScreenEffectPersistent(ByteBuffer _bb, IVisualNovelStopScreenEffectPersistent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelStopScreenEffectPersistent __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IVisualNovelStopScreenEffectPersistent> CreateIVisualNovelStopScreenEffectPersistent(FlatBufferBuilder builder, EVisualNovelStopScreenEffectType Type = EVisualNovelStopScreenEffectType.Persistent, StringOffset PersistentEffectPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPersistentEffectPath(builder, PersistentEffectPathOffset);
		AddType(builder, Type);
		return EndIVisualNovelStopScreenEffectPersistent(builder);
	}

	public static void StartIVisualNovelStopScreenEffectPersistent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelStopScreenEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPersistentEffectPath(FlatBufferBuilder builder, StringOffset persistentEffectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, persistentEffectPathOffset.Value, 0);
	}

	public static Offset<IVisualNovelStopScreenEffectPersistent> EndIVisualNovelStopScreenEffectPersistent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelStopScreenEffectPersistent>(builder.EndTable());
	}

	public IVisualNovelStopScreenEffectPersistentT UnPack()
	{
		IVisualNovelStopScreenEffectPersistentT visualNovelStopScreenEffectPersistentT = new IVisualNovelStopScreenEffectPersistentT();
		UnPackTo(visualNovelStopScreenEffectPersistentT);
		return visualNovelStopScreenEffectPersistentT;
	}

	public void UnPackTo(IVisualNovelStopScreenEffectPersistentT _o)
	{
		_o.Type = Type;
		_o.PersistentEffectPath = PersistentEffectPath;
	}

	public static Offset<IVisualNovelStopScreenEffectPersistent> Pack(FlatBufferBuilder builder, IVisualNovelStopScreenEffectPersistentT _o)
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
		return CreateIVisualNovelStopScreenEffectPersistent(builder, _o.Type, persistentEffectPathOffset);
	}
}
