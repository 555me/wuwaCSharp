using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitBulletGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool MatchAny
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

	public int HitBulletsTypeLength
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

	public int HitBulletsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHitBulletGroup GetRootAsIHitBulletGroup(ByteBuffer _bb)
	{
		return GetRootAsIHitBulletGroup(_bb, default);
	}

	public static IHitBulletGroup GetRootAsIHitBulletGroup(ByteBuffer _bb, IHitBulletGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitBulletGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public THitBulletType HitBulletsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return THitBulletType.NONE;
		}
		return (THitBulletType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<THitBulletType> GetHitBulletsTypeBytes()
	{
		return __p.__vector_as_span<THitBulletType>(6, 1);
	}

	public THitBulletType[] GetHitBulletsTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		THitBulletType[] array = new THitBulletType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (THitBulletType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? HitBullets<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IHitBulletGroup> CreateIHitBulletGroup(FlatBufferBuilder builder, bool MatchAny = false, VectorOffset HitBullets_typeOffset = default(VectorOffset), VectorOffset HitBulletsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddHitBullets(builder, HitBulletsOffset);
		AddHitBulletsType(builder, HitBullets_typeOffset);
		AddMatchAny(builder, MatchAny);
		return EndIHitBulletGroup(builder);
	}

	public static void StartIHitBulletGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddMatchAny(FlatBufferBuilder builder, bool matchAny)
	{
		builder.AddBool(0, matchAny, false);
	}

	public static void AddHitBulletsType(FlatBufferBuilder builder, VectorOffset hitBulletsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, hitBulletsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateHitBulletsTypeVector(FlatBufferBuilder builder, THitBulletType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHitBulletsTypeVectorBlock(FlatBufferBuilder builder, THitBulletType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<THitBulletType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHitBulletsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<THitBulletType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<THitBulletType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHitBulletsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<THitBulletType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHitBulletsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddHitBullets(FlatBufferBuilder builder, VectorOffset hitBulletsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, hitBulletsOffset.Value, 0);
	}

	public static VectorOffset CreateHitBulletsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHitBulletsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHitBulletsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHitBulletsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHitBulletsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IHitBulletGroup> EndIHitBulletGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitBulletGroup>(builder.EndTable());
	}

	public IHitBulletGroupT UnPack()
	{
		IHitBulletGroupT hitBulletGroupT = new IHitBulletGroupT();
		UnPackTo(hitBulletGroupT);
		return hitBulletGroupT;
	}

	public void UnPackTo(IHitBulletGroupT _o)
	{
		_o.MatchAny = MatchAny;
		_o.HitBullets = new List<THitBulletTypeUnion>();
		for (int i = 0; i < HitBulletsLength; i++)
		{
			THitBulletTypeUnion tHitBulletTypeUnion = new THitBulletTypeUnion();
			tHitBulletTypeUnion.Type = HitBulletsType(i);
			switch (HitBulletsType(i))
			{
			case THitBulletType.IHitBulletTypeAllCharacterAttack:
				tHitBulletTypeUnion.Value = (this.HitBullets<IHitBulletTypeAllCharacterAttack>(i).HasValue ? this.HitBullets<IHitBulletTypeAllCharacterAttack>(i).Value.UnPack() : null);
				break;
			case THitBulletType.IHitBulletTypeCrystalAttack:
				tHitBulletTypeUnion.Value = (this.HitBullets<IHitBulletTypeCrystalAttack>(i).HasValue ? this.HitBullets<IHitBulletTypeCrystalAttack>(i).Value.UnPack() : null);
				break;
			case THitBulletType.IHitBulletTypeFixedBulletId:
				tHitBulletTypeUnion.Value = (this.HitBullets<IHitBulletTypeFixedBulletId>(i).HasValue ? this.HitBullets<IHitBulletTypeFixedBulletId>(i).Value.UnPack() : null);
				break;
			case THitBulletType.IHitBulletTypeOnlyDropAttack:
				tHitBulletTypeUnion.Value = (this.HitBullets<IHitBulletTypeOnlyDropAttack>(i).HasValue ? this.HitBullets<IHitBulletTypeOnlyDropAttack>(i).Value.UnPack() : null);
				break;
			case THitBulletType.IHitBulletTypePlayerAttack:
				tHitBulletTypeUnion.Value = (this.HitBullets<IHitBulletTypePlayerAttack>(i).HasValue ? this.HitBullets<IHitBulletTypePlayerAttack>(i).Value.UnPack() : null);
				break;
			case THitBulletType.IHitBulletTypePlayerOrThrenodianAttack:
				tHitBulletTypeUnion.Value = (this.HitBullets<IHitBulletTypePlayerOrThrenodianAttack>(i).HasValue ? this.HitBullets<IHitBulletTypePlayerOrThrenodianAttack>(i).Value.UnPack() : null);
				break;
			}
			_o.HitBullets.Add(tHitBulletTypeUnion);
		}
	}

	public static Offset<IHitBulletGroup> Pack(FlatBufferBuilder builder, IHitBulletGroupT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset hitBullets_typeOffset = default;
		if (_o.HitBullets != null)
		{
			THitBulletType[] array = new THitBulletType[_o.HitBullets.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.HitBullets[i].Type;
			}
			hitBullets_typeOffset = CreateHitBulletsTypeVector(builder, array);
		}
		VectorOffset hitBulletsOffset = default;
		if (_o.HitBullets != null)
		{
			int[] array2 = new int[_o.HitBullets.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = THitBulletTypeUnion.Pack(builder, _o.HitBullets[j]);
			}
			hitBulletsOffset = CreateHitBulletsVector(builder, array2);
		}
		return CreateIHitBulletGroup(builder, _o.MatchAny, hitBullets_typeOffset, hitBulletsOffset);
	}
}
