using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IFollowShooterJellyFishAbility : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowShooterType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowShooterType.JellyFish;
			}
			return (EFollowShooterType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AbilitiesLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFollowShooterJellyFishAbility GetRootAsIFollowShooterJellyFishAbility(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterJellyFishAbility(_bb, default);
	}

	public static IFollowShooterJellyFishAbility GetRootAsIFollowShooterJellyFishAbility(ByteBuffer _bb, IFollowShooterJellyFishAbility obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterJellyFishAbility __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EJellyFishAbilityType Abilities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return EJellyFishAbilityType.Shine;
		}
		return (EJellyFishAbilityType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EJellyFishAbilityType> GetAbilitiesBytes()
	{
		return __p.__vector_as_span<EJellyFishAbilityType>(6, 1);
	}

	public EJellyFishAbilityType[] GetAbilitiesArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EJellyFishAbilityType[] array = new EJellyFishAbilityType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EJellyFishAbilityType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<IFollowShooterJellyFishAbility> CreateIFollowShooterJellyFishAbility(FlatBufferBuilder builder, EFollowShooterType Type = EFollowShooterType.JellyFish, VectorOffset AbilitiesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAbilities(builder, AbilitiesOffset);
		AddType(builder, Type);
		return EndIFollowShooterJellyFishAbility(builder);
	}

	public static void StartIFollowShooterJellyFishAbility(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EFollowShooterType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAbilities(FlatBufferBuilder builder, VectorOffset abilitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, abilitiesOffset.Value, 0);
	}

	public static VectorOffset CreateAbilitiesVector(FlatBufferBuilder builder, EJellyFishAbilityType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAbilitiesVectorBlock(FlatBufferBuilder builder, EJellyFishAbilityType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EJellyFishAbilityType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAbilitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<EJellyFishAbilityType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EJellyFishAbilityType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAbilitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EJellyFishAbilityType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAbilitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static Offset<IFollowShooterJellyFishAbility> EndIFollowShooterJellyFishAbility(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowShooterJellyFishAbility>(builder.EndTable());
	}

	public IFollowShooterJellyFishAbilityT UnPack()
	{
		IFollowShooterJellyFishAbilityT followShooterJellyFishAbilityT = new IFollowShooterJellyFishAbilityT();
		UnPackTo(followShooterJellyFishAbilityT);
		return followShooterJellyFishAbilityT;
	}

	public void UnPackTo(IFollowShooterJellyFishAbilityT _o)
	{
		_o.Type = Type;
		_o.Abilities = new List<EJellyFishAbilityType>();
		for (int i = 0; i < AbilitiesLength; i++)
		{
			_o.Abilities.Add(Abilities(i));
		}
	}

	public static Offset<IFollowShooterJellyFishAbility> Pack(FlatBufferBuilder builder, IFollowShooterJellyFishAbilityT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset abilitiesOffset = default;
		if (_o.Abilities != null)
		{
			EJellyFishAbilityType[] data = _o.Abilities.ToArray();
			abilitiesOffset = CreateAbilitiesVector(builder, data);
		}
		return CreateIFollowShooterJellyFishAbility(builder, _o.Type, abilitiesOffset);
	}
}
