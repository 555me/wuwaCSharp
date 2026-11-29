using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRestorePhantomFormation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TeleportEntityId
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

	public bool RetainPhantom
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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

	public static IRestorePhantomFormation GetRootAsIRestorePhantomFormation(ByteBuffer _bb)
	{
		return GetRootAsIRestorePhantomFormation(_bb, default);
	}

	public static IRestorePhantomFormation GetRootAsIRestorePhantomFormation(ByteBuffer _bb, IRestorePhantomFormation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRestorePhantomFormation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRestorePhantomFormation> CreateIRestorePhantomFormation(FlatBufferBuilder builder, int TeleportEntityId = 0, bool RetainPhantom = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTeleportEntityId(builder, TeleportEntityId);
		AddNullMask(builder, NullMask);
		AddRetainPhantom(builder, RetainPhantom);
		return EndIRestorePhantomFormation(builder);
	}

	public static void StartIRestorePhantomFormation(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTeleportEntityId(FlatBufferBuilder builder, int teleportEntityId)
	{
		builder.AddInt(0, teleportEntityId, 0);
	}

	public static void AddRetainPhantom(FlatBufferBuilder builder, bool retainPhantom)
	{
		builder.AddBool(1, retainPhantom, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IRestorePhantomFormation> EndIRestorePhantomFormation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRestorePhantomFormation>(builder.EndTable());
	}

	public IRestorePhantomFormationT UnPack()
	{
		IRestorePhantomFormationT restorePhantomFormationT = new IRestorePhantomFormationT();
		UnPackTo(restorePhantomFormationT);
		return restorePhantomFormationT;
	}

	public void UnPackTo(IRestorePhantomFormationT _o)
	{
		_o.TeleportEntityId = TeleportEntityId;
		_o.RetainPhantom = RetainPhantom;
		_o.NullMask = NullMask;
	}

	public static Offset<IRestorePhantomFormation> Pack(FlatBufferBuilder builder, IRestorePhantomFormationT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRestorePhantomFormation(builder, _o.TeleportEntityId, _o.RetainPhantom, _o.NullMask);
	}
}
