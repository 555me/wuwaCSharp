using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Path
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TPos2 Pos2Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TPos2.NONE;
			}
			return (TPos2)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayEffect GetRootAsIPlayEffect(ByteBuffer _bb)
	{
		return GetRootAsIPlayEffect(_bb, default);
	}

	public static IPlayEffect GetRootAsIPlayEffect(ByteBuffer _bb, IPlayEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? Pos2<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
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

	public IEntityPos2 Pos2AsIEntityPos2()
	{
		return this.Pos2<IEntityPos2>().Value;
	}

	public IPlayerPos2 Pos2AsIPlayerPos2()
	{
		return this.Pos2<IPlayerPos2>().Value;
	}

	public IEffectPlayerPos2 Pos2AsIEffectPlayerPos2()
	{
		return this.Pos2<IEffectPlayerPos2>().Value;
	}

	public IEffectEntityPos2 Pos2AsIEffectEntityPos2()
	{
		return this.Pos2<IEffectEntityPos2>().Value;
	}

	public static Offset<IPlayEffect> CreateIPlayEffect(FlatBufferBuilder builder, StringOffset PathOffset = default(StringOffset), TPos2 Pos2_type = TPos2.NONE, int Pos2Offset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPos2(builder, Pos2Offset);
		AddPath(builder, PathOffset);
		AddPos2Type(builder, Pos2_type);
		return EndIPlayEffect(builder);
	}

	public static void StartIPlayEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddPath(FlatBufferBuilder builder, StringOffset pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, pathOffset.Value, 0);
	}

	public static void AddPos2Type(FlatBufferBuilder builder, TPos2 pos2Type)
	{
		builder.AddByte(1, (byte)pos2Type, (byte)0);
	}

	public static void AddPos2(FlatBufferBuilder builder, int pos2Offset)
	{
		builder.AddOffset(2, pos2Offset, 0);
	}

	public static Offset<IPlayEffect> EndIPlayEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayEffect>(builder.EndTable());
	}

	public IPlayEffectT UnPack()
	{
		IPlayEffectT playEffectT = new IPlayEffectT();
		UnPackTo(playEffectT);
		return playEffectT;
	}

	public void UnPackTo(IPlayEffectT _o)
	{
		_o.Path = Path;
		_o.Pos2 = new TPos2Union();
		_o.Pos2.Type = Pos2Type;
		switch (Pos2Type)
		{
		case TPos2.IAbsolutePos2:
			_o.Pos2.Value = (this.Pos2<IAbsolutePos2>().HasValue ? this.Pos2<IAbsolutePos2>().Value.UnPack() : null);
			break;
		case TPos2.IEntityPos2:
			_o.Pos2.Value = (this.Pos2<IEntityPos2>().HasValue ? this.Pos2<IEntityPos2>().Value.UnPack() : null);
			break;
		case TPos2.IPlayerPos2:
			_o.Pos2.Value = (this.Pos2<IPlayerPos2>().HasValue ? this.Pos2<IPlayerPos2>().Value.UnPack() : null);
			break;
		case TPos2.IEffectPlayerPos2:
			_o.Pos2.Value = (this.Pos2<IEffectPlayerPos2>().HasValue ? this.Pos2<IEffectPlayerPos2>().Value.UnPack() : null);
			break;
		case TPos2.IEffectEntityPos2:
			_o.Pos2.Value = (this.Pos2<IEffectEntityPos2>().HasValue ? this.Pos2<IEffectEntityPos2>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IPlayEffect> Pack(FlatBufferBuilder builder, IPlayEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		TPos2 pos2_type = ((_o.Pos2 != null) ? _o.Pos2.Type : TPos2.NONE);
		int pos2Offset = ((_o.Pos2 != null) ? TPos2Union.Pack(builder, _o.Pos2) : 0);
		return CreateIPlayEffect(builder, pathOffset, pos2_type, pos2Offset);
	}
}
