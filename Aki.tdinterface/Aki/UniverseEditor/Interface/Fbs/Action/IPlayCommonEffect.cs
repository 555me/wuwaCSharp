using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayCommonEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectType.Effect;
			}
			return (EEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Path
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

	public TEffectPos2 Pos2Type
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TEffectPos2.NONE;
			}
			return (TEffectPos2)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float DestroyTime
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool PlayEffectEnd
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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

	public static IPlayCommonEffect GetRootAsIPlayCommonEffect(ByteBuffer _bb)
	{
		return GetRootAsIPlayCommonEffect(_bb, default);
	}

	public static IPlayCommonEffect GetRootAsIPlayCommonEffect(ByteBuffer _bb, IPlayCommonEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayCommonEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? Pos2<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAbsolutePos2 Pos2AsIAbsolutePos2()
	{
		return this.Pos2<IAbsolutePos2>().Value;
	}

	public IEffectEntityPos2 Pos2AsIEffectEntityPos2()
	{
		return this.Pos2<IEffectEntityPos2>().Value;
	}

	public IEffectPlayerPos2 Pos2AsIEffectPlayerPos2()
	{
		return this.Pos2<IEffectPlayerPos2>().Value;
	}

	public static Offset<IPlayCommonEffect> CreateIPlayCommonEffect(FlatBufferBuilder builder, EEffectType Type = EEffectType.Effect, StringOffset PathOffset = default(StringOffset), TEffectPos2 Pos2_type = TEffectPos2.NONE, int Pos2Offset = 0, float DestroyTime = 0f, bool PlayEffectEnd = false, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddDestroyTime(builder, DestroyTime);
		AddPos2(builder, Pos2Offset);
		AddPath(builder, PathOffset);
		AddNullMask(builder, NullMask);
		AddPlayEffectEnd(builder, PlayEffectEnd);
		AddPos2Type(builder, Pos2_type);
		AddType(builder, Type);
		return EndIPlayCommonEffect(builder);
	}

	public static void StartIPlayCommonEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPath(FlatBufferBuilder builder, StringOffset pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pathOffset.Value, 0);
	}

	public static void AddPos2Type(FlatBufferBuilder builder, TEffectPos2 pos2Type)
	{
		builder.AddByte(2, (byte)pos2Type, (byte)0);
	}

	public static void AddPos2(FlatBufferBuilder builder, int pos2Offset)
	{
		builder.AddOffset(3, pos2Offset, 0);
	}

	public static void AddDestroyTime(FlatBufferBuilder builder, float destroyTime)
	{
		builder.AddFloat(4, destroyTime, 0.0);
	}

	public static void AddPlayEffectEnd(FlatBufferBuilder builder, bool playEffectEnd)
	{
		builder.AddBool(5, playEffectEnd, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IPlayCommonEffect> EndIPlayCommonEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayCommonEffect>(builder.EndTable());
	}

	public IPlayCommonEffectT UnPack()
	{
		IPlayCommonEffectT playCommonEffectT = new IPlayCommonEffectT();
		UnPackTo(playCommonEffectT);
		return playCommonEffectT;
	}

	public void UnPackTo(IPlayCommonEffectT _o)
	{
		_o.Type = Type;
		_o.Path = Path;
		_o.Pos2 = new TEffectPos2Union();
		_o.Pos2.Type = Pos2Type;
		switch (Pos2Type)
		{
		case TEffectPos2.IAbsolutePos2:
			_o.Pos2.Value = (this.Pos2<IAbsolutePos2>().HasValue ? this.Pos2<IAbsolutePos2>().Value.UnPack() : null);
			break;
		case TEffectPos2.IEffectEntityPos2:
			_o.Pos2.Value = (this.Pos2<IEffectEntityPos2>().HasValue ? this.Pos2<IEffectEntityPos2>().Value.UnPack() : null);
			break;
		case TEffectPos2.IEffectPlayerPos2:
			_o.Pos2.Value = (this.Pos2<IEffectPlayerPos2>().HasValue ? this.Pos2<IEffectPlayerPos2>().Value.UnPack() : null);
			break;
		}
		_o.DestroyTime = DestroyTime;
		_o.PlayEffectEnd = PlayEffectEnd;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayCommonEffect> Pack(FlatBufferBuilder builder, IPlayCommonEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		TEffectPos2 pos2_type = ((_o.Pos2 != null) ? _o.Pos2.Type : TEffectPos2.NONE);
		int pos2Offset = ((_o.Pos2 != null) ? TEffectPos2Union.Pack(builder, _o.Pos2) : 0);
		return CreateIPlayCommonEffect(builder, _o.Type, pathOffset, pos2_type, pos2Offset, _o.DestroyTime, _o.PlayEffectEnd, _o.NullMask);
	}
}
