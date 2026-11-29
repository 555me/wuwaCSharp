using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IElementalBoxConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EElementalType ElementalType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EElementalType.Fire;
			}
			return (EElementalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Priority
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string InitState
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string CustomBoxPrefab
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IElementalBoxConfig GetRootAsIElementalBoxConfig(ByteBuffer _bb)
	{
		return GetRootAsIElementalBoxConfig(_bb, default);
	}

	public static IElementalBoxConfig GetRootAsIElementalBoxConfig(ByteBuffer _bb, IElementalBoxConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalBoxConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetInitStateBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetInitStateArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetCustomBoxPrefabBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetCustomBoxPrefabArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public static Offset<IElementalBoxConfig> CreateIElementalBoxConfig(FlatBufferBuilder builder, int Id = 0, StringOffset DescOffset = default(StringOffset), EElementalType ElementalType = EElementalType.Fire, int Priority = 0, StringOffset InitStateOffset = default(StringOffset), StringOffset CustomBoxPrefabOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddCustomBoxPrefab(builder, CustomBoxPrefabOffset);
		AddInitState(builder, InitStateOffset);
		AddPriority(builder, Priority);
		AddDesc(builder, DescOffset);
		AddId(builder, Id);
		AddElementalType(builder, ElementalType);
		return EndIElementalBoxConfig(builder);
	}

	public static void StartIElementalBoxConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddDesc(FlatBufferBuilder builder, StringOffset descOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, descOffset.Value, 0);
	}

	public static void AddElementalType(FlatBufferBuilder builder, EElementalType elementalType)
	{
		builder.AddByte(2, (byte)elementalType, (byte)0);
	}

	public static void AddPriority(FlatBufferBuilder builder, int priority)
	{
		builder.AddInt(3, priority, 0);
	}

	public static void AddInitState(FlatBufferBuilder builder, StringOffset initStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, initStateOffset.Value, 0);
	}

	public static void AddCustomBoxPrefab(FlatBufferBuilder builder, StringOffset customBoxPrefabOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, customBoxPrefabOffset.Value, 0);
	}

	public static Offset<IElementalBoxConfig> EndIElementalBoxConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalBoxConfig>(builder.EndTable());
	}

	public IElementalBoxConfigT UnPack()
	{
		IElementalBoxConfigT elementalBoxConfigT = new IElementalBoxConfigT();
		UnPackTo(elementalBoxConfigT);
		return elementalBoxConfigT;
	}

	public void UnPackTo(IElementalBoxConfigT _o)
	{
		_o.Id = Id;
		_o.Desc = Desc;
		_o.ElementalType = ElementalType;
		_o.Priority = Priority;
		_o.InitState = InitState;
		_o.CustomBoxPrefab = CustomBoxPrefab;
	}

	public static Offset<IElementalBoxConfig> Pack(FlatBufferBuilder builder, IElementalBoxConfigT _o)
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
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset descOffset = ((_o.Desc == null) ? default(StringOffset) : builder.CreateString(_o.Desc));
		StringOffset initStateOffset = ((_o.InitState == null) ? default(StringOffset) : builder.CreateString(_o.InitState));
		StringOffset customBoxPrefabOffset = ((_o.CustomBoxPrefab == null) ? default(StringOffset) : builder.CreateString(_o.CustomBoxPrefab));
		return CreateIElementalBoxConfig(builder, _o.Id, descOffset, _o.ElementalType, _o.Priority, initStateOffset, customBoxPrefabOffset);
	}
}
