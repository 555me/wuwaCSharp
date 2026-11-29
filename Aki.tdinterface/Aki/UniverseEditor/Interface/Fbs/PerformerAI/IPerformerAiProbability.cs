using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public struct IPerformerAiProbability : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPerformerAiNodeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPerformerAiNodeType.Start;
			}
			return (EPerformerAiNodeType)__p.bb.Get(num + __p.bb_pos);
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

	public int ChildrenTypeLength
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

	public int ChildrenLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RandomWeightsLength
	{
		get
		{
			int num = __p.__offset(20);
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
			int num = __p.__offset(22);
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

	public static IPerformerAiProbability GetRootAsIPerformerAiProbability(ByteBuffer _bb)
	{
		return GetRootAsIPerformerAiProbability(_bb, default);
	}

	public static IPerformerAiProbability GetRootAsIPerformerAiProbability(ByteBuffer _bb, IPerformerAiProbability obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformerAiProbability __assign(int _i, ByteBuffer _bb)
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

	public TPerformerAiDecorator DecoratorsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TPerformerAiDecorator.NONE;
		}
		return (TPerformerAiDecorator)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TPerformerAiDecorator> GetDecoratorsTypeBytes()
	{
		return __p.__vector_as_span<TPerformerAiDecorator>(10, 1);
	}

	public TPerformerAiDecorator[] GetDecoratorsTypeArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TPerformerAiDecorator[] array = new TPerformerAiDecorator[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TPerformerAiDecorator)__p.bb.Get(num2 + i);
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

	public TPerformerAiNode ChildrenType(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return TPerformerAiNode.NONE;
		}
		return (TPerformerAiNode)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TPerformerAiNode> GetChildrenTypeBytes()
	{
		return __p.__vector_as_span<TPerformerAiNode>(16, 1);
	}

	public TPerformerAiNode[] GetChildrenTypeArray()
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TPerformerAiNode[] array = new TPerformerAiNode[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TPerformerAiNode)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Children<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public float RandomWeights(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRandomWeightsBytes()
	{
		return __p.__vector_as_span<float>(20, 4);
	}

	public float[] GetRandomWeightsArray()
	{
		return __p.__vector_as_array<float>(20);
	}

	public static Offset<IPerformerAiProbability> CreateIPerformerAiProbability(FlatBufferBuilder builder, EPerformerAiNodeType Type = EPerformerAiNodeType.Start, int Id = 0, StringOffset DescOffset = default(StringOffset), VectorOffset Decorators_typeOffset = default(VectorOffset), VectorOffset DecoratorsOffset = default(VectorOffset), bool _foldedForTree = false, VectorOffset Children_typeOffset = default(VectorOffset), VectorOffset ChildrenOffset = default(VectorOffset), VectorOffset RandomWeightsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddRandomWeights(builder, RandomWeightsOffset);
		AddChildren(builder, ChildrenOffset);
		AddChildrenType(builder, Children_typeOffset);
		AddDecorators(builder, DecoratorsOffset);
		AddDecoratorsType(builder, Decorators_typeOffset);
		AddDesc(builder, DescOffset);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		Add_FoldedForTree(builder, _foldedForTree);
		AddType(builder, Type);
		return EndIPerformerAiProbability(builder);
	}

	public static void StartIPerformerAiProbability(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, EPerformerAiNodeType type)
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

	public static VectorOffset CreateDecoratorsTypeVector(FlatBufferBuilder builder, TPerformerAiDecorator[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDecoratorsTypeVectorBlock(FlatBufferBuilder builder, TPerformerAiDecorator[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TPerformerAiDecorator>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDecoratorsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TPerformerAiDecorator> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TPerformerAiDecorator>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDecoratorsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TPerformerAiDecorator>(dataPtr, sizeInBytes);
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

	public static void AddChildrenType(FlatBufferBuilder builder, VectorOffset childrenTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, childrenTypeOffset.Value, 0);
	}

	public static VectorOffset CreateChildrenTypeVector(FlatBufferBuilder builder, TPerformerAiNode[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenTypeVectorBlock(FlatBufferBuilder builder, TPerformerAiNode[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TPerformerAiNode>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TPerformerAiNode> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TPerformerAiNode>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TPerformerAiNode>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartChildrenTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddChildren(FlatBufferBuilder builder, VectorOffset childrenOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, childrenOffset.Value, 0);
	}

	public static VectorOffset CreateChildrenVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartChildrenVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRandomWeights(FlatBufferBuilder builder, VectorOffset randomWeightsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, randomWeightsOffset.Value, 0);
	}

	public static VectorOffset CreateRandomWeightsVector(FlatBufferBuilder builder, float[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddFloat(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRandomWeightsVectorBlock(FlatBufferBuilder builder, float[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<float>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRandomWeightsVectorBlock(FlatBufferBuilder builder, ArraySegment<float> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<float>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRandomWeightsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<float>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRandomWeightsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IPerformerAiProbability> EndIPerformerAiProbability(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformerAiProbability>(builder.EndTable());
	}

	public IPerformerAiProbabilityT UnPack()
	{
		IPerformerAiProbabilityT performerAiProbabilityT = new IPerformerAiProbabilityT();
		UnPackTo(performerAiProbabilityT);
		return performerAiProbabilityT;
	}

	public void UnPackTo(IPerformerAiProbabilityT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.Desc = Desc;
		_o.Decorators = new List<TPerformerAiDecoratorUnion>();
		for (int i = 0; i < DecoratorsLength; i++)
		{
			TPerformerAiDecoratorUnion tPerformerAiDecoratorUnion = new TPerformerAiDecoratorUnion();
			tPerformerAiDecoratorUnion.Type = DecoratorsType(i);
			switch (DecoratorsType(i))
			{
			case TPerformerAiDecorator.IPerformerAiAlwaysFalseDecorator:
				tPerformerAiDecoratorUnion.Value = (this.Decorators<IPerformerAiAlwaysFalseDecorator>(i).HasValue ? this.Decorators<IPerformerAiAlwaysFalseDecorator>(i).Value.UnPack() : null);
				break;
			case TPerformerAiDecorator.IPerformerAiAlwaysTrueDecorator:
				tPerformerAiDecoratorUnion.Value = (this.Decorators<IPerformerAiAlwaysTrueDecorator>(i).HasValue ? this.Decorators<IPerformerAiAlwaysTrueDecorator>(i).Value.UnPack() : null);
				break;
			case TPerformerAiDecorator.IPerformerAiConditionDecorator:
				tPerformerAiDecoratorUnion.Value = (this.Decorators<IPerformerAiConditionDecorator>(i).HasValue ? this.Decorators<IPerformerAiConditionDecorator>(i).Value.UnPack() : null);
				break;
			case TPerformerAiDecorator.IPerformerAiCoolDownDecorator:
				tPerformerAiDecoratorUnion.Value = (this.Decorators<IPerformerAiCoolDownDecorator>(i).HasValue ? this.Decorators<IPerformerAiCoolDownDecorator>(i).Value.UnPack() : null);
				break;
			case TPerformerAiDecorator.IPerformerAiDoOnceDecorator:
				tPerformerAiDecoratorUnion.Value = (this.Decorators<IPerformerAiDoOnceDecorator>(i).HasValue ? this.Decorators<IPerformerAiDoOnceDecorator>(i).Value.UnPack() : null);
				break;
			}
			_o.Decorators.Add(tPerformerAiDecoratorUnion);
		}
		_o._FoldedForTree = _FoldedForTree;
		_o.Children = new List<TPerformerAiNodeUnion>();
		for (int j = 0; j < ChildrenLength; j++)
		{
			TPerformerAiNodeUnion tPerformerAiNodeUnion = new TPerformerAiNodeUnion();
			tPerformerAiNodeUnion.Type = ChildrenType(j);
			switch (ChildrenType(j))
			{
			case TPerformerAiNode.IPerformerAiProbability:
				tPerformerAiNodeUnion.Value = (this.Children<IPerformerAiProbability>(j).HasValue ? this.Children<IPerformerAiProbability>(j).Value.UnPack() : null);
				break;
			case TPerformerAiNode.IPerformerAiSelector:
				tPerformerAiNodeUnion.Value = (this.Children<IPerformerAiSelector>(j).HasValue ? this.Children<IPerformerAiSelector>(j).Value.UnPack() : null);
				break;
			case TPerformerAiNode.IPerformerAiSequence:
				tPerformerAiNodeUnion.Value = (this.Children<IPerformerAiSequence>(j).HasValue ? this.Children<IPerformerAiSequence>(j).Value.UnPack() : null);
				break;
			case TPerformerAiNode.IPerformerAiStart:
				tPerformerAiNodeUnion.Value = (this.Children<IPerformerAiStart>(j).HasValue ? this.Children<IPerformerAiStart>(j).Value.UnPack() : null);
				break;
			case TPerformerAiNode.IPerformerAiTask:
				tPerformerAiNodeUnion.Value = (this.Children<IPerformerAiTask>(j).HasValue ? this.Children<IPerformerAiTask>(j).Value.UnPack() : null);
				break;
			}
			_o.Children.Add(tPerformerAiNodeUnion);
		}
		_o.RandomWeights = new List<float>();
		for (int k = 0; k < RandomWeightsLength; k++)
		{
			_o.RandomWeights.Add(RandomWeights(k));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPerformerAiProbability> Pack(FlatBufferBuilder builder, IPerformerAiProbabilityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset descOffset = ((_o.Desc == null) ? default(StringOffset) : builder.CreateString(_o.Desc));
		VectorOffset decorators_typeOffset = default;
		if (_o.Decorators != null)
		{
			TPerformerAiDecorator[] array = new TPerformerAiDecorator[_o.Decorators.Count];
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
				array2[j] = TPerformerAiDecoratorUnion.Pack(builder, _o.Decorators[j]);
			}
			decoratorsOffset = CreateDecoratorsVector(builder, array2);
		}
		VectorOffset children_typeOffset = default;
		if (_o.Children != null)
		{
			TPerformerAiNode[] array3 = new TPerformerAiNode[_o.Children.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = _o.Children[k].Type;
			}
			children_typeOffset = CreateChildrenTypeVector(builder, array3);
		}
		VectorOffset childrenOffset = default;
		if (_o.Children != null)
		{
			int[] array4 = new int[_o.Children.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = TPerformerAiNodeUnion.Pack(builder, _o.Children[l]);
			}
			childrenOffset = CreateChildrenVector(builder, array4);
		}
		VectorOffset randomWeightsOffset = default;
		if (_o.RandomWeights != null)
		{
			float[] data = _o.RandomWeights.ToArray();
			randomWeightsOffset = CreateRandomWeightsVector(builder, data);
		}
		return CreateIPerformerAiProbability(builder, _o.Type, _o.Id, descOffset, decorators_typeOffset, decoratorsOffset, _o._FoldedForTree, children_typeOffset, childrenOffset, randomWeightsOffset, _o.NullMask);
	}
}
