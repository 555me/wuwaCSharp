using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayMpcEffect : IFlatbufferObject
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

	public TPos2 Pos2Type
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TPos2.NONE;
			}
			return (TPos2)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ParamsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayMpcEffect GetRootAsIPlayMpcEffect(ByteBuffer _bb)
	{
		return GetRootAsIPlayMpcEffect(_bb, default);
	}

	public static IPlayMpcEffect GetRootAsIPlayMpcEffect(ByteBuffer _bb, IPlayMpcEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayMpcEffect __assign(int _i, ByteBuffer _bb)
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

	public IPostProcessVolumeCenterPosition? Params(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IPostProcessVolumeCenterPosition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPlayMpcEffect> CreateIPlayMpcEffect(FlatBufferBuilder builder, EEffectType Type = EEffectType.Effect, StringOffset PathOffset = default(StringOffset), TPos2 Pos2_type = TPos2.NONE, int Pos2Offset = 0, VectorOffset ParamsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddParams(builder, ParamsOffset);
		AddPos2(builder, Pos2Offset);
		AddPath(builder, PathOffset);
		AddPos2Type(builder, Pos2_type);
		AddType(builder, Type);
		return EndIPlayMpcEffect(builder);
	}

	public static void StartIPlayMpcEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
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

	public static void AddPos2Type(FlatBufferBuilder builder, TPos2 pos2Type)
	{
		builder.AddByte(2, (byte)pos2Type, (byte)0);
	}

	public static void AddPos2(FlatBufferBuilder builder, int pos2Offset)
	{
		builder.AddOffset(3, pos2Offset, 0);
	}

	public static void AddParams(FlatBufferBuilder builder, VectorOffset paramsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, paramsOffset.Value, 0);
	}

	public static VectorOffset CreateParamsVector(FlatBufferBuilder builder, Offset<IPostProcessVolumeCenterPosition>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateParamsVectorBlock(FlatBufferBuilder builder, Offset<IPostProcessVolumeCenterPosition>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPostProcessVolumeCenterPosition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateParamsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPostProcessVolumeCenterPosition>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPostProcessVolumeCenterPosition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateParamsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPostProcessVolumeCenterPosition>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartParamsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPlayMpcEffect> EndIPlayMpcEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayMpcEffect>(builder.EndTable());
	}

	public IPlayMpcEffectT UnPack()
	{
		IPlayMpcEffectT playMpcEffectT = new IPlayMpcEffectT();
		UnPackTo(playMpcEffectT);
		return playMpcEffectT;
	}

	public void UnPackTo(IPlayMpcEffectT _o)
	{
		_o.Type = Type;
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
		_o.Params = new List<IPostProcessVolumeCenterPositionT>();
		for (int i = 0; i < ParamsLength; i++)
		{
			_o.Params.Add(Params(i).HasValue ? Params(i).Value.UnPack() : null);
		}
	}

	public static Offset<IPlayMpcEffect> Pack(FlatBufferBuilder builder, IPlayMpcEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		TPos2 pos2_type = ((_o.Pos2 != null) ? _o.Pos2.Type : TPos2.NONE);
		int pos2Offset = ((_o.Pos2 != null) ? TPos2Union.Pack(builder, _o.Pos2) : 0);
		VectorOffset paramsOffset = default;
		if (_o.Params != null)
		{
			Offset<IPostProcessVolumeCenterPosition>[] array = new Offset<IPostProcessVolumeCenterPosition>[_o.Params.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPostProcessVolumeCenterPosition.Pack(builder, _o.Params[i]);
			}
			paramsOffset = CreateParamsVector(builder, array);
		}
		return CreateIPlayMpcEffect(builder, _o.Type, pathOffset, pos2_type, pos2Offset, paramsOffset);
	}
}
