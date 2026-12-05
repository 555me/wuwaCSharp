using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAnimalModel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EModelType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EModelType.LevelPrefab;
			}
			return (EModelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string BlueprintPath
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

	public IMeshAnimalModel? AnimalModel
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMeshAnimalModel).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string Abp
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAnimalModel GetRootAsIAnimalModel(ByteBuffer _bb)
	{
		return GetRootAsIAnimalModel(_bb, default);
	}

	public static IAnimalModel GetRootAsIAnimalModel(ByteBuffer _bb, IAnimalModel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAnimalModel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBlueprintPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBlueprintPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetAbpBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetAbpArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IAnimalModel> CreateIAnimalModel(FlatBufferBuilder builder, EModelType Type = EModelType.LevelPrefab, StringOffset BlueprintPathOffset = default(StringOffset), Offset<IMeshAnimalModel> AnimalModelOffset = default(Offset<IMeshAnimalModel>), StringOffset AbpOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddAbp(builder, AbpOffset);
		AddAnimalModel(builder, AnimalModelOffset);
		AddBlueprintPath(builder, BlueprintPathOffset);
		AddType(builder, Type);
		return EndIAnimalModel(builder);
	}

	public static void StartIAnimalModel(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EModelType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBlueprintPath(FlatBufferBuilder builder, StringOffset blueprintPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, blueprintPathOffset.Value, 0);
	}

	public static void AddAnimalModel(FlatBufferBuilder builder, Offset<IMeshAnimalModel> animalModelOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, animalModelOffset.Value, 0);
	}

	public static void AddAbp(FlatBufferBuilder builder, StringOffset abpOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, abpOffset.Value, 0);
	}

	public static Offset<IAnimalModel> EndIAnimalModel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAnimalModel>(builder.EndTable());
	}

	public IAnimalModelT UnPack()
	{
		IAnimalModelT animalModelT = new IAnimalModelT();
		UnPackTo(animalModelT);
		return animalModelT;
	}

	public void UnPackTo(IAnimalModelT _o)
	{
		_o.Type = Type;
		_o.BlueprintPath = BlueprintPath;
		_o.AnimalModel = (AnimalModel.HasValue ? AnimalModel.Value.UnPack() : null);
		_o.Abp = Abp;
	}

	public static Offset<IAnimalModel> Pack(FlatBufferBuilder builder, IAnimalModelT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset blueprintPathOffset = ((_o.BlueprintPath == null) ? default(StringOffset) : builder.CreateString(_o.BlueprintPath));
		Offset<IMeshAnimalModel> animalModelOffset = ((_o.AnimalModel == null) ? default(Offset<IMeshAnimalModel>) : IMeshAnimalModel.Pack(builder, _o.AnimalModel));
		StringOffset abpOffset = ((_o.Abp == null) ? default(StringOffset) : builder.CreateString(_o.Abp));
		return CreateIAnimalModel(builder, _o.Type, blueprintPathOffset, animalModelOffset, abpOffset);
	}
}
