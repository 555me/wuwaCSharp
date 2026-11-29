using System;
using Aki.UniverseEditor.Interface.Fbs.Editor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityDescription : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Category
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

	public ETdDeveloper Owner
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETdDeveloper.None;
			}
			return (ETdDeveloper)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Status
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

	public string Description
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

	public static IEntityDescription GetRootAsIEntityDescription(ByteBuffer _bb)
	{
		return GetRootAsIEntityDescription(_bb, default);
	}

	public static IEntityDescription GetRootAsIEntityDescription(ByteBuffer _bb, IEntityDescription obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityDescription __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCategoryBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetCategoryArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetStatusBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetStatusArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IEntityDescription> CreateIEntityDescription(FlatBufferBuilder builder, StringOffset CategoryOffset = default(StringOffset), ETdDeveloper Owner = ETdDeveloper.None, StringOffset StatusOffset = default(StringOffset), StringOffset DescriptionOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDescription(builder, DescriptionOffset);
		AddStatus(builder, StatusOffset);
		AddCategory(builder, CategoryOffset);
		AddOwner(builder, Owner);
		return EndIEntityDescription(builder);
	}

	public static void StartIEntityDescription(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddCategory(FlatBufferBuilder builder, StringOffset categoryOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, categoryOffset.Value, 0);
	}

	public static void AddOwner(FlatBufferBuilder builder, ETdDeveloper owner)
	{
		builder.AddByte(1, (byte)owner, (byte)0);
	}

	public static void AddStatus(FlatBufferBuilder builder, StringOffset statusOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, statusOffset.Value, 0);
	}

	public static void AddDescription(FlatBufferBuilder builder, StringOffset descriptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, descriptionOffset.Value, 0);
	}

	public static Offset<IEntityDescription> EndIEntityDescription(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityDescription>(builder.EndTable());
	}

	public IEntityDescriptionT UnPack()
	{
		IEntityDescriptionT entityDescriptionT = new IEntityDescriptionT();
		UnPackTo(entityDescriptionT);
		return entityDescriptionT;
	}

	public void UnPackTo(IEntityDescriptionT _o)
	{
		_o.Category = Category;
		_o.Owner = Owner;
		_o.Status = Status;
		_o.Description = Description;
	}

	public static Offset<IEntityDescription> Pack(FlatBufferBuilder builder, IEntityDescriptionT _o)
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
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset categoryOffset = ((_o.Category == null) ? default(StringOffset) : builder.CreateString(_o.Category));
		StringOffset statusOffset = ((_o.Status == null) ? default(StringOffset) : builder.CreateString(_o.Status));
		StringOffset descriptionOffset = ((_o.Description == null) ? default(StringOffset) : builder.CreateString(_o.Description));
		return CreateIEntityDescription(builder, categoryOffset, _o.Owner, statusOffset, descriptionOffset);
	}
}
