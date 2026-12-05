using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFoxPickUp : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DataTableIndex
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool MouthOpen
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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

	public static IFoxPickUp GetRootAsIFoxPickUp(ByteBuffer _bb)
	{
		return GetRootAsIFoxPickUp(_bb, default);
	}

	public static IFoxPickUp GetRootAsIFoxPickUp(ByteBuffer _bb, IFoxPickUp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFoxPickUp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFoxPickUp> CreateIFoxPickUp(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, int DataTableIndex = 0, bool MouthOpen = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDataTableIndex(builder, DataTableIndex);
		AddNullMask(builder, NullMask);
		AddMouthOpen(builder, MouthOpen);
		AddType(builder, Type);
		return EndIFoxPickUp(builder);
	}

	public static void StartIFoxPickUp(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDataTableIndex(FlatBufferBuilder builder, int dataTableIndex)
	{
		builder.AddInt(1, dataTableIndex, 0);
	}

	public static void AddMouthOpen(FlatBufferBuilder builder, bool mouthOpen)
	{
		builder.AddBool(2, mouthOpen, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IFoxPickUp> EndIFoxPickUp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFoxPickUp>(builder.EndTable());
	}

	public IFoxPickUpT UnPack()
	{
		IFoxPickUpT foxPickUpT = new IFoxPickUpT();
		UnPackTo(foxPickUpT);
		return foxPickUpT;
	}

	public void UnPackTo(IFoxPickUpT _o)
	{
		_o.Type = Type;
		_o.DataTableIndex = DataTableIndex;
		_o.MouthOpen = MouthOpen;
		_o.NullMask = NullMask;
	}

	public static Offset<IFoxPickUp> Pack(FlatBufferBuilder builder, IFoxPickUpT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFoxPickUp(builder, _o.Type, _o.DataTableIndex, _o.MouthOpen, _o.NullMask);
	}
}
