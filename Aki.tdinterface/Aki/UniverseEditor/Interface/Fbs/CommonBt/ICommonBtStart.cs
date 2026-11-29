using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public struct ICommonBtStart : IFlatbufferObject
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

	public TCommonBtNode ChildType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return TCommonBtNode.NONE;
			}
			return (TCommonBtNode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static ICommonBtStart GetRootAsICommonBtStart(ByteBuffer _bb)
	{
		return GetRootAsICommonBtStart(_bb, default);
	}

	public static ICommonBtStart GetRootAsICommonBtStart(ByteBuffer _bb, ICommonBtStart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtStart __assign(int _i, ByteBuffer _bb)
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

	public TTable? Child<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICommonBtProbability ChildAsICommonBtProbability()
	{
		return this.Child<ICommonBtProbability>().Value;
	}

	public ICommonBtSelector ChildAsICommonBtSelector()
	{
		return this.Child<ICommonBtSelector>().Value;
	}

	public ICommonBtSequence ChildAsICommonBtSequence()
	{
		return this.Child<ICommonBtSequence>().Value;
	}

	public ICommonBtStart ChildAsICommonBtStart()
	{
		return this.Child<ICommonBtStart>().Value;
	}

	public ICommonBtTask ChildAsICommonBtTask()
	{
		return this.Child<ICommonBtTask>().Value;
	}

	public static Offset<ICommonBtStart> CreateICommonBtStart(FlatBufferBuilder builder, ECommonBtNodeType Type = ECommonBtNodeType.Start, int Id = 0, StringOffset DescOffset = default(StringOffset), VectorOffset Decorators_typeOffset = default(VectorOffset), VectorOffset DecoratorsOffset = default(VectorOffset), bool _foldedForTree = false, TCommonBtNode Child_type = TCommonBtNode.NONE, int ChildOffset = 0, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddChild(builder, ChildOffset);
		AddDecorators(builder, DecoratorsOffset);
		AddDecoratorsType(builder, Decorators_typeOffset);
		AddDesc(builder, DescOffset);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddChildType(builder, Child_type);
		Add_FoldedForTree(builder, _foldedForTree);
		AddType(builder, Type);
		return EndICommonBtStart(builder);
	}

	public static void StartICommonBtStart(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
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

	public static void AddChildType(FlatBufferBuilder builder, TCommonBtNode childType)
	{
		builder.AddByte(6, (byte)childType, (byte)0);
	}

	public static void AddChild(FlatBufferBuilder builder, int childOffset)
	{
		builder.AddOffset(7, childOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<ICommonBtStart> EndICommonBtStart(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtStart>(builder.EndTable());
	}

	public ICommonBtStartT UnPack()
	{
		ICommonBtStartT commonBtStartT = new ICommonBtStartT();
		UnPackTo(commonBtStartT);
		return commonBtStartT;
	}

	public void UnPackTo(ICommonBtStartT _o)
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
		_o.Child = new TCommonBtNodeUnion();
		_o.Child.Type = ChildType;
		switch (ChildType)
		{
		case TCommonBtNode.ICommonBtProbability:
			_o.Child.Value = (this.Child<ICommonBtProbability>().HasValue ? this.Child<ICommonBtProbability>().Value.UnPack() : null);
			break;
		case TCommonBtNode.ICommonBtSelector:
			_o.Child.Value = (this.Child<ICommonBtSelector>().HasValue ? this.Child<ICommonBtSelector>().Value.UnPack() : null);
			break;
		case TCommonBtNode.ICommonBtSequence:
			_o.Child.Value = (this.Child<ICommonBtSequence>().HasValue ? this.Child<ICommonBtSequence>().Value.UnPack() : null);
			break;
		case TCommonBtNode.ICommonBtStart:
			_o.Child.Value = (this.Child<ICommonBtStart>().HasValue ? this.Child<ICommonBtStart>().Value.UnPack() : null);
			break;
		case TCommonBtNode.ICommonBtTask:
			_o.Child.Value = (this.Child<ICommonBtTask>().HasValue ? this.Child<ICommonBtTask>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ICommonBtStart> Pack(FlatBufferBuilder builder, ICommonBtStartT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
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
		TCommonBtNode child_type = ((_o.Child != null) ? _o.Child.Type : TCommonBtNode.NONE);
		int childOffset = ((_o.Child != null) ? TCommonBtNodeUnion.Pack(builder, _o.Child) : 0);
		return CreateICommonBtStart(builder, _o.Type, _o.Id, descOffset, decorators_typeOffset, decoratorsOffset, _o._FoldedForTree, child_type, childOffset, _o.NullMask);
	}
}
