using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityMatchPlayer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityMatchType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityMatchType.Player;
			}
			return (EEntityMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MatchRoleOptionTypeLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MatchRoleOptionLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool ChangeRoleTrigger
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static IEntityMatchPlayer GetRootAsIEntityMatchPlayer(ByteBuffer _bb)
	{
		return GetRootAsIEntityMatchPlayer(_bb, default);
	}

	public static IEntityMatchPlayer GetRootAsIEntityMatchPlayer(ByteBuffer _bb, IEntityMatchPlayer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityMatchPlayer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TMatchRoleOption> GetMatchRoleOptionTypeBytes()
	{
		return __p.__vector_as_span<TMatchRoleOption>(6, 1);
	}

	public TMatchRoleOption[] GetMatchRoleOptionTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TMatchRoleOption[] array = new TMatchRoleOption[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TMatchRoleOption)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? MatchRoleOption<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IEntityMatchPlayer> CreateIEntityMatchPlayer(FlatBufferBuilder builder, EEntityMatchType Type = EEntityMatchType.Player, VectorOffset MatchRoleOption_typeOffset = default(VectorOffset), VectorOffset MatchRoleOptionOffset = default(VectorOffset), bool ChangeRoleTrigger = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMatchRoleOption(builder, MatchRoleOptionOffset);
		AddMatchRoleOptionType(builder, MatchRoleOption_typeOffset);
		AddNullMask(builder, NullMask);
		AddChangeRoleTrigger(builder, ChangeRoleTrigger);
		AddType(builder, Type);
		return EndIEntityMatchPlayer(builder);
	}

	public static void StartIEntityMatchPlayer(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityMatchType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMatchRoleOptionType(FlatBufferBuilder builder, VectorOffset matchRoleOptionTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, matchRoleOptionTypeOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionTypeVector(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TMatchRoleOption> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TMatchRoleOption>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddMatchRoleOption(FlatBufferBuilder builder, VectorOffset matchRoleOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, matchRoleOptionOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddChangeRoleTrigger(FlatBufferBuilder builder, bool changeRoleTrigger)
	{
		builder.AddBool(3, changeRoleTrigger, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IEntityMatchPlayer> EndIEntityMatchPlayer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityMatchPlayer>(builder.EndTable());
	}

	public IEntityMatchPlayerT UnPack()
	{
		IEntityMatchPlayerT entityMatchPlayerT = new IEntityMatchPlayerT();
		UnPackTo(entityMatchPlayerT);
		return entityMatchPlayerT;
	}

	public void UnPackTo(IEntityMatchPlayerT _o)
	{
		_o.Type = Type;
		_o.MatchRoleOption = new List<TMatchRoleOptionUnion>();
		for (int i = 0; i < MatchRoleOptionLength; i++)
		{
			TMatchRoleOptionUnion tMatchRoleOptionUnion = new TMatchRoleOptionUnion();
			tMatchRoleOptionUnion.Type = MatchRoleOptionType(i);
			switch (MatchRoleOptionType(i))
			{
			case TMatchRoleOption.IMatchAssistCharacterRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchAssistCharacterRole>(i).HasValue ? this.MatchRoleOption<IMatchAssistCharacterRole>(i).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPhantomRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPhantomRole>(i).HasValue ? this.MatchRoleOption<IMatchPhantomRole>(i).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPlayerRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPlayerRole>(i).HasValue ? this.MatchRoleOption<IMatchPlayerRole>(i).Value.UnPack() : null);
				break;
			}
			_o.MatchRoleOption.Add(tMatchRoleOptionUnion);
		}
		_o.ChangeRoleTrigger = ChangeRoleTrigger;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityMatchPlayer> Pack(FlatBufferBuilder builder, IEntityMatchPlayerT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset matchRoleOption_typeOffset = default;
		if (_o.MatchRoleOption != null)
		{
			TMatchRoleOption[] array = new TMatchRoleOption[_o.MatchRoleOption.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.MatchRoleOption[i].Type;
			}
			matchRoleOption_typeOffset = CreateMatchRoleOptionTypeVector(builder, array);
		}
		VectorOffset matchRoleOptionOffset = default;
		if (_o.MatchRoleOption != null)
		{
			int[] array2 = new int[_o.MatchRoleOption.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TMatchRoleOptionUnion.Pack(builder, _o.MatchRoleOption[j]);
			}
			matchRoleOptionOffset = CreateMatchRoleOptionVector(builder, array2);
		}
		return CreateIEntityMatchPlayer(builder, _o.Type, matchRoleOption_typeOffset, matchRoleOptionOffset, _o.ChangeRoleTrigger, _o.NullMask);
	}
}
