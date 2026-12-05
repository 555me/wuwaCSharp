using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public struct ICommonBtTask : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonBtNodeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonBtNodeType.Start;
			}
			return (ECommonBtNodeType)__p.bb.Get(num + __p.bb_pos);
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

	public string Desc
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DecoratorsTypeLength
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

	public int DecoratorsLength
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

	public bool _FoldedForTree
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

	public ICommonBtActionInfo? ActionInfo
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ICommonBtActionInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static ICommonBtTask GetRootAsICommonBtTask(ByteBuffer _bb)
	{
		return GetRootAsICommonBtTask(_bb, default);
	}

	public static ICommonBtTask GetRootAsICommonBtTask(ByteBuffer _bb, ICommonBtTask obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtTask __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public TCommonBtDecorator DecoratorsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TCommonBtDecorator.NONE;
		}
		return (TCommonBtDecorator)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TCommonBtDecorator> GetDecoratorsTypeBytes()
	{
		return __p.__vector_as_span<TCommonBtDecorator>(10, 1);
	}

	public TCommonBtDecorator[] GetDecoratorsTypeArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TCommonBtDecorator[] array = new TCommonBtDecorator[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TCommonBtDecorator)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Decorators<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ICommonBtTask> CreateICommonBtTask(FlatBufferBuilder builder, ECommonBtNodeType Type = ECommonBtNodeType.Start, int Id = 0, StringOffset DescOffset = default(StringOffset), VectorOffset Decorators_typeOffset = default(VectorOffset), VectorOffset DecoratorsOffset = default(VectorOffset), bool _foldedForTree = false, Offset<ICommonBtActionInfo> ActionInfoOffset = default(Offset<ICommonBtActionInfo>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddActionInfo(builder, ActionInfoOffset);
		AddDecorators(builder, DecoratorsOffset);
		AddDecoratorsType(builder, Decorators_typeOffset);
		AddDesc(builder, DescOffset);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		Add_FoldedForTree(builder, _foldedForTree);
		AddType(builder, Type);
		return EndICommonBtTask(builder);
	}

	public static void StartICommonBtTask(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonBtNodeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddDesc(FlatBufferBuilder builder, StringOffset descOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, descOffset.Value, 0);
	}

	public static void AddDecoratorsType(FlatBufferBuilder builder, VectorOffset decoratorsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, decoratorsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateDecoratorsTypeVector(FlatBufferBuilder builder, TCommonBtDecorator[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDecoratorsTypeVectorBlock(FlatBufferBuilder builder, TCommonBtDecorator[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TCommonBtDecorator>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDecoratorsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TCommonBtDecorator> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TCommonBtDecorator>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDecoratorsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TCommonBtDecorator>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDecoratorsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddDecorators(FlatBufferBuilder builder, VectorOffset decoratorsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, decoratorsOffset.Value, 0);
	}

	public static VectorOffset CreateDecoratorsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDecoratorsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDecoratorsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDecoratorsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDecoratorsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void Add_FoldedForTree(FlatBufferBuilder builder, bool _FoldedForTree)
	{
		builder.AddBool(5, _FoldedForTree, false);
	}

	public static void AddActionInfo(FlatBufferBuilder builder, Offset<ICommonBtActionInfo> actionInfoOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, actionInfoOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ICommonBtTask> EndICommonBtTask(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtTask>(builder.EndTable());
	}

	public ICommonBtTaskT UnPack()
	{
		ICommonBtTaskT commonBtTaskT = new ICommonBtTaskT();
		UnPackTo(commonBtTaskT);
		return commonBtTaskT;
	}

	public void UnPackTo(ICommonBtTaskT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.Desc = Desc;
		_o.Decorators = new List<TCommonBtDecoratorUnion>();
		for (int i = 0; i < DecoratorsLength; i++)
		{
			TCommonBtDecoratorUnion tCommonBtDecoratorUnion = new TCommonBtDecoratorUnion();
			tCommonBtDecoratorUnion.Type = DecoratorsType(i);
			switch (DecoratorsType(i))
			{
			case TCommonBtDecorator.ICommonBtAlwaysFalseDecorator:
				tCommonBtDecoratorUnion.Value = (this.Decorators<ICommonBtAlwaysFalseDecorator>(i).HasValue ? this.Decorators<ICommonBtAlwaysFalseDecorator>(i).Value.UnPack() : null);
				break;
			case TCommonBtDecorator.ICommonBtAlwaysTrueDecorator:
				tCommonBtDecoratorUnion.Value = (this.Decorators<ICommonBtAlwaysTrueDecorator>(i).HasValue ? this.Decorators<ICommonBtAlwaysTrueDecorator>(i).Value.UnPack() : null);
				break;
			case TCommonBtDecorator.ICommonBtConditionDecorator:
				tCommonBtDecoratorUnion.Value = (this.Decorators<ICommonBtConditionDecorator>(i).HasValue ? this.Decorators<ICommonBtConditionDecorator>(i).Value.UnPack() : null);
				break;
			case TCommonBtDecorator.ICommonBtCoolDownDecorator:
				tCommonBtDecoratorUnion.Value = (this.Decorators<ICommonBtCoolDownDecorator>(i).HasValue ? this.Decorators<ICommonBtCoolDownDecorator>(i).Value.UnPack() : null);
				break;
			case TCommonBtDecorator.ICommonBtDoOnceDecorator:
				tCommonBtDecoratorUnion.Value = (this.Decorators<ICommonBtDoOnceDecorator>(i).HasValue ? this.Decorators<ICommonBtDoOnceDecorator>(i).Value.UnPack() : null);
				break;
			}
			_o.Decorators.Add(tCommonBtDecoratorUnion);
		}
		_o._FoldedForTree = _FoldedForTree;
		_o.ActionInfo = (ActionInfo.HasValue ? ActionInfo.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ICommonBtTask> Pack(FlatBufferBuilder builder, ICommonBtTaskT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset descOffset = ((_o.Desc == null) ? default(StringOffset) : builder.CreateString(_o.Desc));
		VectorOffset decorators_typeOffset = default;
		if (_o.Decorators != null)
		{
			TCommonBtDecorator[] array = new TCommonBtDecorator[_o.Decorators.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Decorators[i].Type;
			}
			decorators_typeOffset = CreateDecoratorsTypeVector(builder, array);
		}
		VectorOffset decoratorsOffset = default;
		if (_o.Decorators != null)
		{
			int[] array2 = new int[_o.Decorators.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TCommonBtDecoratorUnion.Pack(builder, _o.Decorators[j]);
			}
			decoratorsOffset = CreateDecoratorsVector(builder, array2);
		}
		Offset<ICommonBtActionInfo> actionInfoOffset = ((_o.ActionInfo == null) ? default(Offset<ICommonBtActionInfo>) : ICommonBtActionInfo.Pack(builder, _o.ActionInfo));
		return CreateICommonBtTask(builder, _o.Type, _o.Id, descOffset, decorators_typeOffset, decoratorsOffset, _o._FoldedForTree, actionInfoOffset, _o.NullMask);
	}
}
