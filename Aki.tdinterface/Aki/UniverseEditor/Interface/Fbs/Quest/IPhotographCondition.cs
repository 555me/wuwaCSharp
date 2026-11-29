using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPhotographCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidTip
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

	public TPhotographTarget TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TPhotographTarget.NONE;
			}
			return (TPhotographTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SubTargetsTypeLength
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

	public int SubTargetsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IPhotographCondition GetRootAsIPhotographCondition(ByteBuffer _bb)
	{
		return GetRootAsIPhotographCondition(_bb, default);
	}

	public static IPhotographCondition GetRootAsIPhotographCondition(ByteBuffer _bb, IPhotographCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTipBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidTipArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPhotographTargetPlayer TargetAsIPhotographTargetPlayer()
	{
		return this.Target<IPhotographTargetPlayer>().Value;
	}

	public IPhotographTargetRolesOnScene TargetAsIPhotographTargetRolesOnScene()
	{
		return this.Target<IPhotographTargetRolesOnScene>().Value;
	}

	public TPhotographSubTarget SubTargetsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TPhotographSubTarget.NONE;
		}
		return (TPhotographSubTarget)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TPhotographSubTarget> GetSubTargetsTypeBytes()
	{
		return __p.__vector_as_span<TPhotographSubTarget>(10, 1);
	}

	public TPhotographSubTarget[] GetSubTargetsTypeArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TPhotographSubTarget[] array = new TPhotographSubTarget[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TPhotographSubTarget)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? SubTargets<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IPhotographCondition> CreateIPhotographCondition(FlatBufferBuilder builder, StringOffset TidTipOffset = default(StringOffset), TPhotographTarget Target_type = TPhotographTarget.NONE, int TargetOffset = 0, VectorOffset SubTargets_typeOffset = default(VectorOffset), VectorOffset SubTargetsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddSubTargets(builder, SubTargetsOffset);
		AddSubTargetsType(builder, SubTargets_typeOffset);
		AddTarget(builder, TargetOffset);
		AddTidTip(builder, TidTipOffset);
		AddNullMask(builder, NullMask);
		AddTargetType(builder, Target_type);
		return EndIPhotographCondition(builder);
	}

	public static void StartIPhotographCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddTidTip(FlatBufferBuilder builder, StringOffset tidTipOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidTipOffset.Value, 0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TPhotographTarget targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddSubTargetsType(FlatBufferBuilder builder, VectorOffset subTargetsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, subTargetsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateSubTargetsTypeVector(FlatBufferBuilder builder, TPhotographSubTarget[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSubTargetsTypeVectorBlock(FlatBufferBuilder builder, TPhotographSubTarget[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TPhotographSubTarget>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubTargetsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TPhotographSubTarget> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TPhotographSubTarget>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubTargetsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TPhotographSubTarget>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSubTargetsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddSubTargets(FlatBufferBuilder builder, VectorOffset subTargetsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, subTargetsOffset.Value, 0);
	}

	public static VectorOffset CreateSubTargetsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSubTargetsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubTargetsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubTargetsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSubTargetsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IPhotographCondition> EndIPhotographCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographCondition>(builder.EndTable());
	}

	public IPhotographConditionT UnPack()
	{
		IPhotographConditionT photographConditionT = new IPhotographConditionT();
		UnPackTo(photographConditionT);
		return photographConditionT;
	}

	public void UnPackTo(IPhotographConditionT _o)
	{
		_o.TidTip = TidTip;
		_o.Target = new TPhotographTargetUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TPhotographTarget.IPhotographTargetPlayer:
			_o.Target.Value = (this.Target<IPhotographTargetPlayer>().HasValue ? this.Target<IPhotographTargetPlayer>().Value.UnPack() : null);
			break;
		case TPhotographTarget.IPhotographTargetRolesOnScene:
			_o.Target.Value = (this.Target<IPhotographTargetRolesOnScene>().HasValue ? this.Target<IPhotographTargetRolesOnScene>().Value.UnPack() : null);
			break;
		}
		_o.SubTargets = new List<TPhotographSubTargetUnion>();
		for (int i = 0; i < SubTargetsLength; i++)
		{
			TPhotographSubTargetUnion tPhotographSubTargetUnion = new TPhotographSubTargetUnion();
			tPhotographSubTargetUnion.Type = SubTargetsType(i);
			switch (SubTargetsType(i))
			{
			case TPhotographSubTarget.IPhotographSubTargetAnyRole:
				tPhotographSubTargetUnion.Value = (this.SubTargets<IPhotographSubTargetAnyRole>(i).HasValue ? this.SubTargets<IPhotographSubTargetAnyRole>(i).Value.UnPack() : null);
				break;
			case TPhotographSubTarget.IPhotographSubTargetSpecificRole:
				tPhotographSubTargetUnion.Value = (this.SubTargets<IPhotographSubTargetSpecificRole>(i).HasValue ? this.SubTargets<IPhotographSubTargetSpecificRole>(i).Value.UnPack() : null);
				break;
			}
			_o.SubTargets.Add(tPhotographSubTargetUnion);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPhotographCondition> Pack(FlatBufferBuilder builder, IPhotographConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidTipOffset = ((_o.TidTip == null) ? default(StringOffset) : builder.CreateString(_o.TidTip));
		TPhotographTarget target_type = ((_o.Target != null) ? _o.Target.Type : TPhotographTarget.NONE);
		int targetOffset = ((_o.Target != null) ? TPhotographTargetUnion.Pack(builder, _o.Target) : 0);
		VectorOffset subTargets_typeOffset = default;
		if (_o.SubTargets != null)
		{
			TPhotographSubTarget[] array = new TPhotographSubTarget[_o.SubTargets.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.SubTargets[i].Type;
			}
			subTargets_typeOffset = CreateSubTargetsTypeVector(builder, array);
		}
		VectorOffset subTargetsOffset = default;
		if (_o.SubTargets != null)
		{
			int[] array2 = new int[_o.SubTargets.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TPhotographSubTargetUnion.Pack(builder, _o.SubTargets[j]);
			}
			subTargetsOffset = CreateSubTargetsVector(builder, array2);
		}
		return CreateIPhotographCondition(builder, tidTipOffset, target_type, targetOffset, subTargets_typeOffset, subTargetsOffset, _o.NullMask);
	}
}
