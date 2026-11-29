using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPlayScreenEffectOneShot : IFlatbufferObject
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

	public string OneShotEffectPath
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

	public static IVisualNovelPlayScreenEffectOneShot GetRootAsIVisualNovelPlayScreenEffectOneShot(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPlayScreenEffectOneShot(_bb, default);
	}

	public static IVisualNovelPlayScreenEffectOneShot GetRootAsIVisualNovelPlayScreenEffectOneShot(ByteBuffer _bb, IVisualNovelPlayScreenEffectOneShot obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPlayScreenEffectOneShot __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetOneShotEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetOneShotEffectPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IVisualNovelPlayScreenEffectOneShot> CreateIVisualNovelPlayScreenEffectOneShot(FlatBufferBuilder builder, EVisualNovelScreenEffectType Type = EVisualNovelScreenEffectType.OneShot, StringOffset OneShotEffectPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOneShotEffectPath(builder, OneShotEffectPathOffset);
		AddType(builder, Type);
		return EndIVisualNovelPlayScreenEffectOneShot(builder);
	}

	public static void StartIVisualNovelPlayScreenEffectOneShot(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelScreenEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOneShotEffectPath(FlatBufferBuilder builder, StringOffset oneShotEffectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, oneShotEffectPathOffset.Value, 0);
	}

	public static Offset<IVisualNovelPlayScreenEffectOneShot> EndIVisualNovelPlayScreenEffectOneShot(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPlayScreenEffectOneShot>(builder.EndTable());
	}

	public IVisualNovelPlayScreenEffectOneShotT UnPack()
	{
		IVisualNovelPlayScreenEffectOneShotT visualNovelPlayScreenEffectOneShotT = new IVisualNovelPlayScreenEffectOneShotT();
		UnPackTo(visualNovelPlayScreenEffectOneShotT);
		return visualNovelPlayScreenEffectOneShotT;
	}

	public void UnPackTo(IVisualNovelPlayScreenEffectOneShotT _o)
	{
		_o.Type = Type;
		_o.OneShotEffectPath = OneShotEffectPath;
	}

	public static Offset<IVisualNovelPlayScreenEffectOneShot> Pack(FlatBufferBuilder builder, IVisualNovelPlayScreenEffectOneShotT _o)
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
		StringOffset oneShotEffectPathOffset = ((_o.OneShotEffectPath == null) ? default(StringOffset) : builder.CreateString(_o.OneShotEffectPath));
		return CreateIVisualNovelPlayScreenEffectOneShot(builder, _o.Type, oneShotEffectPathOffset);
	}
}
