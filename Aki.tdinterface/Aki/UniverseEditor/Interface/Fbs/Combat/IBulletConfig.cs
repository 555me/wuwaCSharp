using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Combat;

public struct IBulletConfig : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBulletConfig GetRootAsIBulletConfig(ByteBuffer _bb)
	{
		return GetRootAsIBulletConfig(_bb, default);
	}

	public static IBulletConfig GetRootAsIBulletConfig(ByteBuffer _bb, IBulletConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBulletConfig __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IBulletConfig> CreateIBulletConfig(FlatBufferBuilder builder, int Id = 0, StringOffset NameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddName(builder, NameOffset);
		AddId(builder, Id);
		return EndIBulletConfig(builder);
	}

	public static void StartIBulletConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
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

	public static Offset<IBulletConfig> EndIBulletConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBulletConfig>(builder.EndTable());
	}

	public IBulletConfigT UnPack()
	{
		IBulletConfigT bulletConfigT = new IBulletConfigT();
		UnPackTo(bulletConfigT);
		return bulletConfigT;
	}

	public void UnPackTo(IBulletConfigT _o)
	{
		_o.Id = Id;
		_o.Name = Name;
	}

	public static Offset<IBulletConfig> Pack(FlatBufferBuilder builder, IBulletConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		return CreateIBulletConfig(builder, _o.Id, nameOffset);
	}
}
