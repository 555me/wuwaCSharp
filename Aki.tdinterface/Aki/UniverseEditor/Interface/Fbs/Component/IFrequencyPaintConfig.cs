using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFrequencyPaintConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EntityState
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

	public TFrequencyPaintLineOption LineTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TFrequencyPaintLineOption.NONE;
			}
			return (TFrequencyPaintLineOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SuccessActionsLength
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IFrequencyPaintConfig GetRootAsIFrequencyPaintConfig(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyPaintConfig(_bb, default);
	}

	public static IFrequencyPaintConfig GetRootAsIFrequencyPaintConfig(ByteBuffer _bb, IFrequencyPaintConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyPaintConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEntityStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEntityStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? LineType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFrequencyPaintConnectLine LineTypeAsIFrequencyPaintConnectLine()
	{
		return this.LineType<IFrequencyPaintConnectLine>().Value;
	}

	public IFrequencyPaintEncloseLine LineTypeAsIFrequencyPaintEncloseLine()
	{
		return this.LineType<IFrequencyPaintEncloseLine>().Value;
	}

	public IFrequencyPaintStraightLine LineTypeAsIFrequencyPaintStraightLine()
	{
		return this.LineType<IFrequencyPaintStraightLine>().Value;
	}

	public IFrequencyPaintStrokeLine LineTypeAsIFrequencyPaintStrokeLine()
	{
		return this.LineType<IFrequencyPaintStrokeLine>().Value;
	}

	public IActionInfo? SuccessActions(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFrequencyPaintConfig> CreateIFrequencyPaintConfig(FlatBufferBuilder builder, StringOffset EntityStateOffset = default(StringOffset), TFrequencyPaintLineOption LineType_type = TFrequencyPaintLineOption.NONE, int LineTypeOffset = 0, VectorOffset SuccessActionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSuccessActions(builder, SuccessActionsOffset);
		AddLineType(builder, LineTypeOffset);
		AddEntityState(builder, EntityStateOffset);
		AddLineTypeType(builder, LineType_type);
		return EndIFrequencyPaintConfig(builder);
	}

	public static void StartIFrequencyPaintConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddEntityState(FlatBufferBuilder builder, StringOffset entityStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityStateOffset.Value, 0);
	}

	public static void AddLineTypeType(FlatBufferBuilder builder, TFrequencyPaintLineOption lineTypeType)
	{
		builder.AddByte(1, (byte)lineTypeType, (byte)0);
	}

	public static void AddLineType(FlatBufferBuilder builder, int lineTypeOffset)
	{
		builder.AddOffset(2, lineTypeOffset, 0);
	}

	public static void AddSuccessActions(FlatBufferBuilder builder, VectorOffset successActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, successActionsOffset.Value, 0);
	}

	public static VectorOffset CreateSuccessActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSuccessActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSuccessActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSuccessActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSuccessActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IFrequencyPaintConfig> EndIFrequencyPaintConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyPaintConfig>(builder.EndTable());
	}

	public IFrequencyPaintConfigT UnPack()
	{
		IFrequencyPaintConfigT frequencyPaintConfigT = new IFrequencyPaintConfigT();
		UnPackTo(frequencyPaintConfigT);
		return frequencyPaintConfigT;
	}

	public void UnPackTo(IFrequencyPaintConfigT _o)
	{
		_o.EntityState = EntityState;
		_o.LineType = new TFrequencyPaintLineOptionUnion();
		_o.LineType.Type = LineTypeType;
		switch (LineTypeType)
		{
		case TFrequencyPaintLineOption.IFrequencyPaintConnectLine:
			_o.LineType.Value = (this.LineType<IFrequencyPaintConnectLine>().HasValue ? this.LineType<IFrequencyPaintConnectLine>().Value.UnPack() : null);
			break;
		case TFrequencyPaintLineOption.IFrequencyPaintEncloseLine:
			_o.LineType.Value = (this.LineType<IFrequencyPaintEncloseLine>().HasValue ? this.LineType<IFrequencyPaintEncloseLine>().Value.UnPack() : null);
			break;
		case TFrequencyPaintLineOption.IFrequencyPaintStraightLine:
			_o.LineType.Value = (this.LineType<IFrequencyPaintStraightLine>().HasValue ? this.LineType<IFrequencyPaintStraightLine>().Value.UnPack() : null);
			break;
		case TFrequencyPaintLineOption.IFrequencyPaintStrokeLine:
			_o.LineType.Value = (this.LineType<IFrequencyPaintStrokeLine>().HasValue ? this.LineType<IFrequencyPaintStrokeLine>().Value.UnPack() : null);
			break;
		}
		_o.SuccessActions = new List<IActionInfoT>();
		for (int i = 0; i < SuccessActionsLength; i++)
		{
			_o.SuccessActions.Add(SuccessActions(i).HasValue ? SuccessActions(i).Value.UnPack() : null);
		}
	}

	public static Offset<IFrequencyPaintConfig> Pack(FlatBufferBuilder builder, IFrequencyPaintConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset entityStateOffset = ((_o.EntityState == null) ? default(StringOffset) : builder.CreateString(_o.EntityState));
		TFrequencyPaintLineOption lineType_type = ((_o.LineType != null) ? _o.LineType.Type : TFrequencyPaintLineOption.NONE);
		int lineTypeOffset = ((_o.LineType != null) ? TFrequencyPaintLineOptionUnion.Pack(builder, _o.LineType) : 0);
		VectorOffset successActionsOffset = default;
		if (_o.SuccessActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.SuccessActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.SuccessActions[i]);
			}
			successActionsOffset = CreateSuccessActionsVector(builder, array);
		}
		return CreateIFrequencyPaintConfig(builder, entityStateOffset, lineType_type, lineTypeOffset, successActionsOffset);
	}
}
