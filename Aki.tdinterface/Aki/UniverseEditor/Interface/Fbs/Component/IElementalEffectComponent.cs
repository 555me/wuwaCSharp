using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IElementalEffectComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TElementalMatchConfig MatchConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TElementalMatchConfig.NONE;
			}
			return (TElementalMatchConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TElementalRange RangeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TElementalRange.NONE;
			}
			return (TElementalRange)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OnActiveEffectActionsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OnLoseEffectActionsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IElementalEffectComponent GetRootAsIElementalEffectComponent(ByteBuffer _bb)
	{
		return GetRootAsIElementalEffectComponent(_bb, default);
	}

	public static IElementalEffectComponent GetRootAsIElementalEffectComponent(ByteBuffer _bb, IElementalEffectComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalEffectComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MatchConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFireElementalMatch MatchConfigAsIFireElementalMatch()
	{
		return this.MatchConfig<IFireElementalMatch>().Value;
	}

	public IWaterElementalMatch MatchConfigAsIWaterElementalMatch()
	{
		return this.MatchConfig<IWaterElementalMatch>().Value;
	}

	public IWoodElementalMatch MatchConfigAsIWoodElementalMatch()
	{
		return this.MatchConfig<IWoodElementalMatch>().Value;
	}

	public TTable? Range<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBaseShapeElementalRange RangeAsIBaseShapeElementalRange()
	{
		return this.Range<IBaseShapeElementalRange>().Value;
	}

	public ITransportBoxElementalRange RangeAsITransportBoxElementalRange()
	{
		return this.Range<ITransportBoxElementalRange>().Value;
	}

	public IElementalMatchActions? OnActiveEffectActions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IElementalMatchActions).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IElementalMatchActions? OnLoseEffectActions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IElementalMatchActions).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IElementalEffectComponent> CreateIElementalEffectComponent(FlatBufferBuilder builder, bool Disabled = false, TElementalMatchConfig MatchConfig_type = TElementalMatchConfig.NONE, int MatchConfigOffset = 0, TElementalRange Range_type = TElementalRange.NONE, int RangeOffset = 0, VectorOffset OnActiveEffectActionsOffset = default(VectorOffset), VectorOffset OnLoseEffectActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddOnLoseEffectActions(builder, OnLoseEffectActionsOffset);
		AddOnActiveEffectActions(builder, OnActiveEffectActionsOffset);
		AddRange(builder, RangeOffset);
		AddMatchConfig(builder, MatchConfigOffset);
		AddNullMask(builder, NullMask);
		AddRangeType(builder, Range_type);
		AddMatchConfigType(builder, MatchConfig_type);
		AddDisabled(builder, Disabled);
		return EndIElementalEffectComponent(builder);
	}

	public static void StartIElementalEffectComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddMatchConfigType(FlatBufferBuilder builder, TElementalMatchConfig matchConfigType)
	{
		builder.AddByte(1, (byte)matchConfigType, (byte)0);
	}

	public static void AddMatchConfig(FlatBufferBuilder builder, int matchConfigOffset)
	{
		builder.AddOffset(2, matchConfigOffset, 0);
	}

	public static void AddRangeType(FlatBufferBuilder builder, TElementalRange rangeType)
	{
		builder.AddByte(3, (byte)rangeType, (byte)0);
	}

	public static void AddRange(FlatBufferBuilder builder, int rangeOffset)
	{
		builder.AddOffset(4, rangeOffset, 0);
	}

	public static void AddOnActiveEffectActions(FlatBufferBuilder builder, VectorOffset onActiveEffectActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, onActiveEffectActionsOffset.Value, 0);
	}

	public static VectorOffset CreateOnActiveEffectActionsVector(FlatBufferBuilder builder, Offset<IElementalMatchActions>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOnActiveEffectActionsVectorBlock(FlatBufferBuilder builder, Offset<IElementalMatchActions>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IElementalMatchActions>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnActiveEffectActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IElementalMatchActions>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IElementalMatchActions>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnActiveEffectActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IElementalMatchActions>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOnActiveEffectActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOnLoseEffectActions(FlatBufferBuilder builder, VectorOffset onLoseEffectActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, onLoseEffectActionsOffset.Value, 0);
	}

	public static VectorOffset CreateOnLoseEffectActionsVector(FlatBufferBuilder builder, Offset<IElementalMatchActions>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOnLoseEffectActionsVectorBlock(FlatBufferBuilder builder, Offset<IElementalMatchActions>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IElementalMatchActions>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnLoseEffectActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IElementalMatchActions>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IElementalMatchActions>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnLoseEffectActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IElementalMatchActions>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOnLoseEffectActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IElementalEffectComponent> EndIElementalEffectComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalEffectComponent>(builder.EndTable());
	}

	public IElementalEffectComponentT UnPack()
	{
		IElementalEffectComponentT elementalEffectComponentT = new IElementalEffectComponentT();
		UnPackTo(elementalEffectComponentT);
		return elementalEffectComponentT;
	}

	public void UnPackTo(IElementalEffectComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.MatchConfig = new TElementalMatchConfigUnion();
		_o.MatchConfig.Type = MatchConfigType;
		switch (MatchConfigType)
		{
		case TElementalMatchConfig.IFireElementalMatch:
			_o.MatchConfig.Value = (this.MatchConfig<IFireElementalMatch>().HasValue ? this.MatchConfig<IFireElementalMatch>().Value.UnPack() : null);
			break;
		case TElementalMatchConfig.IWaterElementalMatch:
			_o.MatchConfig.Value = (this.MatchConfig<IWaterElementalMatch>().HasValue ? this.MatchConfig<IWaterElementalMatch>().Value.UnPack() : null);
			break;
		case TElementalMatchConfig.IWoodElementalMatch:
			_o.MatchConfig.Value = (this.MatchConfig<IWoodElementalMatch>().HasValue ? this.MatchConfig<IWoodElementalMatch>().Value.UnPack() : null);
			break;
		}
		_o.Range = new TElementalRangeUnion();
		_o.Range.Type = RangeType;
		switch (RangeType)
		{
		case TElementalRange.IBaseShapeElementalRange:
			_o.Range.Value = (this.Range<IBaseShapeElementalRange>().HasValue ? this.Range<IBaseShapeElementalRange>().Value.UnPack() : null);
			break;
		case TElementalRange.ITransportBoxElementalRange:
			_o.Range.Value = (this.Range<ITransportBoxElementalRange>().HasValue ? this.Range<ITransportBoxElementalRange>().Value.UnPack() : null);
			break;
		}
		_o.OnActiveEffectActions = new List<IElementalMatchActionsT>();
		for (int i = 0; i < OnActiveEffectActionsLength; i++)
		{
			_o.OnActiveEffectActions.Add(OnActiveEffectActions(i).HasValue ? OnActiveEffectActions(i).Value.UnPack() : null);
		}
		_o.OnLoseEffectActions = new List<IElementalMatchActionsT>();
		for (int j = 0; j < OnLoseEffectActionsLength; j++)
		{
			_o.OnLoseEffectActions.Add(OnLoseEffectActions(j).HasValue ? OnLoseEffectActions(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IElementalEffectComponent> Pack(FlatBufferBuilder builder, IElementalEffectComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TElementalMatchConfig matchConfig_type = ((_o.MatchConfig != null) ? _o.MatchConfig.Type : TElementalMatchConfig.NONE);
		int matchConfigOffset = ((_o.MatchConfig != null) ? TElementalMatchConfigUnion.Pack(builder, _o.MatchConfig) : 0);
		TElementalRange range_type = ((_o.Range != null) ? _o.Range.Type : TElementalRange.NONE);
		int rangeOffset = ((_o.Range != null) ? TElementalRangeUnion.Pack(builder, _o.Range) : 0);
		VectorOffset onActiveEffectActionsOffset = default;
		if (_o.OnActiveEffectActions != null)
		{
			Offset<IElementalMatchActions>[] array = new Offset<IElementalMatchActions>[_o.OnActiveEffectActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IElementalMatchActions.Pack(builder, _o.OnActiveEffectActions[i]);
			}
			onActiveEffectActionsOffset = CreateOnActiveEffectActionsVector(builder, array);
		}
		VectorOffset onLoseEffectActionsOffset = default;
		if (_o.OnLoseEffectActions != null)
		{
			Offset<IElementalMatchActions>[] array2 = new Offset<IElementalMatchActions>[_o.OnLoseEffectActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IElementalMatchActions.Pack(builder, _o.OnLoseEffectActions[j]);
			}
			onLoseEffectActionsOffset = CreateOnLoseEffectActionsVector(builder, array2);
		}
		return CreateIElementalEffectComponent(builder, _o.Disabled, matchConfig_type, matchConfigOffset, range_type, rangeOffset, onActiveEffectActionsOffset, onLoseEffectActionsOffset, _o.NullMask);
	}
}
