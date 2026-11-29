using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Level;

public struct ISubWpMapConfig : IFlatbufferObject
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

	public string Name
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

	public string ContentPath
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

	public bool IsTest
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISubWpMapConfig GetRootAsISubWpMapConfig(ByteBuffer _bb)
	{
		return GetRootAsISubWpMapConfig(_bb, default);
	}

	public static ISubWpMapConfig GetRootAsISubWpMapConfig(ByteBuffer _bb, ISubWpMapConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubWpMapConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetContentPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetContentPathArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ISubWpMapConfig> CreateISubWpMapConfig(FlatBufferBuilder builder, int Id = 0, StringOffset NameOffset = default(StringOffset), StringOffset ContentPathOffset = default(StringOffset), bool IsTest = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddContentPath(builder, ContentPathOffset);
		AddName(builder, NameOffset);
		AddId(builder, Id);
		AddIsTest(builder, IsTest);
		return EndISubWpMapConfig(builder);
	}

	public static void StartISubWpMapConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static void AddContentPath(FlatBufferBuilder builder, StringOffset contentPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, contentPathOffset.Value, 0);
	}

	public static void AddIsTest(FlatBufferBuilder builder, bool isTest)
	{
		builder.AddBool(3, isTest, false);
	}

	public static Offset<ISubWpMapConfig> EndISubWpMapConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubWpMapConfig>(builder.EndTable());
	}

	public ISubWpMapConfigT UnPack()
	{
		ISubWpMapConfigT subWpMapConfigT = new ISubWpMapConfigT();
		UnPackTo(subWpMapConfigT);
		return subWpMapConfigT;
	}

	public void UnPackTo(ISubWpMapConfigT _o)
	{
		_o.Id = Id;
		_o.Name = Name;
		_o.ContentPath = ContentPath;
		_o.IsTest = IsTest;
	}

	public static Offset<ISubWpMapConfig> Pack(FlatBufferBuilder builder, ISubWpMapConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		StringOffset contentPathOffset = ((_o.ContentPath == null) ? default(StringOffset) : builder.CreateString(_o.ContentPath));
		return CreateISubWpMapConfig(builder, _o.Id, nameOffset, contentPathOffset, _o.IsTest);
	}
}
